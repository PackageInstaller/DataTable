using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageBySPLandOnStage : ActorBufDamageBySelf
{
	private sealed class ActorBufEffectTargetsCollectorBySPLand : ActorBufEffectTargetsCollector
	{
		private readonly ActorBufDamageBySPLandOnStage _0024Ai;

		public ActorBufEffectTargetsCollectorBySPLand(ActorBufDamageBySPLandOnStage _1)
			: base(_1, _1._0024zM(), _1._0024ZM())
		{
			_0024Ai = _1;
		}

		public override void _0024vFC()
		{
			List<BattleActorBase> list = new List<BattleActorBase>();
			BattleActorChar battleActorChar = _0024Ai._0024al();
			if (battleActorChar == null)
			{
				_0024zo(list);
				return;
			}
			BattleGrid battleGrid = battleActorChar._0024WbC();
			if (battleGrid == null || !_0024Ai._0024XM(battleGrid._0024oH()))
			{
				_0024zo(list);
				return;
			}
			HashSet<int> hashSet = new HashSet<int>();
			Queue<BattleGrid> queue = new Queue<BattleGrid>();
			hashSet.Add(battleGrid._0024dH()._0024WEb());
			queue.Enqueue(battleGrid);
			while (queue.Count > 0)
			{
				BattleGrid battleGrid2 = queue.Dequeue();
				BattleActorChar battleActorChar2 = battleGrid2._0024jH();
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

		private void _0024yM(BattleGrid _1, int _1, int _1, HashSet<int> _1, Queue<BattleGrid> _1)
		{
			Grid2D grid2D = _1._0024dH();
			BattleGrid battleGrid = _0024Ai._0024El()._0024rad(new Grid2D(grid2D.m_x + _1, grid2D.m_y + _1));
			if (battleGrid != null && _0024Ai._0024XM(battleGrid._0024oH()))
			{
				int item = battleGrid._0024dH()._0024WEb();
				if (_1.Add(item))
				{
					_1.Enqueue(battleGrid);
				}
			}
		}
	}

	private readonly HashSet<int> _0024ai = new HashSet<int>();

	public ActorBufDamageBySPLandOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		for (int i = 18; i < m_confInfo.FuncParams.Count; i++)
		{
			int num = m_confInfo.FuncParams.get_Item(i);
			if (num > 0)
			{
				_0024ai.Add(num);
			}
		}
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySPLand(this);
	}

	private bool _0024XM(BattleActorGroundBuf _1)
	{
		if (_1 == null || _1._0024sEC() || !_0024ai.Contains(_1.Config.ID))
		{
			return false;
		}
		int num = m_confInfo.FuncParams.get_Item(0);
		if (num == 0)
		{
			return true;
		}
		bool flag = BattleTeamTypeRelationship._0024FyA(m_owner, _1);
		return num switch
		{
			1 => flag, 
			2 => !flag, 
			_ => false, 
		};
	}
}
