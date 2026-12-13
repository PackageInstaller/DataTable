using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSrcActorMoveGridsCompare : ActorBufActiveCondBase
{
	private readonly int _0024Lh;

	public ActorBufActiveCondSrcActorMoveGridsCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Lh = _1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		int num = _1._0024al()._0024IEC();
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar != null)
		{
			foreach (ActorBufStoreValueBySkillFromMoveGrids item in battleActorChar._0024wBC<ActorBufStoreValueBySkillFromMoveGrids>(BufFuncType.BufFuncType_StoreValueBySkillFromMoveGrids))
			{
				if (PropertyCompare._0024Lf(_0024Lh, num, item.MoveGrid))
				{
					return true;
				}
			}
		}
		return false;
	}
}
