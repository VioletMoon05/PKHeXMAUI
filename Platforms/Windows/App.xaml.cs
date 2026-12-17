using System.Runtime.CompilerServices;

namespace PKHeXMAUI.WinUI;

/// <summary>
/// Writes startup steps and errors to pkhex-log.txt next to the EXE.
/// </summary>
internal static class StartupLog
{
	private static int exceptionCount;

	public static void Write(string message)
	{
		try
		{
			var folder = System.IO.Path.GetDirectoryName(Environment.ProcessPath) ?? System.IO.Path.GetTempPath();
			File.AppendAllText(System.IO.Path.Combine(folder, "pkhex-log.txt"), $"{DateTime.Now:HH:mm:ss.fff} {message}{Environment.NewLine}");
		}
		catch { }
	}

	[ModuleInitializer]
	internal static void Init()
	{
		// Single-file: point the Windows App SDK at the extraction folder
		Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", AppContext.BaseDirectory);
		Write("=== start ===");
		Write("BaseDirectory: " + AppContext.BaseDirectory);
		Write("PRI files: " + string.Join(", ", Directory.GetFiles(AppContext.BaseDirectory, "*.pri").Select(f => System.IO.Path.GetFileName(f))));
		AppDomain.CurrentDomain.UnhandledException += (_, e) => Write("UNHANDLED: " + e.ExceptionObject);
		AppDomain.CurrentDomain.FirstChanceException += (_, e) =>
		{
			if (Interlocked.Increment(ref exceptionCount) <= 20) Write("EXCEPTION: " + e.Exception);
		};
		AppDomain.CurrentDomain.ProcessExit += (_, _) => Write("process exit");
	}
}

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : MauiWinUIApplication
{
	/// <summary>
	/// Initializes the singleton application object.  This is the first line of authored code
	/// executed, and as such is the logical equivalent of main() or WinMain().
	/// </summary>
	public App()
	{
		StartupLog.Write("App constructor");
		UnhandledException += (_, e) => StartupLog.Write("XAML UNHANDLED: " + e.Message + Environment.NewLine + e.Exception);
		this.InitializeComponent();
		StartupLog.Write("InitializeComponent OK");
	}

	protected override MauiApp CreateMauiApp()
	{
		StartupLog.Write("CreateMauiApp");
		var app = MauiProgram.CreateMauiApp();
		StartupLog.Write("CreateMauiApp OK");
		return app;
	}

	protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
	{
		base.OnLaunched(args);
		StartupLog.Write("OnLaunched OK");
	}
}
