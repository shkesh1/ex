using System.Text;
using Microsoft.EntityFrameworkCore;
using TourAgency.WinForms.Data;
using TourAgency.WinForms.Models;

namespace TourAgency.WinForms.Services;

public sealed class BookingService
{
    private readonly TourAgencyContext _context;

    public BookingService(TourAgencyContext context)
    {
        _context = context;
    }

    public async Task<BookingRequest> CreateRequestAsync(
        int tourId,
        DateTime requestedDate,
        string fullName,
        int age,
        string passportNumber,
        string? internationalPassportNumber,
        CancellationToken cancellationToken = default)
    {
        var tour = await _context.Tours
            .Include(t => t.Country)
            .FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            throw new InvalidOperationException("Выбранный тур не найден.");
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new InvalidOperationException("ФИО клиента обязательно.");
        }

        if (string.IsNullOrWhiteSpace(passportNumber))
        {
            throw new InvalidOperationException("Паспортные данные обязательны.");
        }

        if (tour.Country?.IsForeign == true && string.IsNullOrWhiteSpace(internationalPassportNumber))
        {
            throw new InvalidOperationException("Для заграничного тура обязателен загранпаспорт.");
        }

        var approvedCount = await _context.BookingRequests
            .CountAsync(r => r.TourId == tourId && r.Status == BookingStatus.Approved, cancellationToken);
        var status = approvedCount < tour.Capacity ? BookingStatus.Approved : BookingStatus.Rejected;
        var organizerComment = status == BookingStatus.Approved
            ? "Бронирование подтверждено организатором."
            : "Нет свободных мест, предложите альтернативный тур или дату.";

        var client = new Client
        {
            FullName = fullName.Trim(),
            Age = age,
            PassportNumber = passportNumber.Trim(),
            InternationalPassportNumber = string.IsNullOrWhiteSpace(internationalPassportNumber)
                ? null
                : internationalPassportNumber.Trim()
        };

        var request = new BookingRequest
        {
            TourId = tourId,
            Client = client,
            RequestedDate = requestedDate.Date,
            Status = status,
            OrganizerComment = organizerComment,
            CreatedAt = DateTime.UtcNow
        };

        _context.BookingRequests.Add(request);
        await _context.SaveChangesAsync(cancellationToken);
        return request;
    }

    public async Task<List<TourRequestDto>> GetRequestsByTourAsync(int tourId, CancellationToken cancellationToken = default)
    {
        return await _context.BookingRequests
            .AsNoTracking()
            .Where(r => r.TourId == tourId)
            .Include(r => r.Client)
            .Include(r => r.Tour)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new TourRequestDto
            {
                RequestId = r.BookingRequestId,
                TourName = r.Tour.TourName,
                ClientFullName = r.Client.FullName,
                RequestedDate = r.RequestedDate,
                CreatedAt = r.CreatedAt,
                Status = r.Status,
                OrganizerComment = r.OrganizerComment ?? string.Empty
            })
            .ToListAsync(cancellationToken);
    }

    public async Task ExportRequestsToTextFileAsync(int tourId, string filePath, CancellationToken cancellationToken = default)
    {
        var requests = await GetRequestsByTourAsync(tourId, cancellationToken);
        var tour = await _context.Tours.AsNoTracking().FirstOrDefaultAsync(t => t.TourId == tourId, cancellationToken);

        if (tour is null)
        {
            throw new InvalidOperationException("Тур не найден для экспорта.");
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Заявки по туру: {tour.TourName}");
        sb.AppendLine($"Дата формирования файла: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine(new string('-', 100));

        if (requests.Count == 0)
        {
            sb.AppendLine("По выбранному туру заявок нет.");
        }
        else
        {
            foreach (var request in requests)
            {
                sb.AppendLine(
                    $"ID={request.RequestId}; Клиент={request.ClientFullName}; " +
                    $"Желаемая дата={request.RequestedDate:dd.MM.yyyy}; " +
                    $"Статус={request.Status}; Комментарий={request.OrganizerComment}");
            }
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8, cancellationToken);
    }
}
