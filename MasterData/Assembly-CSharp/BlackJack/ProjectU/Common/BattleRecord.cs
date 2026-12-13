using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class BattleRecord
{
	public BattleType m_battleType;

	public int m_sign;

	public int m_version;

	public int m_randomSeed;

	public int m_battleSceneId;

	public bool m_isGiveUp;

	public BattleCamp m_battleCampOfGiveUp;

	public int m_battleState = 4;

	public List<PlayerTeamBattleFormationInfo> m_playerFormationList = new List<PlayerTeamBattleFormationInfo>();

	public List<int> m_attackCampBattleAssist = new List<int>();

	public List<int> m_defendCampBattleAssist = new List<int>();

	public List<ParticularBufInfo> m_attackCampParticularBufInfos = new List<ParticularBufInfo>();

	public List<ParticularBufInfo> m_defendCampParticularBufInfos = new List<ParticularBufInfo>();

	public List<PlayerEnvironmentInfo> m_playerEnvironmentInfos = new List<PlayerEnvironmentInfo>();

	public List<int> m_eventTriggerIds = new List<int>();

	public BattleTeamType? m_winTeam;

	public bool m_isAllAlive;

	public List<FightCmd> m_fightCmdList = new List<FightCmd>();

	public int m_star;

	public List<int> m_achievements = new List<int>();

	public List<int> m_treasureBoxIds = new List<int>();

	public List<int> m_attackerKillEnemyList = new List<int>();

	public List<BattleControlType> m_controlTypes = new List<BattleControlType>(6);

	public List<int> m_ctxParams = new List<int>();

	public BattleRecordExtraInfo m_extraInfo;

	public Dictionary<int, int> m_actorId2HpRemainPercent = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainPercent = new Dictionary<int, int>();

	public Dictionary<int, int> m_actorId2HpRemainValue = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainValue = new Dictionary<int, int>();

	public bool m_playerControlNPCByGM;

	public int m_battleTurnCount;

	public BattleRecord()
	{
		for (int i = 0; i < 6; i++)
		{
			m_controlTypes.Add(BattleControlType.BattleControlType_Manual);
		}
	}

	public BattleRecord(BattleRecord _1)
		: this()
	{
		if (_1 != null)
		{
			m_battleType = _1.m_battleType;
			m_sign = _1.m_sign;
			m_version = _1.m_version;
			m_randomSeed = _1.m_randomSeed;
			m_battleSceneId = _1.m_battleSceneId;
			m_winTeam = _1.m_winTeam;
			m_isAllAlive = _1.m_isAllAlive;
			m_isGiveUp = _1.m_isGiveUp;
			m_battleCampOfGiveUp = _1.m_battleCampOfGiveUp;
			m_battleState = _1.m_battleState;
			m_fightCmdList.AddRange(_1.m_fightCmdList);
			m_playerFormationList.AddRange(_1.m_playerFormationList);
			m_star = _1.m_star;
			m_achievements.AddRange(_1.m_achievements);
			m_treasureBoxIds.AddRange(_1.m_treasureBoxIds);
			m_attackerKillEnemyList.AddRange(_1.m_attackerKillEnemyList);
			m_controlTypes.Clear();
			m_controlTypes.AddRange(_1.m_controlTypes);
			m_attackCampBattleAssist.AddRange(_1.m_attackCampBattleAssist);
			m_defendCampBattleAssist.AddRange(_1.m_defendCampBattleAssist);
			m_attackCampParticularBufInfos.AddRange(_1.m_attackCampParticularBufInfos);
			m_defendCampParticularBufInfos.AddRange(_1.m_defendCampParticularBufInfos);
			m_playerEnvironmentInfos.AddRange(_1.m_playerEnvironmentInfos);
			m_eventTriggerIds.AddRange(_1.m_eventTriggerIds);
			m_ctxParams.AddRange(_1.m_ctxParams);
			m_extraInfo = _1.m_extraInfo;
			m_actorId2HpRemainPercent = new Dictionary<int, int>(_1.m_actorId2HpRemainPercent);
			m_charId2HpRemainPercent = new Dictionary<int, int>(_1.m_charId2HpRemainPercent);
			m_actorId2HpRemainValue = new Dictionary<int, int>(_1.m_actorId2HpRemainValue);
			m_charId2HpRemainValue = new Dictionary<int, int>(_1.m_charId2HpRemainValue);
			m_playerControlNPCByGM = _1.m_playerControlNPCByGM;
		}
	}

	public string _0024Veb()
	{
		return _0024Web(null);
	}

	public string _0024web(int _1)
	{
		return _0024Web(_1);
	}

	private string _0024Web(int? _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\nBattleInitInfo Begin-----------------------------------------");
		stringBuilder.Append("randomSeed:").Append(m_randomSeed).AppendLine();
		if (_1.HasValue)
		{
			stringBuilder.Append("randomSeedLastResult:").Append(_1.Value).AppendLine();
		}
		stringBuilder.Append("battleSceneId:").Append(m_battleSceneId).AppendLine();
		stringBuilder.Append("achievements:").AppendLine(m_achievements.ToString('|'));
		stringBuilder.Append("treasureBoxIds:").AppendLine(m_treasureBoxIds.ToString('|'));
		stringBuilder.Append("attackCampBattleAssist:").AppendLine(m_attackCampBattleAssist.ToString('|'));
		stringBuilder.Append("defendCampBattleAssist:").AppendLine(m_defendCampBattleAssist.ToString('|'));
		stringBuilder.Append("attackCampParticularBufInfos:").AppendLine(m_attackCampParticularBufInfos.ToString('|'));
		stringBuilder.Append("defendCampParticularBufInfos:").AppendLine(m_defendCampParticularBufInfos.ToString('|'));
		stringBuilder.Append("m_playerEnvironmentInfos:").AppendLine(m_playerEnvironmentInfos.ToString('|'));
		stringBuilder.Append("m_eventTriggerIds:").AppendLine(m_eventTriggerIds.ToString('|'));
		stringBuilder.Append("m_actorId2HpRemainPercent.Keys:").AppendLine(m_actorId2HpRemainPercent.Keys.ToList().ToString('|'));
		stringBuilder.Append("m_actorId2HpRemainPercent.Values:").AppendLine(m_actorId2HpRemainPercent.Values.ToList().ToString('|'));
		stringBuilder.Append("m_charId2HpRemainPercent.Keys:").AppendLine(m_charId2HpRemainPercent.Keys.ToList().ToString('|'));
		stringBuilder.Append("m_charId2HpRemainPercent.Values:").AppendLine(m_charId2HpRemainPercent.Values.ToList().ToString('|'));
		stringBuilder.Append("m_actorId2HpRemainValue.Keys:").AppendLine(m_actorId2HpRemainValue.Keys.ToList().ToString('|'));
		stringBuilder.Append("m_actorId2HpRemainValue.Values:").AppendLine(m_actorId2HpRemainValue.Values.ToList().ToString('|'));
		stringBuilder.Append("m_charId2HpRemainValue.Keys:").AppendLine(m_charId2HpRemainValue.Keys.ToList().ToString('|'));
		stringBuilder.Append("m_charId2HpRemainValue.Values:").AppendLine(m_charId2HpRemainValue.Values.ToList().ToString('|'));
		stringBuilder.Append("m_fightCmdList count:").Append(_0024Yeb()).AppendLine();
		stringBuilder.AppendLine("BattleInitInfo End-----------------------------------------");
		return stringBuilder.ToString();
	}

	public virtual BattleRecord _0024cCd()
	{
		return new BattleRecord(this);
	}

	public void _0024xeb(FightCmd _1)
	{
		m_fightCmdList.Add(_1);
	}

	public IEnumerable<FightCmd> _0024Xeb()
	{
		return m_fightCmdList;
	}

	public FightCmd _0024yeb(int _1)
	{
		return m_fightCmdList.get_Item(_1);
	}

	public int _0024Yeb()
	{
		return m_fightCmdList.Count;
	}

	public bool _0024zeb(BattleTeamType _1)
	{
		if (m_winTeam.HasValue)
		{
			return m_winTeam.Value == _1;
		}
		return false;
	}

	public bool _0024Zeb(string _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == _1);
		if (playerTeamBattleFormationInfo == null)
		{
			return false;
		}
		BattleTeamType battleTeamType = ControllerIdHelper._0024Aeb(playerTeamBattleFormationInfo.m_controllerId);
		return _0024zeb(battleTeamType);
	}

	public bool _0024aEb()
	{
		return _0024zeb(BattleTeamType.TeamC);
	}

	public bool _0024AEb(string _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == _1);
		if (playerTeamBattleFormationInfo == null)
		{
			return false;
		}
		return playerTeamBattleFormationInfo.m_battleCamp == BattleCamp.Attack;
	}

	public bool _0024bEb(List<PlayerTeamBattleFormationInfo.Item> _1, BattleCamp _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_battleCamp == _1);
		if (playerTeamBattleFormationInfo == null)
		{
			return false;
		}
		List<PlayerTeamBattleFormationInfo.Item> members = playerTeamBattleFormationInfo.m_members;
		if (_1 == null || members == null)
		{
			return false;
		}
		if (_1 == members)
		{
			return true;
		}
		if (_1.Count != members.Count)
		{
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item aItem in _1)
		{
			int num = members.FindIndex((PlayerTeamBattleFormationInfo.Item item2) =>
			{
				Grid2D? location = item2.m_location;
				Grid2D? location2 = aItem.m_location;
				if (location.HasValue != location2.HasValue)
				{
					return false;
				}
				return !location.HasValue || Grid2D._0024ZEb(location.GetValueOrDefault(), location2.GetValueOrDefault());
			});
			if (num == -1)
			{
				return false;
			}
			PlayerTeamBattleFormationInfo.Item item = members.get_Item(num);
			if (!aItem._0024meb(item))
			{
				return false;
			}
		}
		return true;
	}

	public Dictionary<string, object> _0024BEb()
	{
		Dictionary<string, object> dictionary = null;
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_playerFormationList.FirstOrDefault((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_controllerId == ControllerId.ControllerId_AttackPlayer0);
		if (playerTeamBattleFormationInfo != null && playerTeamBattleFormationInfo.m_fabaoItems.Any())
		{
			dictionary = new Dictionary<string, object>();
			dictionary.Add("stageid", m_battleSceneId);
			List<object> list = new List<object>();
			foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in playerTeamBattleFormationInfo.m_fabaoItems)
			{
				list.Add(new Dictionary<string, int>
				{
					{
						"itemid",
						fabaoItem.m_faBaoInstanceInfo.FaBaoId
					},
					{
						"itemlevel",
						fabaoItem.m_faBaoInstanceInfo.CurLevel.Level
					}
				});
			}
			dictionary.Add("item", list);
		}
		return dictionary;
	}

	public string _0024cEb()
	{
		Dictionary<string, object> dictionary = _0024BEb();
		if (dictionary == null)
		{
			return null;
		}
		return JsonConvert.SerializeObject(dictionary);
	}
}
