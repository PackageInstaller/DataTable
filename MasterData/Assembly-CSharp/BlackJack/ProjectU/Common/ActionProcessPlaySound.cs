using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlaySound : ActionProcess
{
	public string m_resName;

	public ActionProcessPlaySound(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PlaySound;
	}
}
