using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessLoopEffect : ActionProcess
{
	public BattleActorBase m_srcActor;

	public BattleActorBase m_tgtActor;

	public bool m_isAdd;

	public int m_bufInstanceId;

	public int m_bufId;

	public ActionProcessLoopEffect(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_LoopEffect;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, bufId:{m_bufId}";
	}
}
