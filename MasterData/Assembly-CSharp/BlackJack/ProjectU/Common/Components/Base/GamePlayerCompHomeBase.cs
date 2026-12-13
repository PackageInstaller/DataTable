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
	private Action<IEnumerable<int>> _0024Okb;

	[CompilerGenerated]
	private Action<IEnumerable<BagItem>> _0024pkb;

	[CompilerGenerated]
	private Action<int> _0024Pkb;

	[CompilerGenerated]
	private Action<HomeTravelEventTextProcess> _0024qkb;

	[CompilerGenerated]
	private Action<int> _0024Qkb;

	public event Action<IEnumerable<int>> EventOnHomeSceneObjectGiftRefresh
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<int>> action = _0024Okb;
			Action<IEnumerable<int>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<int>> value2 = (Action<IEnumerable<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Okb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<int>> action = _0024Okb;
			Action<IEnumerable<int>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<int>> value2 = (Action<IEnumerable<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Okb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IEnumerable<BagItem>> EventOnHomeAddInitResource
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<BagItem>> action = _0024pkb;
			Action<IEnumerable<BagItem>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<BagItem>> value2 = (Action<IEnumerable<BagItem>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<BagItem>> action = _0024pkb;
			Action<IEnumerable<BagItem>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<BagItem>> value2 = (Action<IEnumerable<BagItem>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected event Action<int> EventOnFlowerPoolNodeUnlockCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Pkb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Pkb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<HomeTravelEventTextProcess> EventOnHomeTravelEventTextTimeEnd
	{
		[CompilerGenerated]
		add
		{
			Action<HomeTravelEventTextProcess> action = _0024qkb;
			Action<HomeTravelEventTextProcess> action2;
			do
			{
				action2 = action;
				Action<HomeTravelEventTextProcess> value2 = (Action<HomeTravelEventTextProcess>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<HomeTravelEventTextProcess> action = _0024qkb;
			Action<HomeTravelEventTextProcess> action2;
			do
			{
				action2 = action;
				Action<HomeTravelEventTextProcess> value2 = (Action<HomeTravelEventTextProcess>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnHomeTravelComplete
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Qkb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Qkb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompHomeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024ULd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024ZMD(this);
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_random = m_compBasicCtxBase._0024yDD();
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024kPB()._0024hkD(this);
		_0024FxB();
		m_flowerBuilding = _0024HVD<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		_0024UxB();
		_0024kxB();
		_0024GxB();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024Mae();
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024vxB();
	}

	public override string GetName()
	{
		return "Home";
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterAdd };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.CharacterAdd && _1 is GameEventDefault gameEventDefault)
		{
			_0024uae(gameEventDefault.m_p1);
		}
	}

	public T _0024HVD<T>(HomeBuildingType _1) where T : class, IHomeBuilding
	{
		foreach (HomeBuilding item in m_dcBase._0024Gue())
		{
			if (item.GetBuildingType() == _1)
			{
				return item as T;
			}
		}
		return null;
	}

	public T _0024iVD<T>(int _1) where T : class, IHomeBuilding
	{
		return m_dcBase._0024hue(_1) as T;
	}

	public bool _0024IVD(int _1, out int _1)
	{
		_1 = 0;
		HomeBuilding homeBuilding = _0024iVD<HomeBuilding>(_1);
		if (homeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (homeBuilding.IsInLevelUp())
		{
			_1 = 10702;
			return false;
		}
		if (homeBuilding.IsBuildingLevelMax())
		{
			_1 = 10703;
			return false;
		}
		ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.Level);
		if (!m_compConditionBase._0024kkD(levelConfInfo.Conditions, out _1))
		{
			_1 = 10704;
			return false;
		}
		if (!m_compBagBase._0024ucD(levelConfInfo.Materials))
		{
			_1 = 10705;
			return false;
		}
		return true;
	}

	public void _0024jVD(int _1)
	{
		HomeBuilding homeBuilding = _0024iVD<HomeBuilding>(_1);
		if (homeBuilding != null)
		{
			ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.Level);
			string text = $"{_1}_{homeBuilding.GetLevel()}";
			m_compBagBase._0024rcD(levelConfInfo.Materials, GameFunctionType.GameFunctionType_HomeBuildingUpgrade, text);
			DateTime dateTime = m_compBasicCtxBase._0024Jpd().AddSeconds(levelConfInfo.NeedTime);
			m_dcBase._0024Hue(_1, dateTime);
			_0024lPB("GamePlayerCompHomeBase building up start. buildingId:{0} currLevel:{1} endTime:{2}", _1, homeBuilding.GetLevel(), dateTime);
			int level = homeBuilding.GetLevel();
			m_operateLog.OutputHomeBuildingUpgradeOperateLog(_1, 1, dateTime.Ticks.ToString(), level, level + 1);
			m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeBuildingUpgrade);
		}
	}

	public bool _0024JVD(int _1, out int _1)
	{
		_1 = 0;
		IHomeBuilding homeBuilding = _0024iVD<IHomeBuilding>(_1);
		if (homeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (!homeBuilding.IsInLevelUp())
		{
			_1 = 10706;
			return false;
		}
		if (!homeBuilding.IsLevelUpTimeEnd(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 10707;
			return false;
		}
		DateTime levelUpEndTime = homeBuilding.GetLevelUpEndTime();
		int level = homeBuilding.GetLevel();
		m_dcBase._0024iue(_1);
		_0024lPB("GamePlayerCompHomeBase building up end. buildingId:{0} currLevel:{1} endTime:{2}", _1, homeBuilding.GetLevel(), levelUpEndTime);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
		if (homeBuilding.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade));
		}
		_0024CxB(_1);
		m_operateLog.OutputHomeBuildingUpgradeOperateLog(_1, 2, levelUpEndTime.Ticks.ToString(), level, homeBuilding.GetLevel());
		return true;
	}

	public void _0024CxB(int _1)
	{
		IHomeBuilding homeBuilding = _0024iVD<IHomeBuilding>(_1);
		int level = homeBuilding.GetLevel();
		if (homeBuilding.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
		{
			_0024SSd(level);
		}
		_0024jxB();
		_0024JxB(_1);
	}

	public bool _0024kVD(int _1, out int _1)
	{
		HomeBuilding homeBuilding = _0024iVD<HomeBuilding>(_1);
		if (homeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (!homeBuilding.IsInLevelUp())
		{
			_1 = 10706;
			return false;
		}
		if (homeBuilding.IsLevelUpTimeEnd(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 10709;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024KVD(int _1)
	{
		m_dcBase._0024Iue(_1);
	}

	public HomeSceneCustsomizeObjectInfo _0024lVD(HomeSceneCustsomizePosType _1)
	{
		return m_dcBase._0024lue(_1);
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024LVD()
	{
		return m_dcBase._0024Lue();
	}

	public HomeSceneCustsomizeObjectInfo _0024dxB(Func<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo, bool> _1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_dcBase._0024Lue())
		{
			if (_1(item.Key, item.Value))
			{
				return item.Value;
			}
		}
		return null;
	}

	public HomeSceneCustsomizePosType? _0024DxB(HomeSceneCustsomizeObjectType _1, long _1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_dcBase._0024Lue())
		{
			if (item.Value.CustomizeObjectType == _1 && item.Value.CustomizeObjectId == _1)
			{
				return item.Key;
			}
		}
		return null;
	}

	public bool _0024mVD(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		_1 = 0;
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizePosType), _1))
		{
			_1 = -33;
			return false;
		}
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizeObjectType), _1) || _1 == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None || _1 <= 0)
		{
			_1 = -33;
			return false;
		}
		ConfigDataHomeSceneCustsomizePosInfo configDataHomeSceneCustsomizePosInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizePosInfo((int)_1);
		if (configDataHomeSceneCustsomizePosInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (configDataHomeSceneCustsomizePosInfo.ObjectType != _1)
		{
			_1 = 10804;
			return false;
		}
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024lVD(_1);
		HomeSceneCustsomizePosType? homeSceneCustsomizePosType = _0024DxB(_1, _1);
		if (homeSceneCustsomizePosType.HasValue)
		{
			HomeSceneCustsomizePosType value = homeSceneCustsomizePosType.Value;
			if (value == _1)
			{
				_1 = -33;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizePosInfo((int)value).ObjectType != configDataHomeSceneCustsomizePosInfo.ObjectType)
			{
				_1 = -33;
				return false;
			}
		}
		else
		{
			if (homeSceneCustsomizeObjectInfo != null && homeSceneCustsomizeObjectInfo.HasGift)
			{
				_1 = 10809;
				return false;
			}
			switch (_1)
			{
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character:
				if (m_compCharacterBase._0024ahD((int)_1) == null)
				{
					_1 = 10801;
					return false;
				}
				if (_0024dxB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) =>
				{
					if (homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
					{
						ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo((int)homeSceneCustsomizeObjectInfo2.CustomizeObjectId);
						if (configDataCharacterShowInfo != null && configDataCharacterShowInfo.OwnerCharId == (int)_1)
						{
							return true;
						}
					}
					return false;
				}) != null)
				{
					_1 = 10810;
					return false;
				}
				break;
			case HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter:
			{
				int num = (int)_1;
				ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num);
				if (configDataCharacterSkinInfo == null || !configDataCharacterSkinInfo.IsSwim)
				{
					_1 = -33;
					return false;
				}
				int ownerCharId = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num).OwnerCharId;
				IStaticActor staticActor = m_compCharacterBase._0024ahD(ownerCharId);
				if (staticActor == null)
				{
					_1 = 3200;
					return false;
				}
				if (!staticActor._0024jGd().Contains(num))
				{
					_1 = 3227;
					return false;
				}
				if (_0024dxB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) =>
				{
					if (homeSceneCustsomizePosType2 != _1 && homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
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
					_1 = 10806;
					return false;
				}
				if (_0024dxB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) => (homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character && (int)homeSceneCustsomizeObjectInfo2.CustomizeObjectId == ownerCharId) ? true : false) != null)
				{
					_1 = 10807;
					return false;
				}
				break;
			}
			default:
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
				if (instanceBagItem == null)
				{
					_1 = 10801;
					return false;
				}
				if (instanceBagItem.m_type != ItemType.ItemType_HomeSceneCustomizeObject)
				{
					_1 = 10803;
					return false;
				}
				ConfigDataHomeSceneCustsomizeObjectInfo configDataHomeSceneCustsomizeObjectInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizeObjectInfo(instanceBagItem.m_itemId);
				if (configDataHomeSceneCustsomizeObjectInfo == null)
				{
					_1 = 10805;
					return false;
				}
				if (configDataHomeSceneCustsomizeObjectInfo.ObjectType != _1)
				{
					_0024MPB("item objectType not match,{0} {1}", configDataHomeSceneCustsomizeObjectInfo.ObjectType, _1);
					_1 = -33;
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public bool _0024MVD(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		if (!_0024mVD(_1, _1, _1, out _1))
		{
			return false;
		}
		HomeSceneCustsomizePosType? homeSceneCustsomizePosType = _0024DxB(_1, _1);
		if (homeSceneCustsomizePosType.HasValue)
		{
			HomeSceneCustsomizePosType value = homeSceneCustsomizePosType.Value;
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024lVD(value);
			_0024ExB(value);
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2 = _0024lVD(_1);
			if (homeSceneCustsomizeObjectInfo2 != null)
			{
				_0024ExB(_1);
			}
			_0024exB(_1, homeSceneCustsomizeObjectInfo);
			if (homeSceneCustsomizeObjectInfo2 != null)
			{
				_0024exB(value, homeSceneCustsomizeObjectInfo2);
			}
		}
		else
		{
			if (_0024lVD(_1) != null)
			{
				_0024ExB(_1);
			}
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo3 = new HomeSceneCustsomizeObjectInfo
			{
				CustomizeObjectType = _1,
				CustomizeObjectId = _1,
				HasGift = false
			};
			_0024exB(_1, homeSceneCustsomizeObjectInfo3);
		}
		return true;
	}

	private void _0024exB(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectInfo _1)
	{
		HomeSceneCustsomizeObjectType customizeObjectType = _1.CustomizeObjectType;
		long customizeObjectId = _1.CustomizeObjectId;
		m_dcBase._0024kue(_1, _1);
		long? num = null;
		int num2;
		if (customizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character || customizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			num2 = (int)customizeObjectId;
		}
		else
		{
			num2 = m_compBagBase._0024lcD<InstanceBagItem>(customizeObjectId)?.m_itemId ?? 0;
			num = customizeObjectId;
		}
		m_operateLog.OutputHomeSceneOperateLog(_1, 1, customizeObjectType, num2, num);
	}

	public bool _0024nVD(HomeSceneCustsomizePosType _1, out int _1)
	{
		_1 = 0;
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizePosType), _1))
		{
			_1 = -33;
			return false;
		}
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024lVD(_1);
		if (homeSceneCustsomizeObjectInfo == null)
		{
			_1 = 10800;
			return false;
		}
		if (homeSceneCustsomizeObjectInfo.HasGift)
		{
			_1 = 10809;
			return false;
		}
		_0024ExB(_1);
		return true;
	}

	public void _0024NVD(IEnumerable<int> _1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in _0024LVD())
		{
			if (item.Value != null)
			{
				m_dcBase._0024mue(item.Key, _1: false);
			}
		}
		foreach (int item2 in _1)
		{
			m_dcBase._0024mue((HomeSceneCustsomizePosType)item2, _1: true);
		}
		if (_0024Okb != null)
		{
			_0024Okb(_1);
		}
	}

	public void _0024oVD(HomeSceneCustsomizePosType _1)
	{
		if (_0024lVD(_1) == null)
		{
			_0024MPB("OnGetHomeSceneObjectGift failed, posType={0}", _1);
		}
		else
		{
			m_dcBase._0024mue(_1, _1: false);
		}
	}

	private void _0024ExB(HomeSceneCustsomizePosType _1)
	{
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024lVD(_1);
		if (homeSceneCustsomizeObjectInfo == null)
		{
			_0024MPB("PutOffHomeSceneCustomizeObjectImpl failed, posType={0}", _1);
			return;
		}
		m_dcBase._0024Kue(_1);
		long? num = null;
		int num2;
		if (homeSceneCustsomizeObjectInfo.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character || homeSceneCustsomizeObjectInfo.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			num2 = (int)homeSceneCustsomizeObjectInfo.CustomizeObjectId;
		}
		else
		{
			num2 = m_compBagBase._0024lcD<InstanceBagItem>(homeSceneCustsomizeObjectInfo.CustomizeObjectId)?.m_itemId ?? 0;
			num = homeSceneCustsomizeObjectInfo.CustomizeObjectId;
		}
		m_operateLog.OutputHomeSceneOperateLog(_1, 0, homeSceneCustsomizeObjectInfo.CustomizeObjectType, num2, num);
	}

	public IEnumerable<int> _0024OVD()
	{
		foreach (KeyValuePair<int, ConfigDataMusicalSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo())
		{
			int key = item.Key;
			if (item.Value.IsFree)
			{
				yield return key;
			}
			else if (m_dcBase._0024Nue().Contains(key))
			{
				yield return key;
			}
		}
	}

	public IEnumerable<int> _0024pVD()
	{
		foreach (KeyValuePair<int, ConfigDataBgmSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBgmSongInfo())
		{
			int key = item.Key;
			if (item.Value.IsFree)
			{
				yield return key;
			}
			else if (m_dcBase._0024Pue().Contains(key))
			{
				yield return key;
			}
		}
	}

	public MusicGameSongInfo _0024PVD(int _1)
	{
		return m_dcBase._0024nue(_1);
	}

	public void _0024qVD(MusicGameSongPlayResult _1)
	{
		int songId = _1.SongId;
		int highestScore = m_dcBase._0024nue(songId).HighestScore;
		m_dcBase._0024Mue(songId, _1.Score);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HomeMusicGameSongComplete, 1);
		objectGameEvent._0024ZGb(0, _1);
		m_compEventPipeBase._0024AnD(objectGameEvent);
		int highestScore2 = m_dcBase._0024nue(songId).HighestScore;
		ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(songId);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bgm: ", songId.ToString());
		dictionary.Add("difficulty", ((int)configDataMusicalSongInfo.Difficulty).ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MusicGame, null, ScoreChangeType.ScoreChangeType_None, _1.Score, 0, highestScore, highestScore2, JsonConvert.SerializeObject(dictionary));
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeMusicGame);
	}

	public int _0024QVD()
	{
		int num = m_dcBase._0024pue();
		if (num == 0)
		{
			num = _0024fxB();
			if (num != 0)
			{
				m_dcBase._0024Oue(num);
			}
		}
		return num;
	}

	private int _0024fxB()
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

	public bool _0024rVD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024pVD().Contains(_1))
		{
			_1 = 10820;
			return false;
		}
		m_dcBase._0024Oue(_1);
		return true;
	}

	public IEnumerable<RectificationParam> GetRectificationParams()
	{
		List<RectificationParam>  = null;
		foreach (HomeBuilding item in m_dcBase._0024Gue())
		{
			IEnumerable<RectificationParam> rectificationParams = item.GetRectificationParams();
			if (rectificationParams.Count() > 0)
			{
				LogicTools._0024MGb(ref );
				.AddRange(rectificationParams);
			}
		}
		if ( != null)
		{
			return ;
		}
		return ComponentConstDefine.Home.EmptyRectificationParams;
	}

	public void _0024Jae(int _1, int _1, out int _1)
	{
		_1 = 0;
		IHomeBuilding homeBuilding = _0024HVD<IHomeBuilding>((HomeBuildingType)_1);
		if (homeBuilding == null)
		{
			_1 = 10700;
		}
		else if (homeBuilding.GetLevel() < _1)
		{
			_1 = 10708;
		}
	}

	public bool _0024kae(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1) == null)
		{
			_0024MPB("AddUnlockMusicGameSongId failed, songId={0}", _1);
			return false;
		}
		if (!m_dcBase._0024oue(_1))
		{
			return false;
		}
		_0024lPB("AddUnlockMusicGameSongId success, songId={0}", _1);
		return true;
	}

	public bool _0024Kae(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(_1) == null)
		{
			_0024MPB("AddUnlockBgmSongId failed, songId={0}", _1);
			return false;
		}
		if (!m_dcBase._0024que(_1))
		{
			return false;
		}
		_0024lPB("AddUnlockBgmSongId success, songId={0}", _1);
		return true;
	}

	public virtual bool _0024lae(int _1)
	{
		ConfigDataBgmSongInfo configDataBgmSongInfo = ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(_1);
		if (configDataBgmSongInfo == null)
		{
			return false;
		}
		if (configDataBgmSongInfo.IsFree)
		{
			return true;
		}
		return m_dcBase._0024Pue().Contains(_1);
	}

	public void _0024Lae(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(_1) == null)
		{
			_0024MPB("AddUnlockCookingRecipes failed, foodId={0}, config not found", _1);
			return;
		}
		ICookingHomeBuilding cookingHomeBuilding = _0024HVD<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_0024lPB("AddUnlockCookingRecipes failed, building not found");
			return;
		}
		cookingHomeBuilding.AddUnlockFood(_1);
		_0024lPB("AddUnlockCookingRecipes success, foodId={0}", _1);
	}

	private void _0024FxB()
	{
		if (_0024HVD<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool) == null)
		{
			_0024gxB<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool, Array.Empty<object>());
		}
		ICookingHomeBuilding cookingHomeBuilding = _0024HVD<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_0024gxB<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook, Array.Empty<object>());
			cookingHomeBuilding = _0024HVD<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
			_0024SSd(cookingHomeBuilding.GetLevel());
		}
		if (_0024HVD<IRegretHomeBuilding>(HomeBuildingType.HomeBuildingType_Regret) == null)
		{
			_0024gxB<RegretHomeBuilding>(HomeBuildingType.HomeBuildingType_Regret, Array.Empty<object>());
		}
		if (_0024HVD<ISecretsDailySweepHomeBuilding>(HomeBuildingType.HomeBuildingType_SecretsDailySweep) == null)
		{
			_0024gxB<SecretsDailySweepHomeBuilding>(HomeBuildingType.HomeBuildingType_SecretsDailySweep, Array.Empty<object>());
		}
		if (_0024HVD<IDelegateMissionHomeBuilding>(HomeBuildingType.HomeBuildingType_DelegateMission) == null)
		{
			_0024gxB<DelegateMissionHomeBuilding>(HomeBuildingType.HomeBuildingType_DelegateMission, Array.Empty<object>());
		}
		if (_0024HVD<IPrestigeHomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige) == null)
		{
			_0024gxB<PrestigeHomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige, Array.Empty<object>());
		}
		if (_0024HVD<IMountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain) == null)
		{
			_0024gxB<MountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain, Array.Empty<object>());
		}
		if (_0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel) == null)
		{
			List<int> list = new List<int>();
			foreach (CharacterInfo item in m_compCharacterBase._0024ChD())
			{
				list.Add(item.CharId);
			}
			_0024gxB<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel, new object[1] { list });
		}
		if (_0024HVD<IStoreHomeBuilding>(HomeBuildingType.HomeBuildingType_Store) == null)
		{
			_0024gxB<StoreHomeBuilding>(HomeBuildingType.HomeBuildingType_Store, Array.Empty<object>());
		}
		if (_0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant) == null)
		{
			_0024gxB<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant, Array.Empty<object>());
		}
		if (_0024HVD<IWareHouseHomeBuilding>(HomeBuildingType.HomeBuildingType_WareHouse) == null)
		{
			_0024gxB<WareHouseHomeBuilding>(HomeBuildingType.HomeBuildingType_WareHouse, Array.Empty<object>());
		}
	}

	private void _0024gxB<T>(HomeBuildingType _1, params object[] _1) where T : HomeBuilding, new()
	{
		T val = new T();
		val.InitFromConfig(_1, _1);
		m_dcBase._0024gue(val);
		_0024lPB("GamePlayerCOmpHomeBase InitBuilding add building, type = {0}", val.GetBuildingType());
	}

	private void _0024GxB()
	{
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			_0024Mae();
			if (gameFunctionType == GameFunctionType.GameFunctionType_HomeAuto)
			{
				_0024jxB();
			}
			_0024HxB();
		};
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024sxB();
			_0024ixB();
		};
	}

	private void _0024hxB(GameFunctionType _1)
	{
		_0024Mae();
		if (_1 == GameFunctionType.GameFunctionType_HomeAuto)
		{
			_0024jxB();
		}
		_0024HxB();
	}

	private void _0024HxB()
	{
		if (!m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_Home))
		{
			return;
		}
		foreach (HomeBuilding item in m_dcBase._0024Gue())
		{
			if (item.IsAutoLevelMax() && !item.IsBuildingLevelMax())
			{
				m_dcBase._0024Jue(item.GetId());
			}
		}
	}

	private void _0024ixB()
	{
		CookingHomeBuilding cookingHomeBuilding = _0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding != null)
		{
			_0024lPB("OnHomeDailyCookingDeliciousLimitRefresh cookingBuilding Last Day cook DeliciousCount = {0}, the count will be reset at {1}", cookingHomeBuilding.GetDailyCookingDeliciousCount(), m_compBasicCtxBase._0024Jpd());
			cookingHomeBuilding.OnDailyCookingDeliciousLimitRefresh();
		}
	}

	protected virtual void _0024mae()
	{
		_0024sxB();
		_0024ixB();
	}

	protected virtual void _0024Mae()
	{
	}

	protected void _0024IxB(IEnumerable<BagItem> _1)
	{
		if (_0024pkb != null)
		{
			_0024pkb(_1);
		}
	}

	public void _0024nae(int _1, int _1)
	{
		List<HomeBuilding> list = new List<HomeBuilding>();
		if (_1 == -1)
		{
			list.AddRange(m_dcBase._0024Gue());
		}
		else
		{
			HomeBuilding homeBuilding = _0024iVD<HomeBuilding>(_1);
			if (homeBuilding == null)
			{
				return;
			}
			list.Add(homeBuilding);
		}
		for (int i = 0; i < list.Count; i++)
		{
			HomeBuilding homeBuilding2 = list.get_Item(i);
			int num = Math.Min(_1, homeBuilding2.GetMaxLevel());
			int num2 = num - homeBuilding2.GetLevel();
			if (num == 0)
			{
				m_dcBase._0024iue(_1);
				m_compEventPipeBase._0024AnD((homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store) ? new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade) : new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
				int level = homeBuilding2.GetLevel();
				if (homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
				{
					_0024SSd(level);
				}
			}
			else if (num > 0 && num2 > 0)
			{
				for (int j = homeBuilding2.GetLevel(); j < num; j++)
				{
					int id = homeBuilding2.GetId();
					m_dcBase._0024iue(id);
					int level2 = homeBuilding2.GetLevel();
					if (homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
					{
						_0024SSd(level2);
					}
				}
				m_compEventPipeBase._0024AnD((homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store) ? new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade) : new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
			}
			else if (num > 0 && num2 < 0)
			{
				homeBuilding2.GmSetLevel(num);
			}
		}
	}

	public void _0024Nae(int _1)
	{
		IHomeBuilding homeBuilding = _0024iVD<IHomeBuilding>(_1);
		if (homeBuilding != null && !homeBuilding.IsBuildingLevelMax())
		{
			m_dcBase._0024Hue(_1, m_compBasicCtxBase._0024Jpd());
		}
	}

	private void _0024jxB()
	{
		if (!_0024UVD() && m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_HomeAuto))
		{
			PlantHomeBuilding plantHomeBuilding = _0024HVD<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
			TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
			if (plantHomeBuilding.GetLevel() > 0 && travelHomeBuilding.GetLevel() > 0)
			{
				HomeAutoData homeAutoData = new HomeAutoData();
				homeAutoData.IsAuto = false;
				homeAutoData.StartTime = DateTime.MaxValue;
				m_dcBase._0024sue(homeAutoData);
			}
		}
	}

	private void _0024JxB(int _1)
	{
		IHomeBuilding homeBuilding = _0024iVD<IHomeBuilding>(_1);
		foreach (HomeBuildingFunctionInfo item in ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(homeBuilding.GetBuildingType(), homeBuilding.GetLevel()))
		{
			if (item.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockAutoFood)
			{
				m_dcBase._0024tue(item.P1);
			}
		}
	}

	private void _0024kxB()
	{
		foreach (KeyValuePair<int, ConfigDataHomeBuildingLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingLevelInfo())
		{
			foreach (HomeBuildingFunctionInfo function in item.Value.Functions)
			{
				if (function.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockAutoFood && !m_dcBase._0024Tue().Contains(function.P1))
				{
					int buildingId = item.Value.BuildingId;
					int level = item.Value.Level;
					IHomeBuilding homeBuilding = _0024iVD<IHomeBuilding>(buildingId);
					if (homeBuilding != null && homeBuilding.GetLevel() >= level)
					{
						m_dcBase._0024tue(function.P1);
					}
				}
			}
		}
	}

	public bool _0024UVD()
	{
		return m_dcBase._0024Rue() != null;
	}

	public bool _0024RVD(out int _1)
	{
		if (!_0024UVD())
		{
			_1 = 14600;
			return false;
		}
		if (m_dcBase._0024Rue().IsAuto)
		{
			_1 = 14601;
			return false;
		}
		if (!_0024KxB(out _1))
		{
			return false;
		}
		if (_0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelInfos().Any())
		{
			_1 = 14604;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024sVD(out int _1)
	{
		if (!_0024UVD())
		{
			_1 = 14600;
			return false;
		}
		if (!m_dcBase._0024Rue().IsAuto)
		{
			_1 = 14602;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024KxB(out int _1)
	{
		foreach (PlantInfo plant in _0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetPlants())
		{
			if (ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(plant.SeedId).IsMutexWithAuto)
			{
				_1 = 14603;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024SVD(int _1, List<HomeAutoTravelData> _1, out int _1)
	{
		if (!_0024UVD())
		{
			_1 = 14600;
			return false;
		}
		if (!m_dcBase._0024Rue().IsAuto)
		{
			_1 = 14602;
			return false;
		}
		if (_1 != 0 && !m_dcBase._0024Tue().Contains(_1))
		{
			_1 = 14605;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HomeAutoTravelData item in _1)
		{
			if (!_0024wxB(item.CityId, item.CharacterIds, out _1))
			{
				return false;
			}
			foreach (int characterId in item.CharacterIds)
			{
				if (hashSet.Contains(characterId))
				{
					_1 = 14606;
					return false;
				}
				hashSet.Add(characterId);
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024tVD(out int _1)
	{
		if (!_0024UVD())
		{
			_1 = 14600;
			return false;
		}
		if (!m_dcBase._0024Rue().IsAuto)
		{
			_1 = 14602;
			return false;
		}
		_1 = 0;
		return true;
	}

	public HomeAutoData _0024TVD()
	{
		return m_dcBase._0024Rue();
	}

	protected void _0024lxB()
	{
		HomeAutoData homeAutoData = m_dcBase._0024Rue();
		homeAutoData.IsAuto = false;
		homeAutoData.StartTime = DateTime.MaxValue;
		m_dcBase._0024sue(homeAutoData);
	}

	protected void _0024LxB(DateTime _1, int _1, List<HomeAutoTravelData> _1)
	{
		HomeAutoData homeAutoData = m_dcBase._0024Rue();
		homeAutoData.StartTime = _1;
		homeAutoData.FoodId = _1;
		homeAutoData.TravelDatas.Clear();
		homeAutoData.TravelDatas.AddRange(_1);
		m_dcBase._0024sue(homeAutoData);
	}

	protected void _0024mxB(DateTime _1)
	{
		m_dcBase._0024Sue(_1);
	}

	public List<int> _0024uVD()
	{
		return m_dcBase._0024Tue();
	}

	public BagItem _0024MxB()
	{
		HomeAutoData homeAutoData = m_dcBase._0024Rue();
		return _0024nxB(homeAutoData.TravelDatas);
	}

	public BagItem _0024nxB(List<HomeAutoTravelData> _1)
	{
		int num = _0024NxB(_1)?.m_count ?? 0;
		BagItem bagItem = _0024oxB();
		return new BagItem(bagItem.m_type, bagItem.m_itemId, bagItem.m_count - num);
	}

	protected BagItem _0024NxB(List<HomeAutoTravelData> _1)
	{
		int num = _0024PxB();
		BagItem bagItem = null;
		foreach (HomeAutoTravelData item in _1)
		{
			ItemInfo itemInfo = _0024twD(item.CityId, num, item.CharacterIds).FirstOrDefault();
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

	protected BagItem _0024oxB()
	{
		return _0024OxB(_0024PxB());
	}

	protected BagItem _0024OxB(int _1)
	{
		int level = _0024HVD<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetLevel();
		int level2 = _0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetLevel();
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
			d = (double)_1 / (double)configDataHomeAutoProductFoodRate.ProductIntervalTime * (double)itemInfo.Count;
		}
		return new BagItem(itemInfo.ItemType, itemInfo.ItemId, (int)Math.Floor(d));
	}

	protected int _0024pxB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeAutoFullHours);
	}

	protected int _0024PxB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeAutoProductIntervalTime);
	}

	public void _0024oae(DateTime _1)
	{
		_0024mxB(_1);
		HomeAutoData homeAutoData = _0024TVD();
		if (homeAutoData == null)
		{
			return;
		}
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeAutoTravelData travelData in homeAutoData.TravelDatas)
		{
			travelHomeBuilding.GmSetTravelStartTime(travelData.CityId, _1);
		}
	}

	public virtual bool _0024dwD(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024QxB(_1, out _1, 1, _1))
		{
			return false;
		}
		List<HomeCookingSeasoningType> list = new List<HomeCookingSeasoningType>();
		foreach (int item in _1)
		{
			if (!Enum.IsDefined(typeof(HomeCookingSeasoningType), item))
			{
				_1 = 10737;
				return false;
			}
			list.Add((HomeCookingSeasoningType)item);
		}
		CookingHomeBuilding cookingHomeBuilding = _0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (list.Any() && !cookingHomeBuilding.IsSeasoningsUnlocked(list.Distinct().ToList()))
		{
			_1 = 10738;
			return false;
		}
		return true;
	}

	public virtual void _0024DwD(int _1, int _1, out List<BagItem> _1, List<HomeCookingSeasoningType> _1)
	{
		_0024qxB(_1, out _1, _1, 1, _1: false, _1);
		_0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).TryUpdateCorrectSelectSeasonings(_1, _1);
	}

	public bool _0024ewD(int _1, int _1, out int _1)
	{
		CookingHomeBuilding cookingHomeBuilding = _0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (!_0024QxB(_1, out _1, _1))
		{
			return false;
		}
		if (cookingHomeBuilding.IsDeliciousFood(_1))
		{
			if (!cookingHomeBuilding.CanAutoCookDeliciousFood(_1))
			{
				_1 = 10734;
				return false;
			}
		}
		else if (!cookingHomeBuilding.CanAutoCookFood(_1))
		{
			_1 = 10734;
			return false;
		}
		return true;
	}

	public void _0024EwD(int _1, int _1, out List<BagItem> _1)
	{
		_0024qxB(_1, out _1, 0, _1, true);
	}

	public int _0024fwD(int _1)
	{
		return _0024kPB()._0024HkD(RectificationFunctionType.AddFoodConversionQuantity, _1);
	}

	public void _0024Oae(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1) != null)
		{
			_0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook)?.AddFoodKnack(_1, _1);
		}
	}

	public void _0024pae(int _1, bool _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1) != null)
		{
			_0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook)?.SetUnlockedDeliciousStatus(_1, _1);
		}
	}

	private void _0024qxB(int _1, out List<BagItem> _1, int _1 = 0, int _1 = 1, bool _1 = false, List<HomeCookingSeasoningType> _1 = null)
	{
		CookingHomeBuilding cookingHomeBuilding = _0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		int baseFoodId = cookingHomeBuilding.GetBaseFoodId(_1);
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(baseFoodId);
		int solidFoodId = configDataFoodInfo.SolidFoodId;
		int num = (_1 ? configDataFoodInfo.NormalEnergyVal : cookingHomeBuilding.GetEnergyByChangeKnackVal(baseFoodId, _1));
		num += _0024kPB()._0024HkD(RectificationFunctionType.AddFoodConversionQuantity, baseFoodId);
		num *= _1;
		int resultFoodIdByMaterialFoodIdAndSeasonings = cookingHomeBuilding.GetResultFoodIdByMaterialFoodIdAndSeasonings(_1, _1);
		_0024Pae(resultFoodIdByMaterialFoodIdAndSeasonings, _1, solidFoodId, num, out _1);
		bool flag = cookingHomeBuilding.IsDeliciousFood(resultFoodIdByMaterialFoodIdAndSeasonings);
		if (flag && cookingHomeBuilding.CanCookDeliciousFood(_1))
		{
			cookingHomeBuilding.SetDailyCookingDeliciousCount(cookingHomeBuilding.DailyCookingDeliciousCount + _1);
		}
		bool flag2 = !cookingHomeBuilding.IsPreciousUnlockedDelicious(baseFoodId) & flag;
		if (flag2)
		{
			_0024lPB("new Unlock Delicious foodId = {0}", baseFoodId);
			cookingHomeBuilding.SetUnlockedDeliciousStatus(baseFoodId, _1: true);
		}
		FoodInfo foodInfo = cookingHomeBuilding.GetFoodInfo(baseFoodId);
		int knackCount = foodInfo.KnackCount;
		int maxKnack = foodInfo.Conf.MaxKnack;
		bool flag3 = false;
		if (maxKnack <= _1 + knackCount)
		{
			bool flag4 = cookingHomeBuilding.CanAutoCookFood(baseFoodId);
			cookingHomeBuilding.AddFoodKnack(baseFoodId, _1 - (_1 + knackCount - maxKnack));
			bool flag5 = cookingHomeBuilding.CanAutoCookFood(baseFoodId);
			if (!flag4 & flag5)
			{
				flag3 = true;
			}
		}
		else
		{
			cookingHomeBuilding.AddFoodKnack(baseFoodId, _1);
		}
		_0024lPB("CompletedCooking add foodId={0} foodKnack addValue={1} resultFoodId={2}", _1, _1, resultFoodIdByMaterialFoodIdAndSeasonings);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < _1; i++)
		{
			list.AddRange(configDataFoodInfo.Materials);
		}
		m_compBagBase._0024rcD(list, GameFunctionType.GameFunctionType_HomeCooking);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomeCookingComplete)
		{
			m_p1 = baseFoodId,
			m_p2 = _1,
			m_p3 = num,
			m_p4 = _1,
			m_p5 = (flag2 ? 1 : 0),
			m_p6 = (flag3 ? 1 : 0)
		};
		m_compEventPipeBase._0024AnD(gameEventDefault);
		int foodKnackCount = cookingHomeBuilding.GetFoodKnackCount(baseFoodId);
		m_operateLog.OutputHomeCookingOperateLog(cookingHomeBuilding.GetId(), cookingHomeBuilding.GetLevel(), _1, num, foodKnackCount - _1, _1, flag2);
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeCooking);
	}

	private bool _0024QxB(int _1, out int _1, int _1 = 1, int _1 = 0)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1);
		if (configDataFoodInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1 >= configDataFoodInfo.SignalGameMaxKnack || _1 < 0)
		{
			_1 = 10734;
			return false;
		}
		CookingHomeBuilding cookingHomeBuilding = _0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (_1 <= 0 || _1 > _0024rxB())
		{
			_1 = 10735;
			return false;
		}
		bool flag = cookingHomeBuilding.IsDeliciousFood(_1);
		if (flag)
		{
			if (!cookingHomeBuilding.IsDeliciousFoodUnlock(_1))
			{
				_1 = 10730;
				return false;
			}
		}
		else if (!cookingHomeBuilding.IsFoodUnlock(_1))
		{
			_1 = 10730;
			return false;
		}
		int baseFoodId = cookingHomeBuilding.GetBaseFoodId(_1);
		ConfigDataFoodInfo configDataFoodInfo2 = ConfigDataLoader.Instance.GetConfigDataFoodInfo(baseFoodId);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < _1; i++)
		{
			list.AddRange(configDataFoodInfo2.Materials);
		}
		if (!m_compBagBase._0024ucD(list))
		{
			_1 = 10733;
			return false;
		}
		if (flag && !cookingHomeBuilding.CanCookDeliciousFood(_1))
		{
			_1 = 10739;
			return false;
		}
		_1 = 0;
		return true;
	}

	private int _0024rxB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CookingFoodCountLimit);
	}

	protected virtual void _0024Pae(int _1, int _1, int _1, int _1, out List<BagItem> _1)
	{
		_1 = null;
	}

	protected virtual void _0024SSd(int _1)
	{
	}

	protected bool _0024RxB()
	{
		foreach (HomeTravelCharacterInfo characterInfo in _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos())
		{
			if (characterInfo.DailyMission != 0)
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024sxB()
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeTravelCharacterInfo characterInfo in travelHomeBuilding.GetCharacterInfos())
		{
			travelHomeBuilding.UpdateCharacterDailyReceivedGiftCount(characterInfo.CharacterId, 0);
		}
	}

	public bool _0024vVD(int _1, out int _1)
	{
		if (_0024txB())
		{
			_1 = 10881;
			return false;
		}
		HomeTravelCharacterInfo characterInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			_1 = 3200;
			return false;
		}
		_0024lPB("HomeRecoverItem characterId={0} missionId={1}", _1, characterInfo.DailyMission);
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo == null)
		{
			_1 = 10880;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(configDataHomeCharacterDailyMissionInfo.ID);
		if (configDataCharacterAchievementInfo.CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_RecoverItem)
		{
			_1 = 10885;
			return false;
		}
		int p = configDataCharacterAchievementInfo.P1;
		int p2 = configDataCharacterAchievementInfo.P2;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p);
		if (configDataItemInfo == null)
		{
			_1 = 3005;
			return false;
		}
		ItemType itemType = configDataItemInfo.ItemType;
		if (!m_compBagBase._0024ycD(itemType, p, p2))
		{
			_1 = 3002;
			return false;
		}
		string text = $"RecoverItem:{p}_{p2}";
		m_compBagBase._0024ocD(itemType, p, p2, GameFunctionType.GameFunctionType_HomeReputation, text);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RecoverItem, _1, p, p2);
		m_compEventPipeBase._0024AnD(gameEventDefault);
		_1 = 0;
		return true;
	}

	public int _0024VVD()
	{
		int num = 0;
		foreach (HomeTravelCharacterInfo characterInfo in _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos())
		{
			if (characterInfo.DailyMission == 0)
			{
				continue;
			}
			IStaticActor staticActor = m_compCharacterBase._0024ahD(characterInfo.CharacterId);
			if (staticActor != null)
			{
				ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(characterInfo.DailyMission);
				if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024cgd() && iLBStaticActorProcessingAchievement._0024Cgd())
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024wVD(int _1, int _1, bool _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			return false;
		}
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo != null)
		{
			staticActor._0024Lgd(configDataHomeCharacterDailyMissionInfo.ID);
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(_1) == null)
		{
			return false;
		}
		travelHomeBuilding.UpdateCharacterDailyMission(_1, _1);
		staticActor._0024Lgd(_1);
		staticActor._0024kgd(_1);
		if (_1)
		{
			staticActor._0024Igd(_1);
		}
		return true;
	}

	public int _0024WVD(int _1)
	{
		return _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1)?.DailyReceivedGiftCount ?? 0;
	}

	public int _0024XVD()
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeGiveGiftCountLimit);
		int num2 = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_HomeDailyGiftMaxTimes);
		if (num2 > 0)
		{
			num += num2;
		}
		return num;
	}

	public bool _0024xVD(int _1, BagItem _1, out int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding.GetCharacterInfo(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		if (travelHomeBuilding.IsCharacterLevelMax(_1))
		{
			_1 = 10886;
			return false;
		}
		if (_1.m_count <= 0)
		{
			_1 = 10883;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(_1.m_itemId) == null)
		{
			_1 = 10882;
			return false;
		}
		if (!m_compBagBase._0024ycD(_1.m_type, _1.m_itemId, _1.m_count))
		{
			_1 = 3002;
			return false;
		}
		int num = _0024XVD();
		if (_0024WVD(_1) + _1.m_count > num)
		{
			_1 = 10883;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024yVD(int _1, BagItem _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		if (characterInfo != null && ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(_1.m_itemId) != null)
		{
			int level = characterInfo.Level;
			int exp = characterInfo.Exp;
			m_compBagBase._0024QcD(_1, GameFunctionType.GameFunctionType_HomeReputation, _1.ToString());
			travelHomeBuilding.GiveGift(_1, _1.m_itemId, _1.m_count);
			int num = _0024SxB(_1, _1);
			_0024cXB(_1, num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.GiveGift, _1, _1.m_itemId, _1.m_count);
			m_compEventPipeBase._0024AnD(gameEventDefault);
			m_operateLog.OutputHomeReputationOperateLog(_1, 1, _1.m_itemId.ToString(), level, characterInfo.Level, exp, characterInfo.Exp);
		}
	}

	public int _0024YVD(int _1, BagItem _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			return 0;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(_1.m_itemId) == null)
		{
			return 0;
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(_1) == null)
		{
			return 0;
		}
		int num = characterInfo.Level;
		int num2 = 0;
		int exp = characterInfo.Exp;
		int num3 = _0024SxB(_1, _1);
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

	public bool _0024zVD(int _1, out int _1)
	{
		HomeTravelCharacterInfo characterInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			_1 = 3200;
			return false;
		}
		ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(_1);
		if (configDataHomeCharacterGiveGiftInfo == null)
		{
			_1 = 10884;
			return false;
		}
		foreach (HomeCharacterLevelRewardInfo levelReward in configDataHomeCharacterGiveGiftInfo.LevelRewards)
		{
			if (characterInfo.Level >= levelReward.Level && !characterInfo.ReceivedLevelRewards.Contains(levelReward.Level))
			{
				_1 = 0;
				return true;
			}
		}
		_1 = 10884;
		return false;
	}

	public void _0024ZVD(int _1, int _1)
	{
		_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveCharacterLevelReward(_1, _1);
	}

	protected int _0024SxB(int _1, BagItem _1)
	{
		ConfigDataHomeGiftInfo configDataHomeGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(_1.m_itemId);
		ConfigDataHomeCharacterGiveGiftInfo configDataHomeCharacterGiveGiftInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterGiveGiftInfo(_1);
		if (configDataHomeGiftInfo == null || configDataHomeCharacterGiveGiftInfo == null)
		{
			return 0;
		}
		int num = 100;
		if (configDataHomeCharacterGiveGiftInfo.LoveList.Contains(_1.m_itemId))
		{
			num = configDataHomeCharacterGiveGiftInfo.LovePercentage;
		}
		else if (configDataHomeCharacterGiveGiftInfo.DisagreeableList.Contains(_1.m_itemId))
		{
			num = configDataHomeCharacterGiveGiftInfo.DisagreeablePercentage;
		}
		return configDataHomeGiftInfo.Exp * _1.m_count * num / 100;
	}

	protected bool _0024txB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit);
		return _0024VVD() >= configDataConfigableConstInt;
	}

	protected void _0024TxB(int _1, int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomeDailyMissionCompleted, _1, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public bool _0024awD(int _1, out int _1)
	{
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(_1);
		if (configDataFlowerPoolNodeInfo == null)
		{
			_1 = 3101;
			return false;
		}
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (flowerPoolHomeBuilding.IsInProcessingNodeUnlock())
		{
			_1 = 10722;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataFlowerPoolNodeInfo.ConditionInfos, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024ucD(configDataFlowerPoolNodeInfo.Materials))
		{
			_1 = 10721;
			return false;
		}
		if (flowerPoolHomeBuilding.IsNodeUnlocked(_1))
		{
			_1 = 10720;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024AwD(int _1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(_1);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd().AddSeconds(configDataFlowerPoolNodeInfo.NeedTime);
		flowerPoolHomeBuilding.UnlockFlowerPoolNodeStart(_1, dateTime);
		_0024lPB("FlowerPoolUnlockNode start, unlockId={0}, endTime={1}", _1, dateTime);
		m_compBagBase._0024rcD(configDataFlowerPoolNodeInfo.Materials, GameFunctionType.GameFunctionType_HomeFlowerPool);
		m_operateLog.OutputHomeFlowerPoolOperateLog(flowerPoolHomeBuilding.GetId(), flowerPoolHomeBuilding.GetLevel(), _1, 1, flowerPoolHomeBuilding.ProcessingUnlockNodeEndTime.Ticks);
	}

	public void _0024bwD(int _1)
	{
		_0024lPB("FlowerPoolUnlockNode end, unlockId={0}", _1);
		m_operateLog.OutputHomeFlowerPoolOperateLog(m_flowerBuilding.GetId(), m_flowerBuilding.GetLevel(), _1, 2, m_flowerBuilding.ProcessingUnlockNodeEndTime.Ticks);
		m_flowerBuilding.UnlockFlowerPoolNodeEnd();
		_0024uxB(_1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, _1));
	}

	public bool _0024BwD(int _1, out int _1)
	{
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (flowerPoolHomeBuilding.GetConfig() == null)
		{
			_1 = 3101;
			return false;
		}
		if (flowerPoolHomeBuilding.IsNodeUnlocked(_1))
		{
			_1 = 10720;
			return false;
		}
		if (!flowerPoolHomeBuilding.IsInProcessingNodeUnlock())
		{
			_1 = 10724;
			return false;
		}
		if (flowerPoolHomeBuilding.GetProcessingUnlockNode() != _1)
		{
			_1 = 10725;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024cwD(out List<BagItem> _1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		int processingUnlockNode = flowerPoolHomeBuilding.GetProcessingUnlockNode();
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(processingUnlockNode);
		_0024sae(configDataFlowerPoolNodeInfo, out _1);
		_0024lPB("FlowerPoolCancelUnlockNode, nodeId={0} cancel unlock", processingUnlockNode);
		m_operateLog.OutputHomeFlowerPoolOperateLog(flowerPoolHomeBuilding.GetId(), flowerPoolHomeBuilding.GetLevel(), processingUnlockNode, 3, flowerPoolHomeBuilding.ProcessingUnlockNodeEndTime.Ticks);
		flowerPoolHomeBuilding.CancelUnlockingFlowerPoolNode();
	}

	public IEnumerable<int> _0024CwD()
	{
		List<int> list = new List<int>();
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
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
			if (!flowerPoolHomeBuilding.IsNodeUnlocked(item.Value.ID) && m_compConditionBase._0024kkD(item.Value.ConditionInfos, out var _))
			{
				list.Add(item.Value.ID);
			}
		}
		return list;
	}

	public void _0024qae(int _1, bool _1)
	{
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return;
		}
		int id = flowerPoolHomeBuilding.GetId();
		if (_1 == -1)
		{
			foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
			{
				m_dcBase._0024jue(id, item.Key, _1);
				if (_1)
				{
					m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, item.Key));
				}
			}
			return;
		}
		m_dcBase._0024jue(flowerPoolHomeBuilding.GetId(), _1, _1);
		if (_1)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, _1));
		}
	}

	public bool _0024Qae(int _1, out int _1)
	{
		if (!m_flowerBuilding.IsNodeUnlocked(_1))
		{
			_1 = 10723;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024rae(Action<int> _1)
	{
		EventOnFlowerPoolNodeUnlockCompleted += _1;
	}

	public void _0024Rae(Action<int> _1)
	{
		EventOnFlowerPoolNodeUnlockCompleted -= _1;
	}

	private void _0024uxB(int _1)
	{
		if (_0024Pkb != null)
		{
			_0024Pkb(_1);
		}
	}

	protected virtual void _0024sae(ConfigDataFlowerPoolNodeInfo _1, out List<BagItem> _1)
	{
		_1 = null;
	}

	public void _0024FwD(List<PlantInfo> _1)
	{
		Dictionary<int, List<PlantInfo>> dictionary = new Dictionary<int, List<PlantInfo>>();
		foreach (PlantInfo item in _1)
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
			IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(item2.Key);
			if (plantHomeBuilding == null)
			{
				_0024MPB("GamePlayerCompHomeBase.UpdatePlantInfos plant building not find. buildingId={0}", item2.Key);
			}
			else
			{
				plantHomeBuilding.InitPlantsData(item2.Value);
			}
		}
	}

	public bool _0024gwD(int _1, int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!plantHomeBuilding.IsLandUnlock(_1))
		{
			_1 = 10740;
			return false;
		}
		if (plantHomeBuilding.GetPlant(_1) != null)
		{
			_1 = 10741;
			return false;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
		if (configDataHomeSeedInfo == null)
		{
			_1 = 10742;
			return false;
		}
		if (configDataHomeSeedInfo.SeedItemID == 0)
		{
			if (!_0024nwD().Contains(_1))
			{
				_1 = 10743;
				return false;
			}
		}
		else if (!m_compBagBase._0024ycD(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID, 1))
		{
			_1 = 10746;
			return false;
		}
		HomeAutoData homeAutoData = _0024TVD();
		if (homeAutoData != null && homeAutoData.IsAuto && configDataHomeSeedInfo.IsMutexWithAuto)
		{
			_1 = 14603;
			return false;
		}
		_1 = 0;
		return true;
	}

	public DateTime _0024GwD(int _1, DateTime _1)
	{
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
		return _1.AddSeconds(configDataHomeSeedInfo.CompleteTime);
	}

	public PlantInfo _0024hwD(int _1, int _1, int _1, DateTime _1, DateTime _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			return null;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
		if (configDataHomeSeedInfo.SeedItemID != 0)
		{
			m_compBagBase._0024ocD(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID, 1, GameFunctionType.GameFunctionType_HomePlant, _1.ToString());
		}
		PlantInfo plantInfo = new PlantInfo(plantHomeBuilding.GetConfig().ID, _1, _1, _1, _1);
		plantHomeBuilding.AddPlantInfo(plantInfo);
		int level = plantHomeBuilding.GetLevel();
		m_operateLog.OutputHomeBuildFarmOperateLog(_1, level, _1, _1, 1, _1.Ticks.ToString());
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeFarm);
		return plantInfo;
	}

	public bool _0024HwD(int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!plantHomeBuilding.IsLandUnlock(_1))
		{
			_1 = 10740;
			return false;
		}
		PlantInfo plant = plantHomeBuilding.GetPlant(_1);
		if (plant == null)
		{
			_1 = 10744;
			return false;
		}
		if (!plant.IsRipe(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 10745;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024iwD(int _1, int _1)
	{
		PlantHomeBuilding plantHomeBuilding = _0024iVD<PlantHomeBuilding>(_1);
		if (plantHomeBuilding != null)
		{
			PlantInfo plant = plantHomeBuilding.GetPlant(_1);
			if (plant != null)
			{
				plantHomeBuilding.RemovePlant(_1);
				plantHomeBuilding.RemoveSeedEvent(_1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomePlantComplete, plant.SeedId);
				m_compEventPipeBase._0024AnD(gameEventDefault);
				int level = plantHomeBuilding.GetLevel();
				m_operateLog.OutputHomeBuildFarmOperateLog(_1, level, _1, plant.SeedId, 2, plant.GetRipenTime().Ticks.ToString());
			}
		}
	}

	public bool _0024IwD(int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!plantHomeBuilding.IsLandUnlock(_1))
		{
			_1 = 10740;
			return false;
		}
		if (plantHomeBuilding.GetPlant(_1) == null)
		{
			_1 = 10744;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024jwD(int _1, int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding != null)
		{
			PlantInfo plant = plantHomeBuilding.GetPlant(_1);
			if (plant != null)
			{
				plantHomeBuilding.RemovePlant(_1);
				plantHomeBuilding.RemoveSeedEvent(_1);
				int level = plantHomeBuilding.GetLevel();
				m_operateLog.OutputHomeBuildFarmOperateLog(_1, level, _1, plant.SeedId, 3, plant.GetRipenTime().Ticks.ToString());
			}
		}
	}

	public List<ItemInfo> _0024JwD(int _1, int _1)
	{
		PlantHomeBuilding plantHomeBuilding = _0024HVD<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			return new List<ItemInfo>();
		}
		List<ItemInfo> list = _0024Sae(_1);
		int num = _0024kPB()._0024HkD(RectificationFunctionType.AddPlantProductionQuantity, _1);
		int num2 = 0;
		foreach (PlantSeedEventInfo seedEventInfo in plantHomeBuilding.GetSeedEventInfos())
		{
			if (seedEventInfo.IsComplete && seedEventInfo.Index == _1 && seedEventInfo.SeedId == _1)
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

	public bool _0024kwD(int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		PlantSeedEventInfo seedEvent = plantHomeBuilding.GetSeedEvent(_1, _1);
		if (seedEvent == null)
		{
			_1 = 10747;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < seedEvent.StartTime || dateTime > seedEvent.EndTime)
		{
			_1 = 10748;
			return false;
		}
		if (seedEvent.IsComplete)
		{
			_1 = 10749;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024KwD(int _1, int _1)
	{
		_0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant)?.SetSeedEventComplete(_1, _1);
	}

	public List<int> _0024lwD()
	{
		_0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		List<int> list = _0024nwD();
		foreach (KeyValuePair<int, ConfigDataHomeSeedInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeSeedInfo())
		{
			if (item.Value.SeedItemID != 0)
			{
				BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_HomeSeed, item.Value.SeedItemID);
				if (bagItem != null && bagItem.m_count > 0)
				{
					list.Add(item.Key);
				}
			}
		}
		return list;
	}

	public List<int> _0024LwD(int _1)
	{
		List<int> list = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			return list;
		}
		for (int i = 0; i < plantHomeBuilding.GetUnlockLandCount(); i++)
		{
			if (_0024HwD(_1, i, out var _))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public bool _0024mwD()
	{
		return _0024kPB()._0024HkD(RectificationFunctionType.UnlockOneClickGainPlant) != 0;
	}

	public bool _0024MwD()
	{
		return _0024kPB()._0024HkD(RectificationFunctionType.UnlockOneClickPlant) != 0;
	}

	public List<int> _0024nwD()
	{
		List<int> list = new List<int>();
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024HVD<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding != null)
		{
			list.AddRange(flowerPoolHomeBuilding.GetUnlockedPlantSeedIds());
		}
		PlantHomeBuilding plantHomeBuilding = _0024HVD<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding != null)
		{
			list.AddRange(plantHomeBuilding.GetUnlockSeedIds());
		}
		return list;
	}

	public bool _0024NwD(int _1, int _1, out int _1, out List<int> _1)
	{
		_1 = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024iVD<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
		if (configDataHomeSeedInfo == null)
		{
			_1 = 10742;
			return false;
		}
		HomeAutoData homeAutoData = _0024TVD();
		if (homeAutoData != null && homeAutoData.IsAuto && configDataHomeSeedInfo.IsMutexWithAuto)
		{
			_1 = 14603;
			return false;
		}
		int num = 0;
		if (configDataHomeSeedInfo.SeedItemID == 0)
		{
			if (!_0024nwD().Contains(_1))
			{
				_1 = 10743;
				return false;
			}
			num = plantHomeBuilding.GetUnlockLandCount();
		}
		else
		{
			BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID);
			if (bagItem == null || bagItem.m_count == 0)
			{
				_1 = 10746;
				return false;
			}
			num = bagItem.m_count;
		}
		int unlockLandCount = plantHomeBuilding.GetUnlockLandCount();
		for (int i = 0; i < unlockLandCount; i++)
		{
			if (plantHomeBuilding.GetPlant(i) == null)
			{
				_1.Add(i);
				if (_1.Count >= num)
				{
					break;
				}
			}
		}
		if (_1.Count == 0)
		{
			_1 = 10753;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024owD(out int _1, out List<int> _1, out List<int> _1)
	{
		_1 = 0;
		_1 = new List<int>();
		_1 = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024HVD<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			return false;
		}
		_1 = plantHomeBuilding.GetId();
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (PlantInfo plant in plantHomeBuilding.GetPlants())
		{
			if (ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(plant.SeedId).IsMutexWithAuto)
			{
				if (plant.IsRipe(dateTime))
				{
					_1.Add(plant.Index);
				}
				else
				{
					_1.Add(plant.Index);
				}
			}
		}
		return true;
	}

	protected virtual List<ItemInfo> _0024Sae(int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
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

	public void _0024UxB()
	{
		ITravelHomeBuilding travelHomeBuilding = _0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (CharacterInfo item in m_compCharacterBase._0024ChD())
		{
			list.Add(item.CharId);
		}
		travelHomeBuilding.InitAdditionData(list);
	}

	private void _0024vxB()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (HomeTravelInfo travelInfo in _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelInfos())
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
					_0024tae(travelInfo, homeTravelEventTextProcess);
					if (travelInfo.IsAllEventTextProcessEnd())
					{
						_0024Tae(travelInfo.CityId);
					}
				}
			}
		}
	}

	protected bool _0024VxB(int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!_0024WxB(_1))
		{
			_1 = 10840;
			return false;
		}
		if (travelHomeBuilding.GetTravelInfo(_1) != null)
		{
			_1 = 10841;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 1088;
			return false;
		}
		if (!_0024xxB(_1))
		{
			_1 = 10842;
			return false;
		}
		if (_1.Count > _0024vwD(_1))
		{
			_1 = 10855;
			return false;
		}
		if (travelHomeBuilding.GetCurrTravelCharacterCount() + _1.Count > _0024TwD())
		{
			_1 = 10851;
			return false;
		}
		foreach (int item in _1)
		{
			if (travelHomeBuilding.IsCharacterInTravel(item))
			{
				_1 = 10843;
				return false;
			}
		}
		return true;
	}

	public bool _0024OwD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		if (!_0024VxB(_1, _1, out _1))
		{
			return false;
		}
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<ItemInfo> list;
		if (_0024VwD())
		{
			int num = travelHomeBuilding.GetTravelCount() + 1;
			list = _0024YxB(num);
		}
		else
		{
			list = _0024twD(_1, _0024SwD(_1, _1), _1);
		}
		if (!m_compBagBase._0024ucD(list))
		{
			_1 = 10844;
			return false;
		}
		int num2 = _0024WwD(_1);
		if (_1.Count > num2)
		{
			_1 = 10856;
			return false;
		}
		List<ItemInfo> list2 = new List<ItemInfo>();
		foreach (int item in _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataHomeTravelFoodFixInfo(item) == null)
			{
				_1 = 10857;
				return false;
			}
			list2.Add(new ItemInfo
			{
				ItemType = ItemType.ItemType_HomeFood,
				ItemId = item,
				Count = 1
			});
		}
		if (!m_compBagBase._0024ucD(BagItemHelper._0024qKB(list2)))
		{
			_1 = 10858;
			return false;
		}
		HomeAutoData homeAutoData = _0024TVD();
		if (homeAutoData != null && homeAutoData.IsAuto)
		{
			_1 = 14604;
			return false;
		}
		return true;
	}

	public bool _0024wxB(int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		if (_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel) == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!_0024WxB(_1))
		{
			_1 = 10840;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 1088;
			return false;
		}
		if (!_0024xxB(_1))
		{
			_1 = 10842;
			return false;
		}
		if (_1.Count > _0024vwD(_1))
		{
			_1 = 10855;
			return false;
		}
		return true;
	}

	public bool _0024pwD(int _1, out int _1)
	{
		_1 = 0;
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(_1);
		if (travelInfo == null)
		{
			_1 = 10845;
			return false;
		}
		if (!travelInfo.IsTravelComplete(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 10846;
			return false;
		}
		return true;
	}

	public bool _0024PwD(int _1, out int _1)
	{
		_1 = 0;
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (travelHomeBuilding.GetTravelInfo(_1) == null)
		{
			_1 = 10845;
			return false;
		}
		return true;
	}

	public void _0024qwD(HomeTravelInfo _1, bool _1)
	{
		if (_1)
		{
			List<ItemInfo> list = null;
			if (_1.CustomId != 0)
			{
				list = _0024YxB(_1.CustomId);
			}
			else
			{
				int num = (int)(_1.EndTime - _1.StartTime).TotalSeconds;
				list = _0024twD(_1.CityId, num, _1.CharacterIds);
			}
			m_compBagBase._0024rcD(list, GameFunctionType.GameFunctionType_HomeTravel, _1.CityId.ToString());
			if (_1.FoodIds.Count > 0)
			{
				foreach (int foodId in _1.FoodIds)
				{
					m_compBagBase._0024ocD(ItemType.ItemType_HomeFood, foodId, 1, GameFunctionType.GameFunctionType_HomeTravel, _1.CityId.ToString());
				}
			}
		}
		_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).AddTravelInfo(_1);
		EnumableGameEvent enumableGameEvent = new EnumableGameEvent(GameEventIdDefine.HomeTravelStart, _1.CityId, 0, 0, 0, 0, 0, _1.CharacterIds);
		m_compEventPipeBase._0024AnD(enumableGameEvent);
		_0024DXB(_1, 1);
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeTour);
	}

	public bool _0024QwD(int _1, out int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelNoteInfo note = travelHomeBuilding.GetNote(_1);
		if (note == null)
		{
			_1 = 10847;
			return false;
		}
		if (note.IsReceiveReward)
		{
			_1 = 10849;
			return false;
		}
		foreach (int achievement in ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(_1).Achievements)
		{
			HomeTravelNoteAchievementInfo achievementInfo = travelHomeBuilding.GetAchievementInfo(achievement);
			if (achievementInfo == null || !achievementInfo.IsComplete)
			{
				_1 = 10848;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024rwD(int _1)
	{
		_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveNoteReward(_1);
	}

	public bool _0024RwD(int _1, out int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(_1) == null)
		{
			_1 = 10852;
			return false;
		}
		HomeTravelNoteAchievementInfo achievementInfo = travelHomeBuilding.GetAchievementInfo(_1);
		if (achievementInfo == null || !achievementInfo.IsComplete)
		{
			_1 = 10854;
			return false;
		}
		if (achievementInfo.IsReceiveReward)
		{
			_1 = 10853;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024swD(int _1)
	{
		_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveAchievementReward(_1);
	}

	public int _0024TwD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeTravelMaxCount) + _0024kPB()._0024HkD(RectificationFunctionType.AddTravelCharacterQuantity);
	}

	public List<ItemInfo> _0024uwD(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		if (_1.CustomId != 0)
		{
			return _0024bXB(_1);
		}
		return _0024AXB(_1, _1, _1);
	}

	public double _0024UwD(int _1, List<int> _1, List<int> _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding.GetCityInfo(_1) == null)
		{
			return 1.0;
		}
		int num = 0;
		if (_1.Count > 0)
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1.get_Item(0));
			if (characterInfo != null)
			{
				num = characterInfo.Level;
			}
		}
		int num2 = 0;
		for (int i = 1; i < _1.Count; i++)
		{
			HomeTravelCharacterInfo characterInfo2 = travelHomeBuilding.GetCharacterInfo(_1.get_Item(i));
			if (characterInfo2 != null)
			{
				num2 += characterInfo2.Level;
			}
		}
		double num3 = ((double)num * 0.3 + (double)num2 * 0.2) / (double)travelHomeBuilding.GetCharacterLevelLimit();
		double num4 = (double)_0024kPB()._0024HkD(RectificationFunctionType.AddTravelResourcesQuantity, _1) / 10000.0;
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		if (_1 != null && _1.Count > 0)
		{
			_0024wwD(_1, out _2, out _3, out _4);
		}
		double num5 = (double)_4 / 100.0;
		return 1.0 + num3 + num4 + num5;
	}

	public bool _0024VwD()
	{
		int num = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelCount() + 1;
		foreach (KeyValuePair<int, ConfigDataHomeTravelFirstCustomInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFirstCustomInfo())
		{
			if (item.Key == num)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024wwD(List<int> _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		foreach (int item in _1)
		{
			ConfigDataHomeTravelFoodFixInfo configDataHomeTravelFoodFixInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFoodFixInfo(item);
			if (configDataHomeTravelFoodFixInfo != null)
			{
				if (configDataHomeTravelFoodFixInfo.Time > 0)
				{
					_1 += configDataHomeTravelFoodFixInfo.Time;
				}
				if (configDataHomeTravelFoodFixInfo.CharacterExp > 0)
				{
					_1 += configDataHomeTravelFoodFixInfo.CharacterExp;
				}
				if (configDataHomeTravelFoodFixInfo.CityProduct > 0)
				{
					_1 += configDataHomeTravelFoodFixInfo.CityProduct;
				}
			}
		}
		return true;
	}

	public int _0024WwD(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		int num = 0;
		foreach (int item in _1)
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

	public IEnumerable<HomeTravelCharacterInfo> _0024xwD()
	{
		return _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos();
	}

	public bool _0024WxB(int _1)
	{
		ConfigDataHomeTravelCityInfo configDataHomeTravelCityInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(_1);
		if (configDataHomeTravelCityInfo == null)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataHomeTravelCityInfo.Conditions, out _2);
	}

	public int _0024vwD(int _1)
	{
		HomeTravelCityInfo cityInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1);
		if (cityInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, cityInfo.Level)?.DalegateCountLimit ?? 0;
	}

	public bool _0024xxB(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		foreach (int item in _1)
		{
			if (m_compCharacterBase._0024yGD(item) == null)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024XxB(bool _1, int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(_1);
		if (travelInfo != null)
		{
			travelHomeBuilding.RemoveTravelInfo(travelInfo);
			travelHomeBuilding.AddCityExp(_1, _1);
			_0024BXB(travelInfo.CharacterIds, _1);
			if (_1 != null)
			{
				travelHomeBuilding.AddTravelHistoryInfo(_1);
			}
			if (_1)
			{
				m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HomeTravelEnd, travelInfo.CityId));
			}
		}
	}

	public int _0024SwD(List<int> _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			return 0;
		}
		if (_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1.get_Item(0)) == null)
		{
			return 0;
		}
		double num = _0024yxB(_1.get_Item(0), 0);
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		if (_1 != null && _1.Count > 0)
		{
			_0024wwD(_1, out _2, out _3, out _4);
		}
		return (int)Math.Floor(num + (double)_2);
	}

	private double _0024yxB(int _1, int _1)
	{
		if (_1 == 0 || _1 < 0 || _1 > 2)
		{
			return 0.0;
		}
		HomeTravelCharacterInfo characterInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			return 0.0;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_Unknow;
		switch (_1)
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

	public List<ItemInfo> _0024twD(int _1, int _1, List<int> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (_1 == null || _1.Count == 0)
		{
			return list;
		}
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1.get_Item(0));
		if (characterInfo == null)
		{
			return list;
		}
		int num = 0;
		for (int i = 1; i < _1.Count; i++)
		{
			HomeTravelCharacterInfo characterInfo2 = travelHomeBuilding.GetCharacterInfo(_1.get_Item(i));
			if (characterInfo2 != null)
			{
				num += characterInfo2.Level;
			}
		}
		double num2 = ((double)characterInfo.Level * 0.3 + (double)num * 0.2) / (double)travelHomeBuilding.GetCharacterLevelLimit();
		HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(_1);
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, cityInfo.Level);
		double num3 = (double)_1 / (double)homeTravelCityLevelConf.ConsumeFoodIntervalTime;
		foreach (ItemInfo item in homeTravelCityLevelConf.ConsumeFood)
		{
			ItemInfo itemInfo = item.Copy();
			itemInfo.Count = (int)Math.Floor((double)itemInfo.Count * num3 * (1.0 + num2));
			list.Add(itemInfo);
		}
		return list;
	}

	public List<ItemInfo> _0024YxB(int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataHomeTravelFirstCustomInfo configDataHomeTravelFirstCustomInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(_1);
		if (configDataHomeTravelFirstCustomInfo == null)
		{
			return list;
		}
		list.AddRange(configDataHomeTravelFirstCustomInfo.ConsumeFood);
		return list;
	}

	protected int _0024zxB(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		if (_1.CustomId != 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(_1.CustomId)?.CityExp ?? 0;
		}
		DateTime dateTime = (_1 ? _1.EndTime : _1);
		HomeTravelCityInfo cityInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
		if (cityInfo == null)
		{
			return 0;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(cityInfo.CityId, cityInfo.Level);
		if (homeTravelCityLevelConf == null)
		{
			return 0;
		}
		return (int)Math.Floor((dateTime - _1.StartTime).TotalSeconds / (double)homeTravelCityLevelConf.CityDalegateExpIntervalTime) * homeTravelCityLevelConf.CityExp;
	}

	protected int _0024ZxB(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		if (_1.CustomId != 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(_1.CustomId)?.CharacterExp ?? 0;
		}
		DateTime dateTime = (_1 ? _1.EndTime : _1);
		HomeTravelCityInfo cityInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
		if (cityInfo == null)
		{
			return 0;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(cityInfo.CityId, cityInfo.Level);
		if (homeTravelCityLevelConf == null)
		{
			return 0;
		}
		double num = (dateTime - _1.StartTime).TotalSeconds / (double)homeTravelCityLevelConf.CharacterExpIntervalTime * (double)homeTravelCityLevelConf.CharacterExp;
		double num2 = (double)_0024kPB()._0024HkD(RectificationFunctionType.AddTravelCharacterExpQuantity) / 10000.0;
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		if (_1.FoodIds.Count > 0)
		{
			_0024wwD(_1.FoodIds, out _2, out _3, out _4);
		}
		double num3 = (double)_3 / 100.0;
		return (int)Math.Floor(num * (1.0 + num2 + num3));
	}

	protected void _0024aXB(int _1, int _1, int _1, DateTime _1)
	{
		_0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).CompleteAchievement(_1, _1, _1, _1);
	}

	public List<ItemInfo> _0024AXB(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (_1 == null)
		{
			return list;
		}
		DateTime dateTime = (_1 ? _1.EndTime : _1);
		double num = _0024UwD(_1.CityId, _1.CharacterIds, _1.FoodIds);
		HomeTravelCityInfo cityInfo = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
		if (cityInfo == null)
		{
			return list;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1.CityId, cityInfo.Level);
		double totalSeconds = (dateTime - _1.StartTime).TotalSeconds;
		foreach (ItemInfo item in homeTravelCityLevelConf.Product)
		{
			ItemInfo itemInfo = item.Copy();
			itemInfo.Count = (int)Math.Floor((double)itemInfo.Count * num * totalSeconds / (double)homeTravelCityLevelConf.ProductIntervalTime);
			list.Add(itemInfo);
		}
		return list;
	}

	public List<ItemInfo> _0024bXB(HomeTravelInfo _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (_1.CustomId == 0)
		{
			return list;
		}
		ConfigDataHomeTravelFirstCustomInfo configDataHomeTravelFirstCustomInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(_1.CustomId);
		if (configDataHomeTravelFirstCustomInfo == null)
		{
			return list;
		}
		list.AddRange(configDataHomeTravelFirstCustomInfo.Product);
		return list;
	}

	protected void _0024BXB(IEnumerable<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			_0024cXB(item, _1);
		}
	}

	protected void _0024cXB(int _1, int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		int level = characterInfo.Level;
		travelHomeBuilding.AddCharactersExp(_1, _1);
		int level2 = characterInfo.Level;
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomeCharacterAddExp, _1, _1, level, level2);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	protected virtual void _0024tae(HomeTravelInfo _1, HomeTravelEventTextProcess _1)
	{
		_0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).SetEventTextComplete(_1.CityId, _1.TextId);
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelAchievementInfo())
		{
			if (item.Value.EventTextId == _1.TextId)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0)
		{
			_0024aXB(_1.CityId, num, _1.CharacterIds.get_Item(0), _1.EndTime);
		}
		_0024CXB(_1);
	}

	protected virtual void _0024Tae(int _1)
	{
	}

	protected virtual void _0024uae(int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo homeTravelCharacterInfo = HomeTravelCharacterInfo.CreateDefault(_1);
		travelHomeBuilding.AddCharacter(homeTravelCharacterInfo);
	}

	protected void _0024CXB(HomeTravelEventTextProcess _1)
	{
		if (_0024qkb != null)
		{
			_0024qkb(_1);
		}
	}

	protected void _0024dXB(int _1)
	{
		if (_0024Qkb != null)
		{
			_0024Qkb(_1);
		}
	}

	protected void _0024DXB(HomeTravelInfo _1, int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(_1.CityId);
		if (cityInfo == null)
		{
			return;
		}
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		for (int i = 0; i < _1.CharacterIds.Count; i++)
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1.CharacterIds.get_Item(i));
			if (characterInfo != null)
			{
				list.Add(characterInfo);
			}
		}
		int num = 0;
		foreach (int eventId in _1.EventIds)
		{
			ConfigDataHomeTravelEventInfo configDataHomeTravelEventInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventInfo(eventId);
			if (configDataHomeTravelEventInfo != null && configDataHomeTravelEventInfo.EventType != HomeTravelEventType.HomeTravelEventType_Normal && configDataHomeTravelEventInfo.EventType != HomeTravelEventType.HomeTravelEventType_None)
			{
				num = eventId;
				break;
			}
		}
		List<int> list2 = new List<int>();
		if (_1 == 1)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (HomeTravelEventTextProcess eventTextProcess in _1.EventTextProcesses)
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
			foreach (KeyValuePair<int, bool> completeAchievementId in _1.CompleteAchievementIds)
			{
				list2.Add(completeAchievementId.Key);
			}
		}
		int num2 = (int)Math.Floor((_1.EndTime - _1.StartTime).TotalSeconds);
		JArray jArray = new JArray();
		int num3 = _0024kPB()._0024HkD(RectificationFunctionType.AddTravelResourcesQuantity, _1.CityId);
		int num4 = _0024kPB()._0024HkD(RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity);
		int num5 = _0024kPB()._0024HkD(RectificationFunctionType.AddTravelCharacterExpQuantity);
		JObject jObject = new JObject();
		jObject.Add("effectid", 10);
		jObject.Add("value", num3);
		JObject jObject2 = new JObject();
		jObject2.Add("effectid", 11);
		jObject2.Add("value", num4);
		JObject jObject3 = new JObject();
		jObject3.Add("effectid", 12);
		jObject3.Add("value", num5);
		jArray.Add(jObject);
		jArray.Add(jObject2);
		jArray.Add(jObject3);
		m_operateLog.OutputHomeBuildTourOperateLog(_1.CityId, cityInfo.Exp, cityInfo.Level, list, _1, _1.StartTime.Ticks.ToString(), num, _1.EventIds, list2, JsonConvert.SerializeObject(jArray), num2);
	}

	public void _0024Uae(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		if (_1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCharacterInfos());
		}
		else
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
			if (characterInfo == null)
			{
				return;
			}
			list.Add(characterInfo);
		}
		foreach (HomeTravelCharacterInfo item in list)
		{
			travelHomeBuilding.GmSetCharacterLevel(item.CharacterId, _1);
		}
	}

	public void _0024vae(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCityInfo> list = new List<HomeTravelCityInfo>();
		if (_1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCityInfos());
		}
		else
		{
			HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(_1);
			if (cityInfo == null)
			{
				return;
			}
			list.Add(cityInfo);
		}
		foreach (HomeTravelCityInfo item in list)
		{
			travelHomeBuilding.GmSetCityLevel(item.CityId, _1);
		}
	}

	public void _0024Vae(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		if (_1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCharacterInfos());
		}
		else
		{
			HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
			if (characterInfo == null)
			{
				return;
			}
			list.Add(characterInfo);
		}
		foreach (HomeTravelCharacterInfo item in list)
		{
			_0024cXB(item.CharacterId, _1);
		}
	}

	public void _0024wae(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024HVD<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<HomeTravelCityInfo> list = new List<HomeTravelCityInfo>();
		if (_1 == 0)
		{
			list.AddRange(travelHomeBuilding.GetCityInfos());
		}
		else
		{
			HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(_1);
			if (cityInfo == null)
			{
				return;
			}
			list.Add(cityInfo);
		}
		foreach (HomeTravelCityInfo item in list)
		{
			_ = item;
			travelHomeBuilding.AddCityExp(_1, _1);
		}
	}

	public void _0024Wae(int _1, int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		new List<int>();
		List<int> list = new List<int>();
		if (_1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataHomeTravelNoteInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelNoteInfo())
			{
				list.AddRange(item.Value.Achievements);
			}
		}
		else if (_1 == 0)
		{
			ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(_1);
			if (configDataHomeTravelNoteInfo == null)
			{
				return;
			}
			list.AddRange(configDataHomeTravelNoteInfo.Achievements);
		}
		else
		{
			list.Add(_1);
		}
		List<HomeTravelCharacterInfo> list2 = new List<HomeTravelCharacterInfo>(travelHomeBuilding.GetCharacterInfos());
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (int item2 in list)
		{
			if (item2 != 0)
			{
				int index = m_random.Next(list2.Count);
				travelHomeBuilding.CompleteAchievement(0, item2, list2.get_Item(index).CharacterId, dateTime);
			}
		}
	}
}
