using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveDirectionSameAsRecord : ActorBufActiveCondBase
{
	private static readonly List<BufFuncType> _0024sG = new List<BufFuncType> { BufFuncType.BufFuncType_RecordDirectionAfterCastSkill };

	public ActorBufActiveCondMoveDirectionSameAsRecord(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024bl();
		if (battleActorChar == null)
		{
			return false;
		}
		Grid2D p2 = _0024bJ(battleActorChar);
		if (Grid2D._0024hFb(p2, Grid2D.Null))
		{
			return false;
		}
		BattleActorChar battleActorChar2 = p1._0024al();
		IBattleActorEnv battleActorEnv = p1._0024El();
		FightCtx fightCtx = battleActorEnv._0024Wed();
		bool flag = (battleActorChar2._0024dGC() || battleActorChar2._0024DGC()) && fightCtx.CurStage == BattleActionStage.PostActionExec;
		bool num = (fightCtx.ActiveSkill == null) | flag;
		BattleGrid battleGrid = null;
		BattleGrid battleGrid2 = null;
		if (num)
		{
			battleGrid = battleActorChar2._0024pGC();
			battleGrid2 = battleActorChar2._0024oGC();
		}
		else
		{
			MovePassThroughInfo movePassThroughInfo = battleActorEnv._0024xed();
			if (movePassThroughInfo.m_actorId != battleActorChar2._0024wgC() || movePassThroughInfo.m_path.Count == 0)
			{
				return false;
			}
			battleGrid = movePassThroughInfo.m_path.get_Item(0);
			battleGrid2 = battleActorEnv._0024Bgd(battleActorChar2);
		}
		if (battleGrid == null || battleGrid2 == null)
		{
			return false;
		}
		Grid2D p3 = Grid2D._0024KFb(battleGrid2._0024DH(), battleGrid._0024DH());
		return _0024BJ(p2, p3);
	}

	protected Grid2D _0024bJ(BattleActorBase p1)
	{
		foreach (ActorBufBase item in p1._0024qhC(_0024sG))
		{
			if (item._0024WlC() && item is IActorBufRecordDirection actorBufRecordDirection)
			{
				Grid2D grid2D = actorBufRecordDirection._0024hnC();
				if (Grid2D._0024HFb(grid2D, Grid2D.Null))
				{
					return grid2D;
				}
			}
		}
		return Grid2D.Null;
	}

	protected bool _0024BJ(Grid2D p1, Grid2D p2)
	{
		if (p1.X > 0 && p2.X > 0)
		{
			return true;
		}
		if (p1.X < 0 && p2.X < 0)
		{
			return true;
		}
		if (p1.Y > 0 && p2.Y > 0)
		{
			return true;
		}
		if (p1.Y < 0 && p2.Y < 0)
		{
			return true;
		}
		return false;
	}
}
