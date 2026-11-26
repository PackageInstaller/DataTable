using System.Collections.Generic;
using Vuplex.WebView;

namespace Lens.Gameplay.UI.WebView;

public sealed class WebGameConfig
{
	public string url;

	public List<Cookie> cookies;

	public string jsBridgeScript;

	public bool injectBeforeLoad;

	public bool isFullScreen;

	public bool appendTimestampToUrl;

	public float resolutionScale = 1f;

	public WebViewEngineThrottleConfig engineThrottle = new WebViewEngineThrottleConfig();

	public bool injectAutoplayScript = true;
}
