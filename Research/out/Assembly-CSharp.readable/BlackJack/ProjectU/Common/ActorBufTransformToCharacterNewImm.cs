using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterNewImm : ActorBufBase
{
	public ActorBufTransformToCharacterNewImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		int p2 = _0024Pu();
		ActorBufTriggerHelper._0024zu(p1, p2, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
	}

	protected int _0024Pu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
