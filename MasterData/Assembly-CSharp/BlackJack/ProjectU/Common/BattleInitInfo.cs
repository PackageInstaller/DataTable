using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleInitInfo
{
	public BattleType m_battleType;

	public ConfigDataBattleSceneInfo m_battleSceneInfo;

	public List<PlayerTeamBattleFormationInfo> m_playerInitFormations = new List<PlayerTeamBattleFormationInfo>();

	public List<BattleNpcInitInfo> m_defendNpcInfos = new List<BattleNpcInitInfo>();

	public List<int> m_completedAchievementIds;

	public List<int> m_gainedTreasureBoxIds;

	public BattleBeginInfo m_beginInfo;

	public bool m_skipPreCutScene;

	public bool m_skipPostCutScene;

	public uint m_formationConfirmTimeOut;

	public uint m_playerTeamInputTimeOut;

	public uint m_teamVoteTimeout;

	public uint m_teamVoteCD;

	public uint m_cardExchangeHandTimeout;

	public List<ParticularBufInfo> m_attackCampParticularBufInfos = new List<ParticularBufInfo>();

	public List<ParticularBufInfo> m_defendCampParticularBufInfos = new List<ParticularBufInfo>();

	public List<int> m_attackCampBattleAssist = new List<int>();

	public List<int> m_defendCampBattleAssist = new List<int>();

	public List<PlayerEnvironmentInfo> m_playerEnvironmentInfos = new List<PlayerEnvironmentInfo>();

	public List<int> m_eventTriggerIds = new List<int>();

	public List<int> m_ctxParams = new List<int>();

	public List<int> m_battleParams = new List<int>();

	public Dictionary<GameInitParamType, int> m_battleParamExts = new Dictionary<GameInitParamType, int>();

	public Dictionary<int, int> m_actorId2HpRemainPercent = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainPercent = new Dictionary<int, int>();

	public Dictionary<int, int> m_actorId2HpRemainValue = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainValue = new Dictionary<int, int>();

	public int _0024BzA(GameInitParamType p1)
	{
		int value = 0;
		m_battleParamExts.TryGetValue(p1, out value);
		return value;
	}

	public void _0024czA(Dictionary<int, int> p1, Dictionary<int, int> p2, Dictionary<int, int> p3, Dictionary<int, int> p4)
	{
		if (p1 != null)
		{
			m_actorId2HpRemainPercent = new Dictionary<int, int>(p1);
		}
		if (p2 != null)
		{
			m_charId2HpRemainPercent = new Dictionary<int, int>(p2);
		}
		if (p3 != null)
		{
			m_actorId2HpRemainValue = new Dictionary<int, int>(p3);
		}
		if (p4 != null)
		{
			m_charId2HpRemainValue = new Dictionary<int, int>(p4);
		}
	}

	public bool _0024CzA(string p1, BufSrcType p2, int p3)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p3) == null)
		{
			return false;
		}
		PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo2) => playerEnvironmentInfo2.UserId == p1);
		if (playerEnvironmentInfo == null)
		{
			playerEnvironmentInfo = new PlayerEnvironmentInfo();
			m_playerEnvironmentInfos.Add(playerEnvironmentInfo);
		}
		PlayerEnvironmentInfo.BuffInfo item = new PlayerEnvironmentInfo.BuffInfo
		{
			BuffId = p3,
			SrcType = p2
		};
		playerEnvironmentInfo.EnvBuffs.Add(item);
		return true;
	}
}
