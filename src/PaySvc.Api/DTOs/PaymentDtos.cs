namespace PaySvc.Api.DTOs;

public record CreatePaymentRequest(
    int ProviderId,
    string Reference,
    decimal TotalDebtAmount,
    decimal AmountToPay,
    Dictionary<string, object>? Metadata
);
