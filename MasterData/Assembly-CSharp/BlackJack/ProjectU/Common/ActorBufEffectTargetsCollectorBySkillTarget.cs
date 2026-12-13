using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySkillTarget(ActorBufBase _1, int _1, int _1) : ActorBufEffectTargetsCollector(_1, _1, _1)
{
	private readonly List<BattleActorBase> _0024Qi = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024ri = new List<Grid2D>();

	public override void _0024RkC()
	{
		_0024Qi.Clear();
		_0024ri.Clear();
		ActorSkillBase activeSkill = m_buf._0024El()._0024Udd().ActiveSkill;
		if (activeSkill == null || activeSkill._0024XeA().Count == 0)
		{
			return;
		}
		foreach (BattleActorBase item in activeSkill._0024XeA())
		{
			if (item != null && !_0024Qi.Contains(item))
			{
				_0024Qi.Add(item);
				_0024ri.Add(item._0024lFC());
			}
		}
		_0024zo(_0024Qi);
	}

	public override List<Grid2D> _0024ZkC()
	{
		return _0024ri;
	}
}
