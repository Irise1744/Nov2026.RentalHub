namespace Nov2026.Supermarket.WebApi.Models;

public class CreateCategoryRequestModel
{
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }
}

public class UpsertCategoryRequestModel
{
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }
}

public class UpdateCategoryRequestModel
{
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }
}