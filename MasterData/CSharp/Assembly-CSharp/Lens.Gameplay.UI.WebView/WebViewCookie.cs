using System;

namespace Lens.Gameplay.UI.WebView;

[Serializable]
public class WebViewCookie
{
	public string name;

	public string value;

	public string domain;

	public string path = "/";

	public bool secure;

	public bool httpOnly;

	public bool IsValid => !string.IsNullOrEmpty(name);
}
