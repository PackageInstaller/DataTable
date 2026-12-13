using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFixedStoreBase : GamePlayerCompBase, IGamePlayerCompFixedStoreBase, IGamePlayerComp, IGamePlayerFixedStoreBase, IGameEventPipeListener
{
	protected IFixedStoresDataContainerBase m_fixedStoresDcBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipe;

	private IGamePlayerCompBasicCtxBase _0024cIb;

	private IGamePlayerCompBagBase _0024CIb;

	private IGamePlayerCompWorldMapBase _0024dIb;

	private IGamePlayerCompPeakArenaBase _0024DIb;

	private IGamePlayerPrestigeBase _0024eIb;

	private IGamePlayerHomeBase _0024EIb;

	private IGamePlayerCompCharacterBase _0024fIb;

	protected GamePlayerCompFixedStoreBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_fixedStoresDcBase = _0024kPB()._0024ALd();
		m_compEventPipe = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024cIb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024CIb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024eIb = _0024kPB()._0024ikD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024dIb = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024DIb = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024EIb = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		_0024fIb = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		_0024cIb.EventOnDailyRefresh += () =>
		{
			_0024PSB();
			_0024rSB();
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compEventPipe._0024ZMD(this);
		_0024PSB();
		_0024rSB();
		_0024QSB();
		return true;
	}

	public override string GetName()
	{
		return "FixedStore";
	}

	public FixedStore _0024nOD(int _1)
	{
		FixedStore fixedStore = m_fixedStoresDcBase._0024Xse(_1);
		if (fixedStore == null)
		{
			return null;
		}
		fixedStore._0024kib(_0024cIb._0024Jpd());
		return fixedStore;
	}

	public bool _0024NOD(FixedStore _1, FixedStoreItem _1, int _1, DateTime _1, out int _1)
	{
		if (_0024CIb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (_1 < 1 || (_1._0024sHb() == 0 && _1 != 1) || (_1._0024sHb() > 0 && _1 > _1._0024sHb()))
		{
			_1 = 5006;
			return false;
		}
		if (_1.LockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			_1 = 5005;
			return false;
		}
		if (!_1._0024eib())
		{
			_1 = 5001;
			return false;
		}
		if (_1._0024PHb().Any())
		{
			if (!_0024CIb._0024ucD(_1._0024qHb(_1)))
			{
				_1 = 3002;
				return false;
			}
		}
		else
		{
			int num = _1._0024LHb(_1, _1);
			if (!_0024cIb._0024reD(_1._0024KHb(), num))
			{
				_1 = 5002;
				return false;
			}
		}
		if (!_1._0024iib(_1, _1, out _1))
		{
			return false;
		}
		DateTime dateTime = _0024cIb._0024Jpd();
		if (dateTime < _1.Cfg.ShowStartTime)
		{
			_1 = 2014;
			return false;
		}
		if (dateTime >= _1.Cfg.ShowEndTime)
		{
			_1 = 2015;
			return false;
		}
		if (_0024cIb._0024VdD() < _1._0024pHb())
		{
			_1 = 5009;
			return false;
		}
		if (_1.Cfg.ItemType == ItemType.ItemType_CharacterSkin && !_0024OSB(_1.Cfg.ItemId, out _1))
		{
			return false;
		}
		if (_1.Cfg.ItemType == ItemType.ItemType_SkillEffect && !_0024pSB(_1.Cfg.ItemId, out _1))
		{
			return false;
		}
		if (_1._0024hib() == 140 && _1.Cfg.ItemType == ItemType.ItemType_CharacterFragment)
		{
			int num2 = _0024CIb._0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, _1.Cfg.ItemId)?.m_count ?? 0;
			int num3 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1.Cfg.ItemId);
			IStaticActor staticActor = _0024fIb._0024ahD(num3);
			if (staticActor != null && (staticActor._0024dGd() || staticActor._0024fGd().Count <= num2))
			{
				_1 = 3032;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024OSB(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || configDataItemInfo.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		int num = configDataItemInfo.FunParams.get_Item(0);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num);
		if (configDataCharacterShowInfo == null)
		{
			_0024MPB("ProductCharacterSkin failed itemId:{0}", _1);
			_1 = 3004;
			return false;
		}
		IStaticActor staticActor = _0024fIb._0024ahD(configDataCharacterShowInfo.OwnerCharId);
		if (staticActor != null)
		{
			if (staticActor._0024jGd().Contains(num))
			{
				_1 = 3237;
				return false;
			}
		}
		else
		{
			IEnumerable<BagItem> enumerable = _0024CIb._0024LcD<BagItem>(ItemType.ItemType_CharacterSkin);
			if (enumerable != null)
			{
				foreach (BagItem item in enumerable)
				{
					if (item.ItemConfig.FunParams.Count > 0 && item.ItemConfig.FunParams.get_Item(0) == num)
					{
						_1 = 3237;
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool _0024pSB(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || configDataItemInfo.FunParams.Count < 1)
		{
			_1 = 3004;
			return false;
		}
		int num = configDataItemInfo.FunParams.get_Item(0);
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(num);
		if (configDataCharacterSkillEffectInfo == null)
		{
			_0024MPB("ProductCharacterSkillEffect failed itemId:{0}", _1);
			_1 = 3004;
			return false;
		}
		IStaticActor staticActor = _0024fIb._0024ahD(configDataCharacterSkillEffectInfo.CharId);
		if (staticActor != null)
		{
			if (staticActor._0024KGd().Contains(num))
			{
				_1 = 3247;
				return false;
			}
		}
		else
		{
			IEnumerable<BagItem> enumerable = _0024CIb._0024LcD<BagItem>(ItemType.ItemType_SkillEffect);
			if (enumerable != null)
			{
				foreach (BagItem item in enumerable)
				{
					if (item.ItemConfig.FunParams.Count > 0 && item.ItemConfig.FunParams.get_Item(0) == num)
					{
						_1 = 3247;
						return false;
					}
				}
			}
		}
		return true;
	}

	public void _0024oOD()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024xse())
		{
			item._0024Jib();
		}
	}

	protected void _0024PSB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024xse())
		{
			_0024qSB(item);
		}
	}

	protected void _0024qSB(FixedStore _1)
	{
		foreach (FixedStoreItem item in _1._0024Hib())
		{
			bool flag = false;
			switch (item._0024aib())
			{
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
				flag = (int)_0024eIb._0024rRD((DistrictType)item._0024Aib()) < item._0024bib();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
				flag = _0024cIb._0024VdD() < item._0024Aib();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
				flag = !_0024dIb._0024LrD(item._0024Aib());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024EIb._0024iVD<IHomeBuilding>(item._0024Aib());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() < item._0024bib();
				}
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
			{
				int num = item._0024Aib();
				DateTime dateTime = _0024cIb._0024fDD(_0024cIb._0024DDD()).AddDays(num);
				flag = _0024cIb._0024Jpd() >= dateTime;
				break;
			}
			}
			if (flag)
			{
				item._0024cib(item._0024aib());
			}
			else
			{
				item._0024Bib();
			}
		}
	}

	protected void _0024QSB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024xse())
		{
			int num = item._0024hib();
			foreach (FixedStoreItem item2 in item._0024Hib())
			{
				int num2 = _0024kPB()._0024HkD(RectificationFunctionType.AddLimitedResourcesQuantity, num, item2.Cfg.ItemId);
				item2._0024Fib(num2);
			}
		}
	}

	protected void _0024rSB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024xse())
		{
			_0024RSB(item);
		}
	}

	protected void _0024RSB(FixedStore _1)
	{
		foreach (FixedStoreItem item in _1._0024Hib())
		{
			bool flag = false;
			switch (item._0024Cib())
			{
			case StoreItemShowType.StoreItemShowType_None:
				flag = true;
				break;
			case StoreItemShowType.StoreItemShowType_PrestigeLevel:
				flag = (int)_0024eIb._0024rRD((DistrictType)item._0024dib()) >= item._0024Dib();
				break;
			case StoreItemShowType.StoreItemShowType_PlayerLevel:
				flag = _0024cIb._0024VdD() >= item._0024dib();
				break;
			case StoreItemShowType.StoreItemShowType_WayPointEvent:
				flag = _0024dIb._0024LrD(item._0024dib());
				break;
			case StoreItemShowType.StoreItemShowType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024EIb._0024iVD<IHomeBuilding>(item._0024dib());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() >= item._0024Dib();
				}
				break;
			}
			case StoreItemShowType.StoreItemShowType_NewPlayer:
			{
				int num = item._0024dib();
				DateTime dateTime = _0024cIb._0024fDD(_0024cIb._0024DDD()).AddDays(num);
				flag = _0024cIb._0024Jpd() < dateTime;
				break;
			}
			}
			if (flag)
			{
				item._0024fib();
			}
			else
			{
				item._0024Eib();
			}
		}
	}

	private void _0024sSB()
	{
		_0024PSB();
		_0024rSB();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.DistrictPrestigeLevelUp,
			GameEventIdDefine.CompleteWayPointEvent,
			GameEventIdDefine.PeakArenaGradeUp,
			GameEventIdDefine.HomeStoreLevelUpgrade,
			GameEventIdDefine.HomeFlowerPoolNodeUnlock
		};
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.DistrictPrestigeLevelUp:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.PeakArenaGradeUp:
		case GameEventIdDefine.HomeStoreLevelUpgrade:
			_0024PSB();
			_0024rSB();
			break;
		case GameEventIdDefine.HomeFlowerPoolNodeUnlock:
		{
			GameEventDefault gameEventDefault = (GameEventDefault)_1;
			bool flag = false;
			foreach (NodeInfo item in ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(gameEventDefault.m_p1).NodeFunc)
			{
				if (item.FuncType == FlowerPoolNodeFuncType.FlowerPoolNodeFuncType_AddLimitedResourcesQuantity)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				_0024QSB();
			}
			break;
		}
		}
	}
}
