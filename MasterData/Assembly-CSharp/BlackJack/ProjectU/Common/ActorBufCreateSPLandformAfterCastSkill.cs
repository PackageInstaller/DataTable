using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateSPLandformAfterCastSkill : ActorBufTriggerable
{
	public ActorBufCreateSPLandformAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024ghC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null || _0024al() != actionInitiatorActiveSkill._0024WtC())
		{
			return;
		}
		IEnumerable<BattleGrid> p = actionInitiatorActiveSkill._0024EEA();
		if (_0024jM(out var p2))
		{
			BattleGrid battleGrid = actionInitiatorActiveSkill._0024CEA();
			if (battleGrid == null)
			{
				return;
			}
			BattleDir value = actionInitiatorActiveSkill._0024WtC()._0024hGC();
			Grid2D? grid2D = actionInitiatorActiveSkill._0024seA();
			if (grid2D.HasValue && (grid2D.Value.X != 0 || grid2D.Value.Y != 0))
			{
				value = Grid2D.Zero._0024oFb(grid2D.Value);
			}
			p = SkillFormHelper._0024Cy(_0024El(), battleGrid, value, p2);
		}
		this._0024qp(_0024IM(), p, p4: false);
	}

	protected int _0024IM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected bool _0024jM(out int p1)
	{
		p1 = 0;
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return false;
		}
		p1 = m_confInfo.FuncParams.get_Item(1);
		return true;
	}
}
