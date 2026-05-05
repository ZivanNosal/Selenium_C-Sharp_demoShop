// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using System.Globalization;
using OpenQA.Selenium;
using UI.Template.Components.Basic;

namespace UI.Template.Pages;

public class CheckoutPage() : BaseEshopPage("/checkout")
{
    private readonly Simple _checkoutTitle = new(By.XPath("//*[@ko-id='checkout-title']"));
    private readonly Button _payButton = new(By.XPath("//*[@ko-id='pay-button']"));
    private readonly Simple _orderConfirmation = new(By.XPath("//*[@class='order-confirmation']"));
    private readonly Simple _orderTotalValue = new(By.XPath("//*[@ko-id='order-total-value']"));
    private readonly Simple _orderSubtotalValue = new(By.XPath("//*[@ko-id='order-subtotal-value']"));

    private TextInput? _firstName;
    private TextInput? _lastName;
    private TextInput? _street;
    private TextInput? _city;
    private TextInput? _zipCode;
    private TextInput? _dateOfBirth;
    private TextInput? _email;
    private TextInput? _phoneNumber;

    public TextInput FirstName => _firstName ??= new(By.XPath("//*[@ko-id='firstName-input']"));
    public TextInput LastName => _lastName ??= new(By.XPath("//*[@ko-id='lastName-input']"));
    public TextInput Street => _street ??= new(By.XPath("//*[@ko-id='street-input']"));
    public TextInput City => _city ??= new(By.XPath("//*[@ko-id='city-input']"));
    public TextInput ZipCode => _zipCode ??= new(By.XPath("//*[@ko-id='zipCode-input']"));
    public TextInput DateOfBirth => _dateOfBirth ??= new(By.XPath("//*[@ko-id='dateOfBirth-input']"));
    public TextInput Email => _email ??= new(By.XPath("//*[@ko-id='email-input']"));
    public TextInput PhoneNumber => _phoneNumber ??= new(By.XPath("//*[@ko-id='phoneNumber-input']"));

    private readonly Simple _deliveryHomeOption = new(By.XPath("//*[@ko-id='delivery-option-home']"));
    private readonly Simple _deliveryBranchOption = new(By.XPath("//*[@ko-id='delivery-option-branch']"));
    private readonly Simple _deliveryBoxOption = new(By.XPath("//*[@ko-id='delivery-option-box']"));

    private readonly Simple _paymentCreditCardOption = new(By.XPath("//*[@ko-id='payment-option-creditCard']"));
    private readonly Simple _paymentCashOption = new(By.XPath("//*[@ko-id='payment-option-cash']"));
    private readonly Simple _paymentPayPalOption = new(By.XPath("//*[@ko-id='payment-option-paypal']"));

    /// <inheritdoc/>
    public override bool IsReady()
    {
        return base.IsReady() && _checkoutTitle.IsDisplayed();
    }

    /// <summary>
    /// Fills the checkout form with required data.
    /// </summary>
    public void FillCheckoutForm(
        string firstName,
        string lastName,
        string street,
        string city,
        string zipCode,
        string dateOfBirth,
        string email,
        string phoneNumber)
    {
        FirstName.Clear();
        FirstName.SendKeys(firstName);

        LastName.Clear();
        LastName.SendKeys(lastName);

        Street.Clear();
        Street.SendKeys(street);

        City.Clear();
        City.SendKeys(city);

        ZipCode.Clear();
        ZipCode.SendKeys(zipCode);

        DateOfBirth.Clear();
        DateOfBirth.SendKeys(dateOfBirth);

        Email.Clear();
        Email.SendKeys(email);

        PhoneNumber.Clear();
        PhoneNumber.SendKeys(phoneNumber);
    }

    /// <summary>
    /// Selects payment method.
    /// </summary>
    public void SelectPaymentMethod(string paymentMethod)
    {
        switch (paymentMethod?.Trim().ToLowerInvariant())
        {
            case "paypal":
                _paymentPayPalOption.ScrollToAndClick();
                break;
            case "credit card":
            case "creditcard":
            case "credit-card":
                _paymentCreditCardOption.ScrollToAndClick();
                break;
            case "cash":
                _paymentCashOption.ScrollToAndClick();
                break;
            default:
                throw new ArgumentException($"Unknown payment method '{paymentMethod}'", nameof(paymentMethod));
        }
    }

    /// <summary>
    /// Selects delivery method.
    /// </summary>
    public void SelectDeliveryMethod(string deliveryMethod)
    {
        switch (deliveryMethod?.Trim().ToLowerInvariant())
        {
            case "home":
                _deliveryHomeOption.ScrollToAndClick();
                break;
            case "branch":
                _deliveryBranchOption.ScrollToAndClick();
                break;
            case "box":
                _deliveryBoxOption.ScrollToAndClick();
                break;
            default:
                throw new ArgumentException($"Unknown delivery method '{deliveryMethod}'", nameof(deliveryMethod));
        }
    }

    /// <summary>
    /// Submits the checkout form.
    /// </summary>
    public void ClickPay()
    {
        _payButton.ScrollToAndClick();
        Wait.Until(_ => _orderConfirmation.IsDisplayed());
    }

    /// <summary>
    /// Returns true if the order confirmation section is displayed.
    /// </summary>
    public bool IsOrderConfirmationDisplayed() => _orderConfirmation.IsDisplayed();

    /// <summary>
    /// Returns the order total value shown on the confirmation page.
    /// </summary>
    public decimal GetOrderTotal()
    {
        return ParseCurrencyValue(_orderTotalValue.GetText());
    }

    /// <summary>
    /// Returns the order subtotal value shown on the confirmation page.
    /// </summary>
    public decimal GetOrderSubtotal()
    {
        return ParseCurrencyValue(_orderSubtotalValue.GetText());
    }

    private static decimal ParseCurrencyValue(string text)
    {
        string cleaned = text.Replace("$", string.Empty)
                             .Replace("€", string.Empty)
                             .Replace("Kč", string.Empty)
                             .Replace("\u00A0", string.Empty)
                             .Replace(" ", string.Empty)
                             .Trim();

        if (cleaned.Contains(',') && cleaned.Contains('.'))
        {
            if (cleaned.LastIndexOf(',') > cleaned.LastIndexOf('.'))
            {
                cleaned = cleaned.Replace(".", string.Empty).Replace(",", ".");
            }
            else
            {
                cleaned = cleaned.Replace(",", string.Empty);
            }
        }
        else if (cleaned.Contains(','))
        {
            cleaned = cleaned.Replace(",", ".");
        }

        if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
        {
            return result;
        }

        throw new FormatException($"Unable to parse currency value from '{text}'");
    }

    /// <summary>
    /// Returns the full confirmation text which includes payment method information.
    /// </summary>
    public string GetConfirmationText()
    {
        return _orderConfirmation.GetText();
    }
}
