// Copyright (c) 2026 Alza.cz a.s. All rights reserved.
//
// This code is provided solely for technical interview purposes.
// Commercial use and use outside Alza.cz recruitment process is prohibited.

using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UI.Template.Components.Basic;

/// <summary>
/// Wraps IWebElement and acts as a select
/// </summary>
public class DropDownList : BaseComponent
{
    public DropDownList(By locator) : base(locator) { }

    public DropDownList(By locator, ISearchContext searchContext) : base(locator, searchContext) { }

    /// <summary>
    /// Select first option of the drop-down list component.
    /// </summary>
    public void SelectFirst()
    {
        SelectElement selectElement = new(Element);
        List<IWebElement> enabledOptions = GetEnabledOptions(selectElement);
        if (enabledOptions.Count == 0)
        {
            throw new InvalidOperationException("No enabled options are available for selection.");
        }

        string? value = enabledOptions[0].GetAttribute("value");
        if (value is null)
        {
            throw new InvalidOperationException("The first enabled option does not contain a value attribute.");
        }

        selectElement.SelectByValue(value);
    }

    /// <summary>
    /// Select option by index in the drop-down list component.
    /// </summary>
    public void SelectByIndex(int index)
    {
        SelectElement selectElement = new(Element);
        List<IWebElement> enabledOptions = GetEnabledOptions(selectElement);
        if (index < 0 || index >= enabledOptions.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Index is out of range of enabled options.");
        }

        string? value = enabledOptions[index].GetAttribute("value");
        if (value is null)
        {
            throw new InvalidOperationException($"The option at index {index} does not contain a value attribute.");
        }

        selectElement.SelectByValue(value);
    }

    /// <summary>
    /// Select last option of the drop-down list component.
    /// </summary>
    public void SelectLast()
    {
        SelectElement selectElement = new(Element);
        List<IWebElement> enabledOptions = GetEnabledOptions(selectElement);
        if (enabledOptions.Count == 0)
        {
            throw new InvalidOperationException("No enabled options are available for selection.");
        }

        string? value = enabledOptions[^1].GetAttribute("value");
        if (value is null)
        {
            throw new InvalidOperationException("The last enabled option does not contain a value attribute.");
        }

        selectElement.SelectByValue(value);
    }

    /// <summary>
    /// Select next option of the drop-down list component.
    /// </summary>
    /// <returns>True if position was set, false if index of the new set option is out of range.</returns>
    public bool SelectNext()
    {
        SelectElement selectElement = new(Element);
        IList<IWebElement> options = selectElement.Options;
        int currentPosition = options.IndexOf(selectElement.SelectedOption);
        int nextPosition = currentPosition + 1;
        while (nextPosition < options.Count)
        {
            if (options[nextPosition].Enabled)
            {
                selectElement.SelectByIndex(nextPosition);
                return true;
            }

            nextPosition++;
        }

        Logger.LogWarning("Selected value is out of range.");
        return false;
    }

    private static List<IWebElement> GetEnabledOptions(SelectElement selectElement)
    {
        return selectElement.Options.Where(option => option.Enabled).ToList();
    }

    /// <summary>
    /// Select option of the drop-down list component by its value attribute.
    /// </summary>
    /// <param name="value">string representation of the value to be selected</param>
    public void SelectByValue(string value)
    {
        SelectElement selectElement = new(Element);
        selectElement.SelectByValue(value);
    }

    /// <summary>
    /// Select option of the drop-down list component by its text value.
    /// </summary>
    /// <param name="text">the text value to be selected</param>
    public void SelectByText(string text)
    {
        SelectElement selectElement = new(Element);
        selectElement.SelectByText(text);
    }

    /// <summary>
    /// Function returns dictionary of the options.
    /// </summary>
    /// <returns><see cref="Dictionary{int, string}"/> where key is the index of the option and value is text of the option</returns>
    public Dictionary<int, string> GetOptions()
    {
        Dictionary<int, string> options = [];

        SelectElement selectElement = new(Element);
        int optionsCount = selectElement.Options.Count;

        for (int i = 0; i < optionsCount; i++)
            options.Add(i, selectElement.Options[i].Text);

        return options;
    }

    /// <summary>
    /// Function returns value of the selected option.
    /// </summary>
    /// <returns>Value of the selected option</returns>
    public string GetSelectedOptionValue()
    {
        SelectElement selectElement = new(Element);
        return selectElement.SelectedOption.GetDomProperty("value") ?? string.Empty;
    }

    /// <summary>
    /// Function returns text of the selected option.
    /// </summary>
    /// <returns>Text of the selected option</returns>
    public string GetSelectedOptionText()
    {
        SelectElement selectElement = new(Element);
        return selectElement.SelectedOption.Text;
    }
}
