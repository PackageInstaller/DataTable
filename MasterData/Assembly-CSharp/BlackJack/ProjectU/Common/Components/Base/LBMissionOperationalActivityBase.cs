using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBMissionOperationalActivityBase : LBOperationalActivityBase, ILBMissionOperationalActivityBase, ILBOperationalActivityBase, IGameEventPipeListener
{
	protected readonly MissionOperationalActivityInfo m_readOnly;

	protected GameEventIdDefine? m_interestEventId;

	public LBMissionOperationalActivityBase(MissionOperationalActivityInfo p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		m_readOnly = p1;
	}

	public override void _0024Dke()
	{
		base._0024Dke();
		_0024Lec();
	}

	public List<OperationalActivityEmbedMission> _0024fec()
	{
		return m_readOnly.Missions;
	}

	public bool _0024ZJe(int p1)
	{
		if (p1 >= 0)
		{
			return p1 < _0024Fke().OperationalActivityParms.Count;
		}
		return false;
	}

	protected override void _0024tke()
	{
		base._0024tke();
		_0024Lec();
	}

	public bool _0024ake(int p1, params int[] p2)
	{
		if (!_0024ZJe(p1))
		{
			return false;
		}
		if (_0024fke() == OperationalActivityType.OperationalActivityType_Survey)
		{
			return p2[0] >= _0024Fke().OperationalActivityParms.get_Item(p1).P2;
		}
		return true;
	}

	public bool _0024Ake(int p1)
	{
		return m_readOnly.Missions.get_Item(p1).Status == OperationalActivityMissionStatus.UnCompleted;
	}

	public bool _0024bke(int p1)
	{
		return m_readOnly.Missions.get_Item(p1).Status == OperationalActivityMissionStatus.Completed;
	}

	public bool _0024Bke(int p1)
	{
		return m_readOnly.Missions.get_Item(p1).Status == OperationalActivityMissionStatus.GetReward;
	}

	public bool _0024cke()
	{
		for (int i = 0; i < _0024Fec().Missions.Count; i++)
		{
			if (_0024Ake(i))
			{
				return false;
			}
		}
		return true;
	}

	public List<EmbedMissionInfoForClient> _0024Cke()
	{
		List<EmbedMissionInfoForClient> list = new List<EmbedMissionInfoForClient>();
		for (int i = 0; i < _0024fec().Count; i++)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = _0024fec().get_Item(i);
			list.Add(new EmbedMissionInfoForClient
			{
				Progress = _0024gec(i),
				MaxProgress = _0024Gec(i),
				Status = operationalActivityEmbedMission.Status
			});
		}
		return list;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		m_interestEventId = GameEventIdDefine.None;
		switch (_0024fke())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			m_interestEventId = GameEventIdDefine.PlayerLevelUp;
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
			m_interestEventId = GameEventIdDefine.PlayerLoginDay;
			break;
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
			m_interestEventId = GameEventIdDefine.WeChatOfficialAccountsFollow;
			break;
		case OperationalActivityType.OperationalActivityType_Survey:
			m_interestEventId = GameEventIdDefine.SurveyCommit;
			break;
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
			m_interestEventId = GameEventIdDefine.PlayerRecharge;
			break;
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
			m_interestEventId = GameEventIdDefine.BuyItemFromGiftStore;
			break;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			m_interestEventId = GameEventIdDefine.CompleteBattleAchievement;
			break;
		}
		List<GameEventIdDefine> list = new List<GameEventIdDefine>();
		if (m_interestEventId.HasValue && m_interestEventId != GameEventIdDefine.None)
		{
			list.Add(m_interestEventId.Value);
		}
		return list;
	}

	public void OnEvent(GameEvent p1)
	{
		if (!m_interestEventId.HasValue || m_interestEventId != p1.m_eventId)
		{
			return;
		}
		DateTime p2 = m_env._0024ple();
		if (_0024ike(p2) && !_0024cke())
		{
			switch (p1.m_eventId)
			{
			case GameEventIdDefine.PlayerLevelUp:
				_0024iec(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.PlayerLoginDay:
				_0024Iec(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.WeChatOfficialAccountsFollow:
				_0024jec(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.SurveyCommit:
				_0024Jec(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.PlayerRecharge:
				_0024kec(p1 as GameEventDefault);
				break;
			case GameEventIdDefine.BuyItemFromGiftStore:
				_0024lec(p1 as GameEventDefault);
				break;
			}
			_0024Lec();
		}
	}

	public void _0024dke()
	{
		if (m_config.ActivityType != OperationalActivityType.OperationalActivityType_AccumulateDaysLogin)
		{
			return;
		}
		DateTime p = m_env._0024ple();
		if (!_0024ike(p))
		{
			return;
		}
		bool flag = true;
		foreach (OperationalActivityEmbedMission item in _0024fec())
		{
			if (item.Progress != 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			for (int i = 0; i < m_readOnly.Missions.Count; i++)
			{
				_0024hec(i, 1);
			}
			_0024Lec();
		}
	}

	protected MissionOperationalActivityInfo _0024Fec()
	{
		return m_readOnly;
	}

	protected int _0024gec(int p1)
	{
		DateTime p2 = m_env._0024ple();
		if (!_0024Kke(p2))
		{
			return 0;
		}
		switch (_0024fke())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			return m_env._0024Ole();
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
		case OperationalActivityType.OperationalActivityType_Survey:
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		case OperationalActivityType.OperationalActivityType_AppointmenteActivity:
			if (p1 >= _0024Fec().Missions.Count)
			{
				DebugUtility._0024WDb("OperationalActivity GetProgress Index flew Id={0} Index={1}", _0024Fke().ID, p1);
				break;
			}
			return _0024Fec().Missions.get_Item(p1).Progress;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			return _0024Kec();
		}
		return 0;
	}

	protected int _0024Gec(int p1)
	{
		DateTime p2 = m_env._0024ple();
		if (!_0024Kke(p2))
		{
			return 1;
		}
		if (p1 >= _0024Fke().OperationalActivityParms.Count)
		{
			DebugUtility._0024WDb("OperationalActivity GetMaxProgress Index flew Id={0} Index={1}", _0024Fke().ID, p1);
			return 1;
		}
		ActivityParam activityParam = _0024Fke().OperationalActivityParms.get_Item(p1);
		switch (_0024fke())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
		case OperationalActivityType.OperationalActivityType_AppointmenteActivity:
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			return activityParam.P1;
		case OperationalActivityType.OperationalActivityType_Survey:
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
			return 1;
		default:
			return 1;
		}
	}

	protected void _0024hec(int p1, int p2)
	{
		int progress = _0024Fec().Missions.get_Item(p1).Progress;
		progress += p2;
		m_env._0024Qle(this, p1, progress);
	}

	protected void _0024Hec(int p1, int p2)
	{
		m_env._0024Qle(this, p1, p2);
	}

	protected void _0024iec(GameEventDefault p1)
	{
	}

	protected void _0024Iec(GameEventDefault p1)
	{
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024Ake(i))
			{
				_0024hec(i, 1);
			}
		}
	}

	protected void _0024jec(GameEventDefault p1)
	{
		if (_0024Ake(0))
		{
			_0024hec(0, 1);
		}
	}

	protected void _0024Jec(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		if (_0024Ake(p2))
		{
			_0024hec(p2, 1);
		}
	}

	protected void _0024kec(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024Ake(i))
			{
				_0024hec(i, p2);
			}
		}
	}

	protected int _0024Kec()
	{
		ConfigDataAchievementActivityExtInfo configDataAchievementActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataAchievementActivityExtInfo(m_config.ID);
		if (configDataAchievementActivityExtInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int achievementId in configDataAchievementActivityExtInfo.AchievementIds)
		{
			if (m_env._0024dle(achievementId))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024lec(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		if (_0024Ake(0) && p2 == _0024Fke().OperationalActivityParms.get_Item(0).P1)
		{
			_0024hec(0, 1);
		}
	}

	public void _0024Lec()
	{
		DateTime p = m_env._0024ple();
		if (!_0024ike(p))
		{
			return;
		}
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024Ake(i) && _0024gec(i) >= _0024Gec(i))
			{
				m_env._0024qle(this, i);
			}
		}
	}
}
