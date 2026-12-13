using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerFacilitieInTargetRangeBase : ActorBufTriggerable
{
	protected ActorBufTriggerFacilitieInTargetRangeBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Udd().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return;
		}
		int num = _0024Uu();
		List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
		int num2 = _0024vu();
		int num3 = _0024wu();
		foreach (BattleActorChar item in _0024El()._0024QUC())
		{
			if (item._0024JIC() && item is BattleActorFacilitie battleActorFacilitie && (num2 != 1 || BattleTeamTypeRelationship._0024hyA(m_owner, battleActorFacilitie)) && (num2 != 2 || !BattleTeamTypeRelationship._0024hyA(m_owner, battleActorFacilitie)) && (num3 <= 0 || battleActorFacilitie.CurrentState == null || battleActorFacilitie.CurrentState.Config.ID == num3) && (num == 0 || battleActorFacilitie.FacilitieId == num))
			{
				list.Add(battleActorFacilitie);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		bool flag = _0024Vu();
		List<BattleGrid>  = actionInitiatorActiveSkill._0024aEA();
		if (_0024Wu())
		{
			_0024uu(ref );
		}
		foreach (BattleActorFacilitie item2 in list)
		{
			if (.HasIntersection(item2.FluenceGrids))
			{
				if (flag)
				{
					item2.CurrentState._0024RcA(null, _1: true);
				}
				else
				{
					item2.CurrentState._0024scA(_1: true);
				}
			}
		}
	}

	private void _0024uu(ref List<BattleGrid> _1)
	{
		List<BattleActorChar> list = null;
		List<BattleGrid> list2 = null;
		foreach (BattleGrid item in _1)
		{
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar == null || !battleActorChar._0024LI())
			{
				continue;
			}
			if (list == null)
			{
				list = new List<BattleActorChar>();
			}
			if (list.Contains(battleActorChar))
			{
				continue;
			}
			list.Add(battleActorChar);
			if (list2 == null)
			{
				list2 = new List<BattleGrid>();
			}
			foreach (BattleGrid item2 in battleActorChar._0024SFC()._0024LH())
			{
				if (!_1.Contains(item2) && !list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		if (list2 != null)
		{
			_1.AddRange(list2);
		}
	}

	private int _0024Uu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024vu()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}

	private bool _0024Vu()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	private int _0024wu()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3);
		}
		return 0;
	}

	private bool _0024Wu()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4) > 0;
		}
		return true;
	}
}
