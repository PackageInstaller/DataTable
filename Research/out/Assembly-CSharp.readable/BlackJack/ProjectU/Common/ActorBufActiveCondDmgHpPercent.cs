using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDmgHpPercent : ActorBufActiveCondBase
{
	private readonly int _0024kG;

	private readonly int _0024KG;

	public ActorBufActiveCondDmgHpPercent(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024kG = p1.CondParam1;
		_0024KG = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		return PropertyCompare._0024Mf((PropertyCompare.CompareOperator)_0024kG, battleActorChar._0024GhC().HpPercent, _0024KG);
	}
}
