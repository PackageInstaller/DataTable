using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompRecord(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompRecord, IBattleCompBase
{
	protected BattleRecord m_record = new BattleRecord();

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_record.m_version = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value;
		m_record.m_randomSeed = m_compBasicCtx._0024CEC();
		m_record.m_battleType = m_compBasicCtx._0024HEC();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_record.m_battleSceneId = m_compBasicCtx._0024yeC().ID;
		return true;
	}

	public BattleRecord _0024YBd()
	{
		return m_record;
	}

	public void _0024zBd(FightCmd p1)
	{
		m_record._0024Efb(p1);
		DebugUtility._0024VDb("Record cmd:{0}, total count:{1}", p1.ToString(), m_record._0024gfb());
	}

	public void _0024ZBd(PlayerTeamBattleFormationInfo p1)
	{
		int num = m_record.m_playerFormationList.FindIndex((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_playerCtxKey == p1.m_playerCtxKey);
		if (num != -1)
		{
			m_record.m_playerFormationList.set_Item(num, p1);
		}
		else
		{
			m_record.m_playerFormationList.Add(p1);
		}
	}

	public void _0024acd(ControllerId p1, Dictionary<int, int> p2)
	{
		foreach (PlayerTeamBattleFormationInfo playerFormation in m_record.m_playerFormationList)
		{
			if (playerFormation.m_controllerId != p1)
			{
				continue;
			}
			foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation.m_members)
			{
				if (p2.ContainsKey(member.m_actorId) && p2.get_Item(member.m_actorId) != 0)
				{
					member.m_actionValue = p2.get_Item(member.m_actorId);
				}
			}
		}
	}

	public List<int> _0024Acd(ControllerId p1)
	{
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		foreach (PlayerTeamBattleFormationInfo playerFormation in m_record.m_playerFormationList)
		{
			if (playerFormation.m_controllerId != p1)
			{
				continue;
			}
			foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation.m_members)
			{
				list.Add(member);
			}
		}
		list.Sort((PlayerTeamBattleFormationInfo.Item item2, PlayerTeamBattleFormationInfo.Item item) => item.m_actionValue - item2.m_actionValue);
		List<int> charIds = new List<int>();
		list.ForEach((PlayerTeamBattleFormationInfo.Item item) =>
		{
			charIds.Add(item.m_charIntanceInfo.m_charId);
		});
		return charIds;
	}

	public void _0024bcd(BattleCamp p1, int p2)
	{
		if (p2 == 0)
		{
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p2);
		if (configDataBattleAssistInfo == null)
		{
			return;
		}
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_TearlessGateAssist || configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_EightDiagram)
		{
			switch (p1)
			{
			case BattleCamp.Attack:
				m_record.m_attackCampBattleAssist.Add(p2);
				m_record.m_attackCampBattleAssist.Sort();
				break;
			case BattleCamp.Defend:
				m_record.m_defendCampBattleAssist.Add(p2);
				m_record.m_defendCampBattleAssist.Sort();
				break;
			}
			return;
		}
		switch (p1)
		{
		case BattleCamp.Attack:
			if (!m_record.m_attackCampBattleAssist.Contains(p2))
			{
				m_record.m_attackCampBattleAssist.Add(p2);
				m_record.m_attackCampBattleAssist.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (!m_record.m_defendCampBattleAssist.Contains(p2))
			{
				m_record.m_defendCampBattleAssist.Add(p2);
				m_record.m_defendCampBattleAssist.Sort();
			}
			break;
		}
	}

	public bool _0024Bcd(BattleCamp p1, int p2)
	{
		return p1 switch
		{
			BattleCamp.Attack => m_record.m_attackCampBattleAssist.Remove(p2), 
			BattleCamp.Defend => m_record.m_defendCampBattleAssist.Remove(p2), 
			_ => false, 
		};
	}

	public void _0024ccd(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2)
	{
		foreach (PlayerTeamBattleFormationInfo playerFormation in m_record.m_playerFormationList)
		{
			if (playerFormation.m_controllerId == p1)
			{
				playerFormation.m_huanShouItem = p2;
				break;
			}
		}
	}
}
