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

	public ActorBufTriggerSrcFacilitieImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		BattleActorChar battleActorChar = _0024bl();
		if (battleActorChar != null && battleActorChar is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie)
		{
			battleActorFacilitie.CurrentState._0024ucA(_0024al(), !_0024a);
		}
	}
}
