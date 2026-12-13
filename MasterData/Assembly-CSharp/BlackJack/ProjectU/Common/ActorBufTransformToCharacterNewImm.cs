using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterNewImm : ActorBufBase
{
	public ActorBufTransformToCharacterNewImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		int num = _0024Ou();
		ActorBufTriggerHelper._0024yu(_1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
	}

	protected int _0024Ou()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
