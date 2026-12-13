using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompShareBookBase : GamePlayerCompBase, IGamePlayerCompShareBookBase, IGamePlayerComp, IGamePlayerShareBookBase, IGameEventPipeListener
{
	protected IShareBookDataContainerBase m_dcBase;

	private IGamePlayerCompConditionBase _0024smb;

	private IGamePlayerCompEventPipeBase _0024Smb;

	private IGamePlayerCompBuddhaBase _0024tmb;

	private IGamePlayerCompOperationalActivityBase _0024Tmb;

	private IGamePlayerCompUnrealSeaBase _0024umb;

	private IGamePlayerCompMotseTheoryBase _0024Umb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	private IGamePlayerCompClimbTowerBase _0024vmb;

	private IGamePlayerCompSwordCompetitionBase _0024Vmb;

	private IGamePlayerCompFundBase _0024wmb;

	private IGamePlayerCompYunShanBase _0024Wmb;

	private IOperateLog _0024xmb;

	private static readonly HashSet<GameEventIdDefine> _0024Xmb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.CompleteWayPointEvent,
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.UnrealSeaSectionComplete,
		GameEventIdDefine.MoziStoryComplete,
		GameEventIdDefine.BuddhaChallengeComplete,
		GameEventIdDefine.ClimbTowerEventCompleted,
		GameEventIdDefine.ReceiveAllFundRewards,
		GameEventIdDefine.SwordCompetitionPointCompleted,
		GameEventIdDefine.YunShanEventFinish,
		GameEventIdDefine.SouShenExploreEventComplete
	};

	protected GamePlayerCompShareBookBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "ShareBook";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024JLd();
		_0024Tmb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024smb = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		_0024umb = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024Umb = _0024kPB()._0024ikD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024vmb = _0024kPB()._0024ikD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024wmb = _0024kPB()._0024ikD<IGamePlayerCompFundBase>("Fund");
		_0024xmb = _0024kPB()._0024jkD().GetOperateLog();
		_0024Smb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024tmb = _0024kPB()._0024ikD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024Vmb = _0024kPB()._0024ikD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		_0024Wmb = _0024kPB()._0024ikD<IGamePlayerCompYunShanBase>("YunShan");
		_0024Smb._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024wfc();
		return true;
	}

	public IEnumerable<int> _0024QTD()
	{
		return m_dcBase._0024CaE();
	}

	public IEnumerable<int> _0024rTD()
	{
		return m_dcBase._0024EaE();
	}

	public bool _0024RTD(int _1)
	{
		return m_dcBase._0024caE(_1);
	}

	public int _0024sTD(int _1)
	{
		int _2;
		return m_dcBase._0024eaE(_1, out _2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Xmb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024Ufc(_1.m_eventId))
		{
			_0024wfc();
		}
	}

	private bool _0024Ufc(GameEventIdDefine _1)
	{
		return _0024Xmb.Contains(_1);
	}

	private IEnumerable<int> _0024vfc()
	{
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			if (item.Value.OperationalActivity.Count <= 0 && !m_dcBase._0024caE(item.Key))
			{
				yield return item.Key;
			}
		}
	}

	private IEnumerable<int> _0024Vfc()
	{
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			if (item.Value.OperationalActivity.Count > 0)
			{
				yield return item.Key;
			}
		}
	}

	private void _0024wfc()
	{
		foreach (int item in _0024vfc())
		{
			if (_0024Wfc(item, out var , out var _2, out var _))
			{
				m_dcBase._0024baE(item, , _2);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PictureAlbumUnLock);
				gameEventDefault.m_p1 = item;
				_0024Smb._0024AnD(gameEventDefault);
				_0024xmb.OutputAchievementOperateLog(AchievementType.AchievementType_PictureAlbum, item);
			}
		}
		foreach (int item2 in _0024Vfc())
		{
			bool flag = m_dcBase._0024caE(item2);
			if (_0024Wfc(item2, out var _4, out var _5, out var _))
			{
				m_dcBase._0024baE(item2, _4, _5);
				if (!flag)
				{
					GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.PictureAlbumUnLock);
					gameEventDefault2.m_p1 = item2;
					_0024Smb._0024AnD(gameEventDefault2);
					_0024xmb.OutputAchievementOperateLog(AchievementType.AchievementType_PictureAlbum, item2);
				}
			}
		}
	}

	protected bool _0024Wfc(int _1, out bool _1, out List<int> _1, out int _1)
	{
		_1 = 0;
		_1 = false;
		_1 = new List<int>();
		ConfigDataPictureAlbumOpenInfo configDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetConfigDataPictureAlbumOpenInfo(_1);
		if (configDataPictureAlbumOpenInfo == null)
		{
			_1 = 3101;
			return false;
		}
		bool flag = false;
		if (configDataPictureAlbumOpenInfo.OpenCondition.Count > 0)
		{
			if (!_0024smb._0024kkD(configDataPictureAlbumOpenInfo.OpenCondition, out _1))
			{
				return false;
			}
			_1 = true;
			flag = true;
		}
		if (configDataPictureAlbumOpenInfo.OperationalActivity.Count > 0)
		{
			if (!_0024xfc(configDataPictureAlbumOpenInfo.OperationalActivity, ref _1, ref _1))
			{
				_1 = int.MinValue;
				return false;
			}
			flag = true;
		}
		if (!flag)
		{
			_1 = int.MinValue;
		}
		return flag;
	}

	private bool _0024xfc(List<OperationalActivityInfo> _1, ref bool _1, ref List<int> _1)
	{
		bool result = false;
		foreach (OperationalActivityInfo item in _1)
		{
			if (_0024Xfc(item))
			{
				result = true;
				if (item.P3 > 0 && _1 != null)
				{
					_1.AddUnique(item.ActivityId);
				}
				if (item.P3 <= 0)
				{
					_1 = true;
				}
			}
		}
		return result;
	}

	private bool _0024Xfc(OperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.ActivityId);
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		switch (configDataOperationalActivityInfo.ActivityType)
		{
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_QianNv:
		case OperationalActivityType.OperationalActivityType_GreenSnake:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_FengShenStory:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
		case OperationalActivityType.OperationalActivityType_KongShanLaiKe:
		case OperationalActivityType.OperationalActivityType_NoNameBook:
			if (_0024umb._0024xTD(_1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			if (_0024umb._0024xTD(_1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
			if (_0024Umb._0024puD(_1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024Tmb._0024eTD(_1.ActivityId);
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(dateTime) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				int num = _0024tmb._0024UFD(p);
				if (_0024tmb._0024QFD(num) >= _1.P1)
				{
					return true;
				}
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			if (_0024vmb._0024wID(_1.P1, _1.P2))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_WeekFund:
		{
			int value = 0;
			ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(_1.ActivityId, out value);
			if (_0024wmb._0024MpD(value))
			{
				return true;
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
			if (_0024Vmb._0024zwD(_1.P2))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			if (_0024Wmb._0024fAD(_1.P1, _1.P2))
			{
				return true;
			}
			break;
		}
		return false;
	}
}
