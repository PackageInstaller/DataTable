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

	private IGamePlayerCompBasicCtxBase _0024ZKb;

	private IGamePlayerCompBagBase _0024alb;

	private IGamePlayerCompWorldMapBase _0024Alb;

	private IGamePlayerCompPeakArenaBase _0024blb;

	private IGamePlayerPrestigeBase _0024Blb;

	private IGamePlayerHomeBase _0024clb;

	private IGamePlayerCompCharacterBase _0024Clb;

	protected GamePlayerCompFixedStoreBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_fixedStoresDcBase = _0024NrB()._0024Frd();
		m_compEventPipe = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024ZKb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024alb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024Blb = _0024NrB()._0024aQD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024Alb = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024blb = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024clb = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		_0024Clb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		_0024ZKb.EventOnDailyRefresh += () =>
		{
			_0024tuB();
			_0024UuB();
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compEventPipe._0024RtD(this);
		_0024tuB();
		_0024UuB();
		_0024uuB();
		return true;
	}

	public override string GetName()
	{
		return "FixedStore";
	}

	public FixedStore _0024fvD(int p1)
	{
		FixedStore fixedStore = m_fixedStoresDcBase._0024GaE(p1);
		if (fixedStore == null)
		{
			return null;
		}
		fixedStore._0024SIb(_0024ZKb._0024PUd());
		return fixedStore;
	}

	public bool _0024FvD(FixedStore p1, FixedStoreItem p2, int p3, DateTime p4, out int p5)
	{
		if (_0024alb._0024TiD())
		{
			p5 = 3001;
			return false;
		}
		if (p3 < 1 || (p2._0024AIb() == 0 && p3 != 1) || (p2._0024AIb() > 0 && p3 > p2._0024AIb()))
		{
			p5 = 5006;
			return false;
		}
		if (p2.LockType != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			p5 = 5005;
			return false;
		}
		if (!p2._0024MIb())
		{
			p5 = 5001;
			return false;
		}
		if (p2._0024yib().Any())
		{
			if (!_0024alb._0024UiD(p2._0024Yib(p3)))
			{
				p5 = 3002;
				return false;
			}
		}
		else
		{
			int num = p2._0024uib(p3, p4);
			if (!_0024ZKb._0024RkD(p2._0024tib(), num))
			{
				p5 = 5002;
				return false;
			}
		}
		if (!p1._0024QIb(p2, p3, out p5))
		{
			return false;
		}
		DateTime dateTime = _0024ZKb._0024PUd();
		if (dateTime < p2.Cfg.ShowStartTime)
		{
			p5 = 2014;
			return false;
		}
		if (dateTime >= p2.Cfg.ShowEndTime)
		{
			p5 = 2015;
			return false;
		}
		if (_0024ZKb._0024wjD() < p2._0024Xib())
		{
			p5 = 5009;
			return false;
		}
		if (p2.Cfg.ItemType == ItemType.ItemType_CharacterSkin && !_0024suB(p2.Cfg.ItemId, out p5))
		{
			return false;
		}
		if (p2.Cfg.ItemType == ItemType.ItemType_SkillEffect && !_0024SuB(p2.Cfg.ItemId, out p5))
		{
			return false;
		}
		if (p1._0024PIb() == 140 && p2.Cfg.ItemType == ItemType.ItemType_CharacterFragment)
		{
			int num2 = _0024alb._0024liD<BagItem>(ItemType.ItemType_CharacterFragment, p2.Cfg.ItemId)?.m_count ?? 0;
			int p6 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p2.Cfg.ItemId);
			IStaticActor staticActor = _0024Clb._0024snD(p6);
			if (staticActor != null && (staticActor._0024Hmd() || staticActor._0024Jmd().Count <= num2))
			{
				p5 = 3032;
				return false;
			}
		}
		p5 = 0;
		return true;
	}

	private bool _0024suB(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null || configDataItemInfo.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		int num = configDataItemInfo.FunParams.get_Item(0);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num);
		if (configDataCharacterShowInfo == null)
		{
			_0024qrB("ProductCharacterSkin failed itemId:{0}", p1);
			p2 = 3004;
			return false;
		}
		IStaticActor staticActor = _0024Clb._0024snD(configDataCharacterShowInfo.OwnerCharId);
		if (staticActor != null)
		{
			if (staticActor._0024Nmd().Contains(num))
			{
				p2 = 3237;
				return false;
			}
		}
		else
		{
			IEnumerable<BagItem> enumerable = _0024alb._0024miD<BagItem>(ItemType.ItemType_CharacterSkin);
			if (enumerable != null)
			{
				foreach (BagItem item in enumerable)
				{
					if (item.ItemConfig.FunParams.Count > 0 && item.ItemConfig.FunParams.get_Item(0) == num)
					{
						p2 = 3237;
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool _0024SuB(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null || configDataItemInfo.FunParams.Count < 1)
		{
			p2 = 3004;
			return false;
		}
		int num = configDataItemInfo.FunParams.get_Item(0);
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(num);
		if (configDataCharacterSkillEffectInfo == null)
		{
			_0024qrB("ProductCharacterSkillEffect failed itemId:{0}", p1);
			p2 = 3004;
			return false;
		}
		IStaticActor staticActor = _0024Clb._0024snD(configDataCharacterSkillEffectInfo.CharId);
		if (staticActor != null)
		{
			if (staticActor._0024pmd().Contains(num))
			{
				p2 = 3247;
				return false;
			}
		}
		else
		{
			IEnumerable<BagItem> enumerable = _0024alb._0024miD<BagItem>(ItemType.ItemType_SkillEffect);
			if (enumerable != null)
			{
				foreach (BagItem item in enumerable)
				{
					if (item.ItemConfig.FunParams.Count > 0 && item.ItemConfig.FunParams.get_Item(0) == num)
					{
						p2 = 3247;
						return false;
					}
				}
			}
		}
		return true;
	}

	public void _0024gvD()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024gaE())
		{
			item._0024sIb();
		}
	}

	protected void _0024tuB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024gaE())
		{
			_0024TuB(item);
		}
	}

	protected void _0024TuB(FixedStore p1)
	{
		foreach (FixedStoreItem item in p1._0024qIb())
		{
			bool flag = false;
			switch (item._0024IIb())
			{
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
				flag = (int)_0024Blb._0024KyD((DistrictType)item._0024jIb()) < item._0024JIb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
				flag = _0024ZKb._0024wjD() < item._0024jIb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
				flag = !_0024Alb._0024fXD(item._0024jIb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024clb._0024Bce<IHomeBuilding>(item._0024jIb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() < item._0024JIb();
				}
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
			{
				int num = item._0024jIb();
				DateTime dateTime = _0024ZKb._0024FJD(_0024ZKb._0024eJD()).AddDays(num);
				flag = _0024ZKb._0024PUd() >= dateTime;
				break;
			}
			}
			if (flag)
			{
				item._0024KIb(item._0024IIb());
			}
			else
			{
				item._0024kIb();
			}
		}
	}

	protected void _0024uuB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024gaE())
		{
			int p = item._0024PIb();
			foreach (FixedStoreItem item2 in item._0024qIb())
			{
				int p2 = _0024NrB()._0024ZqD(RectificationFunctionType.AddLimitedResourcesQuantity, p, item2.Cfg.ItemId);
				item2._0024oIb(p2);
			}
		}
	}

	protected void _0024UuB()
	{
		foreach (FixedStore item in m_fixedStoresDcBase._0024gaE())
		{
			_0024vuB(item);
		}
	}

	protected void _0024vuB(FixedStore p1)
	{
		foreach (FixedStoreItem item in p1._0024qIb())
		{
			bool flag = false;
			switch (item._0024lIb())
			{
			case StoreItemShowType.StoreItemShowType_None:
				flag = true;
				break;
			case StoreItemShowType.StoreItemShowType_PrestigeLevel:
				flag = (int)_0024Blb._0024KyD((DistrictType)item._0024LIb()) >= item._0024mIb();
				break;
			case StoreItemShowType.StoreItemShowType_PlayerLevel:
				flag = _0024ZKb._0024wjD() >= item._0024LIb();
				break;
			case StoreItemShowType.StoreItemShowType_WayPointEvent:
				flag = _0024Alb._0024fXD(item._0024LIb());
				break;
			case StoreItemShowType.StoreItemShowType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024clb._0024Bce<IHomeBuilding>(item._0024LIb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() >= item._0024mIb();
				}
				break;
			}
			case StoreItemShowType.StoreItemShowType_NewPlayer:
			{
				int num = item._0024LIb();
				DateTime dateTime = _0024ZKb._0024FJD(_0024ZKb._0024eJD()).AddDays(num);
				flag = _0024ZKb._0024PUd() < dateTime;
				break;
			}
			}
			if (flag)
			{
				item._0024NIb();
			}
			else
			{
				item._0024nIb();
			}
		}
	}

	private void _0024VuB()
	{
		_0024tuB();
		_0024UuB();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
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

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.DistrictPrestigeLevelUp:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.PeakArenaGradeUp:
		case GameEventIdDefine.HomeStoreLevelUpgrade:
			_0024tuB();
			_0024UuB();
			break;
		case GameEventIdDefine.HomeFlowerPoolNodeUnlock:
		{
			GameEventDefault gameEventDefault = (GameEventDefault)p1;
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
				_0024uuB();
			}
			break;
		}
		}
	}
}
