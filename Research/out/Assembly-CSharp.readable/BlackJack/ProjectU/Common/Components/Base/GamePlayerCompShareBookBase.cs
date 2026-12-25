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

	private IGamePlayerCompConditionBase _0024qpb;

	private IGamePlayerCompEventPipeBase _0024Qpb;

	private IGamePlayerCompBuddhaBase _0024rpb;

	private IGamePlayerCompOperationalActivityBase _0024Rpb;

	private IGamePlayerCompUnrealSeaBase _0024spb;

	private IGamePlayerCompMotseTheoryBase _0024Spb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	private IGamePlayerCompClimbTowerBase _0024tpb;

	private IGamePlayerCompSwordCompetitionBase _0024Tpb;

	private IGamePlayerCompFundBase _0024upb;

	private IGamePlayerCompYunShanBase _0024Upb;

	private IOperateLog _0024vpb;

	private static readonly HashSet<GameEventIdDefine> _0024Vpb = new HashSet<GameEventIdDefine>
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

	protected GamePlayerCompShareBookBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024Ord();
		_0024Rpb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024qpb = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		_0024spb = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024Spb = _0024NrB()._0024aQD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024tpb = _0024NrB()._0024aQD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024upb = _0024NrB()._0024aQD<IGamePlayerCompFundBase>("Fund");
		_0024vpb = _0024NrB()._0024bQD().GetOperateLog();
		_0024Qpb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024rpb = _0024NrB()._0024aQD<IGamePlayerCompBuddhaBase>("Buddha");
		_0024Tpb = _0024NrB()._0024aQD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		_0024Upb = _0024NrB()._0024aQD<IGamePlayerCompYunShanBase>("YunShan");
		_0024Qpb._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024JIc();
		return true;
	}

	public IEnumerable<int> _0024kae()
	{
		return m_dcBase._0024BiE();
	}

	public IEnumerable<int> _0024Kae()
	{
		return m_dcBase._0024DiE();
	}

	public bool _0024lae(int p1)
	{
		return m_dcBase._0024biE(p1);
	}

	public int _0024Lae(int p1)
	{
		int p2;
		return m_dcBase._0024diE(p1, out p2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Vpb.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (_0024iIc(p1.m_eventId))
		{
			_0024JIc();
		}
	}

	private bool _0024iIc(GameEventIdDefine p1)
	{
		return _0024Vpb.Contains(p1);
	}

	private IEnumerable<int> _0024IIc()
	{
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			if (item.Value.OperationalActivity.Count <= 0 && !m_dcBase._0024biE(item.Key))
			{
				yield return item.Key;
			}
		}
	}

	private IEnumerable<int> _0024jIc()
	{
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo())
		{
			if (item.Value.OperationalActivity.Count > 0)
			{
				yield return item.Key;
			}
		}
	}

	private void _0024JIc()
	{
		foreach (int item in _0024IIc())
		{
			if (_0024kIc(item, out var p, out var p2, out var _))
			{
				m_dcBase._0024aiE(item, p, p2);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.PictureAlbumUnLock);
				gameEventDefault.m_p1 = item;
				_0024Qpb._0024StD(gameEventDefault);
				_0024vpb.OutputAchievementOperateLog(AchievementType.AchievementType_PictureAlbum, item);
			}
		}
		foreach (int item2 in _0024jIc())
		{
			bool flag = m_dcBase._0024biE(item2);
			if (_0024kIc(item2, out var p4, out var p5, out var _))
			{
				m_dcBase._0024aiE(item2, p4, p5);
				if (!flag)
				{
					GameEventDefault gameEventDefault2 = new GameEventDefault(GameEventIdDefine.PictureAlbumUnLock);
					gameEventDefault2.m_p1 = item2;
					_0024Qpb._0024StD(gameEventDefault2);
					_0024vpb.OutputAchievementOperateLog(AchievementType.AchievementType_PictureAlbum, item2);
				}
			}
		}
	}

	protected bool _0024kIc(int p1, out bool p2, out List<int> p3, out int p4)
	{
		p4 = 0;
		p2 = false;
		p3 = new List<int>();
		ConfigDataPictureAlbumOpenInfo configDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetConfigDataPictureAlbumOpenInfo(p1);
		if (configDataPictureAlbumOpenInfo == null)
		{
			p4 = 3101;
			return false;
		}
		bool flag = false;
		if (configDataPictureAlbumOpenInfo.OpenCondition.Count > 0)
		{
			if (!_0024qpb._0024cQD(configDataPictureAlbumOpenInfo.OpenCondition, out p4))
			{
				return false;
			}
			p2 = true;
			flag = true;
		}
		if (configDataPictureAlbumOpenInfo.OperationalActivity.Count > 0)
		{
			if (!_0024KIc(configDataPictureAlbumOpenInfo.OperationalActivity, ref p2, ref p3))
			{
				p4 = int.MinValue;
				return false;
			}
			flag = true;
		}
		if (!flag)
		{
			p4 = int.MinValue;
		}
		return flag;
	}

	private bool _0024KIc(List<OperationalActivityInfo> p1, ref bool p2, ref List<int> p3)
	{
		bool result = false;
		foreach (OperationalActivityInfo item in p1)
		{
			if (_0024lIc(item))
			{
				result = true;
				if (item.P3 > 0 && p3 != null)
				{
					p3.AddUnique(item.ActivityId);
				}
				if (item.P3 <= 0)
				{
					p2 = true;
				}
			}
		}
		return result;
	}

	private bool _0024lIc(OperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1.ActivityId);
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
			if (_0024spb._0024Qae(p1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			if (_0024spb._0024Qae(p1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
			if (_0024Spb._0024IAe(p1.P1))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024Rpb._0024XZD(p1.ActivityId);
			DateTime p2 = m_compBasicCtxBase._0024PUd();
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(p2) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p3 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				int p4 = _0024rpb._0024vLD(p3);
				if (_0024rpb._0024rLD(p4) >= p1.P1)
				{
					return true;
				}
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			if (_0024tpb._0024opD(p1.P1, p1.P2))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_WeekFund:
		{
			int value = 0;
			ConfigDataFundInfo.OperationalActivityId2FundId.TryGetValue(p1.ActivityId, out value);
			if (_0024upb._0024EVD(value))
			{
				return true;
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
			if (_0024Tpb._0024SCe(p1.P2))
			{
				return true;
			}
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			if (_0024Upb._0024FGD(p1.P1, p1.P2))
			{
				return true;
			}
			break;
		}
		return false;
	}
}
