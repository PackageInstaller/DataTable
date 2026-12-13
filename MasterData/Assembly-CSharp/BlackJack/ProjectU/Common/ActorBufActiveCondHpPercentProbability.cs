using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHpPercentProbability : ActorBufActiveCondBase
{
	private readonly int _0024MG;

	private readonly int _0024nG;

	public ActorBufActiveCondHpPercentProbability(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024MG = _1.CondParam1;
		_0024nG = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (((IBattleActorCompOwner)_1._0024al())._0024tNC()._0024NAd(10000) < _0024Yj(_1._0024al()))
		{
			return true;
		}
		return false;
	}

	private int _0024Yj(BattleActorChar _1)
	{
		int num = _1.GetHpPercent() * _0024nG / 10000;
		return _0024MG + num;
	}
}
