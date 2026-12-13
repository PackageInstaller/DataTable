using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondLingMaiGuanZhuCompare : ActorBufActiveCondBase
{
	private readonly int _0024qG;

	private readonly int _0024QG;

	public ActorBufActiveCondLingMaiGuanZhuCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024qG = _1.CondParam1;
		_0024QG = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		int num = _1._0024El()._0024juC(battleActorChar);
		return PropertyCompare._0024Lf(_0024qG, num, _0024QG);
	}
}
