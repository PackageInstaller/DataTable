using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompRecord(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompRecord, IBattleCompBase
{
	protected BattleRecord m_record = new BattleRecord();

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_record.m_version = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3).Value;
		m_record.m_randomSeed = m_compBasicCtx._0024HDC();
		m_record.m_battleType = m_compBasicCtx._0024MDC();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_record.m_battleSceneId = m_compBasicCtx._0024dDC().ID;
		return true;
	}

	public BattleRecord _0024XAd()
	{
		return m_record;
	}

	public void _0024yAd(FightCmd _1)
	{
		m_record._0024Yeb(_1);
		DebugUtility._0024qdb("Record cmd:{0}, total count:{1}", _1.ToString(), m_record._0024aEb());
	}

	public void _0024YAd(PlayerTeamBattleFormationInfo _1)
	{
		int num = m_record.m_playerFormationList.FindIndex((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo) => playerTeamBattleFormationInfo.m_playerCtxKey == _1.m_playerCtxKey);
		if (num != -1)
		{
			m_record.m_playerFormationList.set_Item(num, _1);
		}
		else
		{
			m_record.m_playerFormationList.Add(_1);
		}
	}

	public void _0024zAd(ControllerId _1, Dictionary<int, int> _1)
	{
		foreach (PlayerTeamBattleFormationInfo playerFormation in m_record.m_playerFormationList)
		{
			if (playerFormation.m_controllerId != _1)
			{
				continue;
			}
			foreach (PlayerTeamBattleFormationInfo.Item member in playerFormation.m_members)
			{
				if (_1.ContainsKey(member.m_actorId) && _1.get_Item(member.m_actorId) != 0)
				{
					member.m_actionValue = _1.get_Item(member.m_actorId);
				}
			}
		}
	}

	public List<int> _0024ZAd(ControllerId _1)
	{
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		foreach (PlayerTeamBattleFormationInfo playerFormation in m_record.m_playerFormationList)
		{
			if (playerFormation.m_controllerId != _1)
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

	public void _0024abd(BattleCamp _1, int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo == null)
		{
			return;
		}
		if (configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_TearlessGateAssist || configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_EightDiagram)
		{
			switch (_1)
			{
			case BattleCamp.Attack:
				m_record.m_attackCampBattleAssist.Add(_1);
				m_record.m_attackCampBattleAssist.Sort();
				break;
			case BattleCamp.Defend:
				m_record.m_defendCampBattleAssist.Add(_1);
				m_record.m_defendCampBattleAssist.Sort();
				break;
			}
			return;
		}
		switch (_1)
		{
		case BattleCamp.Attack:
			if (!m_record.m_attackCampBattleAssist.Contains(_1))
			{
				m_record.m_attackCampBattleAssist.Add(_1);
				m_record.m_attackCampBattleAssist.Sort();
			}
			break;
		case BattleCamp.Defend:
			if (!m_record.m_defendCampBattleAssist.Contains(_1))
			{
				m_record.m_defendCampBattleAssist.Add(_1);
				m_record.m_defendCampBattleAssist.Sort();
			}
			break;
		}
	}

	public bool _0024Abd(BattleCamp _1, int _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => m_record.m_attackCampBattleAssist.Remove(_1), 
			BattleCamp.Defend => m_record.m_defendCampBattleAssist.Remove(_1), 
			_ => false, 
		};
	}

	public void _0024bbd(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1)
	{
		foreach (PlayerTeamBattleFormationInfo playerFormation in m_record.m_playerFormationList)
		{
			if (playerFormation.m_controllerId == _1)
			{
				playerFormation.m_huanShouItem = _1;
				break;
			}
		}
	}
}
