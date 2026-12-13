using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompBagBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompBagBase, IGamePlayerBagBase, IGamePlayerComp
{
	protected DateTime m_checkTitleLastTime = DateTime.MinValue;

	public static int s_checkTitlePeriodSeconds = 60;

	[CompilerGenerated]
	private Action<int> _0024RHb;

	protected IBagDataContainerBase m_dcBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompComposeBase m_compComposeBase;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompSummaryBase m_compSummaryBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompSoulPlanBase m_compSoulPlanBase;

	protected BagItemEventManager m_itemEventManager;

	protected SuhunAutoPutHelper m_suhunAutoPutHelper = new SuhunAutoPutHelper();

	private const int _0024sHb = 100;

	public event Action<int> EventOnPlayerTitleTimeout
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024RHb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RHb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024RHb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RHb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "Bag";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_itemEventManager = new BagItemEventManager();
		m_dcBase = _0024fQB()._0024wPd();
		m_compCharacterBase = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compComposeBase = _0024fQB()._0024ypD<IGamePlayerCompComposeBase>("Compose");
		m_compSummaryBase = _0024fQB()._0024ypD<IGamePlayerCompSummaryBase>("Summary");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compSoulPlanBase = _0024fQB()._0024ypD<IGamePlayerCompSoulPlanBase>("SoulPlan");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compCharacterBase = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024xLB();
		_0024EmB();
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		if (m_compBasicBase._0024NTd() >= m_checkTitleLastTime.AddSeconds(s_checkTitlePeriodSeconds))
		{
			_0024xLB();
			_0024EmB();
			m_checkTitleLastTime = m_compBasicBase._0024NTd();
		}
	}

	public T _0024jhD<T>(ItemType _1, int _1) where T : BagItem
	{
		return m_dcBase._0024ite<T>(_1, _1);
	}

	public T _0024JhD<T>(long _1) where T : BagItem
	{
		return m_dcBase._0024Ite<T>(_1);
	}

	public IEnumerable<T> _0024khD<T>(ItemType _1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024Hte<T>(_1))
		{
			list.Add(item);
		}
		return list;
	}

	public IEnumerable<T> _0024KhD<T>(ItemType _1, int _1) where T : BagItem
	{
		List<T> list = new List<T>();
		if (BagItemHelper._0024OLB(_1))
		{
			foreach (T item in m_dcBase._0024jte<T>())
			{
				if (item.m_type == _1 && item.m_itemId == _1)
				{
					list.Add(item);
				}
			}
			return list;
		}
		T val = _0024jhD<T>(_1, _1);
		if (val != null)
		{
			list.Add(val);
		}
		return list;
	}

	public IEnumerable<T> _0024lhD<T>() where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024jte<T>())
		{
			list.Add(item);
		}
		return list;
	}

	public IEnumerable<T> _0024LhD<T>(ItemFunType _1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024jte<T>())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
			if (configDataItemInfo != null && configDataItemInfo.FunType == _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024mhD(ItemType _1, int _1, int _1, GameFunctionType _1, string _1 = null)
	{
		if (BagItemHelper._0024OLB(_1))
		{
			_0024HQB("实例化物品请使用AddItem(InstanceId)添加");
			return;
		}
		_0024wLB(_1, _1, _1);
		m_operateLog.OutputItemOperateLog(_1, _1, _1, _1, _1);
	}

	public void _0024MhD(ItemType _1, int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		if (_0024vLB(_1))
		{
			long num = BagItem._0024vDb(_1, _1);
			_0024ohD(num, _1, _1, _1, _1);
		}
		else if (_1 == ItemType.ItemType_Currency)
		{
			m_compBasicBase._0024eID((CurrencyType)_1, -_1, _1, _1);
		}
	}

	public void _0024nhD(long _1, GameFunctionType _1, string _1 = null)
	{
		BagItem bagItem = _0024JhD<BagItem>(_1);
		if (bagItem != null)
		{
			_0024ohD(_1, bagItem.m_count, _1, _1);
		}
	}

	public void _0024NhD(BagItem _1, GameFunctionType _1, string _1 = null, Dictionary<string, object> _1 = null)
	{
		if (_1 != null)
		{
			_0024WLB(_1);
			string text = null;
			if (_1 is InstanceBagItem instanceBagItem)
			{
				text = instanceBagItem._0024Dhd(_1);
			}
			m_operateLog.OutputItemOperateLog(_1.m_type, _1.m_itemId, _1.m_count, _1, _1, text);
		}
	}

	public void _0024ohD(long _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		BagItem bagItem = _0024JhD<BagItem>(_1);
		if (bagItem == null)
		{
			return;
		}
		if (_0024XHD(_1))
		{
			int num = _0024yHD(_1);
			if (!m_compCharacterBase._0024lND(num, _1, out var _2))
			{
				_0024hQB("take down soul from character Result:{0} charId:{1} soulInstanceId:{2}", _2, num, _1);
				return;
			}
		}
		else
		{
			int num2 = _0024aHD(_1);
			if (num2 > 0)
			{
				InstanceBagItem instanceBagItem = _0024JhD<InstanceBagItem>(_1);
				if (instanceBagItem != null)
				{
					ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
					if (configDataEnchantmentScrollInfo != null)
					{
						if (!m_compCharacterBase._0024YMD(num2, configDataEnchantmentScrollInfo.Equip, out var _3))
						{
							_0024hQB("TakeDownJewelry scroll from character Result:{0} charId:{1} scrollInstanceId:{2}", _3, num2, _1);
							return;
						}
						m_compCharacterBase._0024zMD(num2, configDataEnchantmentScrollInfo.Equip);
						_0024gQB("TakeDownJewelry scroll from character charId:{0} scrollInstanceId:{1}", num2, _1);
					}
				}
			}
		}
		m_dcBase._0024Kte(_1, _1);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ItemRemove, 3);
		objectGameEvent._0024chb(0, bagItem.m_itemId);
		objectGameEvent._0024chb(1, _1);
		objectGameEvent._0024chb(2, _1);
		m_compPipeBase._0024QsD(objectGameEvent);
		string text = null;
		if (bagItem is InstanceBagItem)
		{
			text = (bagItem as InstanceBagItem)._0024Dhd();
		}
		if (text == null && _1 != null)
		{
			text = _1;
		}
		m_operateLog.OutputItemOperateLog(bagItem.m_type, bagItem.m_itemId, -_1, _1, _1, text);
		m_operateLog.OutputWebActivityRemoveItem(bagItem.m_type, bagItem.m_itemId, Math.Abs(_1).ToString());
	}

	public void _0024OhD(ItemInfo _1, GameFunctionType _1, string _1 = null)
	{
		if (_1 != null)
		{
			_0024MhD(_1.ItemType, _1.ItemId, _1.Count, _1, _1);
		}
	}

	public void _0024phD(BagItem _1, GameFunctionType _1, string _1 = null)
	{
		if (_1 != null)
		{
			_0024ohD(_1.InstanceId, _1.m_count, _1, _1);
		}
	}

	public void _0024PhD(IEnumerable<ItemInfo> _1, GameFunctionType _1, string _1 = null)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (ItemInfo item in _1)
		{
			_0024MhD(item.ItemType, item.ItemId, item.Count, _1, _1);
		}
	}

	public void _0024PhD(IEnumerable<long> _1, GameFunctionType _1, string _1 = null)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (long item in _1)
		{
			_0024nhD(item, _1, _1);
		}
	}

	public void _0024qhD(ItemType _1, GameFunctionType _1, string _1 = null)
	{
		foreach (BagItem item in m_dcBase._0024Hte<BagItem>(_1))
		{
			_0024phD(item, _1, _1);
		}
	}

	public bool _0024QhD(BagType _1)
	{
		return _0024tLB(_1) <= _0024SLB(_1).Count;
	}

	public bool _0024rhD(BagType _1, int _1)
	{
		int num = _0024tLB(_1);
		long num2 = _0024SLB(_1).Count;
		return num < num2 + _1;
	}

	public bool _0024RhD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);
		return m_dcBase._0024qte() >= configDataConfigableConstInt;
	}

	public List<BagItem> _0024SLB(BagType _1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in m_dcBase._0024jte<BagItem>())
		{
			if (BagItemHelper._0024oLB(item.m_type) == _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool _0024shD(out int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBagInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBagInfo())
		{
			if (_0024QhD(item.Value.BagType))
			{
				switch (item.Value.BagType)
				{
				case BagType.BagType_Soul:
					_1 = 3015;
					break;
				case BagType.BagType_EnchantmentScroll:
					_1 = 3018;
					break;
				case BagType.BagType_Item:
					_1 = 3020;
					break;
				case BagType.BagType_CharacterFragment:
					_1 = 3021;
					break;
				default:
					_1 = 3001;
					break;
				}
				return true;
			}
		}
		_1 = 0;
		return false;
	}

	protected int _0024tLB(BagType _1)
	{
		ConfigDataBagInfo bagInfoByType = ConfigDataLoader.Instance.GetBagInfoByType(_1);
		if (bagInfoByType == null)
		{
			return int.MaxValue;
		}
		if (_1 == BagType.BagType_Soul)
		{
			return bagInfoByType.Capacity + m_dcBase._0024Wte();
		}
		return bagInfoByType.Capacity;
	}

	public bool _0024ShD(IEnumerable<ItemInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (ItemInfo item in BagItemHelper._0024pLB(_1))
		{
			if (!_0024thD(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024thD(ItemInfo _1)
	{
		if (_1 == null)
		{
			return true;
		}
		return _0024WhD(_1.ItemType, _1.ItemId, _1.Count);
	}

	public T _0024ThD<T>(ItemType _1, int _1) where T : BagItem
	{
		if (_0024vLB(_1))
		{
			return m_dcBase._0024ite<T>(_1, _1);
		}
		if (_1 == ItemType.ItemType_Currency)
		{
			if (!Enum.IsDefined(typeof(CurrencyType), _1))
			{
				throw new IndexOutOfRangeException($"CurrencyType dont contain {_1}");
			}
			return _0024TLB((CurrencyType)_1) as T;
		}
		return null;
	}

	public IEnumerable<T> _0024uhD<T>() where T : BagItem
	{
		List<T> list = new List<T>(m_dcBase._0024jte<T>());
		foreach (KeyValuePair<CurrencyType, long> item2 in m_compBasicBase._0024AjD())
		{
			if (item2.Value != 0L && new BagItem(ItemType.ItemType_Currency, (int)item2.Key, (int)item2.Value) is T item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected BagItem _0024TLB(CurrencyType _1)
	{
		long num = m_compBasicBase._0024ajD(_1);
		if (num != 0L)
		{
			return new BagItem(ItemType.ItemType_Currency, (int)_1, (int)num);
		}
		return null;
	}

	public void _0024UhD(long _1, int _1)
	{
		m_dcBase._0024nte(_1, _1);
	}

	public void _0024vhD(long _1)
	{
		m_dcBase._0024Nte(_1);
	}

	public Dictionary<long, int> _0024VhD()
	{
		return m_dcBase._0024ote();
	}

	public int _0024whD(long _1)
	{
		Dictionary<long, int> dictionary = _0024VhD();
		if (dictionary == null)
		{
			return -1;
		}
		int value = -1;
		if (dictionary.TryGetValue(_1, out value))
		{
			return value;
		}
		return -1;
	}

	public bool _0024WhD(ItemType _1, int _1, int _1)
	{
		if (_0024vLB(_1))
		{
			BagItem bagItem = _0024jhD<BagItem>(_1, _1);
			if (bagItem != null)
			{
				return bagItem.m_count >= _1;
			}
			return false;
		}
		if (_1 == ItemType.ItemType_Currency)
		{
			return m_compBasicBase._0024PjD((CurrencyType)_1, _1);
		}
		return false;
	}

	public bool _0024xhD(long _1, Predicate<InstanceBagItem> _1 = null)
	{
		InstanceBagItem instanceBagItem = _0024JhD<InstanceBagItem>(_1);
		if (instanceBagItem == null || instanceBagItem.m_count < 1)
		{
			return false;
		}
		if (_1 != null && !_1(instanceBagItem))
		{
			return false;
		}
		return true;
	}

	public bool _0024XhD(IEnumerable<long> _1, Predicate<InstanceBagItem> _1 = null)
	{
		foreach (long item in _1)
		{
			if (!_0024xhD(item, _1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024yhD(List<int> _1, out List<BagItem> _1, out long _1, out int _1)
	{
		_1 = 0L;
		if (_1.Count == 0)
		{
			_1 = null;
			_1 = 3016;
			return false;
		}
		_1 = _1.Distinct().ToList();
		_1 = new List<BagItem>(_1.Count);
		foreach (int item in _1)
		{
			BagItem bagItem = _0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, item);
			if (bagItem == null)
			{
				_1 = 3005;
				return false;
			}
			int num = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(item);
			IStaticActor staticActor = m_compCharacterBase._0024qmD(num);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			if (!staticActor._0024Fld())
			{
				_1 = 3017;
				return false;
			}
			if (m_dcBase._0024yte(item))
			{
				_1 = 3030;
				return false;
			}
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
			_1 += bagItem.m_count * configDataCharacterStarGrowInfo.ClipExchange;
			_1.Add(bagItem);
		}
		_1 = 0;
		return true;
	}

	public bool _0024YhD(int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_1)
		{
			if (m_dcBase._0024yte(_1))
			{
				_1 = 3030;
				return false;
			}
			BagItem bagItem = _0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, _1);
			if (bagItem == null || bagItem.m_count == 0)
			{
				_1 = 3005;
				return false;
			}
		}
		else if (!m_dcBase._0024yte(_1))
		{
			_1 = 3031;
			return false;
		}
		return true;
	}

	public bool _0024zhD(int _1, int _1, out int _1)
	{
		BagItem bagItem = _0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, _1);
		if (bagItem == null)
		{
			_1 = 3005;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		int num = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(_1);
		IStaticActor staticActor = m_compCharacterBase._0024qmD(num);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (staticActor._0024EFC() < Rarity.Rarity_SSR)
		{
			_1 = 3022;
			return false;
		}
		if (!staticActor._0024Fld())
		{
			_1 = 3017;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount);
		if (bagItem.m_count < _1 * configDataConfigableConstInt)
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ZhD(BagType _1, GameFunctionType _1)
	{
		foreach (BagItem item in _0024SLB(_1))
		{
			_0024phD(item, _1);
		}
	}

	public int _0024aHD(long _1)
	{
		Dictionary<long, int> dictionary = m_dcBase._0024ote();
		if (!dictionary.ContainsKey(_1))
		{
			return 0;
		}
		return dictionary.get_Item(_1);
	}

	public void _0024AHD()
	{
		m_dcBase._0024Mte();
	}

	public void _0024bHD()
	{
		m_dcBase._0024Ote();
	}

	public void _0024BHD(Action<BagItem> _1, ItemType _1, int _1)
	{
		m_itemEventManager._0024BLB(_1, _1, _1);
	}

	public void _0024cHD(Action<BagItem> _1, ItemType _1, int _1)
	{
		m_itemEventManager._0024cLB(_1, _1, _1);
	}

	public void _0024CHD(BagItem _1)
	{
		m_dcBase._0024Pte(_1);
	}

	public void _0024uLB(Action<int> _1)
	{
		EventOnPlayerTitleTimeout += _1;
	}

	public void _0024ULB(Action<int> _1)
	{
		EventOnPlayerTitleTimeout -= _1;
	}

	public bool _0024dHD(long _1, bool _1, out int _1)
	{
		_1 = 0;
		BagItem bagItem = m_dcBase._0024Ite<BagItem>(_1);
		if (bagItem == null)
		{
			_1 = 3005;
			return false;
		}
		if (bagItem.m_type == ItemType.ItemType_Soul && ((SoulItemInfo)bagItem).PreDiscard)
		{
			_1 = 3719;
			return false;
		}
		if (bagItem.IsLocked == _1)
		{
			_1 = (_1 ? 3713 : 3714);
			return false;
		}
		return true;
	}

	public bool _0024DHD(IEnumerable<long> _1, bool _1, out HashSet<long> _1, out int _1)
	{
		_1 = 0;
		_1 = new HashSet<long>();
		foreach (long item in _1)
		{
			if (!_0024dHD(item, _1, out var _2))
			{
				if (_2 != 0 && 3714 != _2 && 3713 != _2)
				{
					_1 = _2;
				}
			}
			else
			{
				_1.Add(item);
			}
		}
		return _1.Count > 0;
	}

	public long _0024eHD(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return 0L;
		}
		if (_0024vLB(configDataItemInfo.ItemType))
		{
			BagItem bagItem = _0024jhD<BagItem>(configDataItemInfo.ItemType, _1);
			if (bagItem != null)
			{
				return bagItem.m_count;
			}
			return 0L;
		}
		if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
		{
			return m_compBasicBase._0024ajD((CurrencyType)_1);
		}
		return 0L;
	}

	public bool _0024EHD(IEnumerable<long> _1, bool _1)
	{
		int _2 = 0;
		if (_0024DHD(_1, _1, out var _, out _2))
		{
			return true;
		}
		return false;
	}

	public bool _0024fHD(IEnumerable<long> _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_0024DHD(_1, _1, out var _2, out _1))
		{
			if (3719 == _1)
			{
				_1 = (_1 ? 3723 : 3724);
			}
			foreach (long item in _2)
			{
				m_dcBase._0024pte(item, _1);
				_0024gQB("LockItem success, instanceId={0} isLock={1}", item, _1);
			}
		}
		else
		{
			_0024gQB("LockItem failed set nothing, instanceIds={0} isLock={1} errCode={2}", _1, _1, _1);
		}
		return true;
	}

	protected bool _0024vLB(ItemType _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_SpecialItem:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_WeaponRecipe:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_Voucher:
		case ItemType.ItemType_HomeIngredient:
		case ItemType.ItemType_HomeMaterial:
		case ItemType.ItemType_HomeFood:
		case ItemType.ItemType_HomeSceneCustomizeObject:
		case ItemType.ItemType_HomeCookingRecipes:
		case ItemType.ItemType_HomeSeed:
		case ItemType.ItemType_HomeGift:
		case ItemType.ItemType_CommonCharacterFrag:
		case ItemType.ItemType_Shenlinjindan:
		case ItemType.ItemType_TearlessGateSecret:
		case ItemType.ItemType_HuanShouCrystal:
		case ItemType.ItemType_SouShenYaoChen:
			return true;
		case ItemType.ItemType_Character:
		case ItemType.ItemType_Currency:
		case ItemType.ItemType_CharacterSkin:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_SouShenOriginalCard:
		case ItemType.ItemType_ULRBoxItem:
		case ItemType.ItemType_KillEffectSkin:
		case ItemType.ItemType_SkillEffect:
			return false;
		default:
			_0024HQB("确实物品类型:{0}对是否存在于背包的判断", _1);
			return false;
		}
	}

	protected bool _0024VLB(CurrencyType _1, GameFunctionType _1)
	{
		switch (_1)
		{
		case CurrencyType.CurrencyType_OldWorldCoin2:
			if (_1 != GameFunctionType.GameFunctionType_FriendAssistance && _1 != GameFunctionType.GameFunctionType_FriendshipGiving)
			{
				return _1 != GameFunctionType.GameFunctionType_GuildAssistShared;
			}
			return false;
		case CurrencyType.CurrencyType_Reputation:
			if (_1 != GameFunctionType.GameFunctionType_BackFlowActivity && _1 != GameFunctionType.GameFunctionType_BattlePassReward)
			{
				return _1 == GameFunctionType.GameFunctionType_LostRewardRetrieval;
			}
			return true;
		case CurrencyType.CurrencyType_SBSectReputation:
			return _1 == GameFunctionType.GameFunctionType_SelfBuildSectSeasonMission;
		default:
			return false;
		}
	}

	public bool _0024FHD(ItemType _1, int _1, int _1)
	{
		int _2 = 0;
		int _3 = 0;
		return _0024gHD(_1, _1, _1, out _2, out _3);
	}

	public bool _0024gHD(ItemType _1, int _1, int _1, out int _1, out int _1)
	{
		_1 = _0024GHD(_1, _1);
		_1 = 0;
		if (_1 > 0)
		{
			_1 = _0024jhD<BagItem>(_1, _1)?.m_count ?? 0;
			if (_1 + _1 > _1)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024GHD(ItemType _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		if (configDataItemInfo.BagMaxCount <= 0)
		{
			return 0;
		}
		if (_1 == ItemType.ItemType_Item || _1 == ItemType.ItemType_HomeMaterial)
		{
			return configDataItemInfo.BagMaxCount + _0024fQB()._0024XpD(RectificationFunctionType.AddBagItemCountLimit, _1);
		}
		return 0;
	}

	public bool _0024hHD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(_1) == null)
		{
			_1 = 3005;
			return false;
		}
		if (!m_compBasicBase._0024qjD().Contains(_1))
		{
			_1 = 3002;
			return false;
		}
		if (!ConfigDataLoader.Instance.GetConfigDataNameplateInfo(_1).IsTimeValid(m_compBasicBase._0024NTd()))
		{
			_1 = 12652;
			return false;
		}
		if (m_compBasicBase._0024SjD() == _1)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024HHD(int _1)
	{
		m_compSummaryBase._0024MNe(_1);
		m_compBasicBase._0024tjD(_1);
	}

	public bool _0024iHD(int _1, int _1, out int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BadgeEquipLimit);
		if (_1 < 0 || _1 >= configDataConfigableConstInt)
		{
			_1 = int.MinValue;
			return false;
		}
		if (_1 != 0 && ConfigDataLoader.Instance.GetConfigDataItemInfo(_1) == null)
		{
			_1 = 3005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024IHD(int _1, DateTime _1, int _1)
	{
		if (_1 == 0)
		{
			m_compBasicBase._0024AJD(_1, _1, _1);
			m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.EquipBadge));
			return;
		}
		IList<KeyValuePair<int, DateTime>> list = m_compBasicBase._0024zjD();
		int num = list.ToList().FindIndex((KeyValuePair<int, DateTime> keyValuePair2) => keyValuePair2.Key == _1);
		if (list.get_Item(_1).Key != 0)
		{
			KeyValuePair<int, DateTime> keyValuePair = list.get_Item(_1);
			m_compBasicBase._0024AJD(_1, _1, _1);
			if (num != -1)
			{
				m_compBasicBase._0024AJD(keyValuePair.Key, keyValuePair.Value, num);
			}
			m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.EquipBadge));
		}
		else
		{
			if (num != -1)
			{
				m_compBasicBase._0024AJD(0, DateTime.MinValue, num);
			}
			m_compBasicBase._0024AJD(_1, _1, _1);
			m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.EquipBadge));
		}
	}

	public int _0024jHD()
	{
		return m_dcBase._0024Ute();
	}

	public DateTime _0024JHD(int _1)
	{
		return m_dcBase._0024vte(_1);
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024kHD()
	{
		return m_dcBase._0024Vte();
	}

	protected void _0024wLB(ItemType _1, int _1, int _1)
	{
		m_dcBase._0024Jte(_1, _1, _1);
		if (_1 == ItemType.ItemType_EnchantmentScroll)
		{
			m_dcBase._0024wte(_1, m_compBasicBase._0024NTd());
		}
	}

	protected void _0024WLB(BagItem _1)
	{
		m_dcBase._0024kte(_1);
		if (_1.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_dcBase._0024wte(_1.m_itemId, m_compBasicBase._0024NTd());
		}
	}

	protected void _0024xLB()
	{
		HashSet<int> hashSet = m_compBasicBase._0024ujD();
		foreach (int item in m_compBasicBase._0024qjD())
		{
			if (hashSet == null || !hashSet.Contains(item))
			{
				ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(item);
				if (configDataNameplateInfo != null && !configDataNameplateInfo.IsTimeValid(m_compBasicBase._0024NTd()))
				{
					_0024KHD(item);
				}
			}
		}
	}

	protected virtual void _0024KHD(int _1)
	{
		if (_1 == m_compBasicBase._0024SjD())
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DefaultNameplate);
			_0024HHD(configDataConfigableConstInt);
		}
		_0024gQB("OnTitleOutdate oldTitleId:{0}", _1);
		if (_0024RHb != null)
		{
			_0024RHb(_1);
		}
		m_compBasicBase._0024TjD(_1);
	}

	public bool _0024lHD(long _1, List<long> _1, List<BagItem> _1)
	{
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			return true;
		}
		bool flag = _0024LHD(soulItemInfo, out var _2);
		int num = _0024mHD(soulItemInfo, _2, !flag);
		int num2 = _0024ZLB(_1) + _0024THD(_1);
		return num < num2;
	}

	public int _0024XLB(SoulItemInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity);
		return _0024mHD(_1, configDataSoulRarityInfo.LevelLimit);
	}

	public bool _0024LHD(SoulItemInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 0;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity);
		int soulReachableLevel = ConfigDataLoader.Instance.GetSoulReachableLevel(m_compBasicBase._0024uiD());
		_1 = Math.Min(soulReachableLevel, configDataSoulRarityInfo.LevelLimit);
		return _1 == configDataSoulRarityInfo.LevelLimit;
	}

	public int _0024mHD(SoulItemInfo _1, int _1, bool _1 = false)
	{
		if (_1 == null || _1.Level >= _1)
		{
			return 0;
		}
		int num = -_1.Exp;
		int num2 = _1.Level;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num2);
		while (configDataSoulLevelInfo != null)
		{
			num += configDataSoulLevelInfo.Exp;
			num2++;
			configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num2);
			if (num2 >= _1)
			{
				if (_1 && configDataSoulLevelInfo != null)
				{
					num += configDataSoulLevelInfo.Exp;
				}
				break;
			}
		}
		return Math.Max(0, num);
	}

	public void _0024MHD(List<SoulRemakeWaitSelectItemInfo> _1)
	{
		m_dcBase._0024rte(_1);
	}

	public bool _0024nHD(long _1, out int _1)
	{
		SoulItemInfo soulItem = _0024JhD<SoulItemInfo>(_1);
		if (soulItem == null)
		{
			_1 = 3005;
			return false;
		}
		if (soulItem.Config == null)
		{
			_1 = 5213;
			return false;
		}
		if (soulItem.ItemConfig.Rarity != Rarity.Rarity_SSR)
		{
			_1 = 3718;
			return false;
		}
		if (soulItem.m_redefineLockPropertyId == -1)
		{
			_1 = 52223;
			return false;
		}
		RepeatedField<ItemInfo> materialList = ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value.MaterialList;
		if (!_0024ShD(materialList))
		{
			_1 = 3002;
			return false;
		}
		int num = _0024BiD(soulItem, soulItem.m_redefineLockPropertyId);
		int value = soulItem.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == (PropertiesId)soulItem.m_redefineLockPropertyId).Value;
		if (num <= value)
		{
			_1 = 5222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024NHD()
	{
		return m_dcBase._0024tte();
	}

	public void _0024oHD(int _1)
	{
		m_dcBase._0024ute(_1);
		_0024gQB("SetSoulRedefineLuckValue old luckValue ={0}, new luckValue = {1}", m_dcBase._0024tte(), _1);
	}

	public void _0024OHD(long _1, int _1)
	{
		m_dcBase._0024Ste(_1, _1);
	}

	public void _0024pHD(long _1)
	{
		m_dcBase._0024Tte(_1);
		_0024AmB(_1);
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024PHD()
	{
		return m_dcBase._0024Rte();
	}

	public void _0024qHD()
	{
		m_dcBase._0024ste();
	}

	public bool _0024QHD(long _1, int _1, out int _1)
	{
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3005;
			return false;
		}
		if (soulItemInfo.Config == null)
		{
			_1 = 5213;
			return false;
		}
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
		if (configDataSoulLevelInfo == null)
		{
			_1 = 5213;
			return false;
		}
		if (soulItemInfo.m_redefineLockPropertyId != -1)
		{
			_1 = 5220;
			return false;
		}
		int unlockCount = configDataSoulLevelInfo.UnlockCount;
		bool flag = false;
		for (int i = 0; i < unlockCount; i++)
		{
			if (soulItemInfo.AdvanceProperties.get_Item(i).Id == (PropertiesId)_1)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = 5221;
			return false;
		}
		int num = _0024BiD(soulItemInfo, _1);
		int value = soulItemInfo.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == (PropertiesId)_1).Value;
		if (num <= value)
		{
			_1 = 5222;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024rHD(long _1, out int _1)
	{
		IEnumerable<SoulRemakeWaitSelectItemInfo> enumerable = m_dcBase._0024Rte();
		if (!enumerable.Any())
		{
			_1 = 5219;
			return false;
		}
		bool flag = false;
		foreach (SoulRemakeWaitSelectItemInfo item in enumerable)
		{
			if (item.SoulItem.InstanceId == _1)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_1 = 5219;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024RHD(List<long> _1, int _1, out int _1)
	{
		if (_1.Count != 2)
		{
			_1 = -33;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 5211;
			return false;
		}
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1.get_Item(0));
		SoulItemInfo soulItemInfo2 = _0024JhD<SoulItemInfo>(_1.get_Item(1));
		if (soulItemInfo == null || soulItemInfo2 == null)
		{
			_1 = 5212;
			return false;
		}
		if (soulItemInfo2.Level != 1 || soulItemInfo.Level != 1)
		{
			_1 = 5209;
			return false;
		}
		if (soulItemInfo2.Config == null || soulItemInfo.Config == null)
		{
			_1 = 5214;
			return false;
		}
		if (soulItemInfo2.Config.BaseTemplateId != soulItemInfo.Config.BaseTemplateId)
		{
			_1 = 5208;
			return false;
		}
		if (soulItemInfo2.ItemConfig == null)
		{
			_1 = 5214;
			return false;
		}
		if (soulItemInfo2.ItemConfig.Rarity != Rarity.Rarity_SSR)
		{
			_1 = 3718;
			return false;
		}
		if (!ConfigDataSoulRarityInfo.Rarity2Info.TryGetValue(soulItemInfo2.ItemConfig.Rarity, out var _))
		{
			_1 = 5214;
			return false;
		}
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		if (keyValuePair.Value == null)
		{
			_1 = 5214;
			return false;
		}
		if (!_0024ShD(keyValuePair.Value.MaterialList))
		{
			_1 = 5216;
			return false;
		}
		if (_1 == -1)
		{
			_1 = 0;
			return true;
		}
		PropertiesId lockId = (PropertiesId)_1;
		bool flag = soulItemInfo.AdvanceProperties.Exists((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == lockId);
		bool flag2 = soulItemInfo2.AdvanceProperties.Exists((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == lockId);
		if (!flag || !flag2)
		{
			_1 = 5217;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024sHD(List<long> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		float num = 0f;
		foreach (long item in _1)
		{
			SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				int smeltExp = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(soulItemInfo.ItemConfig.Rarity).SmeltExp;
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SoulExp2HeavenDustRatio);
				num += (float)smeltExp * ((float)configDataConfigableConstInt / 100f);
			}
		}
		return (int)num;
	}

	public int _0024SHD(List<BagItem> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return 0;
		}
		int num = _0024ZLB(_1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SoulExp2HeavenDustRatio);
		return (int)((float)num * ((float)configDataConfigableConstInt / 100f));
	}

	protected bool _0024yLB(long _1, List<long> _1, List<BagItem> _1, out int _1)
	{
		if (_1.Contains(_1))
		{
			_1 = 3720;
			return false;
		}
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3708;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo.m_itemId);
		if (configDataSoulStoneInfo == null)
		{
			_1 = 3101;
			return false;
		}
		List<BagItem> list = BagItemHelper._0024MLB(_1);
		ConfigDataSoulTypeInfo soulTypeInfo = ConfigDataLoader.Instance.GetSoulTypeInfo(configDataSoulStoneInfo.SoulType);
		foreach (BagItem item in list)
		{
			if (item.m_type != ItemType.ItemType_Material)
			{
				_1 = 3007;
				return false;
			}
			if (soulTypeInfo != null && !soulTypeInfo.MaterialIds.Contains(item.m_itemId) && !configDataSoulStoneInfo.CommonMaterialIds.Contains(item.m_itemId))
			{
				_1 = 3007;
				return false;
			}
			if (item.IsLocked)
			{
				_1 = 3010;
				return false;
			}
			if (item.m_count < 0)
			{
				_1 = -33;
				return false;
			}
			if (!_0024WhD(item.m_type, item.m_itemId, item.m_count))
			{
				_1 = 3002;
				return false;
			}
		}
		foreach (long item2 in _1)
		{
			SoulItemInfo soulItemInfo2 = _0024JhD<SoulItemInfo>(item2);
			if (soulItemInfo2 == null)
			{
				_1 = 3708;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo2.m_itemId) == null)
			{
				_1 = 3711;
				return false;
			}
			if (soulItemInfo2.IsLocked)
			{
				_1 = 3010;
				return false;
			}
			if (_0024yHD(item2) > 0)
			{
				_1 = 3715;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024YLB(long _1, List<long> _1, List<BagItem> _1, out int _1)
	{
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3708;
			return false;
		}
		if (soulItemInfo._0024VDb())
		{
			_1 = 3703;
			return false;
		}
		if (!_0024yLB(_1, _1, _1, out _1))
		{
			return false;
		}
		if (_0024ZLB(_1) + _0024THD(_1) < 0)
		{
			_1 = -33;
			return false;
		}
		int num = _0024sHD(_1);
		num += _0024SHD(_1);
		if (!m_compBasicBase._0024PjD(CurrencyType.CurrencyType_Gold, num))
		{
			_1 = 2008;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024zLB(long _1, List<long> _1, List<BagItem> _1)
	{
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1);
		int val = _0024ZLB(_1) + _0024THD(_1);
		bool flag = _0024LHD(soulItemInfo, out var _2);
		int val2 = _0024mHD(soulItemInfo, _2, !flag);
		val = Math.Min(val, val2);
		int num = _0024sHD(_1);
		num += _0024SHD(_1);
		soulItemInfo = _0024tHD(_1, val);
		_0024PhD(_1, GameFunctionType.GameFunctionType_SoulStarUp);
		foreach (BagItem item in _1)
		{
			_0024phD(item, GameFunctionType.GameFunctionType_SoulStarUp);
		}
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_Gold, -num, GameFunctionType.GameFunctionType_SoulStarUp, _1.ToString());
		m_dcBase._0024Pte(soulItemInfo);
		int num2 = _0024yHD(_1);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SoulAddExp, 4);
		objectGameEvent._0024chb(0, _1);
		objectGameEvent._0024chb(1, soulItemInfo.Level);
		objectGameEvent._0024chb(2, num2);
		objectGameEvent._0024chb(3, soulItemInfo.m_itemId);
		m_compPipeBase._0024QsD(objectGameEvent);
	}

	public SoulItemInfo _0024tHD(long _1, int _1)
	{
		SoulItemInfo soulItemInfo = m_dcBase._0024Ite<SoulItemInfo>(_1);
		int level = soulItemInfo.Level;
		bool flag = false;
		int num = _1 + soulItemInfo.Exp;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
		_0024LHD(soulItemInfo, out var _2);
		int num2 = 1000;
		while (num >= configDataSoulLevelInfo.Exp)
		{
			num2--;
			if (num2 < 0)
			{
				break;
			}
			ConfigDataSoulLevelInfo configDataSoulLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level + 1);
			if (configDataSoulLevelInfo2 == null || soulItemInfo.Level >= _2)
			{
				num = configDataSoulLevelInfo.Exp;
				break;
			}
			num -= configDataSoulLevelInfo.Exp;
			soulItemInfo.Level++;
			flag = true;
			configDataSoulLevelInfo = configDataSoulLevelInfo2;
			m_operateLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_SoulLevelUp);
		}
		soulItemInfo.Exp = num;
		if (flag)
		{
			_0024amB(soulItemInfo);
		}
		m_dcBase._0024Pte(soulItemInfo);
		if (num2 < 0)
		{
			_0024HQB("SoulAddExp loop times overflow");
		}
		_0024gQB("after soul add exp! userId:{0} soul:{1}", m_compBasicBase._0024ojD(), soulItemInfo);
		int num3 = 0;
		int num4 = 0;
		int num5 = _0024yHD(_1);
		IStaticActor staticActor = m_compCharacterBase._0024qmD(num5);
		if (staticActor != null)
		{
			num3 = staticActor._0024bFC();
			num4 = staticActor._0024BFC();
		}
		m_operateLog.OutputCharSoulLevelUpLog(num5, num3, num4, soulItemInfo.m_itemId, _1, level, soulItemInfo.Level);
		return soulItemInfo;
	}

	public int _0024THD(List<long> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		float num = 0f;
		foreach (long item in _1)
		{
			SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				num += (float)_0024uHD(soulItemInfo.m_itemId, soulItemInfo.Level, soulItemInfo.Exp);
			}
		}
		return (int)num;
	}

	public int _0024uHD(int _1, int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		if (!ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(configDataItemInfo.Rarity))
		{
			_0024HQB("soul id:{0} rarity:{1}", _1, configDataItemInfo.Rarity);
			return 0;
		}
		float num = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity).SmeltExp;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(_1);
		if (configDataSoulLevelInfo == null)
		{
			_0024HQB("soul id:{0} level:{1}");
			return (int)num;
		}
		num += (float)(_1 * configDataSoulLevelInfo.KeepRatio) / 100f;
		for (int i = 0; i < _1; i++)
		{
			configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(i);
			if (configDataSoulLevelInfo != null)
			{
				num += (float)(configDataSoulLevelInfo.Exp * configDataSoulLevelInfo.KeepRatio) / 100f;
			}
		}
		return (int)num;
	}

	public int _0024ZLB(List<BagItem> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (BagItem item in _1)
		{
			if (item.m_type == ItemType.ItemType_Material)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
				if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddSoulExp && configDataItemInfo.FunParams.Count >= 1)
				{
					num += configDataItemInfo.FunParams.get_Item(0) * item.m_count;
				}
			}
		}
		return num;
	}

	public bool _0024UHD(List<long> _1, out int _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			SoulItemInfo soulItemInfo = m_dcBase._0024Ite<SoulItemInfo>(_1.get_Item(i));
			if (soulItemInfo == null)
			{
				_1 = 3005;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo.m_itemId) == null)
			{
				_1 = 3101;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024vHD(List<long> _1, out int _1)
	{
		if (!_0024UHD(_1, out _1))
		{
			return false;
		}
		foreach (long item in _1)
		{
			SoulItemInfo soulItemInfo = m_dcBase._0024Ite<SoulItemInfo>(item);
			if (soulItemInfo == null)
			{
				_1 = 3005;
				return false;
			}
			_0024ohD(item, 1, GameFunctionType.GameFunctionType_SoulMeltDown);
			ConfigDataLoader.Instance.GetConfigDataItemInfo(soulItemInfo.m_itemId);
			if (!_0024VHD(soulItemInfo, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected virtual bool _0024VHD(SoulItemInfo _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	private void _0024amB(SoulItemInfo _1)
	{
		if (_1 != null)
		{
			int num = _0024yHD(_1.InstanceId);
			if (num > 0)
			{
				m_compCharacterBase._0024qmD(num)?._0024PiC(_1);
			}
			_0024gQB("Soul Level Up " + _1);
		}
	}

	private void _0024AmB(long _1)
	{
		int num = _0024yHD(_1);
		if (num > 0)
		{
			m_compCharacterBase._0024qmD(num)?._0024qiC();
		}
		_0024gQB("Soul Redefine Success Up " + _1);
	}

	public void _0024wHD(long _1, int _1)
	{
		m_dcBase._0024lte(_1, _1);
	}

	public void _0024WHD(long _1)
	{
		m_dcBase._0024Lte(_1);
	}

	public List<SoulItemInfo> _0024xHD(int _1)
	{
		List<SoulItemInfo> result = new List<SoulItemInfo>();
		foreach (KeyValuePair<long, int> item in m_dcBase._0024mte())
		{
			if (item.Value == _1 && _0024JhD<SoulItemInfo>(item.Key) == null)
			{
				_0024HQB("无法通过InstanceId：{0}找到soul", item.Key);
			}
		}
		return result;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024bmB(int _1)
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (KeyValuePair<long, int> item in m_dcBase._0024ote())
		{
			if (item.Value == _1)
			{
				InstanceBagItem instanceBagItem = _0024JhD<InstanceBagItem>(item.Key);
				if (instanceBagItem == null)
				{
					_0024HQB("无法通过InstanceId：{0}找到soul", item.Key);
				}
				else
				{
					ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
					dictionary.set_Item(configDataEnchantmentScrollInfo.Equip, instanceBagItem);
				}
			}
		}
		return dictionary;
	}

	public bool _0024XHD(long _1)
	{
		return m_dcBase._0024mte().ContainsKey(_1);
	}

	public int _0024yHD(long _1)
	{
		Dictionary<long, int> dictionary = m_dcBase._0024mte();
		if (dictionary.ContainsKey(_1))
		{
			return dictionary.get_Item(_1);
		}
		return 0;
	}

	public bool _0024YHD(Rarity _1, int _1, out int _1)
	{
		if (!ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(_1))
		{
			_1 = 3101;
			return false;
		}
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(_1);
		if (configDataSoulRarityInfo.Result == 0)
		{
			_1 = 3716;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSoulRarityInfo.SoulParticleId);
		if (!_0024WhD(configDataItemInfo.ItemType, configDataSoulRarityInfo.SoulParticleId, configDataSoulRarityInfo.SoulParticleCount * _1))
		{
			_1 = 3002;
			return false;
		}
		if (_0024rhD(BagType.BagType_Soul, _1))
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024zHD(Rarity _1, int _1)
	{
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSoulRarityInfo.SoulParticleId);
		_0024MhD(configDataItemInfo.ItemType, configDataSoulRarityInfo.SoulParticleId, configDataSoulRarityInfo.SoulParticleCount * _1, GameFunctionType.GameFunctionType_SoulCompose);
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ComposeSoul, (int)_1));
	}

	public bool _0024ZHD(long _1, bool _1, out int _1)
	{
		_1 = 0;
		BagItem bagItem = _0024JhD<BagItem>(_1);
		if (bagItem == null)
		{
			_1 = 3005;
			return false;
		}
		if (bagItem.m_type != ItemType.ItemType_Soul)
		{
			_1 = 3007;
			return false;
		}
		if (bagItem.IsLocked)
		{
			_1 = 3010;
			return false;
		}
		if (_0024XHD(_1))
		{
			_1 = 3715;
			return false;
		}
		if (((SoulItemInfo)bagItem).PreDiscard == _1)
		{
			_1 = (_1 ? 3719 : 3725);
			return false;
		}
		return true;
	}

	public bool _0024aiD(IEnumerable<long> _1, bool _1)
	{
		int _2 = 0;
		if (_0024AiD(_1, _1, out var _, out _2))
		{
			return true;
		}
		return false;
	}

	public bool _0024AiD(IEnumerable<long> _1, bool _1, out HashSet<long> _1, out int _1)
	{
		_1 = 0;
		_1 = new HashSet<long>();
		foreach (long item in _1)
		{
			if (!_0024ZHD(item, _1, out var _2))
			{
				if (_2 != 0 && 3725 != _2 && 3719 != _2)
				{
					_1 = _2;
				}
			}
			else
			{
				_1.Add(item);
			}
		}
		return _1.Count > 0;
	}

	public bool _0024biD(IEnumerable<long> _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_0024AiD(_1, _1, out var _2, out _1))
		{
			if (3010 == _1 || 3715 == _1)
			{
				_1 = (_1 ? 3721 : 3722);
			}
			foreach (long item in _2)
			{
				m_dcBase._0024Qte(item, _1);
				_0024gQB("SetItemPreDiscard success, instanceId={0} preDiscard={1}", item, _1);
			}
		}
		else
		{
			_0024gQB("SetItemPreDiscard failed set nothing, instanceIds={0} preDiscard={1} errCode={2}", _1, _1, _1);
		}
		return true;
	}

	protected void _0024BmB(List<long> _1, BagItem _1, int _1 = -1)
	{
		List<SoulRemakeWaitSelectItemInfo> list = new List<SoulRemakeWaitSelectItemInfo>();
		foreach (long item in _1)
		{
			list.Add(new SoulRemakeWaitSelectItemInfo
			{
				SoulItem = (_0024JhD<SoulItemInfo>(item)._0024dhd() as SoulItemInfo),
				IsNew = false
			});
		}
		list.Add(new SoulRemakeWaitSelectItemInfo
		{
			SoulItem = (_1 as SoulItemInfo),
			IsNew = true
		});
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		_0024PhD(_1, GameFunctionType.GameFunctionType_SoulRemakeFunc);
		_0024PhD(keyValuePair.Value.MaterialList, GameFunctionType.GameFunctionType_SoulRemakeFunc);
		_0024MHD(list);
	}

	protected void _0024cmB(long _1)
	{
		SoulItemInfo soulItem = _0024PHD().FirstOrDefault((SoulRemakeWaitSelectItemInfo soulRemakeWaitSelectItemInfo) => soulRemakeWaitSelectItemInfo.SoulItem.InstanceId == _1).SoulItem;
		_0024NhD(soulItem, GameFunctionType.GameFunctionType_SoulRemakeFunc);
		_0024qHD();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SoulRemake);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	protected int _0024CmB(ConfigDataSoulStoneInfo _1, PropertiesId _1)
	{
		foreach (KeyValuePair<int, List<ConfigDataSoulRandomPropertyInfo>> item in _1.SubGroup2Info)
		{
			if (item.Value.Find((ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo) => configDataSoulRandomPropertyInfo.PropertyId == _1) != null)
			{
				return item.Key;
			}
		}
		return 0;
	}

	protected void _0024dmB(long _1, bool _1)
	{
		ConfigDataSoulRedefineInfo value = ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value;
		if (_1)
		{
			_0024pHD(_1);
			_0024oHD(0);
		}
		else
		{
			_0024oHD(_0024NHD() + value.ChangeLuckValue);
		}
		_0024PhD(value.MaterialList, GameFunctionType.GameFunctionType_SoulPropRefine);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SoulRedefine);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	public int _0024BiD(SoulItemInfo _1, int _1)
	{
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.Config.BaseTemplateId);
		int key = _0024CmB(configDataSoulStoneInfo, (PropertiesId)_1);
		int num = 0;
		foreach (ConfigDataSoulRandomPropertyInfo item in configDataSoulStoneInfo.SubGroup2Info.get_Item(key))
		{
			if (num < item.PropertyValue)
			{
				num = item.PropertyValue;
			}
		}
		return num;
	}

	public List<ItemInfo> _0024ciD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		ItemInfo itemInfo = _0024DmB(_1, _1);
		if (itemInfo == null)
		{
			return null;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		int num = itemInfo.Count;
		IEnumerable<ConfigDataSoulSuhunMaterialReplaceInfo> allMaterialReplaceInfos = ConfigDataSoulSuhunMaterialReplaceInfo.GetAllMaterialReplaceInfos(_1, itemInfo.ItemId);
		if (allMaterialReplaceInfos == null)
		{
			list.Add(itemInfo);
			_1 = num;
			return list;
		}
		foreach (ConfigDataSoulSuhunMaterialReplaceInfo item2 in allMaterialReplaceInfos)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.ID);
			if (configDataItemInfo == null)
			{
				continue;
			}
			int num2 = (int)_0024eHD(item2.ID);
			if (num2 > 0)
			{
				ItemInfo item = new ItemInfo
				{
					ItemType = configDataItemInfo.ItemType,
					ItemId = configDataItemInfo.ID,
					Count = ((num2 >= num) ? num : num2)
				};
				list.Add(item);
				num -= num2;
				if (num <= 0)
				{
					return list;
				}
			}
		}
		if (num > 0)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			int num3 = (int)_0024eHD(itemInfo.ItemId);
			if (num3 > 0 && num3 >= num)
			{
				list.Add(new ItemInfo
				{
					ItemType = configDataItemInfo2.ItemType,
					ItemId = configDataItemInfo2.ID,
					Count = num
				});
				_1 = num;
				return list;
			}
		}
		list.Add(new ItemInfo
		{
			ItemType = itemInfo.ItemType,
			ItemId = itemInfo.ItemId,
			Count = num
		});
		return list;
	}

	private ItemInfo _0024DmB(int _1, bool _1)
	{
		if (!_1)
		{
			ConfigDataSoulSuhunLockMaterialInfo configDataSoulSuhunLockMaterialInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuhunLockMaterialInfo(_1);
			if (configDataSoulSuhunLockMaterialInfo == null || configDataSoulSuhunLockMaterialInfo.Material.Count != 1)
			{
				return null;
			}
			return configDataSoulSuhunLockMaterialInfo.Material.get_Item(0);
		}
		ConfigDataSoulSuhunSlimModeInfo configDataSoulSuhunSlimModeInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuhunSlimModeInfo(_1);
		if (configDataSoulSuhunSlimModeInfo == null || configDataSoulSuhunSlimModeInfo.Material.Count != 1)
		{
			return null;
		}
		return configDataSoulSuhunSlimModeInfo.Material.get_Item(0);
	}

	public bool _0024CiD(List<long> _1, List<int> _1, bool _1, out int _1, out List<ItemInfo> _1, out int _1)
	{
		_1 = null;
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_Suhun, out _1))
		{
			return false;
		}
		if (_1 == null || _1 == null)
		{
			_1 = -33;
			return false;
		}
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (constInfo == null)
		{
			_1 = -111;
			return false;
		}
		int count = _1.Count;
		if (count < constInfo.MinConsumeCount || count > constInfo.MaxConsumeCount)
		{
			_1 = 5224;
			return false;
		}
		if (_1.Distinct().Count() != count)
		{
			_1 = 5225;
			return false;
		}
		if (!ConfigDataSoulRarityInfo.Rarity2Info.TryGetValue(Rarity.Rarity_SSR, out var value))
		{
			_1 = -111;
			return false;
		}
		int count2 = _1.Count;
		int num = 1;
		if (_1)
		{
			num = constInfo.MinLockCountInSlimMode;
		}
		int num2 = Math.Min(_1 ? constInfo.MaxLockCountInSlimMode : constInfo.MaxLockCount, value.Count);
		if (count2 < num || count2 > num2)
		{
			_1 = 5226;
			return false;
		}
		if (_1.Distinct().Count() != count2)
		{
			_1 = 5227;
			return false;
		}
		int num3 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (long item in _1)
		{
			SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(item);
			if (soulItemInfo == null)
			{
				_1 = 5228;
				return false;
			}
			if (soulItemInfo.Level != 1)
			{
				_1 = 5230;
				return false;
			}
			if (soulItemInfo.Config == null || soulItemInfo.ItemConfig == null)
			{
				_1 = 5231;
				return false;
			}
			if (num3 == -1)
			{
				num3 = soulItemInfo.Config.BaseTemplateId;
			}
			else if (soulItemInfo.Config.BaseTemplateId != num3)
			{
				_1 = 5232;
				return false;
			}
			if (soulItemInfo.ItemConfig.Rarity != Rarity.Rarity_SSR)
			{
				_1 = 5233;
				return false;
			}
			foreach (CommonPropertyInfo advanceProperty in soulItemInfo.AdvanceProperties)
			{
				int id = (int)advanceProperty.Id;
				if (dictionary.ContainsKey(id))
				{
					dictionary.get_Item(id)++;
				}
				else
				{
					dictionary.set_Item(id, 1);
				}
			}
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(num3);
		foreach (int item2 in _1)
		{
			if (!dictionary.TryGetValue(item2, out var value2) || value2 < (_1 ? constInfo.CanLockPropertyCountInSlimMode : constInfo.CanLockPropertyCount))
			{
				_1 = 5234;
				return false;
			}
			int num4 = _0024CmB(configDataSoulStoneInfo, (PropertiesId)item2);
			if (num4 == 0)
			{
				_1 = 5234;
				_0024HQB("SoulCanSuhun propertyId={0} is error", item2);
				return false;
			}
			if (!configDataSoulStoneInfo.SubGroup2Info.ContainsKey(num4))
			{
				_1 = 5234;
				_0024HQB("SoulCanSuhun propertyId={0} subGroupId={1}  is error", item2, num4);
				return false;
			}
		}
		_1 = _0024ciD(count2, num3, _1, out _1);
		if (_1 == null)
		{
			_1 = -111;
			return false;
		}
		if (!_0024ShD(_1))
		{
			_1 = 5235;
			return false;
		}
		return true;
	}

	protected void _0024emB(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1, List<int> _1)
	{
		_0024PhD(_1, GameFunctionType.GameFunctionType_Suhun);
		_0024PhD(_1, GameFunctionType.GameFunctionType_Suhun);
		_1.IsLocked = true;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("lockedpropertyids", (object)((_1 == null) ? new List<int>() : _1));
		_0024NhD(_1, GameFunctionType.GameFunctionType_Suhun, null, dictionary);
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.Suhun, _1.m_itemId, _1));
	}

	protected void _0024EmB()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (BagItem item in m_dcBase._0024jte<BagItem>())
		{
			if (ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(item.m_itemId) != null)
			{
				hashSet.Add(item.m_itemId);
			}
		}
		foreach (KeyValuePair<CurrencyType, long> item2 in m_compBasicBase._0024AjD())
		{
			if (item2.Value > 0 && ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo((int)item2.Key) != null)
			{
				hashSet.Add((int)item2.Key);
			}
		}
		foreach (int item3 in hashSet)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item3);
			if (configDataItemInfo == null)
			{
				break;
			}
			ConfigDataItemTimeLimitInfo configDataItemTimeLimitInfo = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(configDataItemInfo.ID);
			if (configDataItemTimeLimitInfo != null && !(m_compBasicBase._0024NTd() < configDataItemTimeLimitInfo.OvertimeDateTime))
			{
				_0024gQB("CheckTimeLimitItem trigger timeout itemId:{0}", configDataItemInfo.ID);
				_0024fmB(item3);
				BagItem bagItem = null;
				bagItem = ((configDataItemInfo.ItemType != ItemType.ItemType_Currency) ? m_dcBase._0024ite<BagItem>(configDataItemInfo.ItemType, item3) : _0024TLB((CurrencyType)item3));
				if (bagItem != null && bagItem.m_count > 0)
				{
					int count = bagItem.m_count;
					_0024diD(configDataItemInfo.ItemType, configDataItemInfo.ID, count);
					_0024gQB("CompBagBase.CheckTimeLimitItem trigger timeout finish itemId:{0} count:{1}", configDataItemInfo.ID, count);
				}
			}
		}
	}

	protected void _0024fmB(int _1)
	{
		_0024GmB(_1);
	}

	protected virtual void _0024diD(ItemType _1, int _1, int _1)
	{
		_0024MhD(_1, _1, _1, GameFunctionType.GameFunctionType_TimeLimitItem);
	}

	public int _0024DiD(int _1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024FmB(configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId);
	}

	public int _0024kTd()
	{
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				return item.Value.InnerPowerMaterialId;
			}
		}
		return 0;
	}

	public void _0024eiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		if (_1 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024gmB(configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId, _1, _1, _1, _1);
			}
		}
	}

	public int _0024EiD(int _1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024FmB(configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId);
	}

	public int _0024fiD()
	{
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				return item.Value.DivineWeaponMaterialId;
			}
		}
		return 0;
	}

	public void _0024FiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		if (_1 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024gmB(configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId, _1, _1, _1, _1);
			}
		}
	}

	public int _0024KTd(int _1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024FmB(configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId);
	}

	public int _0024giD()
	{
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				return item.Value.InnerForceMaterialId;
			}
		}
		return 0;
	}

	public void _0024GiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		if (_1 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024gmB(configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId, _1, _1, _1, _1);
			}
		}
	}

	public int _0024hiD(int _1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024FmB(configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId);
	}

	public int _0024HiD()
	{
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				return item.Value.ArcaneSkillMaterialId;
			}
		}
		return 0;
	}

	public void _0024iiD(int _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		if (_1 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024gmB(configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId, _1, _1, _1, _1);
			}
		}
	}

	private int _0024FmB(List<int> _1)
	{
		int num = 0;
		foreach (int item in _1)
		{
			BagItem bagItem = _0024jhD<BagItem>(ItemType.ItemType_Material, item);
			if (bagItem != null)
			{
				num += bagItem.m_count;
			}
		}
		return num;
	}

	private void _0024gmB(List<int> _1, int _1, GameFunctionType _1, string _1, string _1)
	{
		int num = _1;
		foreach (int item in _1)
		{
			BagItem bagItem = _0024jhD<BagItem>(ItemType.ItemType_Material, item);
			if (bagItem != null)
			{
				if (bagItem.m_count >= num)
				{
					_0024MhD(ItemType.ItemType_Material, item, num, _1, _1, _1);
					continue;
				}
				_0024phD(bagItem, _1, _1);
				num -= bagItem.m_count;
			}
		}
	}

	protected void _0024GmB(int _1)
	{
		CharacterExclusiveMaterialRecycleInfo characterExclusiveMaterialRecycleInfo = ConfigDataLoader.Instance.GetCharacterExclusiveMaterialRecycleInfo(_1);
		if (characterExclusiveMaterialRecycleInfo == null || characterExclusiveMaterialRecycleInfo.CharIdList.Count == 0)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return;
		}
		BagItem bagItem = m_dcBase._0024ite<BagItem>(configDataItemInfo.ItemType, _1);
		if (bagItem == null || bagItem.m_count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (int charId in characterExclusiveMaterialRecycleInfo.CharIdList)
		{
			if (m_compCharacterBase._0024oMD(charId, _1, _1: false, out var _2, out var _, out var _) && _2 > 0)
			{
				_0024gQB("PreHandleExclusiveMaterialItemOvertime start recycle id={0} count={1} charId={2}", _1, _2, charId);
				num += _2;
				m_compCharacterBase._0024OMD(charId, _1, _2);
			}
		}
		_0024IiD(characterExclusiveMaterialRecycleInfo.RecycleMailId, _1, num, characterExclusiveMaterialRecycleInfo.RecycleItemId);
	}

	protected virtual void _0024IiD(int _1, int _1, int _1, int _1)
	{
	}

	public List<int> _0024jiD(int _1, StarCrystalSlotType _1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		switch (_1)
		{
		case StarCrystalSlotType.StarCrystalSlotType_AttackPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_AttackMagic:
			return configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR;
		case StarCrystalSlotType.StarCrystalSlotType_DefendPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_DefendMagic:
			return configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR;
		case StarCrystalSlotType.StarCrystalSlotType_HpPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_HpMagic:
			return configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR;
		default:
			return EnumerableEmptyRefs.EmptyListInts;
		}
	}

	public int _0024JiD(StarCrystalSlotType _1)
	{
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault();
		switch (_1)
		{
		case StarCrystalSlotType.StarCrystalSlotType_AttackPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_AttackMagic:
			return keyValuePair.Value.StarCrystalAttackSSR;
		case StarCrystalSlotType.StarCrystalSlotType_DefendPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_DefendMagic:
			return keyValuePair.Value.StarCrystalDefendSSR;
		case StarCrystalSlotType.StarCrystalSlotType_HpPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_HpMagic:
			return keyValuePair.Value.StarCrystalHpSSR;
		default:
			return 0;
		}
	}

	public int _0024kiD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value.StarCrystalAttackSSR;
	}

	public int _0024KiD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value.StarCrystalDefendSSR;
	}

	public int _0024liD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value.StarCrystalHpSSR;
	}

	public void _0024LiD(int _1, StarCrystalSlotType _1, int _1, GameFunctionType _1, string _1 = null, string _1 = null)
	{
		if (_1 > 0)
		{
			List<int> list = _0024jiD(_1, _1);
			_0024gmB(list, _1, _1, _1, _1);
		}
	}

	public void _0024miD(out List<BagItem> _1, out List<ItemInfo> _1)
	{
		_1 = new List<BagItem>();
		_1 = new List<ItemInfo>();
		foreach (ConfigDataItemInfo allBox in ConfigDataTreasureBoxAutoDecomposeInfo.GetAllBoxs())
		{
			foreach (BagItem item in _0024KhD<BagItem>(allBox.ItemType, allBox.ID))
			{
				_1.Add(item._0024dhd());
			}
		}
		foreach (BagItem item2 in _1)
		{
			ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(item2.m_itemId);
			if (configDataTreasureBoxItemInfo != null)
			{
				ItemInfo itemInfo = _0024hmB(configDataTreasureBoxItemInfo);
				if (itemInfo != null)
				{
					ItemInfo itemInfo2 = itemInfo.Copy();
					itemInfo2.Count *= item2.m_count;
					_1.Add(itemInfo2);
				}
			}
		}
	}

	protected ItemInfo _0024hmB(ConfigDataTreasureBoxItemInfo _1)
	{
		foreach (ItemInfo item in _1.Items)
		{
			if (ConfigDataTreasureBoxMaterialInfo.IsMaterial(item.ItemId))
			{
				return item;
			}
		}
		return null;
	}

	public List<SoulItemInfo> _0024MiD(int _1, List<PropertiesId> _1, bool _1, bool _1 = false)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024KmB();
		int num = ((!_1) ? 1 : configDataSoulSuhunConstInfo.AutoPutPropertyMinCountInSlimMode);
		int num2 = (_1 ? configDataSoulSuhunConstInfo.AutoPutPropertyMaxCountInSlimMode : configDataSoulSuhunConstInfo.AutoPutPropertyMaxCount);
		if (_1 == null || _1.Count > num2 || _1.Count < num)
		{
			return EnumerableEmptyRefs.EmptySoulItemInfoList;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1);
		if (configDataSoulStoneInfo == null)
		{
			return EnumerableEmptyRefs.EmptySoulItemInfoList;
		}
		foreach (PropertiesId item in _1)
		{
			int num3 = _0024CmB(configDataSoulStoneInfo, item);
			if (num3 == 0)
			{
				_0024HQB("FilterSuhunAutoPutItems propertyId={0} is error", item);
				return EnumerableEmptyRefs.EmptySoulItemInfoList;
			}
			if (!configDataSoulStoneInfo.SubGroup2Info.ContainsKey(num3))
			{
				_0024HQB("FilterSuhunAutoPutItems propertyId={0} subGroupId={1}  is error", item, num3);
				return EnumerableEmptyRefs.EmptySoulItemInfoList;
			}
		}
		List<SoulItemInfo> list = new List<SoulItemInfo>();
		List<SoulItemInfo> list2 = new List<SoulItemInfo>();
		int num4 = 0;
		int count = _1.Count;
		int num5 = count * (_1 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		foreach (SoulItemInfo item2 in _0024khD<SoulItemInfo>(ItemType.ItemType_Soul))
		{
			if (item2 == null || item2.Config == null || item2.Config.BaseTemplateId != configDataSoulStoneInfo.BaseTemplateId || item2.Level != 1 || item2.ItemConfig.Rarity != Rarity.Rarity_SSR || (!_1 && item2.IsLocked) || m_compSoulPlanBase._0024lNe(item2.InstanceId))
			{
				continue;
			}
			int num6 = Enumerable.Count(item2.AdvanceProperties, (CommonPropertyInfo commonPropertyInfo) =>
			{
				foreach (PropertiesId item3 in _1)
				{
					if (item3 == commonPropertyInfo.Id)
					{
						return true;
					}
				}
				return false;
			});
			if (num6 == 0)
			{
				continue;
			}
			num4 += num6;
			if (count <= 1 || num6 < count)
			{
				if (num6 == count - 1 || count == 1)
				{
					list.Add(item2);
				}
				else
				{
					list2.Add(item2);
				}
			}
		}
		if (list.Count == 0 && list2.Count == 0)
		{
			return EnumerableEmptyRefs.EmptySoulItemInfoList;
		}
		if (num5 > num4)
		{
			list.AddRange(list2);
			return list;
		}
		List<SoulItemInfo> list3 = _0024HmB(list, list2, _1, _1);
		_0024lmB(_1, list3);
		int num7 = (_1 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		int maxConsumeCount = configDataSoulSuhunConstInfo.MaxConsumeCount;
		m_suhunAutoPutHelper._0024RmB(list, list2, _1, num7);
		List<SoulItemInfo> list4 = m_suhunAutoPutHelper._0024smB(maxConsumeCount);
		_0024FQB("*****************\n\n\n");
		_0024lmB(_1, list4);
		return list4;
	}

	private List<SoulItemInfo> _0024HmB(List<SoulItemInfo> _1, List<SoulItemInfo> _1, List<PropertiesId> _1, bool _1)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024KmB();
		int singlePropertyNeedCount = (_1 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		Dictionary<PropertiesId, int> dictionary = _1.ToDictionary((PropertiesId result) => result, delegate
		{
			return singlePropertyNeedCount;
		});
		List<SoulItemInfo> list = new List<SoulItemInfo>();
		int num = configDataSoulSuhunConstInfo.MaxConsumeCount;
		List<SoulItemInfo> list2 = new List<SoulItemInfo>(_1);
		list2.AddRange(_1);
		while (num > 0 && list2.Count > 0)
		{
			num--;
			SoulItemInfo soulItemInfo = _0024imB(list2, dictionary, _1);
			if (soulItemInfo != null)
			{
				list.Add(soulItemInfo);
				list2.Remove(soulItemInfo);
				_0024kmB(soulItemInfo, dictionary);
				if (dictionary.Count == 0)
				{
					break;
				}
			}
		}
		return list;
	}

	private SoulItemInfo _0024imB(List<SoulItemInfo> _1, Dictionary<PropertiesId, int> _1, bool _1)
	{
		int num = _0024ImB(_1, _1);
		int num2 = -1;
		SoulItemInfo result = null;
		foreach (SoulItemInfo item in _1)
		{
			int num3 = _0024jmB(_1, item, _1);
			if (num3 != 0)
			{
				if (num3 == num)
				{
					result = item;
					break;
				}
				if (num3 > num2)
				{
					num2 = num3;
					result = item;
				}
			}
		}
		return result;
	}

	private int _0024ImB(Dictionary<PropertiesId, int> _1, bool _1)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024KmB();
		int num = (_1 ? configDataSoulSuhunConstInfo.AutoPutPropertyMaxCountInSlimMode : configDataSoulSuhunConstInfo.AutoPutPropertyMaxCount);
		bool flag = _1.Count > num / 2;
		int num2 = 0;
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			num2 += _0024JmB(flag, item.Value, _1);
		}
		return num2;
	}

	private int _0024jmB(Dictionary<PropertiesId, int> _1, SoulItemInfo _1, bool _1)
	{
		int count = _1.Count;
		int num = Enumerable.Count(_1.AdvanceProperties, (CommonPropertyInfo commonPropertyInfo) => _1.ContainsKey(commonPropertyInfo.Id));
		if (num <= 0)
		{
			return 0;
		}
		bool flag = num > count / 2;
		int num2 = 0;
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			foreach (CommonPropertyInfo advanceProperty in _1.AdvanceProperties)
			{
				if (advanceProperty.Id == item.Key)
				{
					num2 += _0024JmB(flag, item.Value, _1);
				}
			}
		}
		return num2;
	}

	private static int _0024JmB(bool _1, int _1, bool _1)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024KmB();
		int num = (_1 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		if (_1)
		{
			return _1 + 100;
		}
		return num - _1 + 100;
	}

	private static void _0024kmB(SoulItemInfo _1, Dictionary<PropertiesId, int> _1)
	{
		foreach (CommonPropertyInfo advanceProperty in _1.AdvanceProperties)
		{
			if (_1.TryGetValue(advanceProperty.Id, out var value))
			{
				_1.set_Item(advanceProperty.Id, value - 1);
				if (value <= 1)
				{
					_1.Remove(advanceProperty.Id);
				}
			}
		}
	}

	private static ConfigDataSoulSuhunConstInfo _0024KmB()
	{
		return ConfigDataSoulSuhunConstInfo.GetConstInfo();
	}

	private void _0024lmB(List<PropertiesId> _1, List<SoulItemInfo> _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("lockPropertiesIds:");
		foreach (PropertiesId item in _1)
		{
			stringBuilder.Append($"{(int)item} ");
		}
		stringBuilder.AppendLine("");
		foreach (SoulItemInfo item2 in _1)
		{
			int num = 0;
			stringBuilder.Append($"Ins:{item2.InstanceId} Proper:");
			foreach (CommonPropertyInfo advanceProperty in item2.AdvanceProperties)
			{
				stringBuilder.Append($"{(int)advanceProperty.Id} ");
				if (_1.Contains(advanceProperty.Id))
				{
					num++;
				}
			}
			stringBuilder.Append($"  M:{num} ");
			stringBuilder.AppendLine();
		}
		_0024FQB(stringBuilder.ToString());
	}
}
