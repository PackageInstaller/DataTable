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

	public override void _0024OIe()
	{
		base._0024OIe();
		_0024Xdc();
	}

	public List<OperationalActivityEmbedMission> _0024rdc()
	{
		return m_readOnly.Missions;
	}

	public bool _0024KIe(int _1)
	{
		if (_1 >= 0)
		{
			return _1 < _0024QIe().OperationalActivityParms.Count;
		}
		return false;
	}

	protected override void _0024eje()
	{
		base._0024eje();
		_0024Xdc();
	}

	public bool _0024lIe(int _1, params int[] _1)
	{
		if (!_0024KIe(_1))
		{
			return false;
		}
		if (_0024qIe() == OperationalActivityType.OperationalActivityType_Survey)
		{
			return _1[0] >= _0024QIe().OperationalActivityParms.get_Item(_1).P2;
		}
		return true;
	}

	public bool _0024LIe(int _1)
	{
		return m_readOnly.Missions.get_Item(_1).Status == OperationalActivityMissionStatus.UnCompleted;
	}

	public bool _0024mIe(int _1)
	{
		return m_readOnly.Missions.get_Item(_1).Status == OperationalActivityMissionStatus.Completed;
	}

	public bool _0024MIe(int _1)
	{
		return m_readOnly.Missions.get_Item(_1).Status == OperationalActivityMissionStatus.GetReward;
	}

	public bool _0024nIe()
	{
		for (int i = 0; i < _0024Rdc().Missions.Count; i++)
		{
			if (_0024LIe(i))
			{
				return false;
			}
		}
		return true;
	}

	public List<EmbedMissionInfoForClient> _0024NIe()
	{
		List<EmbedMissionInfoForClient> list = new List<EmbedMissionInfoForClient>();
		for (int i = 0; i < _0024rdc().Count; i++)
		{
			OperationalActivityEmbedMission operationalActivityEmbedMission = _0024rdc().get_Item(i);
			list.Add(new EmbedMissionInfoForClient
			{
				Progress = _0024sdc(i),
				MaxProgress = _0024Sdc(i),
				Status = operationalActivityEmbedMission.Status
			});
		}
		return list;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		m_interestEventId = GameEventIdDefine.None;
		switch (_0024qIe())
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
		DateTime dateTime = m_env._0024ake();
		if (_0024tIe(dateTime) && !_0024nIe())
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.PlayerLevelUp:
				_0024udc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.PlayerLoginDay:
				_0024Udc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.WeChatOfficialAccountsFollow:
				_0024vdc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.SurveyCommit:
				_0024Vdc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.PlayerRecharge:
				_0024wdc(_1 as GameEventDefault);
				break;
			case GameEventIdDefine.BuyItemFromGiftStore:
				_0024xdc(_1 as GameEventDefault);
				break;
			}
			_0024Xdc();
		}
	}

	public void _0024oIe()
	{
		if (m_config.ActivityType != OperationalActivityType.OperationalActivityType_AccumulateDaysLogin)
		{
			return;
		}
		DateTime dateTime = m_env._0024ake();
		if (!_0024tIe(dateTime))
		{
			return;
		}
		bool flag = true;
		foreach (OperationalActivityEmbedMission item in _0024rdc())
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
				_0024tdc(i, 1);
			}
			_0024Xdc();
		}
	}

	protected MissionOperationalActivityInfo _0024Rdc()
	{
		return m_readOnly;
	}

	protected int _0024sdc(int _1)
	{
		DateTime dateTime = m_env._0024ake();
		if (!_0024VIe(dateTime))
		{
			return 0;
		}
		switch (_0024qIe())
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
			return m_env._0024ZJe();
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
		case OperationalActivityType.OperationalActivityType_Survey:
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		case OperationalActivityType.OperationalActivityType_AppointmenteActivity:
			if (_1 >= _0024Rdc().Missions.Count)
			{
				DebugUtility._0024rdb("OperationalActivity GetProgress Index flew Id={0} Index={1}", _0024QIe().ID, _1);
				break;
			}
			return _0024Rdc().Missions.get_Item(_1).Progress;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			return _0024Wdc();
		}
		return 0;
	}

	protected int _0024Sdc(int _1)
	{
		DateTime dateTime = m_env._0024ake();
		if (!_0024VIe(dateTime))
		{
			return 1;
		}
		if (_1 >= _0024QIe().OperationalActivityParms.Count)
		{
			DebugUtility._0024rdb("OperationalActivity GetMaxProgress Index flew Id={0} Index={1}", _0024QIe().ID, _1);
			return 1;
		}
		ActivityParam activityParam = _0024QIe().OperationalActivityParms.get_Item(_1);
		switch (_0024qIe())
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

	protected void _0024tdc(int _1, int _1)
	{
		int progress = _0024Rdc().Missions.get_Item(_1).Progress;
		progress += _1;
		m_env._0024Bke(this, _1, progress);
	}

	protected void _0024Tdc(int _1, int _1)
	{
		m_env._0024Bke(this, _1, _1);
	}

	protected void _0024udc(GameEventDefault _1)
	{
	}

	protected void _0024Udc(GameEventDefault _1)
	{
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024LIe(i))
			{
				_0024tdc(i, 1);
			}
		}
	}

	protected void _0024vdc(GameEventDefault _1)
	{
		if (_0024LIe(0))
		{
			_0024tdc(0, 1);
		}
	}

	protected void _0024Vdc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		if (_0024LIe(p))
		{
			_0024tdc(p, 1);
		}
	}

	protected void _0024wdc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024LIe(i))
			{
				_0024tdc(i, p);
			}
		}
	}

	protected int _0024Wdc()
	{
		ConfigDataAchievementActivityExtInfo configDataAchievementActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataAchievementActivityExtInfo(m_config.ID);
		if (configDataAchievementActivityExtInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int achievementId in configDataAchievementActivityExtInfo.AchievementIds)
		{
			if (m_env._0024oJe(achievementId))
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024xdc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		if (_0024LIe(0) && p == _0024QIe().OperationalActivityParms.get_Item(0).P1)
		{
			_0024tdc(0, 1);
		}
	}

	public void _0024Xdc()
	{
		DateTime dateTime = m_env._0024ake();
		if (!_0024tIe(dateTime))
		{
			return;
		}
		for (int i = 0; i < m_readOnly.Missions.Count; i++)
		{
			if (_0024LIe(i) && _0024sdc(i) >= _0024Sdc(i))
			{
				m_env._0024bke(this, i);
			}
		}
	}
}
