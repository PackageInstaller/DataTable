using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResetOverrideAnim : ActionProcess
{
	public int m_actorId;

	public string m_originAnimClipName;

	public ActionProcessResetOverrideAnim(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ResetOverrideAnim;
	}
}
