using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateSPLandformAfterCastSkill : ActorBufTriggerable
{
	public ActorBufCreateSPLandformAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024kgC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null || _0024al() != actionInitiatorActiveSkill._0024ysC())
		{
			return;
		}
		IEnumerable<BattleGrid> enumerable = actionInitiatorActiveSkill._0024aEA();
		if (_0024jM(out var ))
		{
			BattleGrid battleGrid = actionInitiatorActiveSkill._0024yeA();
			if (battleGrid == null)
			{
				return;
			}
			BattleDir value = actionInitiatorActiveSkill._0024ysC()._0024LFC();
			Grid2D? grid2D = actionInitiatorActiveSkill._0024NeA();
			if (grid2D.HasValue && (grid2D.Value.X != 0 || grid2D.Value.Y != 0))
			{
				value = Grid2D.Zero._0024ifb(grid2D.Value);
			}
			enumerable = SkillFormHelper._0024ay(_0024El(), battleGrid, value, );
		}
		this._0024qp(_0024IM(), enumerable, _1: false);
	}

	protected int _0024IM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected bool _0024jM(out int _1)
	{
		_1 = 0;
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return false;
		}
		_1 = m_confInfo.FuncParams.get_Item(1);
		return true;
	}
}
