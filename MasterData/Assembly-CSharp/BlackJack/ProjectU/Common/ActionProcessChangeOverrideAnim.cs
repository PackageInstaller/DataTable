using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeOverrideAnim : ActionProcess
{
	public int m_actorId;

	public string m_originAnimClipName;

	public string m_overrideAnimClipName;

	public ActionProcessChangeOverrideAnim(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeOverrideAnim;
	}
}
