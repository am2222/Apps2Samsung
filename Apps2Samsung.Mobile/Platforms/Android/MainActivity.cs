using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Apps2Samsung.Mobile.Services;

namespace Apps2Samsung.Mobile;

// apps2samsung:// install links (#1066): a browser or another app hands them to this activity.
[IntentFilter(new[] { Intent.ActionView },
    Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
    DataScheme = "apps2samsung")]
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        InstallLinkInbox.Deliver(Intent?.DataString);
    }

    // MAUI swaps the splash theme for its main (Material 3) theme inside OnCreate, which drops the
    // Material You overlay DynamicColors put on at launch. Put it back on whatever theme is set, so
    // the status bar, tab indicator and native dialogs take the wallpaper colours (Android 12+).
    public override void SetTheme(int resid)
    {
        base.SetTheme(resid);
        Google.Android.Material.Color.DynamicColors.ApplyToActivityIfAvailable(this);
        // Android 12+: the status bar is page-coloured (values-v31/colors.xml), so its icons go
        // dark in the light theme (values-v31/styles.xml).
        if (OperatingSystem.IsAndroidVersionAtLeast(31))
            Theme?.ApplyStyle(Resource.Style.StatusBarOverlay, true);
    }

    // SingleTop: a link while the app runs comes here instead of a new activity.
    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        InstallLinkInbox.Deliver(intent?.DataString);
    }

    protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        LocalFilePicker.OnActivityResult(requestCode, resultCode, data);
    }
}
