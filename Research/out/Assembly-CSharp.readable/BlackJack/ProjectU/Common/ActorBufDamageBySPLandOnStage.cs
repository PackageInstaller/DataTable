using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySPLandOnStage : ActorBufDamageBySelf
{
	private sealed class ActorBufEffectTargetsCollectorBySPLand : ActorBufEffectTargetsCollector
	{
		private readonly ActorBufDamageBySPLandOnStage _0024bi;

		public ActorBufEffectTargetsCollectorBySPLand(ActorBufDamageBySPLandOnStage p1)
			: base(p1, p1._0024zM(), p1._0024ZM())
		{
			_0024bi = p1;
		}

		public override void _0024plC()
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			BattleActorChar battleActorChar = _0024bi._0024al();
			if (battleActorChar == null)
			{
				_0024zo(list);
				return;
			}
			BattleGrid battleGrid = battleActorChar._0024oGC();
			if (battleGrid == null || !_0024bi._0024XM(battleGrid._0024OH()))
			{
				_0024zo(list);
				return;
			}
			HashSet<int> hashSet = new HashSet<int>();
			Queue<BattleGrid> queue = new Queue<BattleGrid>();
			hashSet.Add(battleGrid._0024DH()._0024eFb());
			queue.Enqueue(battleGrid);
			while (queue.Count > 0)
			{
				BattleGrid battleGrid2 = queue.Dequeue();
				BattleActorChar battleActorChar2 = battleGrid2._0024JH();
				if (battleActorChar2 != null && !list.Contains(battleActorChar2))
				{
					list.Add(battleActorChar2);
				}
				_0024yM(battleGrid2, 0, 1, hashSet, queue);
				_0024yM(battleGrid2, 1, 0, hashSet, queue);
				_0024yM(battleGrid2, 0, -1, hashSet, queue);
				_0024yM(battleGrid2, -1, 0, hashSet, queue);
			}
			_0024zo(list);
		}

		private void _0024yM(BattleGrid p1, int p2, int p3, HashSet<int> p4, Queue<BattleGrid> p5)
		{
			Grid2D grid2D = p1._0024DH();
			BattleGrid battleGrid = _0024bi._0024El()._0024vFd(new Grid2D(grid2D.m_x + p2, grid2D.m_y + p3));
			if (battleGrid != null && _0024bi._0024XM(battleGrid._0024OH()))
			{
				int item = battleGrid._0024DH()._0024eFb();
				if (p4.Add(item))
				{
					p5.Enqueue(battleGrid);
				}
			}
		}
	}

	private readonly HashSet<int> _0024Ai = new HashSet<int>();

	public ActorBufDamageBySPLandOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		for (int i = 18; i < m_confInfo.FuncParams.Count; i++)
		{
			int num = m_confInfo.FuncParams.get_Item(i);
			if (num > 0)
			{
				_0024Ai.Add(num);
			}
		}
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySPLand(this);
	}

	private bool _0024XM(BattleActorGroundBuf p1)
	{
		if (p1 == null || p1._0024kkC() || !_0024Ai.Contains(p1.Config.ID))
		{
			return false;
		}
		int num = m_confInfo.FuncParams.get_Item(0);
		if (num == 0)
		{
			return true;
		}
		bool flag = BattleTeamTypeRelationship._0024bYA(m_owner, p1);
		return num switch
		{
			1 => flag, 
			2 => !flag, 
			_ => false, 
		};
	}
}
