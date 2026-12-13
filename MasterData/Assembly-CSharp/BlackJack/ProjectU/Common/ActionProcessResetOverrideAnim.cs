using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetOverrideAnim : ActionProcess
{
	public int m_actorId;

	public string m_originAnimClipName;

	public ActionProcessResetOverrideAnim(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ResetOverrideAnim;
	}
}
