using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDmgHpPercent : ActorBufActiveCondBase
{
	private readonly int _0024kG;

	private readonly int _0024KG;

	public ActorBufActiveCondDmgHpPercent(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024kG = _1.CondParam1;
		_0024KG = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		return PropertyCompare._0024mf((PropertyCompare.CompareOperator)_0024kG, battleActorChar._0024pBC().HpPercent, _0024KG);
	}
}
