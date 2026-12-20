namespace HousingCRM.App.Models;

public static class RequestStatus
{
    public const string New = "Новая";
    public const string Assigned = "Назначена";
    public const string InProgress = "В работе";
    public const string Review = "На проверке";
    public const string Closed = "Закрыта";

    public static bool CanTransition(string from, string to) => (from, to) switch
    {
        (Assigned, InProgress) => true,
        (InProgress, Review) => true,
        (Review, Closed or InProgress) => true,
        _ => false
    };
}
