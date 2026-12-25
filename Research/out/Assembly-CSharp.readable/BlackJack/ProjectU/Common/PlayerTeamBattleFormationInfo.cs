using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PlayerTeamBattleFormationInfo
{
	public class Item
	{
		public int m_actorId;

		public CharInstanceInfo m_charIntanceInfo;

		public Grid2D? m_location;

		public int m_actionValue;

		public int m_aiTacticId;

		public bool _0024TEb(Item p1)
		{
			if (p1 == null)
			{
				return false;
			}
			if (this == p1)
			{
				return true;
			}
			Grid2D? location = m_location;
			Grid2D? location2 = p1.m_location;
			if (location.HasValue != location2.HasValue || (location.HasValue && Grid2D._0024HFb(location.GetValueOrDefault(), location2.GetValueOrDefault())))
			{
				return false;
			}
			if (m_actionValue != p1.m_actionValue)
			{
				return false;
			}
			if (m_aiTacticId != p1.m_aiTacticId)
			{
				return false;
			}
			if (!m_charIntanceInfo.Equals(p1.m_charIntanceInfo))
			{
				return false;
			}
			return true;
		}
	}

	public class FaBaoItem
	{
		public int m_actorId;

		public int m_slotId;

		public FaBaoInstanceInfo m_faBaoInstanceInfo;
	}

	public class HuanShouItem
	{
		public int m_prefabIndex;

		public SBSectHuanShouBattleInstanceInfo m_huanShouInstanceInfo;
	}

	public class ReInforceItem
	{
		public int m_charId;

		public int m_skinId;

		public int m_star;

		public int m_skillId;

		public ReInforceItem _0024KKB()
		{
			return new ReInforceItem
			{
				m_charId = m_charId,
				m_skinId = m_skinId,
				m_star = m_star,
				m_skillId = m_skillId
			};
		}
	}

	public string m_playerCtxKey;

	public FormationPlayerInfo m_playerInfo = new FormationPlayerInfo();

	public bool IsRealPlayer = true;

	public BattleCamp m_battleCamp;

	public ControllerId m_controllerId;

	public List<Item> m_members = new List<Item>();

	public List<FaBaoItem> m_fabaoItems = new List<FaBaoItem>();

	public List<ReInforceItem> m_reforceItems = new List<ReInforceItem>();

	public int m_fabaoCarryId;

	public int m_fabaoRuleId;

	public int m_fabaoAttachEnergyId;

	public Dictionary<int, int> m_fabaoCustomized = new Dictionary<int, int>();

	public HuanShouItem m_huanShouItem;

	public SouShenCardGroupInfo m_cardGroupInfo;

	public int m_souShenNPCMonsterRefinerId;

	public List<XiyouRelicInfo> m_xiyouRelicInfos = new List<XiyouRelicInfo>();

	public int m_initBattleAssist;
}
