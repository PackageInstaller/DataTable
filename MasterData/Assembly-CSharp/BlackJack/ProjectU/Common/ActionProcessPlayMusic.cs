using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayMusic : ActionProcess
{
	public string m_bgm;

	public ActionProcessPlayMusic(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PlayMusic;
	}
}
