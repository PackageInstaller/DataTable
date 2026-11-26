namespace Lens.Gameplay.UI;

public class MailWebData
{
	public const string ArgsType = "web";

	public string m_showStr;

	public string m_url;

	public MailWebData(string[] strList)
	{
		m_showStr = ((strList.Length > 1) ? strList[1] : "");
		m_url = ((strList.Length > 2) ? strList[2] : "");
	}
}
