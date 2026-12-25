using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompHomeBase : GamePlayerCompBase, IGamePlayerCompHomeBase, IGamePlayerComp, IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase, IGamePlayerCompHomeFlowerPoolBase, IGamePlayerCompHomeCookingBase, IGamePlayerCompHomePlantBase, IGamePlayerCompHomeTravelBase, IGamePlayerCompHomeDailyBase, IRectificationFuncParamProvider, IGameEventPipeListener
{
	protected IHomeDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected Random m_random;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IOperateLog m_operateLog;

	protected FlowerPoolHomeBuilding m_flowerBuilding;

	[CompilerGenerated]
	private Action<IEnumerable<int>> _0024NMb;

	[CompilerGenerated]
	private Action<IEnumerable<BagItem>> _0024oMb;

	[CompilerGenerated]
	private Action<int> _0024OMb;

	[CompilerGenerated]
	private Action<HomeTravelEventTextProcess> _0024pMb;

	[CompilerGenerated]
	private Action<int> _0024PMb;

	public event Action<IEnumerable<int>> EventOnHomeSceneObjectGiftRefresh
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<int>> action = _0024NMb;
			Action<IEnumerable<int>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<int>> value2 = (Action<IEnumerable<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024NMb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<int>> action = _0024NMb;
			Action<IEnumerable<int>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<int>> value2 = (Action<IEnumerable<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024NMb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IEnumerable<BagItem>> EventOnHomeAddInitResource
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<BagItem>> action = _0024oMb;
			Action<IEnumerable<BagItem>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<BagItem>> value2 = (Action<IEnumerable<BagItem>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oMb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<BagItem>> action = _0024oMb;
			Action<IEnumerable<BagItem>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<BagItem>> value2 = (Action<IEnumerable<BagItem>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oMb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected event Action<int> EventOnFlowerPoolNodeUnlockCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024OMb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OMb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024OMb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OMb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<HomeTravelEventTextProcess> EventOnHomeTravelEventTextTimeEnd
	{
		[CompilerGenerated]
		add
		{
			Action<HomeTravelEventTextProcess> action = _0024pMb;
			Action<HomeTravelEventTextProcess> action2;
			do
			{
				action2 = action;
				Action<HomeTravelEventTextProcess> value2 = (Action<HomeTravelEventTextProcess>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pMb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<HomeTravelEventTextProcess> action = _0024pMb;
			Action<HomeTravelEventTextProcess> action2;
			do
			{
				action2 = action;
				Action<HomeTravelEventTextProcess> value2 = (Action<HomeTravelEventTextProcess>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pMb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnHomeTravelComplete
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024PMb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PMb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024PMb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PMb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompHomeBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024Zrd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024RtD(this);
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_random = m_compBasicCtxBase._0024YJD();
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024NrB()._0024zqD(this);
		_0024rYB();
		m_flowerBuilding = _0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		_0024gzB();
		_0024VYB();
		_0024sYB();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024uhe();
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024GzB();
	}

	public override string GetName()
	{
		return "Home";
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterAdd };
	}

	public void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.CharacterAdd && p1 is GameEventDefault gameEventDefault)
		{
			_0024BHe(gameEventDefault.m_p1);
		}
	}

	public T _0024bce<T>(HomeBuildingType p1) where T : class, IHomeBuilding
	{
		foreach (HomeBuilding item in m_dcBase._0024PBE())
		{
			if (item.GetBuildingType() == p1)
			{
				return item as T;
			}
		}
		return null;
	}

	public T _0024Bce<T>(int p1) where T : class, IHomeBuilding
	{
		return m_dcBase._0024qBE(p1) as T;
	}

	public bool _0024cce(int p1, out int p2)
	{
		p2 = 0;
		HomeBuilding homeBuilding = _0024Bce<HomeBuilding>(p1);
		if (homeBuilding == null)
		{
			p2 = 10700;
			return false;
		}
		if (homeBuilding.IsInLevelUp())
		{
			p2 = 10702;
			return false;
		}
		if (homeBuilding.IsBuildingLevelMax())
		{
			p2 = 10703;
			return false;
		}
		ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.Level);
		if (!m_compConditionBase._0024cQD(levelConfInfo.Conditions, out p2))
		{
			p2 = 10704;
			return false;
		}
		if (!m_compBagBase._0024UiD(levelConfInfo.Materials))
		{
			p2 = 10705;
			return false;
		}
		return true;
	}

	public void _0024Cce(int p1)
	{
		HomeBuilding homeBuilding = _0024Bce<HomeBuilding>(p1);
		if (homeBuilding != null)
		{
			ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.Level);
			string p2 = $"{p1}_{homeBuilding.GetLevel()}";
			m_compBagBase._0024RiD(levelConfInfo.Materials, GameFunctionType.GameFunctionType_HomeBuildingUpgrade, p2);
			DateTime dateTime = m_compBasicCtxBase._0024PUd().AddSeconds(levelConfInfo.NeedTime);
			m_dcBase._0024QBE(p1, dateTime);
			_0024OrB("GamePlayerCompHomeBase building up start. buildingId:{0} currLevel:{1} endTime:{2}", p1, homeBuilding.GetLevel(), dateTime);
			int level = homeBuilding.GetLevel();
			m_operateLog.OutputHomeBuildingUpgradeOperateLog(p1, 1, dateTime.Ticks.ToString(), level, level + 1);
			m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeBuildingUpgrade);
		}
	}

	public bool _0024dce(int p1, out int p2)
	{
		p2 = 0;
		IHomeBuilding homeBuilding = _0024Bce<IHomeBuilding>(p1);
		if (homeBuilding == null)
		{
			p2 = 10700;
			return false;
		}
		if (!homeBuilding.IsInLevelUp())
		{
			p2 = 10706;
			return false;
		}
		if (!homeBuilding.IsLevelUpTimeEnd(m_compBasicCtxBase._0024PUd()))
		{
			p2 = 10707;
			return false;
		}
		DateTime levelUpEndTime = homeBuilding.GetLevelUpEndTime();
		int level = homeBuilding.GetLevel();
		m_dcBase._0024rBE(p1);
		_0024OrB("GamePlayerCompHomeBase building up end. buildingId:{0} currLevel:{1} endTime:{2}", p1, homeBuilding.GetLevel(), levelUpEndTime);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
		if (homeBuilding.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade));
		}
		_0024oYB(p1);
		m_operateLog.OutputHomeBuildingUpgradeOperateLog(p1, 2, levelUpEndTime.Ticks.ToString(), level, homeBuilding.GetLevel());
		return true;
	}

	public void _0024oYB(int p1)
	{
		IHomeBuilding homeBuilding = _0024Bce<IHomeBuilding>(p1);
		int level = homeBuilding.GetLevel();
		if (homeBuilding.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
		{
			_0024zyd(level);
		}
		_0024UYB();
		_0024vYB(p1);
	}

	public bool _0024Dce(int p1, out int p2)
	{
		HomeBuilding homeBuilding = _0024Bce<HomeBuilding>(p1);
		if (homeBuilding == null)
		{
			p2 = 10700;
			return false;
		}
		if (!homeBuilding.IsInLevelUp())
		{
			p2 = 10706;
			return false;
		}
		if (homeBuilding.IsLevelUpTimeEnd(m_compBasicCtxBase._0024PUd()))
		{
			p2 = 10709;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024ece(int p1)
	{
		m_dcBase._0024RBE(p1);
	}

	public HomeSceneCustsomizeObjectInfo _0024Ece(HomeSceneCustsomizePosType p1)
	{
		return m_dcBase._0024uBE(p1);
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024fce()
	{
		return m_dcBase._0024UBE();
	}

	public HomeSceneCustsomizeObjectInfo _0024OYB(Func<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo, bool> p1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_dcBase._0024UBE())
		{
			if (p1(item.Key, item.Value))
			{
				return item.Value;
			}
		}
		return null;
	}

	public HomeSceneCustsomizePosType? _0024pYB(HomeSceneCustsomizeObjectType p1, long p2)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_dcBase._0024UBE())
		{
			if (item.Value.CustomizeObjectType == p1 && item.Value.CustomizeObjectId == p2)
			{
				return item.Key;
			}
		}
		return null;
	}

	public bool _0024Fce(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3, out int p4)
	{
		p4 = 0;
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizePosType), p1))
		{
			p4 = -33;
			return false;
		}
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizeObjectType), p2) || p2 == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None || p3 <= 0)
		{
			p4 = -33;
			return false;
		}
		ConfigDataHomeSceneCustsomizePosInfo configDataHomeSceneCustsomizePosInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizePosInfo((int)p1);
		if (configDataHomeSceneCustsomizePosInfo == null)
		{
			p4 = -33;
			return false;
		}
		if (configDataHomeSceneCustsomizePosInfo.ObjectType != p2)
		{
			p4 = 10804;
			return false;
		}
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Ece(p1);
		HomeSceneCustsomizePosType? homeSceneCustsomizePosType = _0024pYB(p2, p3);
		if (homeSceneCustsomizePosType.HasValue)
		{
			HomeSceneCustsomizePosType value = homeSceneCustsomizePosType.Value;
			if (value == p1)
			{
				p4 = -33;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizePosInfo((int)value).ObjectType != configDataHomeSceneCustsomizePosInfo.ObjectType)
			{
				p4 = -33;
				return false;
			}
		}
		else
		{
			if (homeSceneCustsomizeObjectInfo != null && homeSceneCustsomizeObjectInfo.HasGift)
			{
				p4 = 10809;
				return false;
			}
			switch (p2)
			{
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character:
				if (m_compCharacterBase._0024snD((int)p3) == null)
				{
					p4 = 10801;
					return false;
				}
				if (_0024OYB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) =>
				{
					if (homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
					{
						ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo((int)homeSceneCustsomizeObjectInfo2.CustomizeObjectId);
						if (configDataCharacterShowInfo != null && configDataCharacterShowInfo.OwnerCharId == (int)p3)
						{
							return true;
						}
					}
					return false;
				}) != null)
				{
					p4 = 10810;
					return false;
				}
				break;
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter:
			{
				int num = (int)p3;
				ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num);
				if (configDataCharacterSkinInfo == null || !configDataCharacterSkinInfo.IsSwim)
				{
					p4 = -33;
					return false;
				}
				int ownerCharId = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num).OwnerCharId;
				IStaticActor staticActor = m_compCharacterBase._0024snD(ownerCharId);
				if (staticActor == null)
				{
					p4 = 3200;
					return false;
				}
				if (!staticActor._0024Nmd().Contains(num))
				{
					p4 = 3227;
					return false;
				}
				if (_0024OYB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) =>
				{
					if (homeSceneCustsomizePosType2 != p1 && homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
					{
						ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo((int)homeSceneCustsomizeObjectInfo2.CustomizeObjectId);
						if (configDataCharacterShowInfo != null && configDataCharacterShowInfo.OwnerCharId == ownerCharId)
						{
							return true;
						}
					}
					return false;
				}) != null)
				{
					p4 = 10806;
					return false;
				}
				if (_0024OYB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) => (homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character && (int)homeSceneCustsomizeObjectInfo2.CustomizeObjectId == ownerCharId) ? true : false) != null)
				{
					p4 = 10807;
					return false;
				}
				break;
			}
			default:
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p3);
				if (instanceBagItem == null)
				{
					p4 = 10801;
					return false;
				}
				if (instanceBagItem.m_type != ItemType.ItemType_HomeSceneCustomizeObject)
				{
					p4 = 10803;
					return false;
				}
				ConfigDataHomeSceneCustsomizeObjectInfo configDataHomeSceneCustsomizeObjectInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizeObjectInfo(instanceBagItem.m_itemId);
				if (configDataHomeSceneCustsomizeObjectInfo == null)
				{
					p4 = 10805;
					return false;
				}
				if (configDataHomeSceneCustsomizeObjectInfo.ObjectType != p2)
				{
					_0024qrB("item objectType not match,{0} {1}", configDataHomeSceneCustsomizeObjectInfo.ObjectType, p2);
					p4 = -33;
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public bool _0024gce(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3, out int p4)
	{
		if (!_0024Fce(p1, p2, p3, out p4))
		{
			return false;
		}
		HomeSceneCustsomizePosType? homeSceneCustsomizePosType = _0024pYB(p2, p3);
		if (homeSceneCustsomizePosType.HasValue)
		{
			HomeSceneCustsomizePosType value = homeSceneCustsomizePosType.Value;
			HomeSceneCustsomizeObjectInfo p5 = _0024Ece(value);
			_0024qYB(value);
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Ece(p1);
			if (homeSceneCustsomizeObjectInfo != null)
			{
				_0024qYB(p1);
			}
			_0024PYB(p1, p5);
			if (homeSceneCustsomizeObjectInfo != null)
			{
				_0024PYB(value, homeSceneCustsomizeObjectInfo);
			}
		}
		else
		{
			if (_0024Ece(p1) != null)
			{
				_0024qYB(p1);
			}
			HomeSceneCustsomizeObjectInfo p6 = new HomeSceneCustsomizeObjectInfo
			{
				CustomizeObjectType = p2,
				CustomizeObjectId = p3,
				HasGift = false
			};
			_0024PYB(p1, p6);
		}
		return true;
	}

	private void _0024PYB(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectInfo p2)
	{
		HomeSceneCustsomizeObjectType customizeObjectType = p2.CustomizeObjectType;
		long customizeObjectId = p2.CustomizeObjectId;
		m_dcBase._0024tBE(p1, p2);
		long? p3 = null;
		int p4;
		if (customizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character || customizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			p4 = (int)customizeObjectId;
		}
		else
		{
			p4 = m_compBagBase._0024LiD<InstanceBagItem>(customizeObjectId)?.m_itemId ?? 0;
			p3 = customizeObjectId;
		}
		m_operateLog.OutputHomeSceneOperateLog(p1, 1, customizeObjectType, p4, p3);
	}

	public bool _0024Gce(HomeSceneCustsomizePosType p1, out int p2)
	{
		p2 = 0;
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizePosType), p1))
		{
			p2 = -33;
			return false;
		}
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Ece(p1);
		if (homeSceneCustsomizeObjectInfo == null)
		{
			p2 = 10800;
			return false;
		}
		if (homeSceneCustsomizeObjectInfo.HasGift)
		{
			p2 = 10809;
			return false;
		}
		_0024qYB(p1);
		return true;
	}

	public void _0024hce(IEnumerable<int> p1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in _0024fce())
		{
			if (item.Value != null)
			{
				m_dcBase._0024vBE(item.Key, p2: false);
			}
		}
		foreach (int item2 in p1)
		{
			m_dcBase._0024vBE((HomeSceneCustsomizePosType)item2, p2: true);
		}
		if (_0024NMb != null)
		{
			_0024NMb(p1);
		}
	}

	public void _0024Hce(HomeSceneCustsomizePosType p1)
	{
		if (_0024Ece(p1) == null)
		{
			_0024qrB("OnGetHomeSceneObjectGift failed, posType={0}", p1);
		}
		else
		{
			m_dcBase._0024vBE(p1, p2: false);
		}
	}

	private void _0024qYB(HomeSceneCustsomizePosType p1)
	{
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Ece(p1);
		if (homeSceneCustsomizeObjectInfo == null)
		{
			_0024qrB("PutOffHomeSceneCustomizeObjectImpl failed, posType={0}", p1);
			return;
		}
		m_dcBase._0024TBE(p1);
		long? p2 = null;
		int p3;
		if (homeSceneCustsomizeObjectInfo.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character || homeSceneCustsomizeObjectInfo.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			p3 = (int)homeSceneCustsomizeObjectInfo.CustomizeObjectId;
		}
		else
		{
			p3 = m_compBagBase._0024LiD<InstanceBagItem>(homeSceneCustsomizeObjectInfo.CustomizeObjectId)?.m_itemId ?? 0;
			p2 = homeSceneCustsomizeObjectInfo.CustomizeObjectId;
		}
		m_operateLog.OutputHomeSceneOperateLog(p1, 0, homeSceneCustsomizeObjectInfo.CustomizeObjectType, p3, p2);
	}

	public IEnumerable<int> _0024ice()
	{
		foreach (KeyValuePair<int, ConfigDataMusicalSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo())
		{
			int key = item.Key;
			if (item.Value.IsFree)
			{
				yield return key;
			}
			else if (m_dcBase._0024WBE().Contains(key))
			{
				yield return key;
			}
		}
	}

	public IEnumerable<int> _0024Ice()
	{
		foreach (KeyValuePair<int, ConfigDataBgmSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBgmSongInfo())
		{
			int key = item.Key;
			if (item.Value.IsFree)
			{
				yield return key;
			}
			else if (m_dcBase._0024YBE().Contains(key))
			{
				yield return key;
			}
		}
	}

	public MusicGameSongInfo _0024jce(int p1)
	{
		return m_dcBase._0024wBE(p1);
	}

	public void _0024Jce(MusicGameSongPlayResult p1)
	{
		int songId = p1.SongId;
		int highestScore = m_dcBase._0024wBE(songId).HighestScore;
		m_dcBase._0024VBE(songId, p1.Score);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HomeMusicGameSongComplete, 1);
		objectGameEvent._0024iHb(0, p1);
		m_compEventPipeBase._0024StD(objectGameEvent);
		int highestScore2 = m_dcBase._0024wBE(songId).HighestScore;
		ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(songId);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bgm: ", songId.ToString());
		dictionary.Add("difficulty", ((int)configDataMusicalSongInfo.Difficulty).ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MusicGame, null, ScoreChangeType.ScoreChangeType_None, p1.Score, 0, highestScore, highestScore2, JsonConvert.SerializeObject(dictionary));
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeMusicGame);
	}

	public int _0024kce()
	{
		int num = m_dcBase._0024yBE();
		if (num == 0)
		{
			num = _0024QYB();
			if (num != 0)
			{
				m_dcBase._0024XBE(num);
			}
		}
		return num;
	}

	private int _0024QYB()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataBgmSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBgmSongInfo())
		{
			if (item.Value.IsFree)
			{
				list.Add(item.Key);
			}
		}
		list.Sort();
		if (list.Count <= 0)
		{
			return 0;
		}
		return list.get_Item(0);
	}

	public bool _0024Kce(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(p1) == null)
		{
			p2 = -33;
			return false;
		}
		if (!_0024Ice().Contains(p1))
		{
			p2 = 10820;
			return false;
		}
		m_dcBase._0024XBE(p1);
		return true;
	}

	public IEnumerable<RectificationParam> GetRectificationParams()
	{
		List<RectificationParam> p = null;
		foreach (HomeBuilding item in m_dcBase._0024PBE())
		{
			IEnumerable<RectificationParam> rectificationParams = item.GetRectificationParams();
			if (rectificationParams.Count() > 0)
			{
				LogicTools._0024vhb(ref p);
				p.AddRange(rectificationParams);
			}
		}
		if (p != null)
		{
			return p;
		}
		return ComponentConstDefine.Home.EmptyRectificationParams;
	}

	public void _0024rhe(int p1, int p2, out int p3)
	{
		p3 = 0;
		IHomeBuilding homeBuilding = _0024bce<IHomeBuilding>((HomeBuildingType)p1);
		if (homeBuilding == null)
		{
			p3 = 10700;
		}
		else if (homeBuilding.GetLevel() < p2)
		{
			p3 = 10708;
		}
	}

	public bool _0024Rhe(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(p1) == null)
		{
			_0024qrB("AddUnlockMusicGameSongId failed, songId={0}", p1);
			return false;
		}
		if (!m_dcBase._0024xBE(p1))
		{
			return false;
		}
		_0024OrB("AddUnlockMusicGameSongId success, songId={0}", p1);
		return true;
	}

	public bool _0024she(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(p1) == null)
		{
			_0024qrB("AddUnlockBgmSongId failed, songId={0}", p1);
			return false;
		}
		if (!m_dcBase._0024zBE(p1))
		{
			return false;
		}
		_0024OrB("AddUnlockBgmSongId success, songId={0}", p1);
		return true;
	}

	public virtual bool _0024She(int p1)
	{
		ConfigDataBgmSongInfo configDataBgmSongInfo = ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(p1);
		if (configDataBgmSongInfo == null)
		{
			return false;
		}
		if (configDataBgmSongInfo.IsFree)
		{
			return true;
		}
		return m_dcBase._0024YBE().Contains(p1);
	}

	public void _0024the(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(p1) == null)
		{
			_0024qrB("AddUnlockCookingRecipes failed, foodId={0}, config not found", p1);
			return;
		}
		ICookingHomeBuilding cookingHomeBuilding = _0024bce<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_0024OrB("AddUnlockCookingRecipes failed, building not found");
			return;
		}
		cookingHomeBuilding.AddUnlockFood(p1);
		_0024OrB("AddUnlockCookingRecipes success, foodId={0}", p1);
	}

	private void _0024rYB()
	{
		if (_0024bce<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool) == null)
		{
			_0024RYB<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool, Array.Empty<object>());
		}
		ICookingHomeBuilding cookingHomeBuilding = _0024bce<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_0024RYB<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook, Array.Empty<object>());
			cookingHomeBuilding = _0024bce<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
			_0024zyd(cookingHomeBuilding.GetLevel());
		}
		if (_0024bce<IRegretHomeBuilding>(HomeBuildingType.HomeBuildingType_Regret) == null)
		{
			_0024RYB<RegretHomeBuilding>(HomeBuildingType.HomeBuildingType_Regret, Array.Empty<object>());
		}
		if (_0024bce<ISecretsDailySweepHomeBuilding>(HomeBuildingType.HomeBuildingType_SecretsDailySweep) == null)
		{
			_0024RYB<SecretsDailySweepHomeBuilding>(HomeBuildingType.HomeBuildingType_SecretsDailySweep, Array.Empty<object>());
		}
		if (_0024bce<IDelegateMissionHomeBuilding>(HomeBuildingType.HomeBuildingType_DelegateMission) == null)
		{
			_0024RYB<DelegateMissionHomeBuilding>(HomeBuildingType.HomeBuildingType_DelegateMission, Array.Empty<object>());
		}
		if (_0024bce<IPrestigeHomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige) == null)
		{
			_0024RYB<PrestigeHomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige, Array.Empty<object>());
		}
		if (_0024bce<IMountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain) == null)
		{
			_0024RYB<MountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain, Array.Empty<object>());
		}
		if (_0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel) == null)
		{
			List<int> list = new List<int>();
			foreach (CharacterInfo item in m_compCharacterBase._0024UnD())
			{
				list.Add(item.CharId);
			}
			_0024RYB<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel, new object[1] { list });
		}
		if (_0024bce<IStoreHomeBuilding>(HomeBuildingType.HomeBuildingType_Store) == null)
		{
			_0024RYB<StoreHomeBuilding>(HomeBuildingType.HomeBuildingType_Store, Array.Empty<object>());
		}
		if (_0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant) == null)
		{
			_0024RYB<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant, Array.Empty<object>());
		}
		if (_0024bce<IWareHouseHomeBuilding>(HomeBuildingType.HomeBuildingType_WareHouse) == null)
		{
			_0024RYB<WareHouseHomeBuilding>(HomeBuildingType.HomeBuildingType_WareHouse, Array.Empty<object>());
		}
	}

	private void _0024RYB<T>(HomeBuildingType p1, params object[] p2) where T : HomeBuilding, new()
	{
		T val = new T();
		val.InitFromConfig(p1, p2);
		m_dcBase._0024pBE(val);
		_0024OrB("GamePlayerCOmpHomeBase InitBuilding add building, type = {0}", val.GetBuildingType());
	}

	private void _0024sYB()
	{
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType p1) =>
		{
			_0024uhe();
			if (p1 == GameFunctionType.GameFunctionType_HomeAuto)
			{
				_0024UYB();
			}
			_0024tYB();
		};
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024DzB();
			_0024TYB();
		};
	}

	private void _0024SYB(GameFunctionType p1)
	{
		_0024uhe();
		if (p1 == GameFunctionType.GameFunctionType_HomeAuto)
		{
			_0024UYB();
		}
		_0024tYB();
	}

	private void _0024tYB()
	{
		if (!m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_Home))
		{
			return;
		}
		foreach (HomeBuilding item in m_dcBase._0024PBE())
		{
			if (item.IsAutoLevelMax() && !item.IsBuildingLevelMax())
			{
				m_dcBase._0024SBE(item.GetId());
			}
		}
	}

	private void _0024TYB()
	{
		CookingHomeBuilding cookingHomeBuilding = _0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding != null)
		{
			_0024OrB("OnHomeDailyCookingDeliciousLimitRefresh cookingBuilding Last Day cook DeliciousCount = {0}, the count will be reset at {1}", cookingHomeBuilding.GetDailyCookingDeliciousCount(), m_compBasicCtxBase._0024PUd());
			cookingHomeBuilding.OnDailyCookingDeliciousLimitRefresh();
		}
	}

	protected virtual void _0024The()
	{
		_0024DzB();
		_0024TYB();
	}

	protected virtual void _0024uhe()
	{
	}

	protected void _0024uYB(IEnumerable<BagItem> p1)
	{
		if (_0024oMb != null)
		{
			_0024oMb(p1);
		}
	}

	public void _0024Uhe(int p1, int p2)
	{
		List<HomeBuilding> list = new List<HomeBuilding>();
		if (p1 == -1)
		{
			list.AddRange(m_dcBase._0024PBE());
		}
		else
		{
			HomeBuilding homeBuilding = _0024Bce<HomeBuilding>(p1);
			if (homeBuilding == null)
			{
				return;
			}
			list.Add(homeBuilding);
		}
		for (int i = 0; i < list.Count; i++)
		{
			HomeBuilding homeBuilding2 = list.get_Item(i);
			int num = Math.Min(p2, homeBuilding2.GetMaxLevel());
			int num2 = num - homeBuilding2.GetLevel();
			if (num == 0)
			{
				m_dcBase._0024rBE(p1);
				m_compEventPipeBase._0024StD((homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store) ? new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade) : new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
				int level = homeBuilding2.GetLevel();
				if (homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
				{
					_0024zyd(level);
				}
			}
			else if (num > 0 && num2 > 0)
			{
				for (int j = homeBuilding2.GetLevel(); j < num; j++)
				{
					int id = homeBuilding2.GetId();
					m_dcBase._0024rBE(id);
					int level2 = homeBuilding2.GetLevel();
					if (homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
					{
						_0024zyd(level2);
					}
				}
				m_compEventPipeBase._0024StD((homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store) ? new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade) : new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
			}
			else if (num > 0 && num2 < 0)
			{
				homeBuilding2.GmSetLevel(num);
			}
		}
	}

	public void _0024vhe(int p1)
	{
		IHomeBuilding homeBuilding = _0024Bce<IHomeBuilding>(p1);
		if (homeBuilding != null && !homeBuilding.IsBuildingLevelMax())
		{
			m_dcBase._0024QBE(p1, m_compBasicCtxBase._0024PUd());
		}
	}

	private void _0024UYB()
	{
		if (!_0024oce() && m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_HomeAuto))
		{
			PlantHomeBuilding plantHomeBuilding = _0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
			TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
			if (plantHomeBuilding.GetLevel() > 0 && travelHomeBuilding.GetLevel() > 0)
			{
				HomeAutoData homeAutoData = new HomeAutoData();
				homeAutoData.IsAuto = false;
				homeAutoData.StartTime = DateTime.MaxValue;
				m_dcBase._0024bcE(homeAutoData);
			}
		}
	}

	private void _0024vYB(int p1)
	{
		IHomeBuilding homeBuilding = _0024Bce<IHomeBuilding>(p1);
		foreach (HomeBuildingFunctionInfo item in ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(homeBuilding.GetBuildingType(), homeBuilding.GetLevel()))
		{
			if (item.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockAutoFood)
			{
				m_dcBase._0024ccE(item.P1);
			}
		}
	}

	private void _0024VYB()
	{
		foreach (KeyValuePair<int, ConfigDataHomeBuildingLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingLevelInfo())
		{
			foreach (HomeBuildingFunctionInfo function in item.Value.Functions)
			{
				if (function.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockAutoFood && !m_dcBase._0024CcE().Contains(function.P1))
				{
					int buildingId = item.Value.BuildingId;
					int level = item.Value.Level;
					IHomeBuilding homeBuilding = _0024Bce<IHomeBuilding>(buildingId);
					if (homeBuilding != null && homeBuilding.GetLevel() >= level)
					{
						m_dcBase._0024ccE(function.P1);
					}
				}
			}
		}
	}

	public bool _0024oce()
	{
		return m_dcBase._0024AcE() != null;
	}

	public bool _0024lce(out int p1)
	{
		if (!_0024oce())
		{
			p1 = 14600;
			return false;
		}
		if (m_dcBase._0024AcE().IsAuto)
		{
			p1 = 14601;
			return false;
		}
		if (!_0024wYB(out p1))
		{
			return false;
		}
		if (_0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelInfos().Any())
		{
			p1 = 14604;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024Lce(out int p1)
	{
		if (!_0024oce())
		{
			p1 = 14600;
			return false;
		}
		if (!m_dcBase._0024AcE().IsAuto)
		{
			p1 = 14602;
			return false;
		}
		p1 = 0;
		return true;
	}

	private bool _0024wYB(out int p1)
	{
		foreach (PlantInfo plant in _0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetPlants())
		{
			if (ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(plant.SeedId).IsMutexWithAuto)
			{
				p1 = 14603;
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	public bool _0024mce(int p1, List<HomeAutoTravelData> p2, out int p3)
	{
		if (!_0024oce())
		{
			p3 = 14600;
			return false;
		}
		if (!m_dcBase._0024AcE().IsAuto)
		{
			p3 = 14602;
			return false;
		}
		if (p1 != 0 && !m_dcBase._0024CcE().Contains(p1))
		{
			p3 = 14605;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HomeAutoTravelData item in p2)
		{
			if (!_0024HzB(item.CityId, item.CharacterIds, out p3))
			{
				return false;
			}
			foreach (int characterId in item.CharacterIds)
			{
				if (hashSet.Contains(characterId))
				{
					p3 = 14606;
					return false;
				}
				hashSet.Add(characterId);
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024Mce(out int p1)
	{
		if (!_0024oce())
		{
			p1 = 14600;
			return false;
		}
		if (!m_dcBase._0024AcE().IsAuto)
		{
			p1 = 14602;
			return false;
		}
		p1 = 0;
		return true;
	}

	public HomeAutoData _0024nce()
	{
		return m_dcBase._0024AcE();
	}

	protected void _0024WYB()
	{
		HomeAutoData homeAutoData = m_dcBase._0024AcE();
		homeAutoData.IsAuto = false;
		homeAutoData.StartTime = DateTime.MaxValue;
		m_dcBase._0024bcE(homeAutoData);
	}

	protected void _0024xYB(DateTime p1, int p2, List<HomeAutoTravelData> p3)
	{
		HomeAutoData homeAutoData = m_dcBase._0024AcE();
		homeAutoData.StartTime = p1;
		homeAutoData.FoodId = p2;
		homeAutoData.TravelDatas.Clear();
		homeAutoData.TravelDatas.AddRange(p3);
		m_dcBase._0024bcE(homeAutoData);
	}

	protected void _0024XYB(DateTime p1)
	{
		m_dcBase._0024BcE(p1);
	}

	public List<int> _0024Nce()
	{
		return m_dcBase._0024CcE();
	}

	public BagItem _0024yYB()
	{
		HomeAutoData homeAutoData = m_dcBase._0024AcE();
		return _0024YYB(homeAutoData.TravelDatas);
	}

	public BagItem _0024YYB(List<HomeAutoTravelData> p1)
	{
		int num = _0024zYB(p1)?.m_count ?? 0;
		BagItem bagItem = _0024ZYB();
		return new BagItem(bagItem.m_type, bagItem.m_itemId, bagItem.m_count - num);
	}

	protected BagItem _0024zYB(List<HomeAutoTravelData> p1)
	{
		int p2 = _0024bzB();
		BagItem bagItem = null;
		foreach (HomeAutoTravelData item in p1)
		{
			ItemInfo itemInfo = _0024MCe(item.CityId, p2, item.CharacterIds).FirstOrDefault();
			if (itemInfo != null)
			{
				if (bagItem == null)
				{
					bagItem = new BagItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count);
				}
				else
				{
					bagItem.m_count += itemInfo.Count;
				}
			}
		}
		return bagItem;
	}

	protected BagItem _0024ZYB()
	{
		return _0024azB(_0024bzB());
	}

	protected BagItem _0024azB(int p1)
	{
		int level = _0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetLevel();
		int level2 = _0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetLevel();
		int num = 0;
		int num2 = 0;
		ConfigDataHomeAutoProductFoodRate configDataHomeAutoProductFoodRate = null;
		foreach (KeyValuePair<int, ConfigDataHomeAutoProductFoodRate> item in ConfigDataLoader.Instance.GetAllConfigDataHomeAutoProductFoodRate())
		{
			ConfigDataHomeAutoProductFoodRate value = item.Value;
			if (level >= value.PlantLevel && level2 >= value.CookLevel && (num < value.PlantLevel || num2 < value.CookLevel))
			{
				configDataHomeAutoProductFoodRate = value;
				num = value.PlantLevel;
				num2 = value.CookLevel;
			}
		}
		ItemInfo itemInfo = null;
		double d = 0.0;
		if (configDataHomeAutoProductFoodRate == null)
		{
			itemInfo = ConfigDataLoader.Instance.GetAllConfigDataHomeAutoProductFoodRate().FirstOrDefault().Value.RateProduct.FirstOrDefault();
		}
		else
		{
			itemInfo = configDataHomeAutoProductFoodRate.RateProduct.FirstOrDefault();
			d = (double)p1 / (double)configDataHomeAutoProductFoodRate.ProductIntervalTime * (double)itemInfo.Count;
		}
		return new BagItem(itemInfo.ItemType, itemInfo.ItemId, (int)Math.Floor(d));
	}

	protected int _0024AzB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeAutoFullHours);
	}

	protected int _0024bzB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeAutoProductIntervalTime);
	}

	public void _0024Vhe(DateTime p1)
	{
		_0024XYB(p1);
		HomeAutoData homeAutoData = _0024nce();
		if (homeAutoData == null)
		{
			return;
		}
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeAutoTravelData travelData in homeAutoData.TravelDatas)
		{
			travelHomeBuilding.GmSetTravelStartTime(travelData.CityId, p1);
		}
	}

	public virtual bool _0024Wce(int p1, int p2, IEnumerable<int> p3, out int p4)
	{
		if (!_0024czB(p1, out p4, 1, p2))
		{
			return false;
		}
		List<HomeCookingSeasoningType> list = new List<HomeCookingSeasoningType>();
		foreach (int item in p3)
		{
			if (!Enum.IsDefined(typeof(HomeCookingSeasoningType), item))
			{
				p4 = 10737;
				return false;
			}
			list.Add((HomeCookingSeasoningType)item);
		}
		CookingHomeBuilding cookingHomeBuilding = _0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (list.Any() && !cookingHomeBuilding.IsSeasoningsUnlocked(list.Distinct().ToList()))
		{
			p4 = 10738;
			return false;
		}
		return true;
	}

	public virtual void _0024xce(int p1, int p2, out List<BagItem> p3, List<HomeCookingSeasoningType> p4)
	{
		_0024BzB(p1, out p3, p2, 1, p5: false, p4);
		_0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).TryUpdateCorrectSelectSeasonings(p1, p4);
	}

	public bool _0024Xce(int p1, int p2, out int p3)
	{
		CookingHomeBuilding cookingHomeBuilding = _0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (!_0024czB(p1, out p3, p2))
		{
			return false;
		}
		if (cookingHomeBuilding.IsDeliciousFood(p1))
		{
			if (!cookingHomeBuilding.CanAutoCookDeliciousFood(p1))
			{
				p3 = 10734;
				return false;
			}
		}
		else if (!cookingHomeBuilding.CanAutoCookFood(p1))
		{
			p3 = 10734;
			return false;
		}
		return true;
	}

	public void _0024yce(int p1, int p2, out List<BagItem> p3)
	{
		_0024BzB(p1, out p3, 0, p2, p5: true);
	}

	public int _0024Yce(int p1)
	{
		return _0024NrB()._0024ZqD(RectificationFunctionType.AddFoodConversionQuantity, p1);
	}

	public void _0024whe(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1) != null)
		{
			_0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook)?.AddFoodKnack(p1, p2);
		}
	}

	public void _0024Whe(int p1, bool p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1) != null)
		{
			_0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook)?.SetUnlockedDeliciousStatus(p1, p2);
		}
	}

	private void _0024BzB(int p1, out List<BagItem> p2, int p3 = 0, int p4 = 1, bool p5 = false, List<HomeCookingSeasoningType> p6 = null)
	{
		CookingHomeBuilding cookingHomeBuilding = _0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		int baseFoodId = cookingHomeBuilding.GetBaseFoodId(p1);
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(baseFoodId);
		int solidFoodId = configDataFoodInfo.SolidFoodId;
		int num = (p5 ? configDataFoodInfo.NormalEnergyVal : cookingHomeBuilding.GetEnergyByChangeKnackVal(baseFoodId, p3));
		num += _0024NrB()._0024ZqD(RectificationFunctionType.AddFoodConversionQuantity, baseFoodId);
		num *= p4;
		int resultFoodIdByMaterialFoodIdAndSeasonings = cookingHomeBuilding.GetResultFoodIdByMaterialFoodIdAndSeasonings(p1, p6);
		_0024xhe(resultFoodIdByMaterialFoodIdAndSeasonings, p4, solidFoodId, num, out p2);
		bool flag = cookingHomeBuilding.IsDeliciousFood(resultFoodIdByMaterialFoodIdAndSeasonings);
		if (flag && cookingHomeBuilding.CanCookDeliciousFood(p4))
		{
			cookingHomeBuilding.SetDailyCookingDeliciousCount(cookingHomeBuilding.DailyCookingDeliciousCount + p4);
		}
		bool flag2 = !cookingHomeBuilding.IsPreciousUnlockedDelicious(baseFoodId) & flag;
		if (flag2)
		{
			_0024OrB("new Unlock Delicious foodId = {0}", baseFoodId);
			cookingHomeBuilding.SetUnlockedDeliciousStatus(baseFoodId, p2: true);
		}
		FoodInfo foodInfo = cookingHomeBuilding.GetFoodInfo(baseFoodId);
		int knackCount = foodInfo.KnackCount;
		int maxKnack = foodInfo.Conf.MaxKnack;
		bool flag3 = false;
		if (maxKnack <= p3 + knackCount)
		{
			bool flag4 = cookingHomeBuilding.CanAutoCookFood(baseFoodId);
			cookingHomeBuilding.AddFoodKnack(baseFoodId, p3 - (p3 + knackCount - maxKnack));
			bool flag5 = cookingHomeBuilding.CanAutoCookFood(baseFoodId);
			if (!flag4 & flag5)
			{
				flag3 = true;
			}
		}
		else
		{
			cookingHomeBuilding.AddFoodKnack(baseFoodId, p3);
		}
		_0024OrB("CompletedCooking add foodId={0} foodKnack addValue={1} resultFoodId={2}", p1, p3, resultFoodIdByMaterialFoodIdAndSeasonings);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < p4; i++)
		{
			list.AddRange(configDataFoodInfo.Materials);
		}
		m_compBagBase._0024RiD(list, GameFunctionType.GameFunctionType_HomeCooking);
		GameEventDefault p7 = new GameEventDefault(GameEventIdDefine.HomeCookingComplete)
		{
			m_p1 = baseFoodId,
			m_p2 = p3,
			m_p3 = num,
			m_p4 = p4,
			m_p5 = (flag2 ? 1 : 0),
			m_p6 = (flag3 ? 1 : 0)
		};
		m_compEventPipeBase._0024StD(p7);
		int foodKnackCount = cookingHomeBuilding.GetFoodKnackCount(baseFoodId);
		m_operateLog.OutputHomeCookingOperateLog(cookingHomeBuilding.GetId(), cookingHomeBuilding.GetLevel(), p1, num, foodKnackCount - p3, p3, flag2);
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeCooking);
	}

	private bool _0024czB(int p1, out int p2, int p3 = 1, int p4 = 0)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1);
		if (configDataFoodInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (p4 >= configDataFoodInfo.SignalGameMaxKnack || p4 < 0)
		{
			p2 = 10734;
			return false;
		}
		CookingHomeBuilding cookingHomeBuilding = _0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			p2 = 10700;
			return false;
		}
		if (p3 <= 0 || p3 > _0024CzB())
		{
			p2 = 10735;
			return false;
		}
		bool flag = cookingHomeBuilding.IsDeliciousFood(p1);
		if (flag)
		{
			if (!cookingHomeBuilding.IsDeliciousFoodUnlock(p1))
			{
				p2 = 10730;
				return false;
			}
		}
		else if (!cookingHomeBuilding.IsFoodUnlock(p1))
		{
			p2 = 10730;
			return false;
		}
		int baseFoodId = cookingHomeBuilding.GetBaseFoodId(p1);
		ConfigDataFoodInfo configDataFoodInfo2 = ConfigDataLoader.Instance.GetConfigDataFoodInfo(baseFoodId);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < p3; i++)
		{
			list.AddRange(configDataFoodInfo2.Materials);
		}
		if (!m_compBagBase._0024UiD(list))
		{
			p2 = 10733;
			return false;
		}
		if (flag && !cookingHomeBuilding.CanCookDeliciousFood(p3))
		{
			p2 = 10739;
			return false;
		}
		p2 = 0;
		return true;
	}

	private int _0024CzB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CookingFoodCountLimit);
	}

	protected virtual void _0024xhe(int p1, int p2, int p3, int p4, out List<BagItem> p5)
	{
		p5 = null;
	}

	protected virtual void _0024zyd(int p1)
	{
	}

	protected bool _0024dzB()
	{
		foreach (HomeTravelCharacterInfo characterInfo in _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos())
		{
			if (characterInfo.DailyMission != 0)
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024DzB()
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeTravelCharacterInfo characterInfo in travelHomeBuilding.GetCharacterInfos())
		{
			travelHomeBuilding.UpdateCharacterDailyReceivedGiftCount(characterInfo.CharacterId, 0);
		}
	}

	public bool _0024Oce(int p1, out int p2)
	{
		if (_0024EzB())
		{
			p2 = 10881;
			return false;
		}
		HomeTravelCharacterInfo characterInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1);
		if (characterInfo == null)
		{
			p2 = 3200;
			return false;
		}
		_0024OrB("HomeRecoverItem characterId={0} missionId={1}", p1, characterInfo.DailyMission);
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo == null)
		{
			p2 = 10880;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(configDataHomeCharacterDailyMissionInfo.ID);
		if (configDataCharacterAchievementInfo.CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem)
		{
			p2 = 10885;
			return false;
		}
		int p3 = configDataCharacterAchievementInfo.P1;
		int p4 = configDataCharacterAchievementInfo.P2;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo == null)
		{
			p2 = 3005;
			return false;
		}
		ItemType itemType = configDataItemInfo.ItemType;
		if (!m_compBagBase._0024YiD(itemType, p3, p4))
		{
			p2 = 3002;
			return false;
		}
		string p5 = $"RecoverItem:{p3}_{p4}";
		m_compBagBase._0024OiD(itemType, p3, p4, GameFunctionType.GameFunctionType_HomeReputation, p5);
		GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.RecoverItem, p1, p3, p4);
		m_compEventPipeBase._0024StD(p6);
		p2 = 0;
		return true;
	}

	public int _0024pce()
	{
		int num = 0;
		foreach (HomeTravelCharacterInfo characterInfo in _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos())
		{
			if (characterInfo.DailyMission == 0)
			{
				continue;
			}
			IStaticActor staticActor = m_compCharacterBase._0024snD(characterInfo.CharacterId);
			if (staticActor != null)
			{
				ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024mLd(characterInfo.DailyMission);
				if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024GLd() && iLBStaticActorProcessingAchievement._0024hLd())
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024Pce(int p1, int p2, bool p3)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1);
		if (characterInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo != null)
		{
			staticActor._0024qLd(configDataHomeCharacterDailyMissionInfo.ID);
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(p2) == null)
		{
			return false;
		}
		travelHomeBuilding.UpdateCharacterDailyMission(p1, p2);
		staticActor._0024qLd(p2);
		staticActor._0024OLd(p2);
		if (p3)
		{
			staticActor._0024nLd(p2);
		}
		return true;
	}

	public int _0024qce(int p1)
	{
		return _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1)?.DailyReceivedGiftCount ?? 0;
	}

	public int _0024rce()
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeGiveGiftCountLimit);
		int num2 = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_HomeDailyGiftMaxTimes);
		if (num2 > 0)
		{
			num += num2;
		}
		return num;
	}

	public bool _0024Qce(int p1, BagItem p2, out int p3)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding.GetCharacterInfo(p1) == null)
		{
			p3 = 3200;
			return false;
		}
		if (travelHomeBuilding.IsCharacterLevelMax(p1))
		{
			p3 = 10886;
			return false;
		}
		if (p2.m_count <= 0)
		{
			p3 = 10883;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(p2.m_itemId) == null)
		{
			p3 = 10882;
			return false;
		}
		if (!m_compBagBase._0024YiD(p2.m_type, p2.m_itemId, p2.m_count))
		{
			p3 = 3002;
			return false;
		}
		int num = _0024rce();
		if (_0024qce(p1) + p2.m_count > num)
		{
			p3 = 10883;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024Rce(int p1, BagItem p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1);
		if (characterInfo != null && ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(p2.m_itemId) != null)
		{
			int level = characterInfo.Level;
			int exp = characterInfo.Exp;
			m_compBagBase._0024riD(p2, GameFunctionType.GameFunctionType_HomeReputation, p1.ToString());
			travelHomeBuilding.GiveGift(p1, p2.m_itemId, p2.m_count);
			int p3 = _0024ezB(p1, p2);
			_0024NzB(p1, p3);
			GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.GiveGift, p1, p2.m_itemId, p2.m_count);
			m_compEventPipeBase._0024StD(p4);
			m_operateLog.OutputHomeReputationOperateLog(p1, 1, p2.m_itemId.ToString(), level, characterInfo.Level, exp, characterInfo.Exp);
		}
	}

	public int _0024sce(int p1, BagItem p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1);
		if (characterInfo == null)
		{
			return 0;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(p2.m_itemId) == null)
		{
			return 0;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(p1) == null)
		{
			return 0;
		}
		int num = characterInfo.Level;
		int num2 = 0;
		int exp = characterInfo.Exp;
		int num3 = _0024ezB(p1, p2);
		int num4 = exp;
		int characterLevelLimit = travelHomeBuilding.GetCharacterLevelLimit();
		while (num < characterLevelLimit)
		{
			ConfigDataHomeTravelCharacterLevelInfo configDataHomeTravelCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(num);
			if (configDataHomeTravelCharacterLevelInfo == null || configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp == 0)
			{
				break;
			}
			num4 += num3;
			num2++;
			if (num4 >= configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp)
			{
				num++;
				num4 -= configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp;
			}
		}
		return num2;
	}

	public bool _0024Sce(int p1, out int p2)
	{
		HomeTravelCharacterInfo characterInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1);
		if (characterInfo == null)
		{
			p2 = 3200;
			return false;
		}
		ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(p1);
		if (configDataHomeCharacterGiveGiftInfo == null)
		{
			p2 = 10884;
			return false;
		}
		foreach (HomeCharacterLevelRewardInfo levelReward in configDataHomeCharacterGiveGiftInfo.LevelRewards)
		{
			if (characterInfo.Level >= levelReward.Level && !characterInfo.ReceivedLevelRewards.Contains(levelReward.Level))
			{
				p2 = 0;
				return true;
			}
		}
		p2 = 10884;
		return false;
	}

	public void _0024tce(int p1, int p2)
	{
		_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveCharacterLevelReward(p1, p2);
	}

	protected int _0024ezB(int p1, BagItem p2)
	{
		ConfigDataHomeGiftInfo configDataHomeGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(p2.m_itemId);
		ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(p1);
		if (configDataHomeGiftInfo == null || configDataHomeCharacterGiveGiftInfo == null)
		{
			return 0;
		}
		int num = 100;
		if (configDataHomeCharacterGiveGiftInfo.LoveList.Contains(p2.m_itemId))
		{
			num = configDataHomeCharacterGiveGiftInfo.LovePercentage;
		}
		else if (configDataHomeCharacterGiveGiftInfo.DisagreeableList.Contains(p2.m_itemId))
		{
			num = configDataHomeCharacterGiveGiftInfo.DisagreeablePercentage;
		}
		return configDataHomeGiftInfo.Exp * p2.m_count * num / 100;
	}

	protected bool _0024EzB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit);
		return _0024pce() >= configDataConfigableConstInt;
	}

	protected void _0024fzB(int p1, int p2)
	{
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.HomeDailyMissionCompleted, p1, p2);
		m_compEventPipeBase._0024StD(p3);
	}

	public bool _0024Tce(int p1, out int p2)
	{
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(p1);
		if (configDataFlowerPoolNodeInfo == null)
		{
			p2 = 3101;
			return false;
		}
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			p2 = 10700;
			return false;
		}
		if (flowerPoolHomeBuilding.IsInProcessingNodeUnlock())
		{
			p2 = 10722;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataFlowerPoolNodeInfo.ConditionInfos, out p2))
		{
			return false;
		}
		if (!m_compBagBase._0024UiD(configDataFlowerPoolNodeInfo.Materials))
		{
			p2 = 10721;
			return false;
		}
		if (flowerPoolHomeBuilding.IsNodeUnlocked(p1))
		{
			p2 = 10720;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024uce(int p1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(p1);
		DateTime dateTime = m_compBasicCtxBase._0024PUd().AddSeconds(configDataFlowerPoolNodeInfo.NeedTime);
		flowerPoolHomeBuilding.UnlockFlowerPoolNodeStart(p1, dateTime);
		_0024OrB("FlowerPoolUnlockNode start, unlockId={0}, endTime={1}", p1, dateTime);
		m_compBagBase._0024RiD(configDataFlowerPoolNodeInfo.Materials, GameFunctionType.GameFunctionType_HomeFlowerPool);
		m_operateLog.OutputHomeFlowerPoolOperateLog(flowerPoolHomeBuilding.GetId(), flowerPoolHomeBuilding.GetLevel(), p1, 1, flowerPoolHomeBuilding.ProcessingUnlockNodeEndTime.Ticks);
	}

	public void _0024Uce(int p1)
	{
		_0024OrB("FlowerPoolUnlockNode end, unlockId={0}", p1);
		m_operateLog.OutputHomeFlowerPoolOperateLog(m_flowerBuilding.GetId(), m_flowerBuilding.GetLevel(), p1, 2, m_flowerBuilding.ProcessingUnlockNodeEndTime.Ticks);
		m_flowerBuilding.UnlockFlowerPoolNodeEnd();
		_0024FzB(p1);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, p1));
	}

	public bool _0024vce(int p1, out int p2)
	{
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			p2 = 10700;
			return false;
		}
		if (flowerPoolHomeBuilding.GetConfig() == null)
		{
			p2 = 3101;
			return false;
		}
		if (flowerPoolHomeBuilding.IsNodeUnlocked(p1))
		{
			p2 = 10720;
			return false;
		}
		if (!flowerPoolHomeBuilding.IsInProcessingNodeUnlock())
		{
			p2 = 10724;
			return false;
		}
		if (flowerPoolHomeBuilding.GetProcessingUnlockNode() != p1)
		{
			p2 = 10725;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024Vce(out List<BagItem> p1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		int processingUnlockNode = flowerPoolHomeBuilding.GetProcessingUnlockNode();
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(processingUnlockNode);
		_0024Zhe(configDataFlowerPoolNodeInfo, out p1);
		_0024OrB("FlowerPoolCancelUnlockNode, nodeId={0} cancel unlock", processingUnlockNode);
		m_operateLog.OutputHomeFlowerPoolOperateLog(flowerPoolHomeBuilding.GetId(), flowerPoolHomeBuilding.GetLevel(), processingUnlockNode, 3, flowerPoolHomeBuilding.ProcessingUnlockNodeEndTime.Ticks);
		flowerPoolHomeBuilding.CancelUnlockingFlowerPoolNode();
	}

	public IEnumerable<int> _0024wce()
	{
		List<int> list = new List<int>();
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return list;
		}
		if (flowerPoolHomeBuilding.GetConfig() == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
		{
			if (!flowerPoolHomeBuilding.IsNodeUnlocked(item.Value.ID) && m_compConditionBase._0024cQD(item.Value.ConditionInfos, out var _))
			{
				list.Add(item.Value.ID);
			}
		}
		return list;
	}

	public void _0024Xhe(int p1, bool p2)
	{
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return;
		}
		int id = flowerPoolHomeBuilding.GetId();
		if (p1 == -1)
		{
			foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
			{
				m_dcBase._0024sBE(id, item.Key, p2);
				if (p2)
				{
					m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, item.Key));
				}
			}
			return;
		}
		m_dcBase._0024sBE(flowerPoolHomeBuilding.GetId(), p1, p2);
		if (p2)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, p1));
		}
	}

	public bool _0024yhe(int p1, out int p2)
	{
		if (!m_flowerBuilding.IsNodeUnlocked(p1))
		{
			p2 = 10723;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024Yhe(Action<int> p1)
	{
		EventOnFlowerPoolNodeUnlockCompleted += p1;
	}

	public void _0024zhe(Action<int> p1)
	{
		EventOnFlowerPoolNodeUnlockCompleted -= p1;
	}

	private void _0024FzB(int p1)
	{
		if (_0024OMb != null)
		{
			_0024OMb(p1);
		}
	}

	protected virtual void _0024Zhe(ConfigDataFlowerPoolNodeInfo p1, out List<BagItem> p2)
	{
		p2 = null;
	}

	public void _0024zce(List<PlantInfo> p1)
	{
		Dictionary<int, List<PlantInfo>> dictionary = new Dictionary<int, List<PlantInfo>>();
		foreach (PlantInfo item in p1)
		{
			if (dictionary.TryGetValue(item.BuildingId, out var value))
			{
				value.Add(item);
				continue;
			}
			value = new List<PlantInfo>();
			dictionary.Add(item.BuildingId, value);
			value.Add(item);
		}
		foreach (KeyValuePair<int, List<PlantInfo>> item2 in dictionary)
		{
			IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(item2.Key);
			if (plantHomeBuilding == null)
			{
				_0024qrB("GamePlayerCompHomeBase.UpdatePlantInfos plant building not find. buildingId={0}", item2.Key);
			}
			else
			{
				plantHomeBuilding.InitPlantsData(item2.Value);
			}
		}
	}

	public bool _0024Zce(int p1, int p2, int p3, out int p4)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding == null)
		{
			p4 = int.MinValue;
			return false;
		}
		if (!plantHomeBuilding.IsLandUnlock(p2))
		{
			p4 = 10740;
			return false;
		}
		if (plantHomeBuilding.GetPlant(p2) != null)
		{
			p4 = 10741;
			return false;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p3);
		if (configDataHomeSeedInfo == null)
		{
			p4 = 10742;
			return false;
		}
		if (configDataHomeSeedInfo.SeedItemID == 0)
		{
			if (!_0024GCe().Contains(p3))
			{
				p4 = 10743;
				return false;
			}
		}
		else if (!m_compBagBase._0024YiD(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID, 1))
		{
			p4 = 10746;
			return false;
		}
		HomeAutoData homeAutoData = _0024nce();
		if (homeAutoData != null && homeAutoData.IsAuto && configDataHomeSeedInfo.IsMutexWithAuto)
		{
			p4 = 14603;
			return false;
		}
		p4 = 0;
		return true;
	}

	public DateTime _0024aCe(int p1, DateTime p2)
	{
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p1);
		return p2.AddSeconds(configDataHomeSeedInfo.CompleteTime);
	}

	public PlantInfo _0024ACe(int p1, int p2, int p3, DateTime p4, DateTime p5)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding == null)
		{
			return null;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p3);
		if (configDataHomeSeedInfo.SeedItemID != 0)
		{
			m_compBagBase._0024OiD(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID, 1, GameFunctionType.GameFunctionType_HomePlant, p3.ToString());
		}
		PlantInfo plantInfo = new PlantInfo(plantHomeBuilding.GetConfig().ID, p2, p3, p4, p5);
		plantHomeBuilding.AddPlantInfo(plantInfo);
		int level = plantHomeBuilding.GetLevel();
		m_operateLog.OutputHomeBuildFarmOperateLog(p1, level, p2, p3, 1, p5.Ticks.ToString());
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeFarm);
		return plantInfo;
	}

	public bool _0024bCe(int p1, int p2, out int p3)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding == null)
		{
			p3 = int.MinValue;
			return false;
		}
		if (!plantHomeBuilding.IsLandUnlock(p2))
		{
			p3 = 10740;
			return false;
		}
		PlantInfo plant = plantHomeBuilding.GetPlant(p2);
		if (plant == null)
		{
			p3 = 10744;
			return false;
		}
		if (!plant.IsRipe(m_compBasicCtxBase._0024PUd()))
		{
			p3 = 10745;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024BCe(int p1, int p2)
	{
		PlantHomeBuilding plantHomeBuilding = _0024Bce<PlantHomeBuilding>(p1);
		if (plantHomeBuilding != null)
		{
			PlantInfo plant = plantHomeBuilding.GetPlant(p2);
			if (plant != null)
			{
				plantHomeBuilding.RemovePlant(p2);
				plantHomeBuilding.RemoveSeedEvent(p2);
				GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.HomePlantComplete, plant.SeedId);
				m_compEventPipeBase._0024StD(p3);
				int level = plantHomeBuilding.GetLevel();
				m_operateLog.OutputHomeBuildFarmOperateLog(p1, level, p2, plant.SeedId, 2, plant.GetRipenTime().Ticks.ToString());
			}
		}
	}

	public bool _0024cCe(int p1, int p2, out int p3)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding == null)
		{
			p3 = int.MinValue;
			return false;
		}
		if (!plantHomeBuilding.IsLandUnlock(p2))
		{
			p3 = 10740;
			return false;
		}
		if (plantHomeBuilding.GetPlant(p2) == null)
		{
			p3 = 10744;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024CCe(int p1, int p2)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding != null)
		{
			PlantInfo plant = plantHomeBuilding.GetPlant(p2);
			if (plant != null)
			{
				plantHomeBuilding.RemovePlant(p2);
				plantHomeBuilding.RemoveSeedEvent(p2);
				int level = plantHomeBuilding.GetLevel();
				m_operateLog.OutputHomeBuildFarmOperateLog(p1, level, p2, plant.SeedId, 3, plant.GetRipenTime().Ticks.ToString());
			}
		}
	}

	public List<ItemInfo> _0024dCe(int p1, int p2)
	{
		PlantHomeBuilding plantHomeBuilding = _0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			return new List<ItemInfo>();
		}
		List<ItemInfo> list = _0024aHe(p2);
		int num = _0024NrB()._0024ZqD(RectificationFunctionType.AddPlantProductionQuantity, p2);
		int num2 = 0;
		foreach (PlantSeedEventInfo seedEventInfo in plantHomeBuilding.GetSeedEventInfos())
		{
			if (seedEventInfo.IsComplete && seedEventInfo.Index == p1 && seedEventInfo.SeedId == p2)
			{
				ConfigDataHomeSeedEventInfo configDataHomeSeedEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedEventInfo(seedEventInfo.EventId);
				if (configDataHomeSeedEventInfo != null)
				{
					num2 += configDataHomeSeedEventInfo.ProduceFix;
				}
			}
		}
		double num3 = 1.0 + (double)num / 10000.0 + (double)num2 / 100.0;
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).Count = (int)Math.Floor((double)list.get_Item(i).Count * num3);
		}
		return list;
	}

	public bool _0024DCe(int p1, int p2, out int p3)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			p3 = int.MinValue;
			return false;
		}
		PlantSeedEventInfo seedEvent = plantHomeBuilding.GetSeedEvent(p1, p2);
		if (seedEvent == null)
		{
			p3 = 10747;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < seedEvent.StartTime || dateTime > seedEvent.EndTime)
		{
			p3 = 10748;
			return false;
		}
		if (seedEvent.IsComplete)
		{
			p3 = 10749;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024eCe(int p1, int p2)
	{
		_0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant)?.SetSeedEventComplete(p1, p2);
	}

	public List<int> _0024ECe()
	{
		_0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		List<int> list = _0024GCe();
		foreach (KeyValuePair<int, ConfigDataHomeSeedInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeSeedInfo())
		{
			if (item.Value.SeedItemID != 0)
			{
				BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_HomeSeed, item.Value.SeedItemID);
				if (bagItem != null && bagItem.m_count > 0)
				{
					list.Add(item.Key);
				}
			}
		}
		return list;
	}

	public List<int> _0024fCe(int p1)
	{
		List<int> list = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding == null)
		{
			return list;
		}
		for (int i = 0; i < plantHomeBuilding.GetUnlockLandCount(); i++)
		{
			if (_0024bCe(p1, i, out var _))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public bool _0024FCe()
	{
		return _0024NrB()._0024ZqD(RectificationFunctionType.UnlockOneClickGainPlant) != 0;
	}

	public bool _0024gCe()
	{
		return _0024NrB()._0024ZqD(RectificationFunctionType.UnlockOneClickPlant) != 0;
	}

	public List<int> _0024GCe()
	{
		List<int> list = new List<int>();
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024bce<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding != null)
		{
			list.AddRange(flowerPoolHomeBuilding.GetUnlockedPlantSeedIds());
		}
		PlantHomeBuilding plantHomeBuilding = _0024bce<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding != null)
		{
			list.AddRange(plantHomeBuilding.GetUnlockSeedIds());
		}
		return list;
	}

	public bool _0024hCe(int p1, int p2, out int p3, out List<int> p4)
	{
		p4 = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024Bce<IPlantHomeBuilding>(p1);
		if (plantHomeBuilding == null)
		{
			p3 = int.MinValue;
			return false;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p2);
		if (configDataHomeSeedInfo == null)
		{
			p3 = 10742;
			return false;
		}
		HomeAutoData homeAutoData = _0024nce();
		if (homeAutoData != null && homeAutoData.IsAuto && configDataHomeSeedInfo.IsMutexWithAuto)
		{
			p3 = 14603;
			return false;
		}
		int num = 0;
		if (configDataHomeSeedInfo.SeedItemID == 0)
		{
			if (!_0024GCe().Contains(p2))
			{
				p3 = 10743;
				return false;
			}
			num = plantHomeBuilding.GetUnlockLandCount();
		}
		else
		{
			BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID);
			if (bagItem == null || bagItem.m_count == 0)
			{
				p3 = 10746;
				return false;
			}
			num = bagItem.m_count;
		}
		int unlockLandCount = plantHomeBuilding.GetUnlockLandCount();
		for (int i = 0; i < unlockLandCount; i++)
		{
			if (plantHomeBuilding.GetPlant(i) == null)
			{
				p4.Add(i);
				if (p4.Count >= num)
				{
					break;
				}
			}
		}
		if (p4.Count == 0)
		{
			p3 = 10753;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024HCe(out int p1, out List<int> p2, out List<int> p3)
	{
		p1 = 0;
		p2 = new List<int>();
		p3 = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024bce<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			return false;
		}
		p1 = plantHomeBuilding.GetId();
		DateTime p4 = m_compBasicCtxBase._0024PUd();
		foreach (PlantInfo plant in plantHomeBuilding.GetPlants())
		{
			if (ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(plant.SeedId).IsMutexWithAuto)
			{
				if (plant.IsRipe(p4))
				{
					p2.Add(plant.Index);
				}
				else
				{
					p3.Add(plant.Index);
				}
			}
		}
		return true;
	}

	protected virtual List<ItemInfo> _0024aHe(int p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(p1);
		if (configDataHomeSeedInfo == null)
		{
			return list;
		}
		if (configDataHomeSeedInfo.Produce.Count == 0)
		{
			return list;
		}
		foreach (ItemInfo item in configDataHomeSeedInfo.Produce)
		{
			list.Add(item.Copy());
		}
		return list;
	}

	public void _0024gzB()
	{
		ITravelHomeBuilding travelHomeBuilding = _0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (CharacterInfo item in m_compCharacterBase._0024UnD())
		{
			list.Add(item.CharId);
		}
		travelHomeBuilding.InitAdditionData(list);
	}

	private void _0024GzB()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (HomeTravelInfo travelInfo in _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelInfos())
		{
			if (travelInfo.IsAllEventTextProcessEnd())
			{
				continue;
			}
			for (int i = 0; i < travelInfo.EventTextProcesses.Count; i++)
			{
				HomeTravelEventTextProcess homeTravelEventTextProcess = travelInfo.EventTextProcesses.get_Item(i);
				if (!homeTravelEventTextProcess.IsCompleted)
				{
					if (dateTime < homeTravelEventTextProcess.EndTime)
					{
						break;
					}
					_0024AHe(travelInfo, homeTravelEventTextProcess);
					if (travelInfo.IsAllEventTextProcessEnd())
					{
						_0024bHe(travelInfo.CityId);
					}
				}
			}
		}
	}

	protected bool _0024hzB(int p1, List<int> p2, out int p3)
	{
		p3 = 0;
		if (p2.Count == 0)
		{
			p3 = int.MinValue;
			return false;
		}
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			p3 = int.MinValue;
			return false;
		}
		if (!_0024izB(p1))
		{
			p3 = 10840;
			return false;
		}
		if (travelHomeBuilding.GetTravelInfo(p1) != null)
		{
			p3 = 10841;
			return false;
		}
		if (p2.Distinct().Count() != p2.Count)
		{
			p3 = 1088;
			return false;
		}
		if (!_0024IzB(p2))
		{
			p3 = 10842;
			return false;
		}
		if (p2.Count > _0024OCe(p1))
		{
			p3 = 10855;
			return false;
		}
		if (travelHomeBuilding.GetCurrTravelCharacterCount() + p2.Count > _0024nCe())
		{
			p3 = 10851;
			return false;
		}
		foreach (int item in p2)
		{
			if (travelHomeBuilding.IsCharacterInTravel(item))
			{
				p3 = 10843;
				return false;
			}
		}
		return true;
	}

	public bool _0024iCe(int p1, List<int> p2, List<int> p3, out int p4)
	{
		if (!_0024hzB(p1, p2, out p4))
		{
			return false;
		}
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<ItemInfo> p6;
		if (_0024pCe())
		{
			int p5 = travelHomeBuilding.GetTravelCount() + 1;
			p6 = _0024kzB(p5);
		}
		else
		{
			p6 = _0024MCe(p1, _0024mCe(p2, p3), p2);
		}
		if (!m_compBagBase._0024UiD(p6))
		{
			p4 = 10844;
			return false;
		}
		int num = _0024qCe(p2);
		if (p3.Count > num)
		{
			p4 = 10856;
			return false;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (int item in p3)
		{
			if (ConfigDataLoader.Instance.GetConfigDataHomeTravelFoodFixInfo(item) == null)
			{
				p4 = 10857;
				return false;
			}
			list.Add(new ItemInfo
			{
				ItemType = ItemType.ItemType_HomeFood,
				ItemId = item,
				Count = 1
			});
		}
		if (!m_compBagBase._0024UiD(BagItemHelper._0024XmB(list)))
		{
			p4 = 10858;
			return false;
		}
		HomeAutoData homeAutoData = _0024nce();
		if (homeAutoData != null && homeAutoData.IsAuto)
		{
			p4 = 14604;
			return false;
		}
		return true;
	}

	public bool _0024HzB(int p1, List<int> p2, out int p3)
	{
		p3 = 0;
		if (p2.Count == 0)
		{
			p3 = int.MinValue;
			return false;
		}
		if (_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel) == null)
		{
			p3 = int.MinValue;
			return false;
		}
		if (!_0024izB(p1))
		{
			p3 = 10840;
			return false;
		}
		if (p2.Distinct().Count() != p2.Count)
		{
			p3 = 1088;
			return false;
		}
		if (!_0024IzB(p2))
		{
			p3 = 10842;
			return false;
		}
		if (p2.Count > _0024OCe(p1))
		{
			p3 = 10855;
			return false;
		}
		return true;
	}

	public bool _0024ICe(int p1, out int p2)
	{
		p2 = 0;
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			p2 = int.MinValue;
			return false;
		}
		HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(p1);
		if (travelInfo == null)
		{
			p2 = 10845;
			return false;
		}
		if (!travelInfo.IsTravelComplete(m_compBasicCtxBase._0024PUd()))
		{
			p2 = 10846;
			return false;
		}
		return true;
	}

	public bool _0024jCe(int p1, out int p2)
	{
		p2 = 0;
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			p2 = int.MinValue;
			return false;
		}
		if (travelHomeBuilding.GetTravelInfo(p1) == null)
		{
			p2 = 10845;
			return false;
		}
		return true;
	}

	public void _0024JCe(HomeTravelInfo p1, bool p2)
	{
		if (p2)
		{
			List<ItemInfo> list = null;
			if (p1.CustomId != 0)
			{
				list = _0024kzB(p1.CustomId);
			}
			else
			{
				int p3 = (int)(p1.EndTime - p1.StartTime).TotalSeconds;
				list = _0024MCe(p1.CityId, p3, p1.CharacterIds);
			}
			m_compBagBase._0024RiD(list, GameFunctionType.GameFunctionType_HomeTravel, p1.CityId.ToString());
			if (p1.FoodIds.Count > 0)
			{
				foreach (int foodId in p1.FoodIds)
				{
					m_compBagBase._0024OiD(ItemType.ItemType_HomeFood, foodId, 1, GameFunctionType.GameFunctionType_HomeTravel, p1.CityId.ToString());
				}
			}
		}
		_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).AddTravelInfo(p1);
		EnumableGameEvent p4 = new EnumableGameEvent(GameEventIdDefine.HomeTravelStart, p1.CityId, 0, 0, 0, 0, 0, p1.CharacterIds);
		m_compEventPipeBase._0024StD(p4);
		_0024pzB(p1, 1);
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeTour);
	}

	public bool _0024kCe(int p1, out int p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelNoteInfo note = travelHomeBuilding.GetNote(p1);
		if (note == null)
		{
			p2 = 10847;
			return false;
		}
		if (note.IsReceiveReward)
		{
			p2 = 10849;
			return false;
		}
		foreach (int achievement in ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(p1).Achievements)
		{
			HomeTravelNoteAchievementInfo achievementInfo = travelHomeBuilding.GetAchievementInfo(achievement);
			if (achievementInfo == null || !achievementInfo.IsComplete)
			{
				p2 = 10848;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public void _0024KCe(int p1)
	{
		_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveNoteReward(p1);
	}

	public bool _0024lCe(int p1, out int p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(p1) == null)
		{
			p2 = 10852;
			return false;
		}
		HomeTravelNoteAchievementInfo achievementInfo = travelHomeBuilding.GetAchievementInfo(p1);
		if (achievementInfo == null || !achievementInfo.IsComplete)
		{
			p2 = 10854;
			return false;
		}
		if (achievementInfo.IsReceiveReward)
		{
			p2 = 10853;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024LCe(int p1)
	{
		_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveAchievementReward(p1);
	}

	public int _0024nCe()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeTravelMaxCount) + _0024NrB()._0024ZqD(RectificationFunctionType.AddTravelCharacterQuantity);
	}

	public List<ItemInfo> _0024NCe(bool p1, HomeTravelInfo p2, DateTime p3)
	{
		if (p2.CustomId != 0)
		{
			return _0024MzB(p2);
		}
		return _0024mzB(p1, p2, p3);
	}

	public double _0024oCe(int p1, List<int> p2, List<int> p3)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding.GetCityInfo(p1) == null)
		{
			return 1.0;
		}
		int num = 0;
		if (p2.Count > 0)
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p2.get_Item(0));
			if (characterInfo != null)
			{
				num = characterInfo.Level;
			}
		}
		int num2 = 0;
		for (int i = 1; i < p2.Count; i++)
		{
			HomeTravelCharacterInfo characterInfo2 = travelHomeBuilding.GetCharacterInfo(p2.get_Item(i));
			if (characterInfo2 != null)
			{
				num2 += characterInfo2.Level;
			}
		}
		double num3 = ((double)num * 0.3 + (double)num2 * 0.2) / (double)travelHomeBuilding.GetCharacterLevelLimit();
		double num4 = (double)_0024NrB()._0024ZqD(RectificationFunctionType.AddTravelResourcesQuantity, p1) / 10000.0;
		int p4 = 0;
		int p5 = 0;
		int p6 = 0;
		if (p3 != null && p3.Count > 0)
		{
			_0024PCe(p3, out p4, out p5, out p6);
		}
		double num5 = (double)p6 / 100.0;
		return 1.0 + num3 + num4 + num5;
	}

	public bool _0024pCe()
	{
		int num = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelCount() + 1;
		foreach (KeyValuePair<int, ConfigDataHomeTravelFirstCustomInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFirstCustomInfo())
		{
			if (item.Key == num)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024PCe(List<int> p1, out int p2, out int p3, out int p4)
	{
		p2 = 0;
		p3 = 0;
		p4 = 0;
		if (p1 == null || p1.Count == 0)
		{
			return false;
		}
		foreach (int item in p1)
		{
			ConfigDataHomeTravelFoodFixInfo configDataHomeTravelFoodFixInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFoodFixInfo(item);
			if (configDataHomeTravelFoodFixInfo != null)
			{
				if (configDataHomeTravelFoodFixInfo.Time > 0)
				{
					p2 += configDataHomeTravelFoodFixInfo.Time;
				}
				if (configDataHomeTravelFoodFixInfo.CharacterExp > 0)
				{
					p3 += configDataHomeTravelFoodFixInfo.CharacterExp;
				}
				if (configDataHomeTravelFoodFixInfo.CityProduct > 0)
				{
					p4 += configDataHomeTravelFoodFixInfo.CityProduct;
				}
			}
		}
		return true;
	}

	public int _0024qCe(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		int num = 0;
		foreach (int item in p1)
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(item);
			if (characterInfo != null)
			{
				num += characterInfo.Level;
			}
		}
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelFoodCountInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFoodCountInfo())
		{
			if (num >= item2.Key)
			{
				num2 = Math.Max(num2, item2.Value.FoodCount);
			}
		}
		return num2;
	}

	public IEnumerable<HomeTravelCharacterInfo> _0024QCe()
	{
		return _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos();
	}

	public bool _0024izB(int p1)
	{
		ConfigDataHomeTravelCityInfo configDataHomeTravelCityInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(p1);
		if (configDataHomeTravelCityInfo == null)
		{
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataHomeTravelCityInfo.Conditions, out p2);
	}

	public int _0024OCe(int p1)
	{
		HomeTravelCityInfo cityInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(p1);
		if (cityInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, cityInfo.Level)?.DalegateCountLimit ?? 0;
	}

	public bool _0024IzB(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return false;
		}
		foreach (int item in p1)
		{
			if (m_compCharacterBase._0024qnD(item) == null)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024jzB(bool p1, int p2, int p3, int p4, HomeTravelHistoryInfo p5)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(p2);
		if (travelInfo != null)
		{
			travelHomeBuilding.RemoveTravelInfo(travelInfo);
			travelHomeBuilding.AddCityExp(p2, p3);
			_0024nzB(travelInfo.CharacterIds, p4);
			if (p5 != null)
			{
				travelHomeBuilding.AddTravelHistoryInfo(p5);
			}
			if (p1)
			{
				m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeTravelEnd, travelInfo.CityId));
			}
		}
	}

	public int _0024mCe(List<int> p1, List<int> p2)
	{
		if (p1.Count == 0)
		{
			return 0;
		}
		if (_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1.get_Item(0)) == null)
		{
			return 0;
		}
		double num = _0024JzB(p1.get_Item(0), 0);
		int p3 = 0;
		int p4 = 0;
		int p5 = 0;
		if (p2 != null && p2.Count > 0)
		{
			_0024PCe(p2, out p3, out p4, out p5);
		}
		return (int)Math.Floor(num + (double)p3);
	}

	private double _0024JzB(int p1, int p2)
	{
		if (p1 == 0 || p2 < 0 || p2 > 2)
		{
			return 0.0;
		}
		HomeTravelCharacterInfo characterInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1);
		if (characterInfo == null)
		{
			return 0.0;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_Unknow;
		switch (p2)
		{
		case 0:
			configableConstId = ConfigableConstId.ConfigableConstId_HomeTravelTimeCoe1;
			break;
		case 1:
			configableConstId = ConfigableConstId.ConfigableConstId_HomeTravelTimeCoe2;
			break;
		case 2:
			configableConstId = ConfigableConstId.ConfigableConstId_HomeTravelTimeCoe3;
			break;
		default:
			return 0.0;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		return (double)(characterInfo.GetTravelTime() * configDataConfigableConstInt) / 10000.0;
	}

	public List<ItemInfo> _0024MCe(int p1, int p2, List<int> p3)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (p3 == null || p3.Count == 0)
		{
			return list;
		}
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p3.get_Item(0));
		if (characterInfo == null)
		{
			return list;
		}
		int num = 0;
		for (int i = 1; i < p3.Count; i++)
		{
			HomeTravelCharacterInfo characterInfo2 = travelHomeBuilding.GetCharacterInfo(p3.get_Item(i));
			if (characterInfo2 != null)
			{
				num += characterInfo2.Level;
			}
		}
		double num2 = ((double)characterInfo.Level * 0.3 + (double)num * 0.2) / (double)travelHomeBuilding.GetCharacterLevelLimit();
		HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(p1);
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, cityInfo.Level);
		double num3 = (double)p2 / (double)homeTravelCityLevelConf.ConsumeFoodIntervalTime;
		foreach (ItemInfo item in homeTravelCityLevelConf.ConsumeFood)
		{
			ItemInfo itemInfo = item.Copy();
			itemInfo.Count = (int)Math.Floor((double)itemInfo.Count * num3 * (1.0 + num2));
			list.Add(itemInfo);
		}
		return list;
	}

	public List<ItemInfo> _0024kzB(int p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataHomeTravelFirstCustomInfo configDataHomeTravelFirstCustomInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(p1);
		if (configDataHomeTravelFirstCustomInfo == null)
		{
			return list;
		}
		list.AddRange(configDataHomeTravelFirstCustomInfo.ConsumeFood);
		return list;
	}

	protected int _0024KzB(bool p1, HomeTravelInfo p2, DateTime p3)
	{
		if (p2.CustomId != 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(p2.CustomId)?.CityExp ?? 0;
		}
		DateTime dateTime = (p1 ? p2.EndTime : p3);
		HomeTravelCityInfo cityInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(p2.CityId);
		if (cityInfo == null)
		{
			return 0;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(cityInfo.CityId, cityInfo.Level);
		if (homeTravelCityLevelConf == null)
		{
			return 0;
		}
		return (int)Math.Floor((dateTime - p2.StartTime).TotalSeconds / (double)homeTravelCityLevelConf.CityDalegateExpIntervalTime) * homeTravelCityLevelConf.CityExp;
	}

	protected int _0024lzB(bool p1, HomeTravelInfo p2, DateTime p3)
	{
		if (p2.CustomId != 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(p2.CustomId)?.CharacterExp ?? 0;
		}
		DateTime dateTime = (p1 ? p2.EndTime : p3);
		HomeTravelCityInfo cityInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(p2.CityId);
		if (cityInfo == null)
		{
			return 0;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(cityInfo.CityId, cityInfo.Level);
		if (homeTravelCityLevelConf == null)
		{
			return 0;
		}
		double num = (dateTime - p2.StartTime).TotalSeconds / (double)homeTravelCityLevelConf.CharacterExpIntervalTime * (double)homeTravelCityLevelConf.CharacterExp;
		double num2 = (double)_0024NrB()._0024ZqD(RectificationFunctionType.AddTravelCharacterExpQuantity) / 10000.0;
		int p4 = 0;
		int p5 = 0;
		int p6 = 0;
		if (p2.FoodIds.Count > 0)
		{
			_0024PCe(p2.FoodIds, out p4, out p5, out p6);
		}
		double num3 = (double)p5 / 100.0;
		return (int)Math.Floor(num * (1.0 + num2 + num3));
	}

	protected void _0024LzB(int p1, int p2, int p3, DateTime p4)
	{
		_0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).CompleteAchievement(p1, p2, p3, p4);
	}

	public List<ItemInfo> _0024mzB(bool p1, HomeTravelInfo p2, DateTime p3)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (p2 == null)
		{
			return list;
		}
		DateTime dateTime = (p1 ? p2.EndTime : p3);
		double num = _0024oCe(p2.CityId, p2.CharacterIds, p2.FoodIds);
		HomeTravelCityInfo cityInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(p2.CityId);
		if (cityInfo == null)
		{
			return list;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p2.CityId, cityInfo.Level);
		double totalSeconds = (dateTime - p2.StartTime).TotalSeconds;
		foreach (ItemInfo item in homeTravelCityLevelConf.Product)
		{
			ItemInfo itemInfo = item.Copy();
			itemInfo.Count = (int)Math.Floor((double)itemInfo.Count * num * totalSeconds / (double)homeTravelCityLevelConf.ProductIntervalTime);
			list.Add(itemInfo);
		}
		return list;
	}

	public List<ItemInfo> _0024MzB(HomeTravelInfo p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (p1.CustomId == 0)
		{
			return list;
		}
		ConfigDataHomeTravelFirstCustomInfo configDataHomeTravelFirstCustomInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(p1.CustomId);
		if (configDataHomeTravelFirstCustomInfo == null)
		{
			return list;
		}
		list.AddRange(configDataHomeTravelFirstCustomInfo.Product);
		return list;
	}

	protected void _0024nzB(IEnumerable<int> p1, int p2)
	{
		foreach (int item in p1)
		{
			_0024NzB(item, p2);
		}
	}

	protected void _0024NzB(int p1, int p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1);
		int level = characterInfo.Level;
		travelHomeBuilding.AddCharactersExp(p1, p2);
		int level2 = characterInfo.Level;
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.HomeCharacterAddExp, p1, p2, level, level2);
		m_compEventPipeBase._0024StD(p3);
	}

	protected virtual void _0024AHe(HomeTravelInfo p1, HomeTravelEventTextProcess p2)
	{
		_0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).SetEventTextComplete(p1.CityId, p2.TextId);
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelAchievementInfo())
		{
			if (item.Value.EventTextId == p2.TextId)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0)
		{
			_0024LzB(p1.CityId, num, p1.CharacterIds.get_Item(0), p2.EndTime);
		}
		_0024ozB(p2);
	}

	protected virtual void _0024bHe(int p1)
	{
	}

	protected virtual void _0024BHe(int p1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo p2 = HomeTravelCharacterInfo.CreateDefault(p1);
		travelHomeBuilding.AddCharacter(p2);
	}

	protected void _0024ozB(HomeTravelEventTextProcess p1)
	{
		if (_0024pMb != null)
		{
			_0024pMb(p1);
		}
	}

	protected void _0024OzB(int p1)
	{
		if (_0024PMb != null)
		{
			_0024PMb(p1);
		}
	}

	protected void _0024pzB(HomeTravelInfo p1, int p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(p1.CityId);
		if (cityInfo == null)
		{
			return;
		}
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		for (int i = 0; i < p1.CharacterIds.Count; i++)
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1.CharacterIds.get_Item(i));
			if (characterInfo != null)
			{
				list.Add(characterInfo);
			}
		}
		int p3 = 0;
		foreach (int eventId in p1.EventIds)
		{
			ConfigDataHomeTravelEventInfo configDataHomeTravelEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventInfo(eventId);
			if (configDataHomeTravelEventInfo != null && configDataHomeTravelEventInfo.EventType != HomeTravelEventType.HomeTravelEventType_Normal && configDataHomeTravelEventInfo.EventType != HomeTravelEventType.HomeTravelEventType_None)
			{
				p3 = eventId;
				break;
			}
		}
		List<int> list2 = new List<int>();
		if (p2 == 1)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (HomeTravelEventTextProcess eventTextProcess in p1.EventTextProcesses)
			{
				hashSet.Add(eventTextProcess.TextId);
			}
			foreach (KeyValuePair<int, ConfigDataHomeTravelAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelAchievementInfo())
			{
				if (hashSet.Contains(item.Value.EventTextId))
				{
					list2.Add(item.Key);
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, bool> completeAchievementId in p1.CompleteAchievementIds)
			{
				list2.Add(completeAchievementId.Key);
			}
		}
		int p4 = (int)Math.Floor((p1.EndTime - p1.StartTime).TotalSeconds);
		JArray jArray = new JArray();
		int num = _0024NrB()._0024ZqD(RectificationFunctionType.AddTravelResourcesQuantity, p1.CityId);
		int num2 = _0024NrB()._0024ZqD(RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity);
		int num3 = _0024NrB()._0024ZqD(RectificationFunctionType.AddTravelCharacterExpQuantity);
		JObject jObject = new JObject();
		jObject.Add("effectid", 10);
		jObject.Add("value", num);
		JObject jObject2 = new JObject();
		jObject2.Add("effectid", 11);
		jObject2.Add("value", num2);
		JObject jObject3 = new JObject();
		jObject3.Add("effectid", 12);
		jObject3.Add("value", num3);
		jArray.Add(jObject);
		jArray.Add(jObject2);
		jArray.Add(jObject3);
		m_operateLog.OutputHomeBuildTourOperateLog(p1.CityId, cityInfo.Exp, cityInfo.Level, list, p2, p1.StartTime.Ticks.ToString(), p3, p1.EventIds, list2, JsonConvert.SerializeObject(jArray), p4);
	}

	public void _0024cHe(int p1, int p2)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		if (p1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCharacterInfos());
		}
		else
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1);
			if (characterInfo == null)
			{
				return;
			}
			list.Add(characterInfo);
		}
		foreach (HomeTravelCharacterInfo item in list)
		{
			travelHomeBuilding.GmSetCharacterLevel(item.CharacterId, p2);
		}
	}

	public void _0024CHe(int p1, int p2)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCityInfo> list = new List<HomeTravelCityInfo>();
		if (p1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCityInfos());
		}
		else
		{
			HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(p1);
			if (cityInfo == null)
			{
				return;
			}
			list.Add(cityInfo);
		}
		foreach (HomeTravelCityInfo item in list)
		{
			travelHomeBuilding.GmSetCityLevel(item.CityId, p2);
		}
	}

	public void _0024dHe(int p1, int p2)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		if (p1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCharacterInfos());
		}
		else
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(p1);
			if (characterInfo == null)
			{
				return;
			}
			list.Add(characterInfo);
		}
		foreach (HomeTravelCharacterInfo item in list)
		{
			_0024NzB(item.CharacterId, p2);
		}
	}

	public void _0024DHe(int p1, int p2)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCityInfo> list = new List<HomeTravelCityInfo>();
		if (p1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCityInfos());
		}
		else
		{
			HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(p1);
			if (cityInfo == null)
			{
				return;
			}
			list.Add(cityInfo);
		}
		foreach (HomeTravelCityInfo item in list)
		{
			_ = item;
			travelHomeBuilding.AddCityExp(p1, p2);
		}
	}

	public void _0024eHe(int p1, int p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		new List<int>();
		List<int> list = new List<int>();
		if (p1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataHomeTravelNoteInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelNoteInfo())
			{
				list.AddRange(item.Value.Achievements);
			}
		}
		else if (p2 == 0)
		{
			ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(p1);
			if (configDataHomeTravelNoteInfo == null)
			{
				return;
			}
			list.AddRange(configDataHomeTravelNoteInfo.Achievements);
		}
		else
		{
			list.Add(p2);
		}
		List<HomeTravelCharacterInfo> list2 = new List<HomeTravelCharacterInfo>(travelHomeBuilding.GetCharacterInfos());
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		foreach (int item2 in list)
		{
			if (item2 != 0)
			{
				int index = m_random.Next(list2.Count);
				travelHomeBuilding.CompleteAchievement(0, item2, list2.get_Item(index).CharacterId, p3);
			}
		}
	}
}
