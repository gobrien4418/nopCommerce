using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Tax;

namespace Nop.Services.Orders;

/// <summary>
/// Container for order placement data. Allows plugins to construct orders
/// from in-memory data without requiring database cart staging.
/// </summary>
public class PlaceOrderContainer
{
    public PlaceOrderContainer()
    {
        Cart = new List<ShoppingCartItem>();
        AppliedDiscounts = new List<Discount>();
        AppliedGiftCards = new List<AppliedGiftCard>();
    }

    /// <summary>
    /// Customer
    /// </summary>
    public Customer Customer { get; set; }

    /// <summary>
    /// Customer language
    /// </summary>
    public Language CustomerLanguage { get; set; }

    /// <summary>
    /// Affiliate identifier
    /// </summary>
    public int AffiliateId { get; set; }

    /// <summary>
    /// Tax display type
    /// </summary>
    public TaxDisplayType CustomerTaxDisplayType { get; set; }

    /// <summary>
    /// Selected currency code
    /// </summary>
    public string CustomerCurrencyCode { get; set; }

    /// <summary>
    /// Customer currency rate
    /// </summary>
    public decimal CustomerCurrencyRate { get; set; }

    /// <summary>
    /// Billing address
    /// </summary>
    public Address BillingAddress { get; set; }

    /// <summary>
    /// Shipping address
    /// </summary>
    public Address ShippingAddress { get; set; }

    /// <summary>
    /// Shipping status
    /// </summary>
    public ShippingStatus ShippingStatus { get; set; }

    /// <summary>
    /// Selected shipping method
    /// </summary>
    public string ShippingMethodName { get; set; }

    /// <summary>
    /// Shipping rate computation method system name
    /// </summary>
    public string ShippingRateComputationMethodSystemName { get; set; }

    /// <summary>
    /// Is pickup in store selected?
    /// </summary>
    public bool PickupInStore { get; set; }

    /// <summary>
    /// Selected pickup address
    /// </summary>
    public Address PickupAddress { get; set; }

    /// <summary>
    /// Is recurring shopping cart
    /// </summary>
    public bool IsRecurringShoppingCart { get; set; }

    /// <summary>
    /// Initial order (used with recurring payments)
    /// </summary>
    public Order InitialOrder { get; set; }

    /// <summary>
    /// Checkout attributes description
    /// </summary>
    public string CheckoutAttributeDescription { get; set; }

    /// <summary>
    /// Checkout attributes XML
    /// </summary>
    public string CheckoutAttributesXml { get; set; }

    /// <summary>
    /// Shopping cart items
    /// </summary>
    public IList<ShoppingCartItem> Cart { get; set; }

    /// <summary>
    /// Applied discounts
    /// </summary>
    public List<Discount> AppliedDiscounts { get; set; }

    /// <summary>
    /// Applied gift cards
    /// </summary>
    public List<AppliedGiftCard> AppliedGiftCards { get; set; }

    /// <summary>
    /// Order subtotal (incl tax)
    /// </summary>
    public decimal OrderSubTotalInclTax { get; set; }

    /// <summary>
    /// Order subtotal (excl tax)
    /// </summary>
    public decimal OrderSubTotalExclTax { get; set; }

    /// <summary>
    /// Subtotal discount (incl tax)
    /// </summary>
    public decimal OrderSubTotalDiscountInclTax { get; set; }

    /// <summary>
    /// Subtotal discount (excl tax)
    /// </summary>
    public decimal OrderSubTotalDiscountExclTax { get; set; }

    /// <summary>
    /// Shipping (incl tax)
    /// </summary>
    public decimal OrderShippingTotalInclTax { get; set; }

    /// <summary>
    /// Shipping (excl tax)
    /// </summary>
    public decimal OrderShippingTotalExclTax { get; set; }

    /// <summary>
    /// Payment additional fee (incl tax)
    /// </summary>
    public decimal PaymentAdditionalFeeInclTax { get; set; }

    /// <summary>
    /// Payment additional fee (excl tax)
    /// </summary>
    public decimal PaymentAdditionalFeeExclTax { get; set; }

    /// <summary>
    /// Tax
    /// </summary>
    public decimal OrderTaxTotal { get; set; }

    /// <summary>
    /// VAT number
    /// </summary>
    public string VatNumber { get; set; }

    /// <summary>
    /// Tax rates
    /// </summary>
    public string TaxRates { get; set; }

    /// <summary>
    /// Order total discount amount
    /// </summary>
    public decimal OrderDiscountAmount { get; set; }

    /// <summary>
    /// Redeemed reward points
    /// </summary>
    public int RedeemedRewardPoints { get; set; }

    /// <summary>
    /// Redeemed reward points amount
    /// </summary>
    public decimal RedeemedRewardPointsAmount { get; set; }

    /// <summary>
    /// Order total
    /// </summary>
    public decimal OrderTotal { get; set; }
}
