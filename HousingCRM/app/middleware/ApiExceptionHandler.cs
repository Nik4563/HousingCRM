using HousingCRM.App.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace HousingCRM.App.Middleware;

public class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken token)
    {
        var (code, title, detail) = error switch
        {
            NotFoundException => (404, "Объект не найден", error.Message),
            BusinessRuleException => (409, "Нарушение правил обработки заявки", error.Message),
            DbUpdateConcurrencyException => (409, "Заявка изменилась", "Обновите данные и повторите запрос."),
            _ => (500, "Ошибка сервера", "Не удалось выполнить операцию.")
        };
        await Results.Problem(statusCode: code, title: title, detail: detail).ExecuteAsync(context);
        return true;
    }
}
