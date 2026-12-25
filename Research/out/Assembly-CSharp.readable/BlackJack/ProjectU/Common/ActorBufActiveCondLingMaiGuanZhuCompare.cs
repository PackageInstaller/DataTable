using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondLingMaiGuanZhuCompare : ActorBufActiveCondBase
{
	private readonly int _0024qG;

	private readonly int _0024QG;

	public ActorBufActiveCondLingMaiGuanZhuCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024qG = p1.CondParam1;
		_0024QG = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar == null)
		{
			return false;
		}
		int p2 = p1._0024El()._0024mZC(battleActorChar);
		return PropertyCompare._0024mf(_0024qG, p2, _0024QG);
	}
}
