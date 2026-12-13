using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveDirectionSameAsRecord : ActorBufActiveCondBase
{
	private static readonly List<BufFuncType> _0024sG = new List<BufFuncType> { BufFuncType.BufFuncType_RecordDirectionAfterCastSkill };

	public ActorBufActiveCondMoveDirectionSameAsRecord(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024bl();
		if (battleActorChar == null)
		{
			return false;
		}
		Grid2D grid2D = _0024bJ(battleActorChar);
		if (Grid2D._0024bfb(grid2D, Grid2D.Null))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = _1._0024al();
		IBattleActorEnv battleActorEnv = _1._0024El();
		FightCtx fightCtx = battleActorEnv._0024Udd();
		bool flag = (battleActorChar2._0024HFC() || battleActorChar2._0024iFC()) && fightCtx.CurStage == BattleActionStage.PostActionExec;
		bool num = (fightCtx.ActiveSkill == null) | flag;
		BattleGrid battleGrid = null;
		BattleGrid battleGrid2 = null;
		if (num)
		{
			battleGrid = battleActorChar2._0024TFC();
			battleGrid2 = battleActorChar2._0024SFC();
		}
		else
		{
			MovePassThroughInfo movePassThroughInfo = battleActorEnv._0024vdd();
			if (movePassThroughInfo.m_actorId != battleActorChar2._0024AFC() || movePassThroughInfo.m_path.Count == 0)
			{
				return false;
			}
			battleGrid = movePassThroughInfo.m_path.get_Item(0);
			battleGrid2 = battleActorEnv._0024ZEd(battleActorChar2);
		}
		if (battleGrid == null || battleGrid2 == null)
		{
			return false;
		}
		Grid2D grid2D2 = Grid2D._0024Efb(battleGrid2._0024DH(), battleGrid._0024DH());
		return _0024BJ(grid2D, grid2D2);
	}

	protected Grid2D _0024bJ(BattleActorBase _1)
	{
		foreach (ActorBufBase item in _1._0024ugC(_0024sG))
		{
			if (item._0024zkC() && item is IActorBufRecordDirection actorBufRecordDirection)
			{
				Grid2D grid2D = actorBufRecordDirection._0024JmC();
				if (Grid2D._0024Bfb(grid2D, Grid2D.Null))
				{
					return grid2D;
				}
			}
		}
		return Grid2D.Null;
	}

	protected bool _0024BJ(Grid2D _1, Grid2D _1)
	{
		if (_1.X > 0 && _1.X > 0)
		{
			return true;
		}
		if (_1.X < 0 && _1.X < 0)
		{
			return true;
		}
		if (_1.Y > 0 && _1.Y > 0)
		{
			return true;
		}
		if (_1.Y < 0 && _1.Y < 0)
		{
			return true;
		}
		return false;
	}
}
