using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTriggerSrcFacilitieImm : ActorBufTriggerable
{
	private bool _0024a
	{
		get
		{
			if (m_confInfo.FuncParams.Count > 0)
			{
				return m_confInfo.FuncParams.get_Item(0) != 0;
			}
			return true;
		}
	}

	public ActorBufTriggerSrcFacilitieImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		BattleActorChar battleActorChar = _0024bl();
		if (battleActorChar != null && battleActorChar is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie)
		{
			battleActorFacilitie.CurrentState._0024WcA(_0024al(), !_0024a);
		}
	}
}
