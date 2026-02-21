using System;
using System.IO;
using KVSTORE;
using Xunit;

namespace KVSTORE.Tests;

public class StoreTests
{
    [Fact]
    public void List_WhenEmpty_PrintsNoKeys()
    {
        var (store, dbPath) = CreateStore();
        using (store)
        {
            var output = CaptureConsole(() => store.ListKeys());
            Assert.Contains("(no keys)", output);
        }
        Cleanup(dbPath);
    }

    [Fact]
    public void Add_ThenGet_ReturnsValue()
    {
        var (store, dbPath) = CreateStore();
        using (store)
        {
            store.Add("alpha", "1");
            var output = CaptureConsole(() => store.Get("alpha"));
            Assert.Contains("1", output);
        }
        Cleanup(dbPath);
    }

    [Fact]
    public void Add_ThenList_IncludesKey()
    {
        var (store, dbPath) = CreateStore();
        using (store)
        {
            store.Add("beta", "2");
            var output = CaptureConsole(() => store.ListKeys());
            Assert.Contains("beta", output);
        }
        Cleanup(dbPath);
    }

    [Fact]
    public void Update_ChangesValue()
    {
        var (store, dbPath) = CreateStore();
        using (store)
        {
            store.Add("gamma", "3");
            store.Update("gamma", "4");
            var output = CaptureConsole(() => store.Get("gamma"));
            Assert.Contains("4", output);
        }
        Cleanup(dbPath);
    }

    [Fact]
    public void Remove_DeletesKey()
    {
        var (store, dbPath) = CreateStore();
        using (store)
        {
            store.Add("delta", "5");
            store.Remove("delta");
            var output = CaptureConsole(() => store.Get("delta"));
            Assert.Contains("Key not found", output);
        }
        Cleanup(dbPath);
    }

    private static (Store store, string dbPath) CreateStore()
    {
        string dbPath = CreateTempDbPath();
        return (new Store(dbPath), dbPath);
    }

    private static string CreateTempDbPath()
    {
        string dir = Path.Combine(Path.GetTempPath(), "kvstore-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "store.db");
    }

    private static string CaptureConsole(Action action)
    {
        TextWriter original = Console.Out;
        try
        {
            using var writer = new StringWriter();
            Console.SetOut(writer);
            action();
            return writer.ToString();
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    private static void Cleanup(string dbPath)
    {
        try
        {
            string? dir = Path.GetDirectoryName(dbPath);
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
            }
        }
        catch
        {
            // best-effort cleanup
        }
    }
}
