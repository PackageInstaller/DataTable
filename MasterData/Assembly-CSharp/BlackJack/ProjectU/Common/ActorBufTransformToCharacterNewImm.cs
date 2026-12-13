using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterNewImm : ActorBufBase
{
	public ActorBufTransformToCharacterNewImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		int num = _0024ou();
		ActorBufTriggerHelper._0024Xu(_1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
	}

	protected int _0024ou()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
