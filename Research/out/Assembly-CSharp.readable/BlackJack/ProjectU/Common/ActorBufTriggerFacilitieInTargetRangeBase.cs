using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerFacilitieInTargetRangeBase : ActorBufTriggerable
{
	protected ActorBufTriggerFacilitieInTargetRangeBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Wed().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return;
		}
		int num = _0024wu();
		List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
		int num2 = _0024Wu();
		int num3 = _0024Xu();
		foreach (BattleActorChar item in _0024El()._0024rVC())
		{
			if (item._0024FJC() && item is BattleActorFacilitie battleActorFacilitie && (num2 != 1 || BattleTeamTypeRelationship._0024bYA(m_owner, battleActorFacilitie)) && (num2 != 2 || !BattleTeamTypeRelationship._0024bYA(m_owner, battleActorFacilitie)) && (num3 <= 0 || battleActorFacilitie.CurrentState == null || battleActorFacilitie.CurrentState.Config.ID == num3) && (num == 0 || battleActorFacilitie.FacilitieId == num))
			{
				list.Add(battleActorFacilitie);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		bool flag = _0024xu();
		List<BattleGrid> p = actionInitiatorActiveSkill._0024EEA();
		if (_0024yu())
		{
			_0024Vu(ref p);
		}
		foreach (BattleActorFacilitie item2 in list)
		{
			if (p.HasIntersection(item2.FluenceGrids))
			{
				if (flag)
				{
					item2.CurrentState._0024WcA(null, p2: true);
				}
				else
				{
					item2.CurrentState._0024xcA(p1: true);
				}
			}
		}
	}

	private void _0024Vu(ref List<BattleGrid> p1)
	{
		List<BattleActorChar> list = null;
		List<BattleGrid> list2 = null;
		foreach (BattleGrid item in p1)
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
			foreach (BattleGrid item2 in battleActorChar._0024oGC()._0024LH())
			{
				if (!p1.Contains(item2) && !list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		if (list2 != null)
		{
			p1.AddRange(list2);
		}
	}

	private int _0024wu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Wu()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}

	private bool _0024xu()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	private int _0024Xu()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3);
		}
		return 0;
	}

	private bool _0024yu()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4) > 0;
		}
		return true;
	}
}
