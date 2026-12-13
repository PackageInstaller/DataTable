using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBMissionOperationalActivityBase : LBOperationalActivityBase, ILBMissionOperationalActivityBase, ILBOperationalActivityBase, IGameEventPipeListener
{
	protected readonly MissionOperationalActivityInfo m_readOnly;

	protected GameEventIdDefine? m_interestEventId;

	public LBMissionOperationalActivityBase(MissionOperationalActivityInfo _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		m_readOnly = _1;
	}

	public override void _0024CCe()
	{
		base._0024CCe();
		_0024yAc();
	}

	public List<OperationalActivityEmbedMission> _0024RAc()
	{
		return m_readOnly.Missions;
	}

	public bool _0024Yce(int _1)
	{
		if (_1 >= 0)
		{
			return _1 < _0024ECe().OperationalActivityParms.Count;
		}
		return false;
	}

	protected override void _0024sCe()
	{
		base._0024sCe();
		_0024yAc();
	}

	public bool _0024zce(int _1, params int[] _1)
	{
		if (!_0024Yce(_1))
		{
			return false;
		}
		if (_0024eCe() == OperationalActivityType.OperationalActivityType_Survey)
		{
			return _1[0] >= _0024ECe().OperationalActivityParms.get_Item(_1).P2;
		}
		return true;
	}

	public bool _0024Zce(int _1)
	{
		return m_readOnly.Missions.get_Item(_1).Status == OperationalActivityMissionStatus.UnCompleted;
	}

	public bool _0024aCe(int _1)
	{
		return m_readOnly.Missions.get_Item(_1).Status == OperationalActivityMissionStatus.Completed;
	}

	public bool _0024ACe(int _1)
	{
		return m_readOnly.Missions.get_Item(_1).Status == OperationalActivityMissionStatus.GetReward;
	}

	public bool _0024bCe()
	{
		for (int i = 0; i < _0024sAc().Missions.Count; i++)
		{
			if (_0024Zce(i))
			{
				return false;
			}
		}
		return true;
	}

	public List<EmbedMissionInfoForClient> _0024BCe()
	{
		List<EmbedMissionInfoForClient> list = new List<EmbedMissionInfoForClient>();
		for (int i = 0; i < _0024RAc().Count; i++)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = _0024RAc().get_Item(i);
			list.Add(new EmbedMissionInfoForClient
			{
				Progress = _0024SAc(i),
				MaxProgress = _0024tAc(i),
				Status = operationalActivityEmbedMission.Status
			});
		}
		return list;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		m_interestEventId = GameEventIdDefine.None;
		switch (_0024eCe())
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

	public void OnEvent(GameEvent _1)
	{
		if (!m_interestEventId.HasValue || m_interestEventId != _1.m_eventId)
		{
			return;
		}
		DateTime dateTime = m_env._0024oDe();
		if (_0024hCe(dateTime) && !_0024bCe())
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.PlayerLevelUp:
				_0024UAc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.PlayerLoginDay:
				_0024vAc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.WeChatOfficialAccountsFollow:
				_0024VAc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.SurveyCommit:
				_0024wAc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.PlayerRecharge:
				_0024WAc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.BuyItemFromGiftStore:
				_0024XAc(_1 as GameEventDefault);
				break;
			}
			_0024yAc();
		}
	}

	public void _0024cCe()
	{
		if (m_config.ActivityType != OperationalActivityType.OperationalActivityType_AccumulateDaysLogin)
		{
			return;
		}
		DateTime dateTime = m_env._0024oDe();
		if (!_0024hCe(dateTime))
		{
			return;
		}
		bool flag = true;
		foreach (OperationalActivityEmbedMission item in _0024RAc())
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
				_0024TAc(i, 1);
			}
			_0024yAc();
		}
	}

	protected MissionOperationalActivityInfo _0024sAc()
	{
		return m_readOnly;
	}

	protected int _0024SAc(int _1)
	{
		DateTime dateTime = m_env._0024oDe();
		if (!_0024JCe(dateTime))
		{
			return 0;
		}
		switch (_0024eCe())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			return m_env._0024NDe();
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
		case OperationalActivityType.OperationalActivityType_Survey:
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		case OperationalActivityType.OperationalActivityType_AppointmenteActivity:
			if (_1 >= _0024sAc().Missions.Count)
			{
				DebugUtility._0024Pdb("OperationalActivity GetProgress Index flew Id={0} Index={1}", _0024ECe().ID, _1);
				break;
			}
			return _0024sAc().Missions.get_Item(_1).Progress;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			return _0024xAc();
		}
		return 0;
	}

	protected int _0024tAc(int _1)
	{
		DateTime dateTime = m_env._0024oDe();
		if (!_0024JCe(dateTime))
		{
			return 1;
		}
		if (_1 >= _0024ECe().OperationalActivityParms.Count)
		{
			DebugUtility._0024Pdb("OperationalActivity GetMaxProgress Index flew Id={0} Index={1}", _0024ECe().ID, _1);
			return 1;
		}
		ActivityParam activityParam = _0024ECe().OperationalActivityParms.get_Item(_1);
		switch (_0024eCe())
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

	protected void _0024TAc(int _1, int _1)
	{
		int progress = _0024sAc().Missions.get_Item(_1).Progress;
		progress += _1;
		m_env._0024PDe(this, _1, progress);
	}

	protected void _0024uAc(int _1, int _1)
	{
		m_env._0024PDe(this, _1, _1);
	}

	protected void _0024UAc(GameEventDefault _1)
	{
	}

	protected void _0024vAc(GameEventDefault _1)
	{
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024Zce(i))
			{
				_0024TAc(i, 1);
			}
		}
	}

	protected void _0024VAc(GameEventDefault _1)
	{
		if (_0024Zce(0))
		{
			_0024TAc(0, 1);
		}
	}

	protected void _0024wAc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		if (_0024Zce(p))
		{
			_0024TAc(p, 1);
		}
	}

	protected void _0024WAc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024Zce(i))
			{
				_0024TAc(i, p);
			}
		}
	}

	protected int _0024xAc()
	{
		ConfigDataAchievementActivityExtInfo configDataAchievementActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataAchievementActivityExtInfo(m_config.ID);
		if (configDataAchievementActivityExtInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int achievementId in configDataAchievementActivityExtInfo.AchievementIds)
		{
			if (m_env._0024cDe(achievementId))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024XAc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		if (_0024Zce(0) && p == _0024ECe().OperationalActivityParms.get_Item(0).P1)
		{
			_0024TAc(0, 1);
		}
	}

	public void _0024yAc()
	{
		DateTime dateTime = m_env._0024oDe();
		if (!_0024hCe(dateTime))
		{
			return;
		}
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024Zce(i) && _0024SAc(i) >= _0024tAc(i))
			{
				m_env._0024pDe(this, i);
			}
		}
	}
}
