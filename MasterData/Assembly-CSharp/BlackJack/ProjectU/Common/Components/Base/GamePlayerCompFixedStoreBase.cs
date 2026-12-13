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

	private IGamePlayerCompBasicCtxBase _0024cKb;

	private IGamePlayerCompBagBase _0024CKb;

	private IGamePlayerCompWorldMapBase _0024dKb;

	private IGamePlayerCompPeakArenaBase _0024DKb;

	private IGamePlayerPrestigeBase _0024eKb;

	private IGamePlayerHomeBase _0024EKb;

	private IGamePlayerCompCharacterBase _0024fKb;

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
		m_fixedStoresDcBase = _0024fQB()._0024Dqd();
		m_compEventPipe = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024cKb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024CKb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024eKb = _0024fQB()._0024ypD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024dKb = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024DKb = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024EKb = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		_0024fKb = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		_0024cKb.EventOnDailyRefresh += () =>
		{
			_0024KTB();
			_0024mTB();
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compEventPipe._0024PsD(this);
		_0024KTB();
		_0024mTB();
		_0024LTB();
		return true;
	}

	public override string GetName()
	{
		return "FixedStore";
	}

	public FixedStore _0024duD(int _1)
	{
		FixedStore fixedStore = m_fixedStoresDcBase._0024RYe(_1);
		if (fixedStore == null)
		{
			return null;
		}
		fixedStore._0024Mib(_0024cKb._0024NTd());
		return fixedStore;
	}

	public bool _0024DuD(FixedStore _1, FixedStoreItem _1, int _1, DateTime _1, out int _1)
	{
		if (_0024CKb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (_1 < 1 || (_1._0024UHb() == 0 && _1 != 1) || (_1._0024UHb() > 0 && _1 > _1._0024UHb()))
		{
			_1 = 5006;
			return false;
		}
		if (_1.LockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			_1 = 5005;
			return false;
		}
		if (!_1._0024Gib())
		{
			_1 = 5001;
			return false;
		}
		if (_1._0024sHb().Any())
		{
			if (!_0024CKb._0024ShD(_1._0024SHb(_1)))
			{
				_1 = 3002;
				return false;
			}
		}
		else
		{
			int num = _1._0024oHb(_1, _1);
			if (!_0024cKb._0024PjD(_1._0024nHb(), num))
			{
				_1 = 5002;
				return false;
			}
		}
		if (!_1._0024Kib(_1, _1, out _1))
		{
			return false;
		}
		DateTime dateTime = _0024cKb._0024NTd();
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
		if (_0024cKb._0024uiD() < _1._0024RHb())
		{
			_1 = 5009;
			return false;
		}
		if (_1.Cfg.ItemType == ItemType.ItemType_CharacterSkin && !_0024JTB(_1.Cfg.ItemId, out _1))
		{
			return false;
		}
		if (_1.Cfg.ItemType == ItemType.ItemType_SkillEffect && !_0024kTB(_1.Cfg.ItemId, out _1))
		{
			return false;
		}
		if (_1._0024Jib() == 140 && _1.Cfg.ItemType == ItemType.ItemType_CharacterFragment)
		{
			int num2 = _0024CKb._0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, _1.Cfg.ItemId)?.m_count ?? 0;
			int num3 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1.Cfg.ItemId);
			IStaticActor staticActor = _0024fKb._0024qmD(num3);
			if (staticActor != null && (staticActor._0024Fld() || staticActor._0024Hld().Count <= num2))
			{
				_1 = 3032;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024JTB(int _1, out int _1)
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
			_0024HQB("ProductCharacterSkin failed itemId:{0}", _1);
			_1 = 3004;
			return false;
		}
		IStaticActor staticActor = _0024fKb._0024qmD(configDataCharacterShowInfo.OwnerCharId);
		if (staticActor != null)
		{
			if (staticActor._0024Lld().Contains(num))
			{
				_1 = 3237;
				return false;
			}
		}
		else
		{
			IEnumerable<BagItem> enumerable = _0024CKb._0024khD<BagItem>(ItemType.ItemType_CharacterSkin);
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

	private bool _0024kTB(int _1, out int _1)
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
			_0024HQB("ProductCharacterSkillEffect failed itemId:{0}", _1);
			_1 = 3004;
			return false;
		}
		IStaticActor staticActor = _0024fKb._0024qmD(configDataCharacterSkillEffectInfo.CharId);
		if (staticActor != null)
		{
			if (staticActor._0024nld().Contains(num))
			{
				_1 = 3247;
				return false;
			}
		}
		else
		{
			IEnumerable<BagItem> enumerable = _0024CKb._0024khD<BagItem>(ItemType.ItemType_SkillEffect);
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

	public void _0024euD()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024rYe())
		{
			item._0024mib();
		}
	}

	protected void _0024KTB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024rYe())
		{
			_0024lTB(item);
		}
	}

	protected void _0024lTB(FixedStore _1)
	{
		foreach (FixedStoreItem item in _1._0024kib())
		{
			bool flag = false;
			switch (item._0024Cib())
			{
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
				flag = (int)_0024eKb._0024IxD((DistrictType)item._0024dib()) < item._0024Dib();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
				flag = _0024cKb._0024uiD() < item._0024dib();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
				flag = !_0024dKb._0024dWD(item._0024dib());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024EKb._0024ZAe<IHomeBuilding>(item._0024dib());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() < item._0024Dib();
				}
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
			{
				int num = item._0024dib();
				DateTime dateTime = _0024cKb._0024DID(_0024cKb._0024cID()).AddDays(num);
				flag = _0024cKb._0024NTd() >= dateTime;
				break;
			}
			}
			if (flag)
			{
				item._0024Eib(item._0024Cib());
			}
			else
			{
				item._0024eib();
			}
		}
	}

	protected void _0024LTB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024rYe())
		{
			int num = item._0024Jib();
			foreach (FixedStoreItem item2 in item._0024kib())
			{
				int num2 = _0024fQB()._0024XpD(RectificationFunctionType.AddLimitedResourcesQuantity, num, item2.Cfg.ItemId);
				item2._0024iib(num2);
			}
		}
	}

	protected void _0024mTB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024rYe())
		{
			_0024MTB(item);
		}
	}

	protected void _0024MTB(FixedStore _1)
	{
		foreach (FixedStoreItem item in _1._0024kib())
		{
			bool flag = false;
			switch (item._0024fib())
			{
			case StoreItemShowType.StoreItemShowType_None:
				flag = true;
				break;
			case StoreItemShowType.StoreItemShowType_PrestigeLevel:
				flag = (int)_0024eKb._0024IxD((DistrictType)item._0024Fib()) >= item._0024gib();
				break;
			case StoreItemShowType.StoreItemShowType_PlayerLevel:
				flag = _0024cKb._0024uiD() >= item._0024Fib();
				break;
			case StoreItemShowType.StoreItemShowType_WayPointEvent:
				flag = _0024dKb._0024dWD(item._0024Fib());
				break;
			case StoreItemShowType.StoreItemShowType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024EKb._0024ZAe<IHomeBuilding>(item._0024Fib());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() >= item._0024gib();
				}
				break;
			}
			case StoreItemShowType.StoreItemShowType_NewPlayer:
			{
				int num = item._0024Fib();
				DateTime dateTime = _0024cKb._0024DID(_0024cKb._0024cID()).AddDays(num);
				flag = _0024cKb._0024NTd() < dateTime;
				break;
			}
			}
			if (flag)
			{
				item._0024Hib();
			}
			else
			{
				item._0024hib();
			}
		}
	}

	private void _0024nTB()
	{
		_0024KTB();
		_0024mTB();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
			_0024KTB();
			_0024mTB();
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
				_0024LTB();
			}
			break;
		}
		}
	}
}
