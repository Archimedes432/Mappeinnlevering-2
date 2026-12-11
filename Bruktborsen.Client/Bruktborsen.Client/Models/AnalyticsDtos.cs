namespace Bruktborsen.Client.Models;

public class PriceSuggestionDto
{
    public int CategoryId { get; set; }
    public string Condition { get; set; } = string.Empty;
    public bool HasEnoughData { get; set; }
    public int? SuggestedPrice { get; set; }
    public int NumberOfSales { get; set; }
    public string? Message { get; set; }
}

public class PriceEvaluationDto
{
    public int ListingId { get; set; }
    public string Rating { get; set; } = string.Empty;
    public double NormalizedPrice { get; set; }
    public double? LowerLimit { get; set; }
    public double? UpperLimit { get; set; }
    public int NumberOfSales { get; set; }
}

public class CategoryStatsDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ActiveCount { get; set; }
    public int SoldCount { get; set; }
    public int RemoveCount { get; set; }
    public double? AverageSoldPrice { get; set; }
    public double? MedianSoldPrice  { get; set; }
    public double? StandardDeviationSoldPrice { get; set; }
    public double? AverageDaysToSell { get; set; }
    public double? AverageDiscountPercent { get; set; }
    public double? SalesRate { get; set; }
}

public class PriceHistoryDto
{
    public int ListingId { get; set; }
    public int CurrentPrice { get; set; }
    public List<PriceChangeDto> Changes { get; set;  }
}

public class PriceChangeDto
{
    public int OldPrice { get; set; }
    public int NewPrice { get; set; }
    public DateTime ChangedDate { get; set; }
}