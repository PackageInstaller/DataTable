namespace Lens.Gameplay.UI;

public class MailURLData
{
	public const string ArgsType = "url";

	public string m_showStr;

	public string m_url;

	public int m_questionId;

	public int rwMailId;

	public MailURLData(string[] strList)
	{
		m_showStr = strList[1];
		m_url = strList[2];
		m_questionId = int.Parse(strList[3]);
		rwMailId = int.Parse(strList[4]);
	}
}
