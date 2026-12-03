using Android.App;
using Android.Runtime;

namespace Apps2Samsung.Mobile;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	public override void OnCreate()
	{
		// Material You: native dialogs, pickers and text fields take the wallpaper colours on
		// Android 12+ (no-op before that).
		Google.Android.Material.Color.DynamicColors.ApplyToActivitiesIfAvailable(this);
		base.OnCreate();
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
