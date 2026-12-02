namespace TheSnake.Services;

/// <summary>
/// AdMob banner unit. This is Google's public test ID, which always shows test ads and is safe to use in
/// development. Replace it, and the app ID in Platforms/Android/AndroidManifest.xml, with the real IDs from
/// the AdMob console before a Play Store release.
/// </summary>
public static class AdConfig
{
    public const string BannerUnitId = "ca-app-pub-3940256099942544/9214589741";
}

public interface IAdService
{
    /// <summary>True once consent is settled and the Ads SDK may request ads.</summary>
    bool CanRequestAds { get; }

    /// <summary>True when the player must be offered a Privacy options entry (UMP decides this).</summary>
    bool PrivacyOptionsRequired { get; }

    event EventHandler? StateChanged;

    /// <summary>Runs the consent flow (only shown where the law needs it) and starts the Ads SDK.</summary>
    Task InitializeAsync();

    Task ShowPrivacyOptionsAsync();

    /// <summary>Height in device independent units of an anchored adaptive banner for the given width.</summary>
    double BannerHeight(double widthDp);
}

public enum PurchaseOutcome
{
    Purchased,
    Pending,
    Cancelled,
    NotAvailable,
    Failed,
}

public interface IStoreService
{
    /// <summary>Ad free entitlement. Google Play is the source of truth, this is the cached value.</summary>
    bool IsAdFree { get; }

    string? RemoveAdsPrice { get; }

    event EventHandler? EntitlementChanged;

    /// <summary>Re-reads purchases from Google Play and acknowledges any that need it.</summary>
    Task RefreshAsync();

    Task<PurchaseOutcome> BuyRemoveAdsAsync();
}
