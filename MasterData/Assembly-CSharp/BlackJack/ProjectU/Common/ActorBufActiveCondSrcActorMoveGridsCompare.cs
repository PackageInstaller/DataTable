using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSrcActorMoveGridsCompare : ActorBufActiveCondBase
{
	private readonly int _0024Lh;

	public ActorBufActiveCondSrcActorMoveGridsCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Lh = p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		int p2 = p1._0024al()._0024AkC();
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar != null)
		{
			foreach (ActorBufStoreValueBySkillFromMoveGrids item in battleActorChar._0024NhC<ActorBufStoreValueBySkillFromMoveGrids>(BufFuncType.BufFuncType_StoreValueBySkillFromMoveGrids))
			{
				if (PropertyCompare._0024mf(_0024Lh, p2, item.MoveGrid))
				{
					return true;
				}
			}
		}
		return false;
	}
}
