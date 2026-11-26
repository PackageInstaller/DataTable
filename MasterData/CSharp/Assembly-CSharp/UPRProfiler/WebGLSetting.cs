using UnityEngine;

namespace UPRProfiler;

public class WebGLSetting : ScriptableObject
{
	[SerializeField]
	private string buildUrl = "";

	private static string _prefix = "Assets/UPRTools/Resources";

	private static string assetPath = "Assets/UPRTools/Resources/WebGLSettings.asset";

	private static string assetFile = "WebGLSettings";

	public string BuildUrl => buildUrl;

	public static WebGLSetting GetInstance()
	{
		return Resources.Load<WebGLSetting>(assetFile);
	}
}
