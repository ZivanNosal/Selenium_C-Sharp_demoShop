// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using UI.Template.Components.Containers;
using UI.Template.Pages;

namespace UI.Template.Tests;

[TestFixture]
public class AdminAddProductTest : BaseTest
{
    [Test]
    public void AdminCanAddNewProductAndVerifyProductDetails()
    {
        // TC3: Add and verify a new product
        // 1. Navigate to the Admin panel.
        // 2. Add a new product with these parameters:
        //    Name = "Camera M25"
        //    Category = "Cameras"
        //    Price = "50.5"
        //    Stock = "5"
        //    Image = "Camera 2"
        //    Description = "Camera"
        // 3. Save the new product.
        // 4. Return from the Admin panel to the demoShop e-shop.
        // 5. Go to the "Cameras" category.
        // 6. Open the detail page for the newly added product "Camera M25".
        // 7. Compare that Name, Price, and Stock match the values entered earlier.

        string expectedProductName = "Camera M25";
        string expectedCategory = "Cameras";
        decimal expectedPrice = 50.5m;
        int expectedStock = 5;
        string expectedImage = "Camera 2";
        string expectedDescription = "Camera";

        HomePage homePage = new();
        homePage.Open();

        AdminPage adminPage = homePage.Header.OpenAdminPage();
        EditProductContainer editProductContainer = adminPage.OpenAddNewProductContainer();

        editProductContainer.SetName(expectedProductName);
        editProductContainer.SelectCategory(expectedCategory);
        editProductContainer.SetPrice((double)expectedPrice);
        editProductContainer.SetStock(expectedStock);
        editProductContainer.SelectImage(expectedImage);
        editProductContainer.SetDescription(expectedDescription);
        editProductContainer.SaveChanges();

        HomePage shopPage = adminPage.GoToEshopHome();
        ProductDetailPage productDetailPage = shopPage.OpenProductByNameFromCategory(expectedCategory, expectedProductName);
        productDetailPage.WaitForReady();

        var actualProduct = productDetailPage.ProductInfoForm.ToProductModel();

        Assert.Multiple(() =>
        {
            Assert.That(actualProduct.Name, Is.EqualTo(expectedProductName), "Product name on detail page should match the created product.");
            Assert.That(actualProduct.Price, Is.EqualTo(expectedPrice), "Product price on detail page does not match the expected value.");
            Assert.That(actualProduct.Stock, Is.EqualTo(expectedStock), "Product stock on detail page does not match the expected value.");
        });
    }
}
