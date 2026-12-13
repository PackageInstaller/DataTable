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
	private Action<IEnumerable<int>> _0024qmb;

	[CompilerGenerated]
	private Action<IEnumerable<BagItem>> _0024Qmb;

	[CompilerGenerated]
	private Action<int> _0024rmb;

	[CompilerGenerated]
	private Action<HomeTravelEventTextProcess> _0024Rmb;

	[CompilerGenerated]
	private Action<int> _0024smb;

	public event Action<IEnumerable<int>> EventOnHomeSceneObjectGiftRefresh
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<int>> action = _0024qmb;
			Action<IEnumerable<int>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<int>> value2 = (Action<IEnumerable<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qmb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<int>> action = _0024qmb;
			Action<IEnumerable<int>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<int>> value2 = (Action<IEnumerable<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qmb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IEnumerable<BagItem>> EventOnHomeAddInitResource
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<BagItem>> action = _0024Qmb;
			Action<IEnumerable<BagItem>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<BagItem>> value2 = (Action<IEnumerable<BagItem>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qmb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<BagItem>> action = _0024Qmb;
			Action<IEnumerable<BagItem>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<BagItem>> value2 = (Action<IEnumerable<BagItem>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Qmb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected event Action<int> EventOnFlowerPoolNodeUnlockCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024rmb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rmb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024rmb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rmb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<HomeTravelEventTextProcess> EventOnHomeTravelEventTextTimeEnd
	{
		[CompilerGenerated]
		add
		{
			Action<HomeTravelEventTextProcess> action = _0024Rmb;
			Action<HomeTravelEventTextProcess> action2;
			do
			{
				action2 = action;
				Action<HomeTravelEventTextProcess> value2 = (Action<HomeTravelEventTextProcess>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Rmb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<HomeTravelEventTextProcess> action = _0024Rmb;
			Action<HomeTravelEventTextProcess> action2;
			do
			{
				action2 = action;
				Action<HomeTravelEventTextProcess> value2 = (Action<HomeTravelEventTextProcess>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Rmb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnHomeTravelComplete
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024smb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024smb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024smb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024smb, value2, action2);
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
		m_dcBase = _0024fQB()._0024Xqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024PsD(this);
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_random = m_compBasicCtxBase._0024WID();
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024fQB()._0024xpD(this);
		_0024FyB();
		m_flowerBuilding = _0024zAe<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		_0024UyB();
		_0024kyB();
		_0024GyB();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Jge();
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024vyB();
	}

	public override string GetName()
	{
		return "Home";
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterAdd };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.CharacterAdd && _1 is GameEventDefault gameEventDefault)
		{
			_0024rge(gameEventDefault.m_p1);
		}
	}

	public T _0024zAe<T>(HomeBuildingType _1) where T : class, IHomeBuilding
	{
		foreach (HomeBuilding item in m_dcBase._0024AAE())
		{
			if (item.GetBuildingType() == _1)
			{
				return item as T;
			}
		}
		return null;
	}

	public T _0024ZAe<T>(int _1) where T : class, IHomeBuilding
	{
		return m_dcBase._0024bAE(_1) as T;
	}

	public bool _0024abe(int _1, out int _1)
	{
		_1 = 0;
		HomeBuilding homeBuilding = _0024ZAe<HomeBuilding>(_1);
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
		if (!m_compConditionBase._0024aPD(levelConfInfo.Conditions, out _1))
		{
			_1 = 10704;
			return false;
		}
		if (!m_compBagBase._0024ShD(levelConfInfo.Materials))
		{
			_1 = 10705;
			return false;
		}
		return true;
	}

	public void _0024Abe(int _1)
	{
		HomeBuilding homeBuilding = _0024ZAe<HomeBuilding>(_1);
		if (homeBuilding != null)
		{
			ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.Level);
			string text = $"{_1}_{homeBuilding.GetLevel()}";
			m_compBagBase._0024PhD(levelConfInfo.Materials, GameFunctionType.GameFunctionType_HomeBuildingUpgrade, text);
			DateTime dateTime = m_compBasicCtxBase._0024NTd().AddSeconds(levelConfInfo.NeedTime);
			m_dcBase._0024BAE(_1, dateTime);
			_0024gQB("GamePlayerCompHomeBase building up start. buildingId:{0} currLevel:{1} endTime:{2}", _1, homeBuilding.GetLevel(), dateTime);
			int level = homeBuilding.GetLevel();
			m_operateLog.OutputHomeBuildingUpgradeOperateLog(_1, 1, dateTime.Ticks.ToString(), level, level + 1);
			m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeBuildingUpgrade);
		}
	}

	public bool _0024bbe(int _1, out int _1)
	{
		_1 = 0;
		IHomeBuilding homeBuilding = _0024ZAe<IHomeBuilding>(_1);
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
		if (!homeBuilding.IsLevelUpTimeEnd(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 10707;
			return false;
		}
		DateTime levelUpEndTime = homeBuilding.GetLevelUpEndTime();
		int level = homeBuilding.GetLevel();
		m_dcBase._0024cAE(_1);
		_0024gQB("GamePlayerCompHomeBase building up end. buildingId:{0} currLevel:{1} endTime:{2}", _1, homeBuilding.GetLevel(), levelUpEndTime);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
		if (homeBuilding.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade));
		}
		_0024CyB(_1);
		m_operateLog.OutputHomeBuildingUpgradeOperateLog(_1, 2, levelUpEndTime.Ticks.ToString(), level, homeBuilding.GetLevel());
		return true;
	}

	public void _0024CyB(int _1)
	{
		IHomeBuilding homeBuilding = _0024ZAe<IHomeBuilding>(_1);
		int level = homeBuilding.GetLevel();
		if (homeBuilding.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
		{
			_0024xxd(level);
		}
		_0024jyB();
		_0024JyB(_1);
	}

	public bool _0024Bbe(int _1, out int _1)
	{
		HomeBuilding homeBuilding = _0024ZAe<HomeBuilding>(_1);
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
		if (homeBuilding.IsLevelUpTimeEnd(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 10709;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024cbe(int _1)
	{
		m_dcBase._0024CAE(_1);
	}

	public HomeSceneCustsomizeObjectInfo _0024Cbe(HomeSceneCustsomizePosType _1)
	{
		return m_dcBase._0024fAE(_1);
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024dbe()
	{
		return m_dcBase._0024FAE();
	}

	public HomeSceneCustsomizeObjectInfo _0024dyB(Func<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo, bool> _1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_dcBase._0024FAE())
		{
			if (_1(item.Key, item.Value))
			{
				return item.Value;
			}
		}
		return null;
	}

	public HomeSceneCustsomizePosType? _0024DyB(HomeSceneCustsomizeObjectType _1, long _1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in m_dcBase._0024FAE())
		{
			if (item.Value.CustomizeObjectType == _1 && item.Value.CustomizeObjectId == _1)
			{
				return item.Key;
			}
		}
		return null;
	}

	public bool _0024Dbe(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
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
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Cbe(_1);
		HomeSceneCustsomizePosType? homeSceneCustsomizePosType = _0024DyB(_1, _1);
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
				if (m_compCharacterBase._0024qmD((int)_1) == null)
				{
					_1 = 10801;
					return false;
				}
				if (_0024dyB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) =>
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
				IStaticActor staticActor = m_compCharacterBase._0024qmD(ownerCharId);
				if (staticActor == null)
				{
					_1 = 3200;
					return false;
				}
				if (!staticActor._0024Lld().Contains(num))
				{
					_1 = 3227;
					return false;
				}
				if (_0024dyB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) =>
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
				if (_0024dyB((HomeSceneCustsomizePosType homeSceneCustsomizePosType2, HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2) => (homeSceneCustsomizeObjectInfo2.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character && (int)homeSceneCustsomizeObjectInfo2.CustomizeObjectId == ownerCharId) ? true : false) != null)
				{
					_1 = 10807;
					return false;
				}
				break;
			}
			default:
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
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
					_0024HQB("item objectType not match,{0} {1}", configDataHomeSceneCustsomizeObjectInfo.ObjectType, _1);
					_1 = -33;
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public bool _0024ebe(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		if (!_0024Dbe(_1, _1, _1, out _1))
		{
			return false;
		}
		HomeSceneCustsomizePosType? homeSceneCustsomizePosType = _0024DyB(_1, _1);
		if (homeSceneCustsomizePosType.HasValue)
		{
			HomeSceneCustsomizePosType value = homeSceneCustsomizePosType.Value;
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Cbe(value);
			_0024EyB(value);
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo2 = _0024Cbe(_1);
			if (homeSceneCustsomizeObjectInfo2 != null)
			{
				_0024EyB(_1);
			}
			_0024eyB(_1, homeSceneCustsomizeObjectInfo);
			if (homeSceneCustsomizeObjectInfo2 != null)
			{
				_0024eyB(value, homeSceneCustsomizeObjectInfo2);
			}
		}
		else
		{
			if (_0024Cbe(_1) != null)
			{
				_0024EyB(_1);
			}
			HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo3 = new HomeSceneCustsomizeObjectInfo
			{
				CustomizeObjectType = _1,
				CustomizeObjectId = _1,
				HasGift = false
			};
			_0024eyB(_1, homeSceneCustsomizeObjectInfo3);
		}
		return true;
	}

	private void _0024eyB(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectInfo _1)
	{
		HomeSceneCustsomizeObjectType customizeObjectType = _1.CustomizeObjectType;
		long customizeObjectId = _1.CustomizeObjectId;
		m_dcBase._0024eAE(_1, _1);
		long? num = null;
		int num2;
		if (customizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character || customizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			num2 = (int)customizeObjectId;
		}
		else
		{
			num2 = m_compBagBase._0024JhD<InstanceBagItem>(customizeObjectId)?.m_itemId ?? 0;
			num = customizeObjectId;
		}
		m_operateLog.OutputHomeSceneOperateLog(_1, 1, customizeObjectType, num2, num);
	}

	public bool _0024Ebe(HomeSceneCustsomizePosType _1, out int _1)
	{
		_1 = 0;
		if (!Enum.IsDefined(typeof(HomeSceneCustsomizePosType), _1))
		{
			_1 = -33;
			return false;
		}
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Cbe(_1);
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
		_0024EyB(_1);
		return true;
	}

	public void _0024fbe(IEnumerable<int> _1)
	{
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in _0024dbe())
		{
			if (item.Value != null)
			{
				m_dcBase._0024gAE(item.Key, _1: false);
			}
		}
		foreach (int item2 in _1)
		{
			m_dcBase._0024gAE((HomeSceneCustsomizePosType)item2, _1: true);
		}
		if (_0024qmb != null)
		{
			_0024qmb(_1);
		}
	}

	public void _0024Fbe(HomeSceneCustsomizePosType _1)
	{
		if (_0024Cbe(_1) == null)
		{
			_0024HQB("OnGetHomeSceneObjectGift failed, posType={0}", _1);
		}
		else
		{
			m_dcBase._0024gAE(_1, _1: false);
		}
	}

	private void _0024EyB(HomeSceneCustsomizePosType _1)
	{
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = _0024Cbe(_1);
		if (homeSceneCustsomizeObjectInfo == null)
		{
			_0024HQB("PutOffHomeSceneCustomizeObjectImpl failed, posType={0}", _1);
			return;
		}
		m_dcBase._0024EAE(_1);
		long? num = null;
		int num2;
		if (homeSceneCustsomizeObjectInfo.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character || homeSceneCustsomizeObjectInfo.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			num2 = (int)homeSceneCustsomizeObjectInfo.CustomizeObjectId;
		}
		else
		{
			num2 = m_compBagBase._0024JhD<InstanceBagItem>(homeSceneCustsomizeObjectInfo.CustomizeObjectId)?.m_itemId ?? 0;
			num = homeSceneCustsomizeObjectInfo.CustomizeObjectId;
		}
		m_operateLog.OutputHomeSceneOperateLog(_1, 0, homeSceneCustsomizeObjectInfo.CustomizeObjectType, num2, num);
	}

	public IEnumerable<int> _0024gbe()
	{
		foreach (KeyValuePair<int, ConfigDataMusicalSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMusicalSongInfo())
		{
			int key = item.Key;
			if (item.Value.IsFree)
			{
				yield return key;
			}
			else if (m_dcBase._0024HAE().Contains(key))
			{
				yield return key;
			}
		}
	}

	public IEnumerable<int> _0024Gbe()
	{
		foreach (KeyValuePair<int, ConfigDataBgmSongInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBgmSongInfo())
		{
			int key = item.Key;
			if (item.Value.IsFree)
			{
				yield return key;
			}
			else if (m_dcBase._0024JAE().Contains(key))
			{
				yield return key;
			}
		}
	}

	public MusicGameSongInfo _0024hbe(int _1)
	{
		return m_dcBase._0024hAE(_1);
	}

	public void _0024Hbe(MusicGameSongPlayResult _1)
	{
		int songId = _1.SongId;
		int highestScore = m_dcBase._0024hAE(songId).HighestScore;
		m_dcBase._0024GAE(songId, _1.Score);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.HomeMusicGameSongComplete, 1);
		objectGameEvent._0024chb(0, _1);
		m_compEventPipeBase._0024QsD(objectGameEvent);
		int highestScore2 = m_dcBase._0024hAE(songId).HighestScore;
		ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(songId);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bgm: ", songId.ToString());
		dictionary.Add("difficulty", ((int)configDataMusicalSongInfo.Difficulty).ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MusicGame, null, ScoreChangeType.ScoreChangeType_None, _1.Score, 0, highestScore, highestScore2, JsonConvert.SerializeObject(dictionary));
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeMusicGame);
	}

	public int _0024ibe()
	{
		int num = m_dcBase._0024jAE();
		if (num == 0)
		{
			num = _0024fyB();
			if (num != 0)
			{
				m_dcBase._0024IAE(num);
			}
		}
		return num;
	}

	private int _0024fyB()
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

	public bool _0024Ibe(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024Gbe().Contains(_1))
		{
			_1 = 10820;
			return false;
		}
		m_dcBase._0024IAE(_1);
		return true;
	}

	public IEnumerable<RectificationParam> GetRectificationParams()
	{
		List<RectificationParam>  = null;
		foreach (HomeBuilding item in m_dcBase._0024AAE())
		{
			IEnumerable<RectificationParam> rectificationParams = item.GetRectificationParams();
			if (rectificationParams.Count() > 0)
			{
				LogicTools._0024pGb(ref );
				.AddRange(rectificationParams);
			}
		}
		if ( != null)
		{
			return ;
		}
		return ComponentConstDefine.Home.EmptyRectificationParams;
	}

	public void _0024Gge(int _1, int _1, out int _1)
	{
		_1 = 0;
		IHomeBuilding homeBuilding = _0024zAe<IHomeBuilding>((HomeBuildingType)_1);
		if (homeBuilding == null)
		{
			_1 = 10700;
		}
		else if (homeBuilding.GetLevel() < _1)
		{
			_1 = 10708;
		}
	}

	public bool _0024hge(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1) == null)
		{
			_0024HQB("AddUnlockMusicGameSongId failed, songId={0}", _1);
			return false;
		}
		if (!m_dcBase._0024iAE(_1))
		{
			return false;
		}
		_0024gQB("AddUnlockMusicGameSongId success, songId={0}", _1);
		return true;
	}

	public bool _0024Hge(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(_1) == null)
		{
			_0024HQB("AddUnlockBgmSongId failed, songId={0}", _1);
			return false;
		}
		if (!m_dcBase._0024kAE(_1))
		{
			return false;
		}
		_0024gQB("AddUnlockBgmSongId success, songId={0}", _1);
		return true;
	}

	public virtual bool _0024ige(int _1)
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
		return m_dcBase._0024JAE().Contains(_1);
	}

	public void _0024Ige(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(_1) == null)
		{
			_0024HQB("AddUnlockCookingRecipes failed, foodId={0}, config not found", _1);
			return;
		}
		ICookingHomeBuilding cookingHomeBuilding = _0024zAe<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_0024gQB("AddUnlockCookingRecipes failed, building not found");
			return;
		}
		cookingHomeBuilding.AddUnlockFood(_1);
		_0024gQB("AddUnlockCookingRecipes success, foodId={0}", _1);
	}

	private void _0024FyB()
	{
		if (_0024zAe<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool) == null)
		{
			_0024gyB<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool, Array.Empty<object>());
		}
		ICookingHomeBuilding cookingHomeBuilding = _0024zAe<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_0024gyB<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook, Array.Empty<object>());
			cookingHomeBuilding = _0024zAe<ICookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
			_0024xxd(cookingHomeBuilding.GetLevel());
		}
		if (_0024zAe<IRegretHomeBuilding>(HomeBuildingType.HomeBuildingType_Regret) == null)
		{
			_0024gyB<RegretHomeBuilding>(HomeBuildingType.HomeBuildingType_Regret, Array.Empty<object>());
		}
		if (_0024zAe<ISecretsDailySweepHomeBuilding>(HomeBuildingType.HomeBuildingType_SecretsDailySweep) == null)
		{
			_0024gyB<SecretsDailySweepHomeBuilding>(HomeBuildingType.HomeBuildingType_SecretsDailySweep, Array.Empty<object>());
		}
		if (_0024zAe<IDelegateMissionHomeBuilding>(HomeBuildingType.HomeBuildingType_DelegateMission) == null)
		{
			_0024gyB<DelegateMissionHomeBuilding>(HomeBuildingType.HomeBuildingType_DelegateMission, Array.Empty<object>());
		}
		if (_0024zAe<IPrestigeHomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige) == null)
		{
			_0024gyB<PrestigeHomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige, Array.Empty<object>());
		}
		if (_0024zAe<IMountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain) == null)
		{
			_0024gyB<MountainHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain, Array.Empty<object>());
		}
		if (_0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel) == null)
		{
			List<int> list = new List<int>();
			foreach (CharacterInfo item in m_compCharacterBase._0024SmD())
			{
				list.Add(item.CharId);
			}
			_0024gyB<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel, new object[1] { list });
		}
		if (_0024zAe<IStoreHomeBuilding>(HomeBuildingType.HomeBuildingType_Store) == null)
		{
			_0024gyB<StoreHomeBuilding>(HomeBuildingType.HomeBuildingType_Store, Array.Empty<object>());
		}
		if (_0024zAe<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant) == null)
		{
			_0024gyB<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant, Array.Empty<object>());
		}
		if (_0024zAe<IWareHouseHomeBuilding>(HomeBuildingType.HomeBuildingType_WareHouse) == null)
		{
			_0024gyB<WareHouseHomeBuilding>(HomeBuildingType.HomeBuildingType_WareHouse, Array.Empty<object>());
		}
	}

	private void _0024gyB<T>(HomeBuildingType _1, params object[] _1) where T : HomeBuilding, new()
	{
		T val = new T();
		val.InitFromConfig(_1, _1);
		m_dcBase._0024aAE(val);
		_0024gQB("GamePlayerCOmpHomeBase InitBuilding add building, type = {0}", val.GetBuildingType());
	}

	private void _0024GyB()
	{
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			_0024Jge();
			if (gameFunctionType == GameFunctionType.GameFunctionType_HomeAuto)
			{
				_0024jyB();
			}
			_0024HyB();
		};
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			_0024syB();
			_0024iyB();
		};
	}

	private void _0024hyB(GameFunctionType _1)
	{
		_0024Jge();
		if (_1 == GameFunctionType.GameFunctionType_HomeAuto)
		{
			_0024jyB();
		}
		_0024HyB();
	}

	private void _0024HyB()
	{
		if (!m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_Home))
		{
			return;
		}
		foreach (HomeBuilding item in m_dcBase._0024AAE())
		{
			if (item.IsAutoLevelMax() && !item.IsBuildingLevelMax())
			{
				m_dcBase._0024DAE(item.GetId());
			}
		}
	}

	private void _0024iyB()
	{
		CookingHomeBuilding cookingHomeBuilding = _0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding != null)
		{
			_0024gQB("OnHomeDailyCookingDeliciousLimitRefresh cookingBuilding Last Day cook DeliciousCount = {0}, the count will be reset at {1}", cookingHomeBuilding.GetDailyCookingDeliciousCount(), m_compBasicCtxBase._0024NTd());
			cookingHomeBuilding.OnDailyCookingDeliciousLimitRefresh();
		}
	}

	protected virtual void _0024jge()
	{
		_0024syB();
		_0024iyB();
	}

	protected virtual void _0024Jge()
	{
	}

	protected void _0024IyB(IEnumerable<BagItem> _1)
	{
		if (_0024Qmb != null)
		{
			_0024Qmb(_1);
		}
	}

	public void _0024kge(int _1, int _1)
	{
		List<HomeBuilding> list = new List<HomeBuilding>();
		if (_1 == -1)
		{
			list.AddRange(m_dcBase._0024AAE());
		}
		else
		{
			HomeBuilding homeBuilding = _0024ZAe<HomeBuilding>(_1);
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
				m_dcBase._0024cAE(_1);
				m_compEventPipeBase._0024QsD((homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store) ? new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade) : new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
				int level = homeBuilding2.GetLevel();
				if (homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
				{
					_0024xxd(level);
				}
			}
			else if (num > 0 && num2 > 0)
			{
				for (int j = homeBuilding2.GetLevel(); j < num; j++)
				{
					int id = homeBuilding2.GetId();
					m_dcBase._0024cAE(id);
					int level2 = homeBuilding2.GetLevel();
					if (homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Cook)
					{
						_0024xxd(level2);
					}
				}
				m_compEventPipeBase._0024QsD((homeBuilding2.GetBuildingType() == HomeBuildingType.HomeBuildingType_Store) ? new GameEventDefault(GameEventIdDefine.HomeStoreLevelUpgrade) : new GameEventDefault(GameEventIdDefine.HomeBuildingUpgrade));
			}
			else if (num > 0 && num2 < 0)
			{
				homeBuilding2.GmSetLevel(num);
			}
		}
	}

	public void _0024Kge(int _1)
	{
		IHomeBuilding homeBuilding = _0024ZAe<IHomeBuilding>(_1);
		if (homeBuilding != null && !homeBuilding.IsBuildingLevelMax())
		{
			m_dcBase._0024BAE(_1, m_compBasicCtxBase._0024NTd());
		}
	}

	private void _0024jyB()
	{
		if (!_0024mbe() && m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_HomeAuto))
		{
			PlantHomeBuilding plantHomeBuilding = _0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
			TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
			if (plantHomeBuilding.GetLevel() > 0 && travelHomeBuilding.GetLevel() > 0)
			{
				HomeAutoData homeAutoData = new HomeAutoData();
				homeAutoData.IsAuto = false;
				homeAutoData.StartTime = DateTime.MaxValue;
				m_dcBase._0024mAE(homeAutoData);
			}
		}
	}

	private void _0024JyB(int _1)
	{
		IHomeBuilding homeBuilding = _0024ZAe<IHomeBuilding>(_1);
		foreach (HomeBuildingFunctionInfo item in ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(homeBuilding.GetBuildingType(), homeBuilding.GetLevel()))
		{
			if (item.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockAutoFood)
			{
				m_dcBase._0024nAE(item.P1);
			}
		}
	}

	private void _0024kyB()
	{
		foreach (KeyValuePair<int, ConfigDataHomeBuildingLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingLevelInfo())
		{
			foreach (HomeBuildingFunctionInfo function in item.Value.Functions)
			{
				if (function.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_UnlockAutoFood && !m_dcBase._0024NAE().Contains(function.P1))
				{
					int buildingId = item.Value.BuildingId;
					int level = item.Value.Level;
					IHomeBuilding homeBuilding = _0024ZAe<IHomeBuilding>(buildingId);
					if (homeBuilding != null && homeBuilding.GetLevel() >= level)
					{
						m_dcBase._0024nAE(function.P1);
					}
				}
			}
		}
	}

	public bool _0024mbe()
	{
		return m_dcBase._0024LAE() != null;
	}

	public bool _0024jbe(out int _1)
	{
		if (!_0024mbe())
		{
			_1 = 14600;
			return false;
		}
		if (m_dcBase._0024LAE().IsAuto)
		{
			_1 = 14601;
			return false;
		}
		if (!_0024KyB(out _1))
		{
			return false;
		}
		if (_0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelInfos().Any())
		{
			_1 = 14604;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Jbe(out int _1)
	{
		if (!_0024mbe())
		{
			_1 = 14600;
			return false;
		}
		if (!m_dcBase._0024LAE().IsAuto)
		{
			_1 = 14602;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024KyB(out int _1)
	{
		foreach (PlantInfo plant in _0024zAe<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetPlants())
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

	public bool _0024kbe(int _1, List<HomeAutoTravelData> _1, out int _1)
	{
		if (!_0024mbe())
		{
			_1 = 14600;
			return false;
		}
		if (!m_dcBase._0024LAE().IsAuto)
		{
			_1 = 14602;
			return false;
		}
		if (_1 != 0 && !m_dcBase._0024NAE().Contains(_1))
		{
			_1 = 14605;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HomeAutoTravelData item in _1)
		{
			if (!_0024wyB(item.CityId, item.CharacterIds, out _1))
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

	public bool _0024Kbe(out int _1)
	{
		if (!_0024mbe())
		{
			_1 = 14600;
			return false;
		}
		if (!m_dcBase._0024LAE().IsAuto)
		{
			_1 = 14602;
			return false;
		}
		_1 = 0;
		return true;
	}

	public HomeAutoData _0024lbe()
	{
		return m_dcBase._0024LAE();
	}

	protected void _0024lyB()
	{
		HomeAutoData homeAutoData = m_dcBase._0024LAE();
		homeAutoData.IsAuto = false;
		homeAutoData.StartTime = DateTime.MaxValue;
		m_dcBase._0024mAE(homeAutoData);
	}

	protected void _0024LyB(DateTime _1, int _1, List<HomeAutoTravelData> _1)
	{
		HomeAutoData homeAutoData = m_dcBase._0024LAE();
		homeAutoData.StartTime = _1;
		homeAutoData.FoodId = _1;
		homeAutoData.TravelDatas.Clear();
		homeAutoData.TravelDatas.AddRange(_1);
		m_dcBase._0024mAE(homeAutoData);
	}

	protected void _0024myB(DateTime _1)
	{
		m_dcBase._0024MAE(_1);
	}

	public List<int> _0024Lbe()
	{
		return m_dcBase._0024NAE();
	}

	public BagItem _0024MyB()
	{
		HomeAutoData homeAutoData = m_dcBase._0024LAE();
		return _0024nyB(homeAutoData.TravelDatas);
	}

	public BagItem _0024nyB(List<HomeAutoTravelData> _1)
	{
		int num = _0024NyB(_1)?.m_count ?? 0;
		BagItem bagItem = _0024oyB();
		return new BagItem(bagItem.m_type, bagItem.m_itemId, bagItem.m_count - num);
	}

	protected BagItem _0024NyB(List<HomeAutoTravelData> _1)
	{
		int num = _0024PyB();
		BagItem bagItem = null;
		foreach (HomeAutoTravelData item in _1)
		{
			ItemInfo itemInfo = _0024KBe(item.CityId, num, item.CharacterIds).FirstOrDefault();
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

	protected BagItem _0024oyB()
	{
		return _0024OyB(_0024PyB());
	}

	protected BagItem _0024OyB(int _1)
	{
		int level = _0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant).GetLevel();
		int level2 = _0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).GetLevel();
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

	protected int _0024pyB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeAutoFullHours);
	}

	protected int _0024PyB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeAutoProductIntervalTime);
	}

	public void _0024lge(DateTime _1)
	{
		_0024myB(_1);
		HomeAutoData homeAutoData = _0024lbe();
		if (homeAutoData == null)
		{
			return;
		}
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeAutoTravelData travelData in homeAutoData.TravelDatas)
		{
			travelHomeBuilding.GmSetTravelStartTime(travelData.CityId, _1);
		}
	}

	public virtual bool _0024Ube(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024QyB(_1, out _1, 1, _1))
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
		CookingHomeBuilding cookingHomeBuilding = _0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (list.Any() && !cookingHomeBuilding.IsSeasoningsUnlocked(list.Distinct().ToList()))
		{
			_1 = 10738;
			return false;
		}
		return true;
	}

	public virtual void _0024vbe(int _1, int _1, out List<BagItem> _1, List<HomeCookingSeasoningType> _1)
	{
		_0024qyB(_1, out _1, _1, 1, _1: false, _1);
		_0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook).TryUpdateCorrectSelectSeasonings(_1, _1);
	}

	public bool _0024Vbe(int _1, int _1, out int _1)
	{
		CookingHomeBuilding cookingHomeBuilding = _0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (!_0024QyB(_1, out _1, _1))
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

	public void _0024wbe(int _1, int _1, out List<BagItem> _1)
	{
		_0024qyB(_1, out _1, 0, _1, true);
	}

	public int _0024Wbe(int _1)
	{
		return _0024fQB()._0024XpD(RectificationFunctionType.AddFoodConversionQuantity, _1);
	}

	public void _0024Lge(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1) != null)
		{
			_0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook)?.AddFoodKnack(_1, _1);
		}
	}

	public void _0024mge(int _1, bool _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFoodInfo(_1) != null)
		{
			_0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook)?.SetUnlockedDeliciousStatus(_1, _1);
		}
	}

	private void _0024qyB(int _1, out List<BagItem> _1, int _1 = 0, int _1 = 1, bool _1 = false, List<HomeCookingSeasoningType> _1 = null)
	{
		CookingHomeBuilding cookingHomeBuilding = _0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		int baseFoodId = cookingHomeBuilding.GetBaseFoodId(_1);
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(baseFoodId);
		int solidFoodId = configDataFoodInfo.SolidFoodId;
		int num = (_1 ? configDataFoodInfo.NormalEnergyVal : cookingHomeBuilding.GetEnergyByChangeKnackVal(baseFoodId, _1));
		num += _0024fQB()._0024XpD(RectificationFunctionType.AddFoodConversionQuantity, baseFoodId);
		num *= _1;
		int resultFoodIdByMaterialFoodIdAndSeasonings = cookingHomeBuilding.GetResultFoodIdByMaterialFoodIdAndSeasonings(_1, _1);
		_0024Mge(resultFoodIdByMaterialFoodIdAndSeasonings, _1, solidFoodId, num, out _1);
		bool flag = cookingHomeBuilding.IsDeliciousFood(resultFoodIdByMaterialFoodIdAndSeasonings);
		if (flag && cookingHomeBuilding.CanCookDeliciousFood(_1))
		{
			cookingHomeBuilding.SetDailyCookingDeliciousCount(cookingHomeBuilding.DailyCookingDeliciousCount + _1);
		}
		bool flag2 = !cookingHomeBuilding.IsPreciousUnlockedDelicious(baseFoodId) & flag;
		if (flag2)
		{
			_0024gQB("new Unlock Delicious foodId = {0}", baseFoodId);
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
		_0024gQB("CompletedCooking add foodId={0} foodKnack addValue={1} resultFoodId={2}", _1, _1, resultFoodIdByMaterialFoodIdAndSeasonings);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = 0; i < _1; i++)
		{
			list.AddRange(configDataFoodInfo.Materials);
		}
		m_compBagBase._0024PhD(list, GameFunctionType.GameFunctionType_HomeCooking);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomeCookingComplete)
		{
			m_p1 = baseFoodId,
			m_p2 = _1,
			m_p3 = num,
			m_p4 = _1,
			m_p5 = (flag2 ? 1 : 0),
			m_p6 = (flag3 ? 1 : 0)
		};
		m_compEventPipeBase._0024QsD(gameEventDefault);
		int foodKnackCount = cookingHomeBuilding.GetFoodKnackCount(baseFoodId);
		m_operateLog.OutputHomeCookingOperateLog(cookingHomeBuilding.GetId(), cookingHomeBuilding.GetLevel(), _1, num, foodKnackCount - _1, _1, flag2);
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeCooking);
	}

	private bool _0024QyB(int _1, out int _1, int _1 = 1, int _1 = 0)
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
		CookingHomeBuilding cookingHomeBuilding = _0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding == null)
		{
			_1 = 10700;
			return false;
		}
		if (_1 <= 0 || _1 > _0024ryB())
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
		if (!m_compBagBase._0024ShD(list))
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

	private int _0024ryB()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CookingFoodCountLimit);
	}

	protected virtual void _0024Mge(int _1, int _1, int _1, int _1, out List<BagItem> _1)
	{
		_1 = null;
	}

	protected virtual void _0024xxd(int _1)
	{
	}

	protected bool _0024RyB()
	{
		foreach (HomeTravelCharacterInfo characterInfo in _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos())
		{
			if (characterInfo.DailyMission != 0)
			{
				return true;
			}
		}
		return false;
	}

	protected void _0024syB()
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeTravelCharacterInfo characterInfo in travelHomeBuilding.GetCharacterInfos())
		{
			travelHomeBuilding.UpdateCharacterDailyReceivedGiftCount(characterInfo.CharacterId, 0);
		}
	}

	public bool _0024Mbe(int _1, out int _1)
	{
		if (_0024tyB())
		{
			_1 = 10881;
			return false;
		}
		HomeTravelCharacterInfo characterInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			_1 = 3200;
			return false;
		}
		_0024gQB("HomeRecoverItem characterId={0} missionId={1}", _1, characterInfo.DailyMission);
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
		if (!m_compBagBase._0024WhD(itemType, p, p2))
		{
			_1 = 3002;
			return false;
		}
		string text = $"RecoverItem:{p}_{p2}";
		m_compBagBase._0024MhD(itemType, p, p2, GameFunctionType.GameFunctionType_HomeReputation, text);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.RecoverItem, _1, p, p2);
		m_compEventPipeBase._0024QsD(gameEventDefault);
		_1 = 0;
		return true;
	}

	public int _0024nbe()
	{
		int num = 0;
		foreach (HomeTravelCharacterInfo characterInfo in _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos())
		{
			if (characterInfo.DailyMission == 0)
			{
				continue;
			}
			IStaticActor staticActor = m_compCharacterBase._0024qmD(characterInfo.CharacterId);
			if (staticActor != null)
			{
				ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024kKd(characterInfo.DailyMission);
				if (iLBStaticActorProcessingAchievement != null && iLBStaticActorProcessingAchievement._0024EKd() && iLBStaticActorProcessingAchievement._0024fKd())
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024Nbe(int _1, int _1, bool _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo != null)
		{
			staticActor._0024oKd(configDataHomeCharacterDailyMissionInfo.ID);
		}
		if (ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(_1) == null)
		{
			return false;
		}
		travelHomeBuilding.UpdateCharacterDailyMission(_1, _1);
		staticActor._0024oKd(_1);
		staticActor._0024MKd(_1);
		if (_1)
		{
			staticActor._0024lKd(_1);
		}
		return true;
	}

	public int _0024obe(int _1)
	{
		return _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1)?.DailyReceivedGiftCount ?? 0;
	}

	public int _0024pbe()
	{
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeGiveGiftCountLimit);
		int num2 = m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_HomeDailyGiftMaxTimes);
		if (num2 > 0)
		{
			num += num2;
		}
		return num;
	}

	public bool _0024Obe(int _1, BagItem _1, out int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
		if (!m_compBagBase._0024WhD(_1.m_type, _1.m_itemId, _1.m_count))
		{
			_1 = 3002;
			return false;
		}
		int num = _0024pbe();
		if (_0024obe(_1) + _1.m_count > num)
		{
			_1 = 10883;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024Pbe(int _1, BagItem _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		if (characterInfo != null && ConfigDataLoader.Instance.GetConfigDataHomeGiftInfo(_1.m_itemId) != null)
		{
			int level = characterInfo.Level;
			int exp = characterInfo.Exp;
			m_compBagBase._0024phD(_1, GameFunctionType.GameFunctionType_HomeReputation, _1.ToString());
			travelHomeBuilding.GiveGift(_1, _1.m_itemId, _1.m_count);
			int num = _0024SyB(_1, _1);
			_0024cYB(_1, num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.GiveGift, _1, _1.m_itemId, _1.m_count);
			m_compEventPipeBase._0024QsD(gameEventDefault);
			m_operateLog.OutputHomeReputationOperateLog(_1, 1, _1.m_itemId.ToString(), level, characterInfo.Level, exp, characterInfo.Exp);
		}
	}

	public int _0024qbe(int _1, BagItem _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
		int num3 = _0024SyB(_1, _1);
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

	public bool _0024Qbe(int _1, out int _1)
	{
		HomeTravelCharacterInfo characterInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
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

	public void _0024rbe(int _1, int _1)
	{
		_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveCharacterLevelReward(_1, _1);
	}

	protected int _0024SyB(int _1, BagItem _1)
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

	protected bool _0024tyB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeDailyMissionCountLimit);
		return _0024nbe() >= configDataConfigableConstInt;
	}

	protected void _0024TyB(int _1, int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomeDailyMissionCompleted, _1, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public bool _0024Rbe(int _1, out int _1)
	{
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(_1);
		if (configDataFlowerPoolNodeInfo == null)
		{
			_1 = 3101;
			return false;
		}
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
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
		if (!m_compConditionBase._0024aPD(configDataFlowerPoolNodeInfo.ConditionInfos, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024ShD(configDataFlowerPoolNodeInfo.Materials))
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

	public void _0024sbe(int _1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(_1);
		DateTime dateTime = m_compBasicCtxBase._0024NTd().AddSeconds(configDataFlowerPoolNodeInfo.NeedTime);
		flowerPoolHomeBuilding.UnlockFlowerPoolNodeStart(_1, dateTime);
		_0024gQB("FlowerPoolUnlockNode start, unlockId={0}, endTime={1}", _1, dateTime);
		m_compBagBase._0024PhD(configDataFlowerPoolNodeInfo.Materials, GameFunctionType.GameFunctionType_HomeFlowerPool);
		m_operateLog.OutputHomeFlowerPoolOperateLog(flowerPoolHomeBuilding.GetId(), flowerPoolHomeBuilding.GetLevel(), _1, 1, flowerPoolHomeBuilding.ProcessingUnlockNodeEndTime.Ticks);
	}

	public void _0024Sbe(int _1)
	{
		_0024gQB("FlowerPoolUnlockNode end, unlockId={0}", _1);
		m_operateLog.OutputHomeFlowerPoolOperateLog(m_flowerBuilding.GetId(), m_flowerBuilding.GetLevel(), _1, 2, m_flowerBuilding.ProcessingUnlockNodeEndTime.Ticks);
		m_flowerBuilding.UnlockFlowerPoolNodeEnd();
		_0024uyB(_1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, _1));
	}

	public bool _0024tbe(int _1, out int _1)
	{
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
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

	public void _0024Tbe(out List<BagItem> _1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<FlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		int processingUnlockNode = flowerPoolHomeBuilding.GetProcessingUnlockNode();
		ConfigDataFlowerPoolNodeInfo configDataFlowerPoolNodeInfo = ConfigDataLoader.Instance.GetConfigDataFlowerPoolNodeInfo(processingUnlockNode);
		_0024pge(configDataFlowerPoolNodeInfo, out _1);
		_0024gQB("FlowerPoolCancelUnlockNode, nodeId={0} cancel unlock", processingUnlockNode);
		m_operateLog.OutputHomeFlowerPoolOperateLog(flowerPoolHomeBuilding.GetId(), flowerPoolHomeBuilding.GetLevel(), processingUnlockNode, 3, flowerPoolHomeBuilding.ProcessingUnlockNodeEndTime.Ticks);
		flowerPoolHomeBuilding.CancelUnlockingFlowerPoolNode();
	}

	public IEnumerable<int> _0024ube()
	{
		List<int> list = new List<int>();
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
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
			if (!flowerPoolHomeBuilding.IsNodeUnlocked(item.Value.ID) && m_compConditionBase._0024aPD(item.Value.ConditionInfos, out var _))
			{
				list.Add(item.Value.ID);
			}
		}
		return list;
	}

	public void _0024nge(int _1, bool _1)
	{
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding == null)
		{
			return;
		}
		int id = flowerPoolHomeBuilding.GetId();
		if (_1 == -1)
		{
			foreach (KeyValuePair<int, ConfigDataFlowerPoolNodeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo())
			{
				m_dcBase._0024dAE(id, item.Key, _1);
				if (_1)
				{
					m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, item.Key));
				}
			}
			return;
		}
		m_dcBase._0024dAE(flowerPoolHomeBuilding.GetId(), _1, _1);
		if (_1)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeFlowerPoolNodeUnlock, _1));
		}
	}

	public bool _0024Nge(int _1, out int _1)
	{
		if (!m_flowerBuilding.IsNodeUnlocked(_1))
		{
			_1 = 10723;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024oge(Action<int> _1)
	{
		EventOnFlowerPoolNodeUnlockCompleted += _1;
	}

	public void _0024Oge(Action<int> _1)
	{
		EventOnFlowerPoolNodeUnlockCompleted -= _1;
	}

	private void _0024uyB(int _1)
	{
		if (_0024rmb != null)
		{
			_0024rmb(_1);
		}
	}

	protected virtual void _0024pge(ConfigDataFlowerPoolNodeInfo _1, out List<BagItem> _1)
	{
		_1 = null;
	}

	public void _0024xbe(List<PlantInfo> _1)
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
			IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(item2.Key);
			if (plantHomeBuilding == null)
			{
				_0024HQB("GamePlayerCompHomeBase.UpdatePlantInfos plant building not find. buildingId={0}", item2.Key);
			}
			else
			{
				plantHomeBuilding.InitPlantsData(item2.Value);
			}
		}
	}

	public bool _0024Xbe(int _1, int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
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
			if (!_0024EBe().Contains(_1))
			{
				_1 = 10743;
				return false;
			}
		}
		else if (!m_compBagBase._0024WhD(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID, 1))
		{
			_1 = 10746;
			return false;
		}
		HomeAutoData homeAutoData = _0024lbe();
		if (homeAutoData != null && homeAutoData.IsAuto && configDataHomeSeedInfo.IsMutexWithAuto)
		{
			_1 = 14603;
			return false;
		}
		_1 = 0;
		return true;
	}

	public DateTime _0024ybe(int _1, DateTime _1)
	{
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
		return _1.AddSeconds(configDataHomeSeedInfo.CompleteTime);
	}

	public PlantInfo _0024Ybe(int _1, int _1, int _1, DateTime _1, DateTime _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			return null;
		}
		ConfigDataHomeSeedInfo configDataHomeSeedInfo = ConfigDataLoader.Instance.GetConfigDataHomeSeedInfo(_1);
		if (configDataHomeSeedInfo.SeedItemID != 0)
		{
			m_compBagBase._0024MhD(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID, 1, GameFunctionType.GameFunctionType_HomePlant, _1.ToString());
		}
		PlantInfo plantInfo = new PlantInfo(plantHomeBuilding.GetConfig().ID, _1, _1, _1, _1);
		plantHomeBuilding.AddPlantInfo(plantInfo);
		int level = plantHomeBuilding.GetLevel();
		m_operateLog.OutputHomeBuildFarmOperateLog(_1, level, _1, _1, 1, _1.Ticks.ToString());
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeFarm);
		return plantInfo;
	}

	public bool _0024zbe(int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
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
		if (!plant.IsRipe(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 10745;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024Zbe(int _1, int _1)
	{
		PlantHomeBuilding plantHomeBuilding = _0024ZAe<PlantHomeBuilding>(_1);
		if (plantHomeBuilding != null)
		{
			PlantInfo plant = plantHomeBuilding.GetPlant(_1);
			if (plant != null)
			{
				plantHomeBuilding.RemovePlant(_1);
				plantHomeBuilding.RemoveSeedEvent(_1);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomePlantComplete, plant.SeedId);
				m_compEventPipeBase._0024QsD(gameEventDefault);
				int level = plantHomeBuilding.GetLevel();
				m_operateLog.OutputHomeBuildFarmOperateLog(_1, level, _1, plant.SeedId, 2, plant.GetRipenTime().Ticks.ToString());
			}
		}
	}

	public bool _0024aBe(int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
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

	public void _0024ABe(int _1, int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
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

	public List<ItemInfo> _0024bBe(int _1, int _1)
	{
		PlantHomeBuilding plantHomeBuilding = _0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			return new List<ItemInfo>();
		}
		List<ItemInfo> list = _0024Pge(_1);
		int num = _0024fQB()._0024XpD(RectificationFunctionType.AddPlantProductionQuantity, _1);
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

	public bool _0024BBe(int _1, int _1, out int _1)
	{
		IPlantHomeBuilding plantHomeBuilding = _0024zAe<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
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
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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

	public void _0024cBe(int _1, int _1)
	{
		_0024zAe<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant)?.SetSeedEventComplete(_1, _1);
	}

	public List<int> _0024CBe()
	{
		_0024zAe<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		List<int> list = _0024EBe();
		foreach (KeyValuePair<int, ConfigDataHomeSeedInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeSeedInfo())
		{
			if (item.Value.SeedItemID != 0)
			{
				BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_HomeSeed, item.Value.SeedItemID);
				if (bagItem != null && bagItem.m_count > 0)
				{
					list.Add(item.Key);
				}
			}
		}
		return list;
	}

	public List<int> _0024dBe(int _1)
	{
		List<int> list = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
		if (plantHomeBuilding == null)
		{
			return list;
		}
		for (int i = 0; i < plantHomeBuilding.GetUnlockLandCount(); i++)
		{
			if (_0024zbe(_1, i, out var _))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public bool _0024DBe()
	{
		return _0024fQB()._0024XpD(RectificationFunctionType.UnlockOneClickGainPlant) != 0;
	}

	public bool _0024eBe()
	{
		return _0024fQB()._0024XpD(RectificationFunctionType.UnlockOneClickPlant) != 0;
	}

	public List<int> _0024EBe()
	{
		List<int> list = new List<int>();
		IFlowerPoolHomeBuilding flowerPoolHomeBuilding = _0024zAe<IFlowerPoolHomeBuilding>(HomeBuildingType.HomeBuildingType_FlowerPool);
		if (flowerPoolHomeBuilding != null)
		{
			list.AddRange(flowerPoolHomeBuilding.GetUnlockedPlantSeedIds());
		}
		PlantHomeBuilding plantHomeBuilding = _0024zAe<PlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding != null)
		{
			list.AddRange(plantHomeBuilding.GetUnlockSeedIds());
		}
		return list;
	}

	public bool _0024fBe(int _1, int _1, out int _1, out List<int> _1)
	{
		_1 = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024ZAe<IPlantHomeBuilding>(_1);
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
		HomeAutoData homeAutoData = _0024lbe();
		if (homeAutoData != null && homeAutoData.IsAuto && configDataHomeSeedInfo.IsMutexWithAuto)
		{
			_1 = 14603;
			return false;
		}
		int num = 0;
		if (configDataHomeSeedInfo.SeedItemID == 0)
		{
			if (!_0024EBe().Contains(_1))
			{
				_1 = 10743;
				return false;
			}
			num = plantHomeBuilding.GetUnlockLandCount();
		}
		else
		{
			BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_HomeSeed, configDataHomeSeedInfo.SeedItemID);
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

	public bool _0024FBe(out int _1, out List<int> _1, out List<int> _1)
	{
		_1 = 0;
		_1 = new List<int>();
		_1 = new List<int>();
		IPlantHomeBuilding plantHomeBuilding = _0024zAe<IPlantHomeBuilding>(HomeBuildingType.HomeBuildingType_Plant);
		if (plantHomeBuilding == null)
		{
			return false;
		}
		_1 = plantHomeBuilding.GetId();
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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

	protected virtual List<ItemInfo> _0024Pge(int _1)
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

	public void _0024UyB()
	{
		ITravelHomeBuilding travelHomeBuilding = _0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (CharacterInfo item in m_compCharacterBase._0024SmD())
		{
			list.Add(item.CharId);
		}
		travelHomeBuilding.InitAdditionData(list);
	}

	private void _0024vyB()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (HomeTravelInfo travelInfo in _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelInfos())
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
					_0024qge(travelInfo, homeTravelEventTextProcess);
					if (travelInfo.IsAllEventTextProcessEnd())
					{
						_0024Qge(travelInfo.CityId);
					}
				}
			}
		}
	}

	protected bool _0024VyB(int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!_0024WyB(_1))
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
		if (!_0024xyB(_1))
		{
			_1 = 10842;
			return false;
		}
		if (_1.Count > _0024MBe(_1))
		{
			_1 = 10855;
			return false;
		}
		if (travelHomeBuilding.GetCurrTravelCharacterCount() + _1.Count > _0024lBe())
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

	public bool _0024gBe(int _1, List<int> _1, List<int> _1, out int _1)
	{
		if (!_0024VyB(_1, _1, out _1))
		{
			return false;
		}
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<ItemInfo> list;
		if (_0024nBe())
		{
			int num = travelHomeBuilding.GetTravelCount() + 1;
			list = _0024YyB(num);
		}
		else
		{
			list = _0024KBe(_1, _0024kBe(_1, _1), _1);
		}
		if (!m_compBagBase._0024ShD(list))
		{
			_1 = 10844;
			return false;
		}
		int num2 = _0024oBe(_1);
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
		if (!m_compBagBase._0024ShD(BagItemHelper._0024pLB(list2)))
		{
			_1 = 10858;
			return false;
		}
		HomeAutoData homeAutoData = _0024lbe();
		if (homeAutoData != null && homeAutoData.IsAuto)
		{
			_1 = 14604;
			return false;
		}
		return true;
	}

	public bool _0024wyB(int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		if (_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel) == null)
		{
			_1 = int.MinValue;
			return false;
		}
		if (!_0024WyB(_1))
		{
			_1 = 10840;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 1088;
			return false;
		}
		if (!_0024xyB(_1))
		{
			_1 = 10842;
			return false;
		}
		if (_1.Count > _0024MBe(_1))
		{
			_1 = 10855;
			return false;
		}
		return true;
	}

	public bool _0024GBe(int _1, out int _1)
	{
		_1 = 0;
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
		if (!travelInfo.IsTravelComplete(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 10846;
			return false;
		}
		return true;
	}

	public bool _0024hBe(int _1, out int _1)
	{
		_1 = 0;
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public void _0024HBe(HomeTravelInfo _1, bool _1)
	{
		if (_1)
		{
			List<ItemInfo> list = null;
			if (_1.CustomId != 0)
			{
				list = _0024YyB(_1.CustomId);
			}
			else
			{
				int num = (int)(_1.EndTime - _1.StartTime).TotalSeconds;
				list = _0024KBe(_1.CityId, num, _1.CharacterIds);
			}
			m_compBagBase._0024PhD(list, GameFunctionType.GameFunctionType_HomeTravel, _1.CityId.ToString());
			if (_1.FoodIds.Count > 0)
			{
				foreach (int foodId in _1.FoodIds)
				{
					m_compBagBase._0024MhD(ItemType.ItemType_HomeFood, foodId, 1, GameFunctionType.GameFunctionType_HomeTravel, _1.CityId.ToString());
				}
			}
		}
		_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).AddTravelInfo(_1);
		EnumableGameEvent enumableGameEvent = new EnumableGameEvent(GameEventIdDefine.HomeTravelStart, _1.CityId, 0, 0, 0, 0, 0, _1.CharacterIds);
		m_compEventPipeBase._0024QsD(enumableGameEvent);
		_0024DYB(_1, 1);
		m_operateLog.OutputWebActivityOperateLog("home", WebActivityEventId.WebActivityEventId_HomeTour);
	}

	public bool _0024iBe(int _1, out int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public void _0024IBe(int _1)
	{
		_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveNoteReward(_1);
	}

	public bool _0024jBe(int _1, out int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public void _0024JBe(int _1)
	{
		_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).ReceiveAchievementReward(_1);
	}

	public int _0024lBe()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeTravelMaxCount) + _0024fQB()._0024XpD(RectificationFunctionType.AddTravelCharacterQuantity);
	}

	public List<ItemInfo> _0024LBe(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		if (_1.CustomId != 0)
		{
			return _0024bYB(_1);
		}
		return _0024AYB(_1, _1, _1);
	}

	public double _0024mBe(int _1, List<int> _1, List<int> _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
		double num4 = (double)_0024fQB()._0024XpD(RectificationFunctionType.AddTravelResourcesQuantity, _1) / 10000.0;
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		if (_1 != null && _1.Count > 0)
		{
			_0024NBe(_1, out _2, out _3, out _4);
		}
		double num5 = (double)_4 / 100.0;
		return 1.0 + num3 + num4 + num5;
	}

	public bool _0024nBe()
	{
		int num = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetTravelCount() + 1;
		foreach (KeyValuePair<int, ConfigDataHomeTravelFirstCustomInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFirstCustomInfo())
		{
			if (item.Key == num)
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024NBe(List<int> _1, out int _1, out int _1, out int _1)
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

	public int _0024oBe(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public IEnumerable<HomeTravelCharacterInfo> _0024OBe()
	{
		return _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfos();
	}

	public bool _0024WyB(int _1)
	{
		ConfigDataHomeTravelCityInfo configDataHomeTravelCityInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(_1);
		if (configDataHomeTravelCityInfo == null)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024aPD(configDataHomeTravelCityInfo.Conditions, out _2);
	}

	public int _0024MBe(int _1)
	{
		HomeTravelCityInfo cityInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1);
		if (cityInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, cityInfo.Level)?.DalegateCountLimit ?? 0;
	}

	public bool _0024xyB(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		foreach (int item in _1)
		{
			if (m_compCharacterBase._0024omD(item) == null)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024XyB(bool _1, int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(_1);
		if (travelInfo != null)
		{
			travelHomeBuilding.RemoveTravelInfo(travelInfo);
			travelHomeBuilding.AddCityExp(_1, _1);
			_0024BYB(travelInfo.CharacterIds, _1);
			if (_1 != null)
			{
				travelHomeBuilding.AddTravelHistoryInfo(_1);
			}
			if (_1)
			{
				m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeTravelEnd, travelInfo.CityId));
			}
		}
	}

	public int _0024kBe(List<int> _1, List<int> _1)
	{
		if (_1.Count == 0)
		{
			return 0;
		}
		if (_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1.get_Item(0)) == null)
		{
			return 0;
		}
		double num = _0024yyB(_1.get_Item(0), 0);
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		if (_1 != null && _1.Count > 0)
		{
			_0024NBe(_1, out _2, out _3, out _4);
		}
		return (int)Math.Floor(num + (double)_2);
	}

	private double _0024yyB(int _1, int _1)
	{
		if (_1 == 0 || _1 < 0 || _1 > 2)
		{
			return 0.0;
		}
		HomeTravelCharacterInfo characterInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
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

	public List<ItemInfo> _0024KBe(int _1, int _1, List<int> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public List<ItemInfo> _0024YyB(int _1)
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

	protected int _0024zyB(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		if (_1.CustomId != 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(_1.CustomId)?.CityExp ?? 0;
		}
		DateTime dateTime = (_1 ? _1.EndTime : _1);
		HomeTravelCityInfo cityInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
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

	protected int _0024ZyB(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		if (_1.CustomId != 0)
		{
			return ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(_1.CustomId)?.CharacterExp ?? 0;
		}
		DateTime dateTime = (_1 ? _1.EndTime : _1);
		HomeTravelCityInfo cityInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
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
		double num2 = (double)_0024fQB()._0024XpD(RectificationFunctionType.AddTravelCharacterExpQuantity) / 10000.0;
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		if (_1.FoodIds.Count > 0)
		{
			_0024NBe(_1.FoodIds, out _2, out _3, out _4);
		}
		double num3 = (double)_3 / 100.0;
		return (int)Math.Floor(num * (1.0 + num2 + num3));
	}

	protected void _0024aYB(int _1, int _1, int _1, DateTime _1)
	{
		_0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).CompleteAchievement(_1, _1, _1, _1);
	}

	public List<ItemInfo> _0024AYB(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (_1 == null)
		{
			return list;
		}
		DateTime dateTime = (_1 ? _1.EndTime : _1);
		double num = _0024mBe(_1.CityId, _1.CharacterIds, _1.FoodIds);
		HomeTravelCityInfo cityInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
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

	public List<ItemInfo> _0024bYB(HomeTravelInfo _1)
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

	protected void _0024BYB(IEnumerable<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			_0024cYB(item, _1);
		}
	}

	protected void _0024cYB(int _1, int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo characterInfo = travelHomeBuilding.GetCharacterInfo(_1);
		int level = characterInfo.Level;
		travelHomeBuilding.AddCharactersExp(_1, _1);
		int level2 = characterInfo.Level;
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HomeCharacterAddExp, _1, _1, level, level2);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	protected virtual void _0024qge(HomeTravelInfo _1, HomeTravelEventTextProcess _1)
	{
		_0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).SetEventTextComplete(_1.CityId, _1.TextId);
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
			_0024aYB(_1.CityId, num, _1.CharacterIds.get_Item(0), _1.EndTime);
		}
		_0024CYB(_1);
	}

	protected virtual void _0024Qge(int _1)
	{
	}

	protected virtual void _0024rge(int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		HomeTravelCharacterInfo homeTravelCharacterInfo = HomeTravelCharacterInfo.CreateDefault(_1);
		travelHomeBuilding.AddCharacter(homeTravelCharacterInfo);
	}

	protected void _0024CYB(HomeTravelEventTextProcess _1)
	{
		if (_0024Rmb != null)
		{
			_0024Rmb(_1);
		}
	}

	protected void _0024dYB(int _1)
	{
		if (_0024smb != null)
		{
			_0024smb(_1);
		}
	}

	protected void _0024DYB(HomeTravelInfo _1, int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
		int num3 = _0024fQB()._0024XpD(RectificationFunctionType.AddTravelResourcesQuantity, _1.CityId);
		int num4 = _0024fQB()._0024XpD(RectificationFunctionType.AddTravelCharacterSpecialResourcesQuantity);
		int num5 = _0024fQB()._0024XpD(RectificationFunctionType.AddTravelCharacterExpQuantity);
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

	public void _0024Rge(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public void _0024sge(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public void _0024Sge(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
			_0024cYB(item.CharacterId, _1);
		}
	}

	public void _0024tge(int _1, int _1)
	{
		ITravelHomeBuilding travelHomeBuilding = _0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public void _0024Tge(int _1, int _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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
