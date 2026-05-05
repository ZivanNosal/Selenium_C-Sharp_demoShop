// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using UI.Template.Models;

namespace UI.Template.Data;

public static class TestData
{
    public static TestProduct ParametersTestProduct { get; } = new TestProduct
    {
        ProductCategory = "Accessories",
        ProductName = "Wireless Mouse",
        ProductUrl = "/product/2"
    };

    public static TestProduct CardTestProduct { get; } = new TestProduct
    {
        ProductCategory = "Accessories",
        ProductName = "Gaming Keyboard RGB"
    };

    public static TestProduct CheckoutTestProduct { get; } = new TestProduct
    {
        ProductCategory = "Cameras",
        ProductName = "DSLR Camera X200",
        ProductUrl = "/product/10"
    };

    public static CheckoutCustomer CheckoutTestCustomer { get; } = new CheckoutCustomer
    {
        FirstName = "John",
        LastName = "Doe",
        Street = "x",
        City = "Os",
        ZipCode = "70800",
        DateOfBirth = "2000-01-01",
        Email = "test@test.cz",
        PhoneNumber = "777777777"
    };
}
