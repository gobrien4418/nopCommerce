namespace Nop.Services.Orders;

/// <summary>
/// Options for controlling order placement behavior.
/// Allows plugins to customize which steps are executed during order processing.
/// </summary>
public class PlaceOrderOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether to skip sending notifications (emails).
    /// Useful for bulk order processing where notifications would be overwhelming.
    /// Default: false (notifications are sent)
    /// </summary>
    public bool SkipNotifications { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to skip clearing the shopping cart after order placement.
    /// Useful when using in-memory cart items that don't exist in the database.
    /// Default: false (cart is cleared)
    /// </summary>
    public bool SkipCartClearing { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to skip inventory adjustment.
    /// Useful when inventory has already been reserved or is managed externally.
    /// Default: false (inventory is adjusted)
    /// </summary>
    public bool SkipInventoryAdjustment { get; set; }

    /// <summary>
    /// Gets the default options (all steps executed)
    /// </summary>
    public static PlaceOrderOptions Default => new();
}
