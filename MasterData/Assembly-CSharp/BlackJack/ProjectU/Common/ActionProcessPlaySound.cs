using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlaySound : ActionProcess
{
	public string m_resName;

	public ActionProcessPlaySound(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PlaySound;
	}
}
