using FastReport.Olap.Web;

namespace OlapCheck.Providers.OlapProviders;

/// <summary>
/// Пример реализации OLAP-провайдера
/// </summary>
public interface ISampleOlapProvider
{
    /// <summary>
    /// Сконфигурировать OLAP-провайдер
    /// </summary>
    /// <returns></returns>
    WebGrid ConfigureOlap();
}
