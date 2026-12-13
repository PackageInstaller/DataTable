using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayMusic : ActionProcess
{
	public string m_bgm;

	public ActionProcessPlayMusic(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PlayMusic;
	}
}
