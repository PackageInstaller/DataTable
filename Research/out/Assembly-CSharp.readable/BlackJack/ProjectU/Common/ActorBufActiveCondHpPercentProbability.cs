using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHpPercentProbability : ActorBufActiveCondBase
{
	private readonly int _0024MG;

	private readonly int _0024nG;

	public ActorBufActiveCondHpPercentProbability(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024MG = p1.CondParam1;
		_0024nG = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (((IBattleActorCompOwner)p1._0024al())._0024OtC()._0024Rgd(10000) < _0024Yj(p1._0024al()))
		{
			return true;
		}
		return false;
	}

	private int _0024Yj(BattleActorChar p1)
	{
		int num = p1.GetHpPercent() * _0024nG / 10000;
		return _0024MG + num;
	}
}
