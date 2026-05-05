// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using System.Globalization;
using UI.Template.Data;
using UI.Template.Models;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class CheckoutTest : BaseTest
{
    [Test]
    public void CustomerCanCompleteCheckoutWithPayPal()
    {
        // TC4: Pass through the cart and purchase a product
        // 1. Navigate to the demoEshop.
        // 2. Go to the "Cameras" category.
        // 3. Add the item "DSLR Camera X200" to the cart using the "Add" button.
        // 4. Tap on "Cart" (1 unit should be added to the cart).
        // 5. Verify the product name, price, and quantity in the cart.
        // 6. Tap on "Checkout".
        // 7. Validly fill in all required fields.
        // 8. Payment method: PayPal.
        // 9. Tap on "Pay" and complete the order.
        // 10. On the order confirmation, compare the purchase price and payment method.

        TestProduct checkoutProduct = TestData.CheckoutTestProduct;
        CheckoutCustomer checkoutCustomer = TestData.CheckoutTestCustomer;

        HomePage homePage = new();
        homePage.Open();

        ProductDetailPage productDetailPage = homePage.OpenProductByNameFromCategory(checkoutProduct.ProductCategory, checkoutProduct.ProductName);
        productDetailPage.WaitForReady();

        decimal productPrice = productDetailPage.ProductInfoForm.GetPrice();

        productDetailPage.ProductInfoForm.AddToCart();
        Assert.That(productDetailPage.Header.GetBasketCount(), Is.EqualTo(1), "The product was not added to the basket.");

        productDetailPage.Header.OpenBasketContainer();

        string expectedPriceText = productPrice.ToString("0.00", CultureInfo.InvariantCulture);

        Assert.That(productDetailPage.Header.GetNthProduct(1, out string basketProductName, out string basketProductDetail), Is.True, "The first product was not found in the basket.");
        Assert.That(basketProductName, Is.EqualTo(checkoutProduct.ProductName), "Basket product name does not match the selected product.");
        Assert.That(basketProductDetail, Does.Contain(expectedPriceText), "Basket product price does not match the selected product price.");
        Assert.That(basketProductDetail, Does.Contain("× 1").Or.Contain("x 1"), "Basket quantity should be 1.");

        CheckoutPage checkoutPage = productDetailPage.Header.GoToCheckout();
        checkoutPage.FillCheckoutForm(
            firstName: checkoutCustomer.FirstName,
            lastName: checkoutCustomer.LastName,
            street: checkoutCustomer.Street,
            city: checkoutCustomer.City,
            zipCode: checkoutCustomer.ZipCode,
            dateOfBirth: checkoutCustomer.DateOfBirth,
            email: checkoutCustomer.Email,
            phoneNumber: checkoutCustomer.PhoneNumber);

        checkoutPage.SelectDeliveryMethod("branch");
        checkoutPage.SelectPaymentMethod("PayPal");
        checkoutPage.ClickPay();

        Assert.That(checkoutPage.IsOrderConfirmationDisplayed(), Is.True, "Order confirmation should be displayed after payment.");

        decimal orderTotal = checkoutPage.GetOrderTotal();
        Assert.That(orderTotal, Is.EqualTo(productPrice), "The order total on the confirmation should match the selected product price.");

        string confirmationText = checkoutPage.GetConfirmationText();
        Assert.That(confirmationText, Does.Contain("PayPal"), "The confirmation should display PayPal as the payment method.");
    }
}
