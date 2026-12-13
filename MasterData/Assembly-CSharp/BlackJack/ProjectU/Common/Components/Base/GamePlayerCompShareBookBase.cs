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

	private IGamePlayerCompConditionBase _0024SOb;

	private IGamePlayerCompEventPipeBase _0024tOb;

	private IGamePlayerCompBuddhaBase _0024TOb;

	private IGamePlayerCompOperationalActivityBase _0024uOb;

	private IGamePlayerCompUnrealSeaBase _0024UOb;

	private IGamePlayerCompMotseTheoryBase _0024vOb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	private IGamePlayerCompClimbTowerBase _0024VOb;

	private IGamePlayerCompSwordCompetitionBase _0024wOb;

	private IGamePlayerCompFundBase _0024WOb;

	private IGamePlayerCompYunShanBase _0024xOb;

	private IOperateLog _0024XOb;

	private static readonly HashSet<GameEventIdDefine> _0024yOb = new HashSet<GameEventIdDefine>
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
		m_dcBase = _0024fQB()._0024Mqd();
		_0024uOb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024SOb = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		_0024UOb = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024vOb = _0024fQB()._0024ypD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024VOb = _0024fQB()._0024ypD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024WOb = _0024fQB()._0024ypD<IGamePlayerCompFundBase>("Fund");
		_0024XOb = _0024fQB()._0024zpD().GetOperateLog();
		_0024tOb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024TOb = _0024fQB()._0024ypD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024wOb = _0024fQB()._0024ypD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		_0024xOb = _0024fQB()._0024ypD<IGamePlayerCompYunShanBase>("YunShan");
		_0024tOb._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024VHc();
		return true;
	}

	public IEnumerable<int> _0024izD()
	{
		return m_dcBase._0024lGE();
	}

	public IEnumerable<int> _0024IzD()
	{
		return m_dcBase._0024nGE();
	}

	public bool _0024jzD(int _1)
	{
		return m_dcBase._0024KGE(_1);
	}

	public int _0024JzD(int _1)
	{
		int _2;
		return m_dcBase._0024MGE(_1, out _2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024yOb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024uHc(_1.m_eventId))
		{
			_0024VHc();
		}
	}

	private bool _0024uHc(GameEventIdDefine _1)
	{
		return _0024yOb.Contains(_1);
	}

	private IEnumerable<int> _0024UHc()
	{
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			if (item.Value.OperationalActivity.Count <= 0 && !m_dcBase._0024KGE(item.Key))
			{
				yield return item.Key;
			}
		}
	}

	private IEnumerable<int> _0024vHc()
	{
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			if (item.Value.OperationalActivity.Count > 0)
			{
				yield return item.Key;
			}
		}
	}

	private void _0024VHc()
	{
		foreach (int item in _0024UHc())
		{
			if (_0024wHc(item, out var , out var _2, out var _))
			{
				m_dcBase._0024JGE(item, , _2);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PictureAlbumUnLock);
				gameEventDefault.m_p1 = item;
				_0024tOb._0024QsD(gameEventDefault);
				_0024XOb.OutputAchievementOperateLog(AchievementType.AchievementType_PictureAlbum, item);
			}
		}
		foreach (int item2 in _0024vHc())
		{
			bool flag = m_dcBase._0024KGE(item2);
			if (_0024wHc(item2, out var _4, out var _5, out var _))
			{
				m_dcBase._0024JGE(item2, _4, _5);
				if (!flag)
				{
					GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.PictureAlbumUnLock);
					gameEventDefault2.m_p1 = item2;
					_0024tOb._0024QsD(gameEventDefault2);
					_0024XOb.OutputAchievementOperateLog(AchievementType.AchievementType_PictureAlbum, item2);
				}
			}
		}
	}

	protected bool _0024wHc(int _1, out bool _1, out List<int> _1, out int _1)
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
			if (!_0024SOb._0024aPD(configDataPictureAlbumOpenInfo.OpenCondition, out _1))
			{
				return false;
			}
			_1 = true;
			flag = true;
		}
		if (configDataPictureAlbumOpenInfo.OperationalActivity.Count > 0)
		{
			if (!_0024WHc(configDataPictureAlbumOpenInfo.OperationalActivity, ref _1, ref _1))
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

	private bool _0024WHc(List<OperationalActivityInfo> _1, ref bool _1, ref List<int> _1)
	{
		bool result = false;
		foreach (OperationalActivityInfo item in _1)
		{
			if (_0024xHc(item))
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

	private bool _0024xHc(OperationalActivityInfo _1)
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
			if (_0024UOb._0024OzD(_1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			if (_0024UOb._0024OzD(_1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
			if (_0024vOb._0024GZD(_1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024uOb._0024VYD(_1.ActivityId);
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(dateTime) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				int num = _0024TOb._0024tKD(p);
				if (_0024TOb._0024pKD(num) >= _1.P1)
				{
					return true;
				}
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			if (_0024VOb._0024moD(_1.P1, _1.P2))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_WeekFund:
		{
			int value = 0;
			ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(_1.ActivityId, out value);
			if (_0024WOb._0024CUD(value))
			{
				return true;
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
			if (_0024wOb._0024QBe(_1.P2))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			if (_0024xOb._0024DFD(_1.P1, _1.P2))
			{
				return true;
			}
			break;
		}
		return false;
	}
}
