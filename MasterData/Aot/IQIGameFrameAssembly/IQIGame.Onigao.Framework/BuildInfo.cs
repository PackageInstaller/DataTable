using UnityEngine;

namespace IQIGame.Onigao.Framework;

[CreateAssetMenu(menuName = "AutoBuild/IQIGame BuildInfo")]
public class BuildInfo : ScriptableObject
{
	[SerializeField]
	private string m_FileName = "BuildInfo";

	[SerializeField]
	private string m_SDKName = "Builtin";

	[SerializeField]
	private string m_ChannelName = "none";

	[SerializeField]
	private string m_LoginUrl;

	[SerializeField]
	private string m_PayNotifyUrl;

	[SerializeField]
	private string m_ResourceUrl;

	[SerializeField]
	private string m_CheckVersionPath;

	[SerializeField]
	private string m_GameUpdatePath;

	[SerializeField]
	private string m_MediaPath;

	[SerializeField]
	private string m_UpdateAppPath;

	public string FileName => m_FileName;

	public string SDKName => m_SDKName;

	public string ChannelName => m_ChannelName;

	public string LoginUrl => m_LoginUrl;

	public string PayNotifyUrl => m_PayNotifyUrl;

	public string CheckVersionUrl => CombineResUrl(m_ResourceUrl, m_CheckVersionPath);

	public string GameUpdateUrl => CombineResUrl(m_ResourceUrl, m_GameUpdatePath);

	public string MediaUrl => CombineResUrl(m_ResourceUrl, m_MediaPath);

	public string UpdateAppUrl => CombineResUrl(m_ResourceUrl, m_UpdateAppPath);

	private string CombineResUrl(string prefix, string ext)
	{
		if (ext.StartsWith("http"))
		{
			return ext;
		}
		if (ext.Length == 0)
		{
			return prefix;
		}
		return prefix + "/" + ext;
	}
}
