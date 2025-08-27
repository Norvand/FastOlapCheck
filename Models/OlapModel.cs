using FastReport.Olap.Web;

namespace OlapCheck.Models;

/// <summary>
/// Model for olap controller.
/// </summary>
public class OlapModel
{
    /// <summary>
    /// Gets or sets reference to grid.
    /// </summary>
    public WebGrid WebGrid { get; set; }
}