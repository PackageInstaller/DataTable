using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHpPercent : ActorBufActiveCondBase
{
	private readonly int _0024LG;

	private readonly int _0024mG;

	public ActorBufActiveCondHpPercent(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024LG = _1.CondParam1;
		_0024mG = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		return PropertyCompare._0024mf((PropertyCompare.CompareOperator)_0024LG, battleActorChar.GetHpPercent(), _0024mG);
	}
}
