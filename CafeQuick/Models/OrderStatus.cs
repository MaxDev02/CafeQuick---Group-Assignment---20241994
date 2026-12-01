namespace CafeQuick.Models;

// Explicit values preserve existing database records.
public enum OrderStatus
{
    Pending = 0,
    Ready = 1,
    Collected = 2,
    Cancelled = 3
}
