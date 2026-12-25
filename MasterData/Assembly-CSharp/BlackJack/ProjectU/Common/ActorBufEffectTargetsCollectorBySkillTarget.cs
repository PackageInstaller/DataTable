using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySkillTarget(ActorBufBase p1, int p2, int p3) : ActorBufEffectTargetsCollector(p1, p2, p3)
{
	private readonly List<BattleActorBase> _0024ri = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024Ri = new List<Grid2D>();

	public override void _0024plC()
	{
		_0024ri.Clear();
		_0024Ri.Clear();
		ActorSkillBase activeSkill = m_buf._0024El()._0024Wed().ActiveSkill;
		if (activeSkill == null || activeSkill._0024cEA().Count == 0)
		{
			return;
		}
		foreach (BattleActorBase item in activeSkill._0024cEA())
		{
			if (item != null && !_0024ri.Contains(item))
			{
				_0024ri.Add(item);
				_0024Ri.Add(item._0024GGC());
			}
		}
		_0024zo(_0024ri);
	}

	public override List<Grid2D> _0024xlC()
	{
		return _0024Ri;
	}
}
