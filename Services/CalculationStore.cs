using System.Text.Json;
using HeatExchange.Models;

namespace HeatExchange.Services;

public sealed class CalculationStore(IWebHostEnvironment environment)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _directory = Path.Combine(environment.ContentRootPath, "App_Data", "Calculations");

    public async Task<SavedCalculation> SaveAsync(string name, HeatInput input, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_directory);
        var saved = new SavedCalculation(Guid.NewGuid(), name, DateTimeOffset.UtcNow, input);
        var path = GetPath(saved.Id);
        var temporary = path + ".tmp";

        try
        {
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 4096, useAsync: true))
            {
                await JsonSerializer.SerializeAsync(stream, saved, JsonOptions, cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporary, path);
        }
        finally
        {
            File.Delete(temporary);
        }

        return saved;
    }

    public async Task<SavedCalculation?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return await ReadAsync(GetPath(id), cancellationToken);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<SavedCalculation>> ListAsync(CancellationToken cancellationToken)
    {
        if (!Directory.Exists(_directory))
            return [];

        var results = new List<SavedCalculation>();
        foreach (var path in Directory.EnumerateFiles(_directory, "*.json"))
        {
            results.Add(await ReadAsync(path, cancellationToken));
        }
        return results.OrderByDescending(item => item.SavedAt).ToArray();
    }

    private string GetPath(Guid id) => Path.Combine(_directory, id.ToString("N") + ".json");

    private static async Task<SavedCalculation> ReadAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<SavedCalculation>(stream, JsonOptions, cancellationToken)
            ?? throw new InvalidDataException("A saved calculation contains no values.");
    }
}
