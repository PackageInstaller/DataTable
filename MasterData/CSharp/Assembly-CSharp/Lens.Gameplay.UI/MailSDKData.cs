namespace Lens.Gameplay.UI;

public class MailSDKData
{
	public const string ArgsType = "sdk";

	public string m_showStr;

	public string m_apiName;

	public string m_param1;

	public string m_param2;

	public MailSDKData(string[] strList)
	{
		m_showStr = ((strList.Length > 1) ? strList[1] : "");
		m_apiName = ((strList.Length > 2) ? strList[2] : "");
		m_param1 = ((strList.Length > 3) ? strList[3] : "");
		m_param2 = ((strList.Length > 4) ? strList[4] : "");
	}
}
