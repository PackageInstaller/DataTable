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

public class GamePlayerCompBagBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompBagBase, IGamePlayerBagBase, IGamePlayerComp
{
	protected DateTime m_checkTitleLastTime = DateTime.MinValue;

	public static int s_checkTitlePeriodSeconds = 60;

	[CompilerGenerated]
	private Action<int> _0024pib;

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

	private const int _0024Pib = 100;

	public event Action<int> EventOnPlayerTitleTimeout
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024pib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024pib;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pib, value2, action2);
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
		m_dcBase = _0024NrB()._0024yQd();
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compComposeBase = _0024NrB()._0024aQD<IGamePlayerCompComposeBase>("Compose");
		m_compSummaryBase = _0024NrB()._0024aQD<IGamePlayerCompSummaryBase>("Summary");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compSoulPlanBase = _0024NrB()._0024aQD<IGamePlayerCompSoulPlanBase>("SoulPlan");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024FMB();
		_0024nMB();
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		if (m_compBasicBase._0024PUd() >= m_checkTitleLastTime.AddSeconds(s_checkTitlePeriodSeconds))
		{
			_0024FMB();
			_0024nMB();
			m_checkTitleLastTime = m_compBasicBase._0024PUd();
		}
	}

	public T _0024liD<T>(ItemType p1, int p2) where T : BagItem
	{
		return m_dcBase._0024xue<T>(p1, p2);
	}

	public T _0024LiD<T>(long p1) where T : BagItem
	{
		return m_dcBase._0024Xue<T>(p1);
	}

	public IEnumerable<T> _0024miD<T>(ItemType p1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024Wue<T>(p1))
		{
			list.Add(item);
		}
		return list;
	}

	public IEnumerable<T> _0024MiD<T>(ItemType p1, int p2) where T : BagItem
	{
		List<T> list = new List<T>();
		if (BagItemHelper._0024xmB(p1))
		{
			foreach (T item in m_dcBase._0024yue<T>())
			{
				if (item.m_type == p1 && item.m_itemId == p2)
				{
					list.Add(item);
				}
			}
			return list;
		}
		T val = _0024liD<T>(p1, p2);
		if (val != null)
		{
			list.Add(val);
		}
		return list;
	}

	public IEnumerable<T> _0024niD<T>() where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024yue<T>())
		{
			list.Add(item);
		}
		return list;
	}

	public IEnumerable<T> _0024NiD<T>(ItemFunType p1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024yue<T>())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
			if (configDataItemInfo != null && configDataItemInfo.FunType == p1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024oiD(ItemType p1, int p2, int p3, GameFunctionType p4, string p5 = null)
	{
		if (BagItemHelper._0024xmB(p1))
		{
			_0024qrB("实例化物品请使用AddItem(InstanceId)添加");
			return;
		}
		_0024EMB(p1, p2, p3);
		m_operateLog.OutputItemOperateLog(p1, p2, p3, p4, p5);
	}

	public void _0024OiD(ItemType p1, int p2, int p3, GameFunctionType p4, string p5 = null, string p6 = null)
	{
		if (_0024DMB(p1))
		{
			long p7 = BagItem._0024AEb(p1, p2);
			_0024qiD(p7, p3, p4, p5, p6);
		}
		else if (p1 == ItemType.ItemType_Currency)
		{
			m_compBasicBase._0024gJD((CurrencyType)p2, -p3, p4, p5);
		}
	}

	public void _0024piD(long p1, GameFunctionType p2, string p3 = null)
	{
		BagItem bagItem = _0024LiD<BagItem>(p1);
		if (bagItem != null)
		{
			_0024qiD(p1, bagItem.m_count, p2, p3);
		}
	}

	public void _0024PiD(BagItem p1, GameFunctionType p2, string p3 = null, Dictionary<string, object> p4 = null)
	{
		if (p1 != null)
		{
			_0024fMB(p1);
			string p5 = null;
			if (p1 is InstanceBagItem instanceBagItem)
			{
				p5 = instanceBagItem._0024Fid(p4);
			}
			m_operateLog.OutputItemOperateLog(p1.m_type, p1.m_itemId, p1.m_count, p2, p3, p5);
		}
	}

	public void _0024qiD(long p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null)
	{
		BagItem bagItem = _0024LiD<BagItem>(p1);
		if (bagItem == null)
		{
			return;
		}
		if (_0024ZID(p1))
		{
			int num = _0024ajD(p1);
			if (!m_compCharacterBase._0024nOD(num, p1, out var p6))
			{
				_0024PrB("take down soul from character Result:{0} charId:{1} soulInstanceId:{2}", p6, num, p1);
				return;
			}
		}
		else
		{
			int num2 = _0024cID(p1);
			if (num2 > 0)
			{
				InstanceBagItem instanceBagItem = _0024LiD<InstanceBagItem>(p1);
				if (instanceBagItem != null)
				{
					ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
					if (configDataEnchantmentScrollInfo != null)
					{
						if (!m_compCharacterBase._0024AoD(num2, configDataEnchantmentScrollInfo.Equip, out var p7))
						{
							_0024PrB("TakeDownJewelry scroll from character Result:{0} charId:{1} scrollInstanceId:{2}", p7, num2, p1);
							return;
						}
						m_compCharacterBase._0024boD(num2, configDataEnchantmentScrollInfo.Equip);
						_0024OrB("TakeDownJewelry scroll from character charId:{0} scrollInstanceId:{1}", num2, p1);
					}
				}
			}
		}
		m_dcBase._0024Zue(p1, p2);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.ItemRemove, 3);
		objectGameEvent._0024iHb(0, bagItem.m_itemId);
		objectGameEvent._0024iHb(1, p2);
		objectGameEvent._0024iHb(2, p1);
		m_compPipeBase._0024StD(objectGameEvent);
		string text = null;
		if (bagItem is InstanceBagItem)
		{
			text = (bagItem as InstanceBagItem)._0024Fid();
		}
		if (text == null && p5 != null)
		{
			text = p5;
		}
		m_operateLog.OutputItemOperateLog(bagItem.m_type, bagItem.m_itemId, -p2, p3, p4, text);
		m_operateLog.OutputWebActivityRemoveItem(bagItem.m_type, bagItem.m_itemId, Math.Abs(p2).ToString());
	}

	public void _0024QiD(ItemInfo p1, GameFunctionType p2, string p3 = null)
	{
		if (p1 != null)
		{
			_0024OiD(p1.ItemType, p1.ItemId, p1.Count, p2, p3);
		}
	}

	public void _0024riD(BagItem p1, GameFunctionType p2, string p3 = null)
	{
		if (p1 != null)
		{
			_0024qiD(p1.InstanceId, p1.m_count, p2, p3);
		}
	}

	public void _0024RiD(IEnumerable<ItemInfo> p1, GameFunctionType p2, string p3 = null)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (ItemInfo item in p1)
		{
			_0024OiD(item.ItemType, item.ItemId, item.Count, p2, p3);
		}
	}

	public void _0024RiD(IEnumerable<long> p1, GameFunctionType p2, string p3 = null)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (long item in p1)
		{
			_0024piD(item, p2, p3);
		}
	}

	public void _0024siD(ItemType p1, GameFunctionType p2, string p3 = null)
	{
		foreach (BagItem item in m_dcBase._0024Wue<BagItem>(p1))
		{
			_0024riD(item, p2, p3);
		}
	}

	public bool _0024SiD(BagType p1)
	{
		return _0024BMB(p1) <= _0024bMB(p1).Count;
	}

	public bool _0024tiD(BagType p1, int p2)
	{
		int num = _0024BMB(p1);
		long num2 = _0024bMB(p1).Count;
		return num < num2 + p2;
	}

	public bool _0024TiD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);
		return m_dcBase._0024fUe() >= configDataConfigableConstInt;
	}

	public List<BagItem> _0024bMB(BagType p1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in m_dcBase._0024yue<BagItem>())
		{
			if (BagItemHelper._0024WmB(item.m_type) == p1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool _0024uiD(out int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBagInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBagInfo())
		{
			if (_0024SiD(item.Value.BagType))
			{
				switch (item.Value.BagType)
				{
				case BagType.BagType_Soul:
					p1 = 3015;
					break;
				case BagType.BagType_EnchantmentScroll:
					p1 = 3018;
					break;
				case BagType.BagType_Item:
					p1 = 3020;
					break;
				case BagType.BagType_CharacterFragment:
					p1 = 3021;
					break;
				default:
					p1 = 3001;
					break;
				}
				return true;
			}
		}
		p1 = 0;
		return false;
	}

	protected int _0024BMB(BagType p1)
	{
		ConfigDataBagInfo bagInfoByType = ConfigDataLoader.Instance.GetBagInfoByType(p1);
		if (bagInfoByType == null)
		{
			return int.MaxValue;
		}
		if (p1 == BagType.BagType_Soul)
		{
			return bagInfoByType.Capacity + m_dcBase._0024LUe();
		}
		return bagInfoByType.Capacity;
	}

	public bool _0024UiD(IEnumerable<ItemInfo> p1)
	{
		if (p1 == null)
		{
			return true;
		}
		foreach (ItemInfo item in BagItemHelper._0024XmB(p1))
		{
			if (!_0024viD(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024viD(ItemInfo p1)
	{
		if (p1 == null)
		{
			return true;
		}
		return _0024YiD(p1.ItemType, p1.ItemId, p1.Count);
	}

	public T _0024ViD<T>(ItemType p1, int p2) where T : BagItem
	{
		if (_0024DMB(p1))
		{
			return m_dcBase._0024xue<T>(p1, p2);
		}
		if (p1 == ItemType.ItemType_Currency)
		{
			if (!Enum.IsDefined(typeof(CurrencyType), p2))
			{
				throw new IndexOutOfRangeException($"CurrencyType dont contain {p2}");
			}
			return _0024cMB((CurrencyType)p2) as T;
		}
		return null;
	}

	public IEnumerable<T> _0024wiD<T>() where T : BagItem
	{
		List<T> list = new List<T>(m_dcBase._0024yue<T>());
		foreach (KeyValuePair<CurrencyType, long> item2 in m_compBasicBase._0024CkD())
		{
			if (item2.Value != 0L && new BagItem(ItemType.ItemType_Currency, (int)item2.Key, (int)item2.Value) is T item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected BagItem _0024cMB(CurrencyType p1)
	{
		long num = m_compBasicBase._0024ckD(p1);
		if (num != 0L)
		{
			return new BagItem(ItemType.ItemType_Currency, (int)p1, (int)num);
		}
		return null;
	}

	public void _0024WiD(long p1, int p2)
	{
		m_dcBase._0024cUe(p1, p2);
	}

	public void _0024xiD(long p1)
	{
		m_dcBase._0024CUe(p1);
	}

	public Dictionary<long, int> _0024XiD()
	{
		return m_dcBase._0024dUe();
	}

	public int _0024yiD(long p1)
	{
		Dictionary<long, int> dictionary = _0024XiD();
		if (dictionary == null)
		{
			return -1;
		}
		int value = -1;
		if (dictionary.TryGetValue(p1, out value))
		{
			return value;
		}
		return -1;
	}

	public bool _0024YiD(ItemType p1, int p2, int p3)
	{
		if (_0024DMB(p1))
		{
			BagItem bagItem = _0024liD<BagItem>(p1, p2);
			if (bagItem != null)
			{
				return bagItem.m_count >= p3;
			}
			return false;
		}
		if (p1 == ItemType.ItemType_Currency)
		{
			return m_compBasicBase._0024RkD((CurrencyType)p2, p3);
		}
		return false;
	}

	public bool _0024ziD(long p1, Predicate<InstanceBagItem> p2 = null)
	{
		InstanceBagItem instanceBagItem = _0024LiD<InstanceBagItem>(p1);
		if (instanceBagItem == null || instanceBagItem.m_count < 1)
		{
			return false;
		}
		if (p2 != null && !p2(instanceBagItem))
		{
			return false;
		}
		return true;
	}

	public bool _0024ZiD(IEnumerable<long> p1, Predicate<InstanceBagItem> p2 = null)
	{
		foreach (long item in p1)
		{
			if (!_0024ziD(item, p2))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024aID(List<int> p1, out List<BagItem> p2, out long p3, out int p4)
	{
		p3 = 0L;
		if (p1.Count == 0)
		{
			p2 = null;
			p4 = 3016;
			return false;
		}
		p1 = p1.Distinct().ToList();
		p2 = new List<BagItem>(p1.Count);
		foreach (int item in p1)
		{
			BagItem bagItem = _0024liD<BagItem>(ItemType.ItemType_CharacterFragment, item);
			if (bagItem == null)
			{
				p4 = 3005;
				return false;
			}
			int p5 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(item);
			IStaticActor staticActor = m_compCharacterBase._0024snD(p5);
			if (staticActor == null)
			{
				p4 = 3200;
				return false;
			}
			if (!staticActor._0024Hmd())
			{
				p4 = 3017;
				return false;
			}
			if (m_dcBase._0024nUe(item))
			{
				p4 = 3030;
				return false;
			}
			ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p5);
			p3 += bagItem.m_count * configDataCharacterStarGrowInfo.ClipExchange;
			p2.Add(bagItem);
		}
		p4 = 0;
		return true;
	}

	public bool _0024AID(int p1, bool p2, out int p3)
	{
		p3 = 0;
		if (p2)
		{
			if (m_dcBase._0024nUe(p1))
			{
				p3 = 3030;
				return false;
			}
			BagItem bagItem = _0024liD<BagItem>(ItemType.ItemType_CharacterFragment, p1);
			if (bagItem == null || bagItem.m_count == 0)
			{
				p3 = 3005;
				return false;
			}
		}
		else if (!m_dcBase._0024nUe(p1))
		{
			p3 = 3031;
			return false;
		}
		return true;
	}

	public bool _0024bID(int p1, int p2, out int p3)
	{
		BagItem bagItem = _0024liD<BagItem>(ItemType.ItemType_CharacterFragment, p1);
		if (bagItem == null)
		{
			p3 = 3005;
			return false;
		}
		if (p2 <= 0)
		{
			p3 = -33;
			return false;
		}
		int p4 = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(p1);
		IStaticActor staticActor = m_compCharacterBase._0024snD(p4);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (staticActor._0024aGC() < Rarity.Rarity_SSR)
		{
			p3 = 3022;
			return false;
		}
		if (!staticActor._0024Hmd())
		{
			p3 = 3017;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount);
		if (bagItem.m_count < p2 * configDataConfigableConstInt)
		{
			p3 = 3002;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024BID(BagType p1, GameFunctionType p2)
	{
		foreach (BagItem item in _0024bMB(p1))
		{
			_0024riD(item, p2);
		}
	}

	public int _0024cID(long p1)
	{
		Dictionary<long, int> dictionary = m_dcBase._0024dUe();
		if (!dictionary.ContainsKey(p1))
		{
			return 0;
		}
		return dictionary.get_Item(p1);
	}

	public void _0024CID()
	{
		m_dcBase._0024BUe();
	}

	public void _0024dID()
	{
		m_dcBase._0024DUe();
	}

	public void _0024DID(Action<BagItem> p1, ItemType p2, int p3)
	{
		m_itemEventManager._0024kmB(p2, p1, p3);
	}

	public void _0024eID(Action<BagItem> p1, ItemType p2, int p3)
	{
		m_itemEventManager._0024KmB(p2, p1, p3);
	}

	public void _0024EID(BagItem p1)
	{
		m_dcBase._0024EUe(p1);
	}

	public void _0024CMB(Action<int> p1)
	{
		EventOnPlayerTitleTimeout += p1;
	}

	public void _0024dMB(Action<int> p1)
	{
		EventOnPlayerTitleTimeout -= p1;
	}

	public bool _0024fID(long p1, bool p2, out int p3)
	{
		p3 = 0;
		BagItem bagItem = m_dcBase._0024Xue<BagItem>(p1);
		if (bagItem == null)
		{
			p3 = 3005;
			return false;
		}
		if (bagItem.m_type == ItemType.ItemType_Soul && ((SoulItemInfo)bagItem).PreDiscard)
		{
			p3 = 3719;
			return false;
		}
		if (bagItem.IsLocked == p2)
		{
			p3 = (p2 ? 3713 : 3714);
			return false;
		}
		return true;
	}

	public bool _0024FID(IEnumerable<long> p1, bool p2, out HashSet<long> p3, out int p4)
	{
		p4 = 0;
		p3 = new HashSet<long>();
		foreach (long item in p1)
		{
			if (!_0024fID(item, p2, out var p5))
			{
				if (p5 != 0 && 3714 != p5 && 3713 != p5)
				{
					p4 = p5;
				}
			}
			else
			{
				p3.Add(item);
			}
		}
		return p3.Count > 0;
	}

	public long _0024gID(int p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return 0L;
		}
		if (_0024DMB(configDataItemInfo.ItemType))
		{
			BagItem bagItem = _0024liD<BagItem>(configDataItemInfo.ItemType, p1);
			if (bagItem != null)
			{
				return bagItem.m_count;
			}
			return 0L;
		}
		if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
		{
			return m_compBasicBase._0024ckD((CurrencyType)p1);
		}
		return 0L;
	}

	public bool _0024GID(IEnumerable<long> p1, bool p2)
	{
		int p3 = 0;
		if (_0024FID(p1, p2, out var _, out p3))
		{
			return true;
		}
		return false;
	}

	public bool _0024hID(IEnumerable<long> p1, bool p2, out int p3)
	{
		p3 = 0;
		if (_0024FID(p1, p2, out var p4, out p3))
		{
			if (3719 == p3)
			{
				p3 = (p2 ? 3723 : 3724);
			}
			foreach (long item in p4)
			{
				m_dcBase._0024eUe(item, p2);
				_0024OrB("LockItem success, instanceId={0} isLock={1}", item, p2);
			}
		}
		else
		{
			_0024OrB("LockItem failed set nothing, instanceIds={0} isLock={1} errCode={2}", p1, p2, p3);
		}
		return true;
	}

	protected bool _0024DMB(ItemType p1)
	{
		switch (p1)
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
			_0024qrB("确实物品类型:{0}对是否存在于背包的判断", p1);
			return false;
		}
	}

	protected bool _0024eMB(CurrencyType p1, GameFunctionType p2)
	{
		switch (p1)
		{
		case CurrencyType.CurrencyType_OldWorldCoin2:
			if (p2 != GameFunctionType.GameFunctionType_FriendAssistance && p2 != GameFunctionType.GameFunctionType_FriendshipGiving)
			{
				return p2 != GameFunctionType.GameFunctionType_GuildAssistShared;
			}
			return false;
		case CurrencyType.CurrencyType_Reputation:
			if (p2 != GameFunctionType.GameFunctionType_BackFlowActivity && p2 != GameFunctionType.GameFunctionType_BattlePassReward)
			{
				return p2 == GameFunctionType.GameFunctionType_LostRewardRetrieval;
			}
			return true;
		case CurrencyType.CurrencyType_SBSectReputation:
			return p2 == GameFunctionType.GameFunctionType_SelfBuildSectSeasonMission;
		default:
			return false;
		}
	}

	public bool _0024HID(ItemType p1, int p2, int p3)
	{
		int p4 = 0;
		int p5 = 0;
		return _0024iID(p1, p2, p3, out p4, out p5);
	}

	public bool _0024iID(ItemType p1, int p2, int p3, out int p4, out int p5)
	{
		p4 = _0024IID(p1, p2);
		p5 = 0;
		if (p4 > 0)
		{
			p5 = _0024liD<BagItem>(p1, p2)?.m_count ?? 0;
			if (p3 + p5 > p4)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024IID(ItemType p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		if (configDataItemInfo.BagMaxCount <= 0)
		{
			return 0;
		}
		if (p1 == ItemType.ItemType_Item || p1 == ItemType.ItemType_HomeMaterial)
		{
			return configDataItemInfo.BagMaxCount + _0024NrB()._0024ZqD(RectificationFunctionType.AddBagItemCountLimit, p2);
		}
		return 0;
	}

	public bool _0024jID(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(p1) == null)
		{
			p2 = 3005;
			return false;
		}
		if (!m_compBasicBase._0024skD().Contains(p1))
		{
			p2 = 3002;
			return false;
		}
		if (!ConfigDataLoader.Instance.GetConfigDataNameplateInfo(p1).IsTimeValid(m_compBasicBase._0024PUd()))
		{
			p2 = 12652;
			return false;
		}
		if (m_compBasicBase._0024UkD() == p1)
		{
			p2 = int.MinValue;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024JID(int p1)
	{
		m_compSummaryBase._0024Bpe(p1);
		m_compBasicBase._0024vkD(p1);
	}

	public bool _0024kID(int p1, int p2, out int p3)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BadgeEquipLimit);
		if (p2 < 0 || p2 >= configDataConfigableConstInt)
		{
			p3 = int.MinValue;
			return false;
		}
		if (p1 != 0 && ConfigDataLoader.Instance.GetConfigDataItemInfo(p1) == null)
		{
			p3 = 3005;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024KID(int p1, DateTime p2, int p3)
	{
		if (p1 == 0)
		{
			m_compBasicBase._0024CKD(p1, p2, p3);
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.EquipBadge));
			return;
		}
		IList<KeyValuePair<int, DateTime>> list = m_compBasicBase._0024bKD();
		int num = list.ToList().FindIndex((KeyValuePair<int, DateTime> keyValuePair2) => keyValuePair2.Key == p1);
		if (list.get_Item(p3).Key != 0)
		{
			KeyValuePair<int, DateTime> keyValuePair = list.get_Item(p3);
			m_compBasicBase._0024CKD(p1, p2, p3);
			if (num != -1)
			{
				m_compBasicBase._0024CKD(keyValuePair.Key, keyValuePair.Value, num);
			}
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.EquipBadge));
		}
		else
		{
			if (num != -1)
			{
				m_compBasicBase._0024CKD(0, DateTime.MinValue, num);
			}
			m_compBasicBase._0024CKD(p1, p2, p3);
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.EquipBadge));
		}
	}

	public int _0024lID()
	{
		return m_dcBase._0024JUe();
	}

	public DateTime _0024LID(int p1)
	{
		return m_dcBase._0024kUe(p1);
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024mID()
	{
		return m_dcBase._0024KUe();
	}

	protected void _0024EMB(ItemType p1, int p2, int p3)
	{
		m_dcBase._0024Yue(p1, p2, p3);
		if (p1 == ItemType.ItemType_EnchantmentScroll)
		{
			m_dcBase._0024lUe(p2, m_compBasicBase._0024PUd());
		}
	}

	protected void _0024fMB(BagItem p1)
	{
		m_dcBase._0024zue(p1);
		if (p1.m_type == ItemType.ItemType_EnchantmentScroll)
		{
			m_dcBase._0024lUe(p1.m_itemId, m_compBasicBase._0024PUd());
		}
	}

	protected void _0024FMB()
	{
		HashSet<int> hashSet = m_compBasicBase._0024wkD();
		foreach (int item in m_compBasicBase._0024skD())
		{
			if (hashSet == null || !hashSet.Contains(item))
			{
				ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(item);
				if (configDataNameplateInfo != null && !configDataNameplateInfo.IsTimeValid(m_compBasicBase._0024PUd()))
				{
					_0024MID(item);
				}
			}
		}
	}

	protected virtual void _0024MID(int p1)
	{
		if (p1 == m_compBasicBase._0024UkD())
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DefaultNameplate);
			_0024JID(configDataConfigableConstInt);
		}
		_0024OrB("OnTitleOutdate oldTitleId:{0}", p1);
		if (_0024pib != null)
		{
			_0024pib(p1);
		}
		m_compBasicBase._0024VkD(p1);
	}

	public bool _0024nID(long p1, List<long> p2, List<BagItem> p3)
	{
		SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(p1);
		if (soulItemInfo == null)
		{
			return true;
		}
		bool flag = _0024NID(soulItemInfo, out var p4);
		int num = _0024oID(soulItemInfo, p4, !flag);
		int num2 = _0024iMB(p3) + _0024VID(p2);
		return num < num2;
	}

	public int _0024gMB(SoulItemInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity);
		return _0024oID(p1, configDataSoulRarityInfo.LevelLimit);
	}

	public bool _0024NID(SoulItemInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 0;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity);
		int soulReachableLevel = ConfigDataLoader.Instance.GetSoulReachableLevel(m_compBasicBase._0024wjD());
		p2 = Math.Min(soulReachableLevel, configDataSoulRarityInfo.LevelLimit);
		return p2 == configDataSoulRarityInfo.LevelLimit;
	}

	public int _0024oID(SoulItemInfo p1, int p2, bool p3 = false)
	{
		if (p1 == null || p1.Level >= p2)
		{
			return 0;
		}
		int num = -p1.Exp;
		int num2 = p1.Level;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num2);
		while (configDataSoulLevelInfo != null)
		{
			num += configDataSoulLevelInfo.Exp;
			num2++;
			configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num2);
			if (num2 >= p2)
			{
				if (p3 && configDataSoulLevelInfo != null)
				{
					num += configDataSoulLevelInfo.Exp;
				}
				break;
			}
		}
		return Math.Max(0, num);
	}

	public void _0024OID(List<SoulRemakeWaitSelectItemInfo> p1)
	{
		m_dcBase._0024gUe(p1);
	}

	public bool _0024pID(long p1, out int p2)
	{
		SoulItemInfo soulItem = _0024LiD<SoulItemInfo>(p1);
		if (soulItem == null)
		{
			p2 = 3005;
			return false;
		}
		if (soulItem.Config == null)
		{
			p2 = 5213;
			return false;
		}
		if (soulItem.ItemConfig.Rarity != Rarity.Rarity_SSR)
		{
			p2 = 3718;
			return false;
		}
		if (soulItem.m_redefineLockPropertyId == -1)
		{
			p2 = 52223;
			return false;
		}
		RepeatedField<ItemInfo> materialList = ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value.MaterialList;
		if (!_0024UiD(materialList))
		{
			p2 = 3002;
			return false;
		}
		int num = _0024DjD(soulItem, soulItem.m_redefineLockPropertyId);
		int value = soulItem.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == (PropertiesId)soulItem.m_redefineLockPropertyId).Value;
		if (num <= value)
		{
			p2 = 5222;
			return false;
		}
		p2 = 0;
		return true;
	}

	public int _0024PID()
	{
		return m_dcBase._0024iUe();
	}

	public void _0024qID(int p1)
	{
		m_dcBase._0024jUe(p1);
		_0024OrB("SetSoulRedefineLuckValue old luckValue ={0}, new luckValue = {1}", m_dcBase._0024iUe(), p1);
	}

	public void _0024QID(long p1, int p2)
	{
		m_dcBase._0024HUe(p1, p2);
	}

	public void _0024rID(long p1)
	{
		m_dcBase._0024IUe(p1);
		_0024jMB(p1);
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024RID()
	{
		return m_dcBase._0024GUe();
	}

	public void _0024sID()
	{
		m_dcBase._0024hUe();
	}

	public bool _0024SID(long p1, int p2, out int p3)
	{
		SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(p1);
		if (soulItemInfo == null)
		{
			p3 = 3005;
			return false;
		}
		if (soulItemInfo.Config == null)
		{
			p3 = 5213;
			return false;
		}
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
		if (configDataSoulLevelInfo == null)
		{
			p3 = 5213;
			return false;
		}
		if (soulItemInfo.m_redefineLockPropertyId != -1)
		{
			p3 = 5220;
			return false;
		}
		int unlockCount = configDataSoulLevelInfo.UnlockCount;
		bool flag = false;
		for (int i = 0; i < unlockCount; i++)
		{
			if (soulItemInfo.AdvanceProperties.get_Item(i).Id == (PropertiesId)p2)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			p3 = 5221;
			return false;
		}
		int num = _0024DjD(soulItemInfo, p2);
		int value = soulItemInfo.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == (PropertiesId)p2).Value;
		if (num <= value)
		{
			p3 = 5222;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024tID(long p1, out int p2)
	{
		IEnumerable<SoulRemakeWaitSelectItemInfo> enumerable = m_dcBase._0024GUe();
		if (!enumerable.Any())
		{
			p2 = 5219;
			return false;
		}
		bool flag = false;
		foreach (SoulRemakeWaitSelectItemInfo item in enumerable)
		{
			if (item.SoulItem.InstanceId == p1)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			p2 = 5219;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024TID(List<long> p1, int p2, out int p3)
	{
		if (p1.Count != 2)
		{
			p3 = -33;
			return false;
		}
		if (p1.Distinct().Count() != p1.Count)
		{
			p3 = 5211;
			return false;
		}
		SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(p1.get_Item(0));
		SoulItemInfo soulItemInfo2 = _0024LiD<SoulItemInfo>(p1.get_Item(1));
		if (soulItemInfo == null || soulItemInfo2 == null)
		{
			p3 = 5212;
			return false;
		}
		if (soulItemInfo2.Level != 1 || soulItemInfo.Level != 1)
		{
			p3 = 5209;
			return false;
		}
		if (soulItemInfo2.Config == null || soulItemInfo.Config == null)
		{
			p3 = 5214;
			return false;
		}
		if (soulItemInfo2.Config.BaseTemplateId != soulItemInfo.Config.BaseTemplateId)
		{
			p3 = 5208;
			return false;
		}
		if (soulItemInfo2.ItemConfig == null)
		{
			p3 = 5214;
			return false;
		}
		if (soulItemInfo2.ItemConfig.Rarity != Rarity.Rarity_SSR)
		{
			p3 = 3718;
			return false;
		}
		if (!ConfigDataSoulRarityInfo.Rarity2Info.TryGetValue(soulItemInfo2.ItemConfig.Rarity, out var _))
		{
			p3 = 5214;
			return false;
		}
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		if (keyValuePair.Value == null)
		{
			p3 = 5214;
			return false;
		}
		if (!_0024UiD(keyValuePair.Value.MaterialList))
		{
			p3 = 5216;
			return false;
		}
		if (p2 == -1)
		{
			p3 = 0;
			return true;
		}
		PropertiesId lockId = (PropertiesId)p2;
		bool flag = soulItemInfo.AdvanceProperties.Exists((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == lockId);
		bool flag2 = soulItemInfo2.AdvanceProperties.Exists((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == lockId);
		if (!flag || !flag2)
		{
			p3 = 5217;
			return false;
		}
		p3 = 0;
		return true;
	}

	public int _0024uID(List<long> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		float num = 0f;
		foreach (long item in p1)
		{
			SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				int smeltExp = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(soulItemInfo.ItemConfig.Rarity).SmeltExp;
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SoulExp2HeavenDustRatio);
				num += (float)smeltExp * ((float)configDataConfigableConstInt / 100f);
			}
		}
		return (int)num;
	}

	public int _0024UID(List<BagItem> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return 0;
		}
		int num = _0024iMB(p1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SoulExp2HeavenDustRatio);
		return (int)((float)num * ((float)configDataConfigableConstInt / 100f));
	}

	protected bool _0024GMB(long p1, List<long> p2, List<BagItem> p3, out int p4)
	{
		if (p2.Contains(p1))
		{
			p4 = 3720;
			return false;
		}
		SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(p1);
		if (soulItemInfo == null)
		{
			p4 = 3708;
			return false;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo.m_itemId);
		if (configDataSoulStoneInfo == null)
		{
			p4 = 3101;
			return false;
		}
		List<BagItem> list = BagItemHelper._0024vmB(p3);
		ConfigDataSoulTypeInfo soulTypeInfo = ConfigDataLoader.Instance.GetSoulTypeInfo(configDataSoulStoneInfo.SoulType);
		foreach (BagItem item in list)
		{
			if (item.m_type != ItemType.ItemType_Material)
			{
				p4 = 3007;
				return false;
			}
			if (soulTypeInfo != null && !soulTypeInfo.MaterialIds.Contains(item.m_itemId) && !configDataSoulStoneInfo.CommonMaterialIds.Contains(item.m_itemId))
			{
				p4 = 3007;
				return false;
			}
			if (item.IsLocked)
			{
				p4 = 3010;
				return false;
			}
			if (item.m_count < 0)
			{
				p4 = -33;
				return false;
			}
			if (!_0024YiD(item.m_type, item.m_itemId, item.m_count))
			{
				p4 = 3002;
				return false;
			}
		}
		foreach (long item2 in p2)
		{
			SoulItemInfo soulItemInfo2 = _0024LiD<SoulItemInfo>(item2);
			if (soulItemInfo2 == null)
			{
				p4 = 3708;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo2.m_itemId) == null)
			{
				p4 = 3711;
				return false;
			}
			if (soulItemInfo2.IsLocked)
			{
				p4 = 3010;
				return false;
			}
			if (_0024ajD(item2) > 0)
			{
				p4 = 3715;
				return false;
			}
		}
		p4 = 0;
		return true;
	}

	protected bool _0024hMB(long p1, List<long> p2, List<BagItem> p3, out int p4)
	{
		SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(p1);
		if (soulItemInfo == null)
		{
			p4 = 3708;
			return false;
		}
		if (soulItemInfo._0024bEb())
		{
			p4 = 3703;
			return false;
		}
		if (!_0024GMB(p1, p2, p3, out p4))
		{
			return false;
		}
		if (_0024iMB(p3) + _0024VID(p2) < 0)
		{
			p4 = -33;
			return false;
		}
		int num = _0024uID(p2);
		num += _0024UID(p3);
		if (!m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Gold, num))
		{
			p4 = 2008;
			return false;
		}
		p4 = 0;
		return true;
	}

	public void _0024HMB(long p1, List<long> p2, List<BagItem> p3)
	{
		SoulItemInfo p4 = _0024LiD<SoulItemInfo>(p1);
		int val = _0024iMB(p3) + _0024VID(p2);
		bool flag = _0024NID(p4, out var p5);
		int val2 = _0024oID(p4, p5, !flag);
		val = Math.Min(val, val2);
		int num = _0024uID(p2);
		num += _0024UID(p3);
		p4 = _0024vID(p1, val);
		_0024RiD(p2, GameFunctionType.GameFunctionType_SoulStarUp);
		foreach (BagItem item in p3)
		{
			_0024riD(item, GameFunctionType.GameFunctionType_SoulStarUp);
		}
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Gold, -num, GameFunctionType.GameFunctionType_SoulStarUp, p1.ToString());
		m_dcBase._0024EUe(p4);
		int num2 = _0024ajD(p1);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SoulAddExp, 4);
		objectGameEvent._0024iHb(0, p1);
		objectGameEvent._0024iHb(1, p4.Level);
		objectGameEvent._0024iHb(2, num2);
		objectGameEvent._0024iHb(3, p4.m_itemId);
		m_compPipeBase._0024StD(objectGameEvent);
	}

	public SoulItemInfo _0024vID(long p1, int p2)
	{
		SoulItemInfo soulItemInfo = m_dcBase._0024Xue<SoulItemInfo>(p1);
		int level = soulItemInfo.Level;
		bool flag = false;
		int num = p2 + soulItemInfo.Exp;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
		_0024NID(soulItemInfo, out var p3);
		int num2 = 1000;
		while (num >= configDataSoulLevelInfo.Exp)
		{
			num2--;
			if (num2 < 0)
			{
				break;
			}
			ConfigDataSoulLevelInfo configDataSoulLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level + 1);
			if (configDataSoulLevelInfo2 == null || soulItemInfo.Level >= p3)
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
			_0024IMB(soulItemInfo);
		}
		m_dcBase._0024EUe(soulItemInfo);
		if (num2 < 0)
		{
			_0024qrB("SoulAddExp loop times overflow");
		}
		_0024OrB("after soul add exp! userId:{0} soul:{1}", m_compBasicBase._0024qkD(), soulItemInfo);
		int p4 = 0;
		int p5 = 0;
		int p6 = _0024ajD(p1);
		IStaticActor staticActor = m_compCharacterBase._0024snD(p6);
		if (staticActor != null)
		{
			p4 = staticActor._0024WgC();
			p5 = staticActor._0024xgC();
		}
		m_operateLog.OutputCharSoulLevelUpLog(p6, p4, p5, soulItemInfo.m_itemId, p1, level, soulItemInfo.Level);
		return soulItemInfo;
	}

	public int _0024VID(List<long> p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		float num = 0f;
		foreach (long item in p1)
		{
			SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				num += (float)_0024wID(soulItemInfo.m_itemId, soulItemInfo.Level, soulItemInfo.Exp);
			}
		}
		return (int)num;
	}

	public int _0024wID(int p1, int p2, int p3)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		if (!ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(configDataItemInfo.Rarity))
		{
			_0024qrB("soul id:{0} rarity:{1}", p1, configDataItemInfo.Rarity);
			return 0;
		}
		float num = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity).SmeltExp;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(p2);
		if (configDataSoulLevelInfo == null)
		{
			_0024qrB("soul id:{0} level:{1}");
			return (int)num;
		}
		num += (float)(p3 * configDataSoulLevelInfo.KeepRatio) / 100f;
		for (int i = 0; i < p2; i++)
		{
			configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(i);
			if (configDataSoulLevelInfo != null)
			{
				num += (float)(configDataSoulLevelInfo.Exp * configDataSoulLevelInfo.KeepRatio) / 100f;
			}
		}
		return (int)num;
	}

	public int _0024iMB(List<BagItem> p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (BagItem item in p1)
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

	public bool _0024WID(List<long> p1, out int p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			SoulItemInfo soulItemInfo = m_dcBase._0024Xue<SoulItemInfo>(p1.get_Item(i));
			if (soulItemInfo == null)
			{
				p2 = 3005;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo.m_itemId) == null)
			{
				p2 = 3101;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public virtual bool _0024xID(List<long> p1, out int p2)
	{
		if (!_0024WID(p1, out p2))
		{
			return false;
		}
		foreach (long item in p1)
		{
			SoulItemInfo soulItemInfo = m_dcBase._0024Xue<SoulItemInfo>(item);
			if (soulItemInfo == null)
			{
				p2 = 3005;
				return false;
			}
			_0024qiD(item, 1, GameFunctionType.GameFunctionType_SoulMeltDown);
			ConfigDataLoader.Instance.GetConfigDataItemInfo(soulItemInfo.m_itemId);
			if (!_0024XID(soulItemInfo, out p2))
			{
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	protected virtual bool _0024XID(SoulItemInfo p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	private void _0024IMB(SoulItemInfo p1)
	{
		if (p1 != null)
		{
			int num = _0024ajD(p1.InstanceId);
			if (num > 0)
			{
				m_compCharacterBase._0024snD(num)?._0024LjC(p1);
			}
			_0024OrB("Soul Level Up " + p1);
		}
	}

	private void _0024jMB(long p1)
	{
		int num = _0024ajD(p1);
		if (num > 0)
		{
			m_compCharacterBase._0024snD(num)?._0024mjC();
		}
		_0024OrB("Soul Redefine Success Up " + p1);
	}

	public void _0024yID(long p1, int p2)
	{
		m_dcBase._0024aUe(p1, p2);
	}

	public void _0024YID(long p1)
	{
		m_dcBase._0024AUe(p1);
	}

	public List<SoulItemInfo> _0024zID(int p1)
	{
		List<SoulItemInfo> result = new List<SoulItemInfo>();
		foreach (KeyValuePair<long, int> item in m_dcBase._0024bUe())
		{
			if (item.Value == p1 && _0024LiD<SoulItemInfo>(item.Key) == null)
			{
				_0024qrB("无法通过InstanceId：{0}找到soul", item.Key);
			}
		}
		return result;
	}

	public Dictionary<CharacterEquipType, InstanceBagItem> _0024JMB(int p1)
	{
		Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
		foreach (KeyValuePair<long, int> item in m_dcBase._0024dUe())
		{
			if (item.Value == p1)
			{
				InstanceBagItem instanceBagItem = _0024LiD<InstanceBagItem>(item.Key);
				if (instanceBagItem == null)
				{
					_0024qrB("无法通过InstanceId：{0}找到soul", item.Key);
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

	public bool _0024ZID(long p1)
	{
		return m_dcBase._0024bUe().ContainsKey(p1);
	}

	public int _0024ajD(long p1)
	{
		Dictionary<long, int> dictionary = m_dcBase._0024bUe();
		if (dictionary.ContainsKey(p1))
		{
			return dictionary.get_Item(p1);
		}
		return 0;
	}

	public bool _0024AjD(Rarity p1, int p2, out int p3)
	{
		if (!ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(p1))
		{
			p3 = 3101;
			return false;
		}
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(p1);
		if (configDataSoulRarityInfo.Result == 0)
		{
			p3 = 3716;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSoulRarityInfo.SoulParticleId);
		if (!_0024YiD(configDataItemInfo.ItemType, configDataSoulRarityInfo.SoulParticleId, configDataSoulRarityInfo.SoulParticleCount * p2))
		{
			p3 = 3002;
			return false;
		}
		if (_0024tiD(BagType.BagType_Soul, p2))
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024bjD(Rarity p1, int p2)
	{
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSoulRarityInfo.SoulParticleId);
		_0024OiD(configDataItemInfo.ItemType, configDataSoulRarityInfo.SoulParticleId, configDataSoulRarityInfo.SoulParticleCount * p2, GameFunctionType.GameFunctionType_SoulCompose);
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ComposeSoul, (int)p1));
	}

	public bool _0024BjD(long p1, bool p2, out int p3)
	{
		p3 = 0;
		BagItem bagItem = _0024LiD<BagItem>(p1);
		if (bagItem == null)
		{
			p3 = 3005;
			return false;
		}
		if (bagItem.m_type != ItemType.ItemType_Soul)
		{
			p3 = 3007;
			return false;
		}
		if (bagItem.IsLocked)
		{
			p3 = 3010;
			return false;
		}
		if (_0024ZID(p1))
		{
			p3 = 3715;
			return false;
		}
		if (((SoulItemInfo)bagItem).PreDiscard == p2)
		{
			p3 = (p2 ? 3719 : 3725);
			return false;
		}
		return true;
	}

	public bool _0024cjD(IEnumerable<long> p1, bool p2)
	{
		int p3 = 0;
		if (_0024CjD(p1, p2, out var _, out p3))
		{
			return true;
		}
		return false;
	}

	public bool _0024CjD(IEnumerable<long> p1, bool p2, out HashSet<long> p3, out int p4)
	{
		p4 = 0;
		p3 = new HashSet<long>();
		foreach (long item in p1)
		{
			if (!_0024BjD(item, p2, out var p5))
			{
				if (p5 != 0 && 3725 != p5 && 3719 != p5)
				{
					p4 = p5;
				}
			}
			else
			{
				p3.Add(item);
			}
		}
		return p3.Count > 0;
	}

	public bool _0024djD(IEnumerable<long> p1, bool p2, out int p3)
	{
		p3 = 0;
		if (_0024CjD(p1, p2, out var p4, out p3))
		{
			if (3010 == p3 || 3715 == p3)
			{
				p3 = (p2 ? 3721 : 3722);
			}
			foreach (long item in p4)
			{
				m_dcBase._0024FUe(item, p2);
				_0024OrB("SetItemPreDiscard success, instanceId={0} preDiscard={1}", item, p2);
			}
		}
		else
		{
			_0024OrB("SetItemPreDiscard failed set nothing, instanceIds={0} preDiscard={1} errCode={2}", p1, p2, p3);
		}
		return true;
	}

	protected void _0024kMB(List<long> p1, BagItem p2, int p3 = -1)
	{
		List<SoulRemakeWaitSelectItemInfo> list = new List<SoulRemakeWaitSelectItemInfo>();
		foreach (long item in p1)
		{
			list.Add(new SoulRemakeWaitSelectItemInfo
			{
				SoulItem = (_0024LiD<SoulItemInfo>(item)._0024fid() as SoulItemInfo),
				IsNew = false
			});
		}
		list.Add(new SoulRemakeWaitSelectItemInfo
		{
			SoulItem = (p2 as SoulItemInfo),
			IsNew = true
		});
		KeyValuePair<int, ConfigDataSoulRemakeMaterialInfo> keyValuePair = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataSoulRemakeMaterialInfo().FirstOrDefault();
		_0024RiD(p1, GameFunctionType.GameFunctionType_SoulRemakeFunc);
		_0024RiD(keyValuePair.Value.MaterialList, GameFunctionType.GameFunctionType_SoulRemakeFunc);
		_0024OID(list);
	}

	protected void _0024KMB(long p1)
	{
		SoulItemInfo soulItem = _0024RID().FirstOrDefault((SoulRemakeWaitSelectItemInfo soulRemakeWaitSelectItemInfo) => soulRemakeWaitSelectItemInfo.SoulItem.InstanceId == p1).SoulItem;
		_0024PiD(soulItem, GameFunctionType.GameFunctionType_SoulRemakeFunc);
		_0024sID();
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SoulRemake);
		m_compPipeBase._0024StD(p2);
	}

	protected int _0024lMB(ConfigDataSoulStoneInfo p1, PropertiesId p2)
	{
		foreach (KeyValuePair<int, List<ConfigDataSoulRandomPropertyInfo>> item in p1.SubGroup2Info)
		{
			if (item.Value.Find((ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo) => configDataSoulRandomPropertyInfo.PropertyId == p2) != null)
			{
				return item.Key;
			}
		}
		return 0;
	}

	protected void _0024LMB(long p1, bool p2)
	{
		ConfigDataSoulRedefineInfo value = ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value;
		if (p2)
		{
			_0024rID(p1);
			_0024qID(0);
		}
		else
		{
			_0024qID(_0024PID() + value.ChangeLuckValue);
		}
		_0024RiD(value.MaterialList, GameFunctionType.GameFunctionType_SoulPropRefine);
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SoulRedefine);
		m_compPipeBase._0024StD(p3);
	}

	public int _0024DjD(SoulItemInfo p1, int p2)
	{
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1.Config.BaseTemplateId);
		int key = _0024lMB(configDataSoulStoneInfo, (PropertiesId)p2);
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

	public List<ItemInfo> _0024ejD(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		ItemInfo itemInfo = _0024mMB(p1, p3);
		if (itemInfo == null)
		{
			return null;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		int num = itemInfo.Count;
		IEnumerable<ConfigDataSoulSuhunMaterialReplaceInfo> allMaterialReplaceInfos = ConfigDataSoulSuhunMaterialReplaceInfo.GetAllMaterialReplaceInfos(p2, itemInfo.ItemId);
		if (allMaterialReplaceInfos == null)
		{
			list.Add(itemInfo);
			p4 = num;
			return list;
		}
		foreach (ConfigDataSoulSuhunMaterialReplaceInfo item2 in allMaterialReplaceInfos)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.ID);
			if (configDataItemInfo == null)
			{
				continue;
			}
			int num2 = (int)_0024gID(item2.ID);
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
			int num3 = (int)_0024gID(itemInfo.ItemId);
			if (num3 > 0 && num3 >= num)
			{
				list.Add(new ItemInfo
				{
					ItemType = configDataItemInfo2.ItemType,
					ItemId = configDataItemInfo2.ID,
					Count = num
				});
				p4 = num;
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

	private ItemInfo _0024mMB(int p1, bool p2)
	{
		if (!p2)
		{
			ConfigDataSoulSuhunLockMaterialInfo configDataSoulSuhunLockMaterialInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuhunLockMaterialInfo(p1);
			if (configDataSoulSuhunLockMaterialInfo == null || configDataSoulSuhunLockMaterialInfo.Material.Count != 1)
			{
				return null;
			}
			return configDataSoulSuhunLockMaterialInfo.Material.get_Item(0);
		}
		ConfigDataSoulSuhunSlimModeInfo configDataSoulSuhunSlimModeInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuhunSlimModeInfo(p1);
		if (configDataSoulSuhunSlimModeInfo == null || configDataSoulSuhunSlimModeInfo.Material.Count != 1)
		{
			return null;
		}
		return configDataSoulSuhunSlimModeInfo.Material.get_Item(0);
	}

	public bool _0024EjD(List<long> p1, List<int> p2, bool p3, out int p4, out List<ItemInfo> p5, out int p6)
	{
		p5 = null;
		p6 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_Suhun, out p4))
		{
			return false;
		}
		if (p1 == null || p2 == null)
		{
			p4 = -33;
			return false;
		}
		ConfigDataSoulSuhunConstInfo constInfo = ConfigDataSoulSuhunConstInfo.GetConstInfo();
		if (constInfo == null)
		{
			p4 = -111;
			return false;
		}
		int count = p1.Count;
		if (count < constInfo.MinConsumeCount || count > constInfo.MaxConsumeCount)
		{
			p4 = 5224;
			return false;
		}
		if (p1.Distinct().Count() != count)
		{
			p4 = 5225;
			return false;
		}
		if (!ConfigDataSoulRarityInfo.Rarity2Info.TryGetValue(Rarity.Rarity_SSR, out var value))
		{
			p4 = -111;
			return false;
		}
		int count2 = p2.Count;
		int num = 1;
		if (p3)
		{
			num = constInfo.MinLockCountInSlimMode;
		}
		int num2 = Math.Min(p3 ? constInfo.MaxLockCountInSlimMode : constInfo.MaxLockCount, value.Count);
		if (count2 < num || count2 > num2)
		{
			p4 = 5226;
			return false;
		}
		if (p2.Distinct().Count() != count2)
		{
			p4 = 5227;
			return false;
		}
		int num3 = -1;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (long item in p1)
		{
			SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(item);
			if (soulItemInfo == null)
			{
				p4 = 5228;
				return false;
			}
			if (soulItemInfo.Level != 1)
			{
				p4 = 5230;
				return false;
			}
			if (soulItemInfo.Config == null || soulItemInfo.ItemConfig == null)
			{
				p4 = 5231;
				return false;
			}
			if (num3 == -1)
			{
				num3 = soulItemInfo.Config.BaseTemplateId;
			}
			else if (soulItemInfo.Config.BaseTemplateId != num3)
			{
				p4 = 5232;
				return false;
			}
			if (soulItemInfo.ItemConfig.Rarity != Rarity.Rarity_SSR)
			{
				p4 = 5233;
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
		foreach (int item2 in p2)
		{
			if (!dictionary.TryGetValue(item2, out var value2) || value2 < (p3 ? constInfo.CanLockPropertyCountInSlimMode : constInfo.CanLockPropertyCount))
			{
				p4 = 5234;
				return false;
			}
			int num4 = _0024lMB(configDataSoulStoneInfo, (PropertiesId)item2);
			if (num4 == 0)
			{
				p4 = 5234;
				_0024qrB("SoulCanSuhun propertyId={0} is error", item2);
				return false;
			}
			if (!configDataSoulStoneInfo.SubGroup2Info.ContainsKey(num4))
			{
				p4 = 5234;
				_0024qrB("SoulCanSuhun propertyId={0} subGroupId={1}  is error", item2, num4);
				return false;
			}
		}
		p5 = _0024ejD(count2, num3, p3, out p6);
		if (p5 == null)
		{
			p4 = -111;
			return false;
		}
		if (!_0024UiD(p5))
		{
			p4 = 5235;
			return false;
		}
		return true;
	}

	protected void _0024MMB(List<long> p1, List<ItemInfo> p2, BagItem p3, int p4, List<int> p5)
	{
		_0024RiD(p1, GameFunctionType.GameFunctionType_Suhun);
		_0024RiD(p2, GameFunctionType.GameFunctionType_Suhun);
		p3.IsLocked = true;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("lockedpropertyids", (object)((p5 == null) ? new List<int>() : p5));
		_0024PiD(p3, GameFunctionType.GameFunctionType_Suhun, null, dictionary);
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.Suhun, p3.m_itemId, p4));
	}

	protected void _0024nMB()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (BagItem item in m_dcBase._0024yue<BagItem>())
		{
			if (ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(item.m_itemId) != null)
			{
				hashSet.Add(item.m_itemId);
			}
		}
		foreach (KeyValuePair<CurrencyType, long> item2 in m_compBasicBase._0024CkD())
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
			if (configDataItemTimeLimitInfo != null && !(m_compBasicBase._0024PUd() < configDataItemTimeLimitInfo.OvertimeDateTime))
			{
				_0024OrB("CheckTimeLimitItem trigger timeout itemId:{0}", configDataItemInfo.ID);
				_0024NMB(item3);
				BagItem bagItem = null;
				bagItem = ((configDataItemInfo.ItemType != ItemType.ItemType_Currency) ? m_dcBase._0024xue<BagItem>(configDataItemInfo.ItemType, item3) : _0024cMB((CurrencyType)item3));
				if (bagItem != null && bagItem.m_count > 0)
				{
					int count = bagItem.m_count;
					_0024fjD(configDataItemInfo.ItemType, configDataItemInfo.ID, count);
					_0024OrB("CompBagBase.CheckTimeLimitItem trigger timeout finish itemId:{0} count:{1}", configDataItemInfo.ID, count);
				}
			}
		}
	}

	protected void _0024NMB(int p1)
	{
		_0024pMB(p1);
	}

	protected virtual void _0024fjD(ItemType p1, int p2, int p3)
	{
		_0024OiD(p1, p2, p3, GameFunctionType.GameFunctionType_TimeLimitItem);
	}

	public int _0024FjD(int p1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024oMB(configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId);
	}

	public int _0024mUd()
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

	public void _0024gjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null)
	{
		if (p2 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024OMB(configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId, p2, p3, p4, p5);
			}
		}
	}

	public int _0024GjD(int p1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024oMB(configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId);
	}

	public int _0024hjD()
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

	public void _0024HjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null)
	{
		if (p2 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024OMB(configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId, p2, p3, p4, p5);
			}
		}
	}

	public int _0024MUd(int p1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024oMB(configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId);
	}

	public int _0024ijD()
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

	public void _0024IjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null)
	{
		if (p2 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024OMB(configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId, p2, p3, p4, p5);
			}
		}
	}

	public int _0024jjD(int p1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		return _0024oMB(configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId);
	}

	public int _0024JjD()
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

	public void _0024kjD(int p1, int p2, GameFunctionType p3, string p4 = null, string p5 = null)
	{
		if (p2 > 0)
		{
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				_0024OMB(configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId, p2, p3, p4, p5);
			}
		}
	}

	private int _0024oMB(List<int> p1)
	{
		int num = 0;
		foreach (int item in p1)
		{
			BagItem bagItem = _0024liD<BagItem>(ItemType.ItemType_Material, item);
			if (bagItem != null)
			{
				num += bagItem.m_count;
			}
		}
		return num;
	}

	private void _0024OMB(List<int> p1, int p2, GameFunctionType p3, string p4, string p5)
	{
		int num = p2;
		foreach (int item in p1)
		{
			BagItem bagItem = _0024liD<BagItem>(ItemType.ItemType_Material, item);
			if (bagItem != null)
			{
				if (bagItem.m_count >= num)
				{
					_0024OiD(ItemType.ItemType_Material, item, num, p3, p4, p5);
					continue;
				}
				_0024riD(bagItem, p3, p4);
				num -= bagItem.m_count;
			}
		}
	}

	protected void _0024pMB(int p1)
	{
		CharacterExclusiveMaterialRecycleInfo characterExclusiveMaterialRecycleInfo = ConfigDataLoader.Instance.GetCharacterExclusiveMaterialRecycleInfo(p1);
		if (characterExclusiveMaterialRecycleInfo == null || characterExclusiveMaterialRecycleInfo.CharIdList.Count == 0)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return;
		}
		BagItem bagItem = m_dcBase._0024xue<BagItem>(configDataItemInfo.ItemType, p1);
		if (bagItem == null || bagItem.m_count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (int charId in characterExclusiveMaterialRecycleInfo.CharIdList)
		{
			if (m_compCharacterBase._0024qND(charId, p1, p3: false, out var p2, out var _, out var _) && p2 > 0)
			{
				_0024OrB("PreHandleExclusiveMaterialItemOvertime start recycle id={0} count={1} charId={2}", p1, p2, charId);
				num += p2;
				m_compCharacterBase._0024QND(charId, p1, p2);
			}
		}
		_0024KjD(characterExclusiveMaterialRecycleInfo.RecycleMailId, p1, num, characterExclusiveMaterialRecycleInfo.RecycleItemId);
	}

	protected virtual void _0024KjD(int p1, int p2, int p3, int p4)
	{
	}

	public List<int> _0024ljD(int p1, StarCrystalSlotType p2)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		switch (p2)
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

	public int _0024LjD(StarCrystalSlotType p1)
	{
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault();
		switch (p1)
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

	public int _0024mjD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value.StarCrystalAttackSSR;
	}

	public int _0024MjD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value.StarCrystalDefendSSR;
	}

	public int _0024njD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value.StarCrystalHpSSR;
	}

	public void _0024NjD(int p1, StarCrystalSlotType p2, int p3, GameFunctionType p4, string p5 = null, string p6 = null)
	{
		if (p3 > 0)
		{
			List<int> p7 = _0024ljD(p1, p2);
			_0024OMB(p7, p3, p4, p5, p6);
		}
	}

	public void _0024ojD(out List<BagItem> p1, out List<ItemInfo> p2)
	{
		p1 = new List<BagItem>();
		p2 = new List<ItemInfo>();
		foreach (ConfigDataItemInfo allBox in ConfigDataTreasureBoxAutoDecomposeInfo.GetAllBoxs())
		{
			foreach (BagItem item in _0024MiD<BagItem>(allBox.ItemType, allBox.ID))
			{
				p1.Add(item._0024fid());
			}
		}
		foreach (BagItem item2 in p1)
		{
			ConfigDataTreasureBoxItemInfo configDataTreasureBoxItemInfo = ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(item2.m_itemId);
			if (configDataTreasureBoxItemInfo != null)
			{
				ItemInfo itemInfo = _0024PMB(configDataTreasureBoxItemInfo);
				if (itemInfo != null)
				{
					ItemInfo itemInfo2 = itemInfo.Copy();
					itemInfo2.Count *= item2.m_count;
					p2.Add(itemInfo2);
				}
			}
		}
	}

	protected ItemInfo _0024PMB(ConfigDataTreasureBoxItemInfo p1)
	{
		foreach (ItemInfo item in p1.Items)
		{
			if (ConfigDataTreasureBoxMaterialInfo.IsMaterial(item.ItemId))
			{
				return item;
			}
		}
		return null;
	}

	public List<SoulItemInfo> _0024OjD(int p1, List<PropertiesId> p2, bool p3, bool p4 = false)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024tMB();
		int num = ((!p4) ? 1 : configDataSoulSuhunConstInfo.AutoPutPropertyMinCountInSlimMode);
		int num2 = (p4 ? configDataSoulSuhunConstInfo.AutoPutPropertyMaxCountInSlimMode : configDataSoulSuhunConstInfo.AutoPutPropertyMaxCount);
		if (p2 == null || p2.Count > num2 || p2.Count < num)
		{
			return EnumerableEmptyRefs.EmptySoulItemInfoList;
		}
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1);
		if (configDataSoulStoneInfo == null)
		{
			return EnumerableEmptyRefs.EmptySoulItemInfoList;
		}
		foreach (PropertiesId item in p2)
		{
			int num3 = _0024lMB(configDataSoulStoneInfo, item);
			if (num3 == 0)
			{
				_0024qrB("FilterSuhunAutoPutItems propertyId={0} is error", item);
				return EnumerableEmptyRefs.EmptySoulItemInfoList;
			}
			if (!configDataSoulStoneInfo.SubGroup2Info.ContainsKey(num3))
			{
				_0024qrB("FilterSuhunAutoPutItems propertyId={0} subGroupId={1}  is error", item, num3);
				return EnumerableEmptyRefs.EmptySoulItemInfoList;
			}
		}
		List<SoulItemInfo> list = new List<SoulItemInfo>();
		List<SoulItemInfo> list2 = new List<SoulItemInfo>();
		int num4 = 0;
		int count = p2.Count;
		int num5 = count * (p4 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		foreach (SoulItemInfo item2 in _0024miD<SoulItemInfo>(ItemType.ItemType_Soul))
		{
			if (item2 == null || item2.Config == null || item2.Config.BaseTemplateId != configDataSoulStoneInfo.BaseTemplateId || item2.Level != 1 || item2.ItemConfig.Rarity != Rarity.Rarity_SSR || (!p3 && item2.IsLocked) || m_compSoulPlanBase._0024ape(item2.InstanceId))
			{
				continue;
			}
			int num6 = Enumerable.Count(item2.AdvanceProperties, (CommonPropertyInfo commonPropertyInfo) =>
			{
				foreach (PropertiesId item3 in p2)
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
		List<SoulItemInfo> p5 = _0024qMB(list, list2, p2, p4);
		_0024TMB(p2, p5);
		int p6 = (p4 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		int maxConsumeCount = configDataSoulSuhunConstInfo.MaxConsumeCount;
		m_suhunAutoPutHelper._0024anB(list, list2, p2, p6);
		List<SoulItemInfo> list3 = m_suhunAutoPutHelper._0024AnB(maxConsumeCount);
		_0024orB("*****************\n\n\n");
		_0024TMB(p2, list3);
		return list3;
	}

	private List<SoulItemInfo> _0024qMB(List<SoulItemInfo> p1, List<SoulItemInfo> p2, List<PropertiesId> p3, bool p4)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024tMB();
		int singlePropertyNeedCount = (p4 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		Dictionary<PropertiesId, int> dictionary = p3.ToDictionary((PropertiesId result) => result, (PropertiesId propertiesId) => singlePropertyNeedCount);
		List<SoulItemInfo> list = new List<SoulItemInfo>();
		int num = configDataSoulSuhunConstInfo.MaxConsumeCount;
		List<SoulItemInfo> list2 = new List<SoulItemInfo>(p1);
		list2.AddRange(p2);
		while (num > 0 && list2.Count > 0)
		{
			num--;
			SoulItemInfo soulItemInfo = _0024QMB(list2, dictionary, p4);
			if (soulItemInfo != null)
			{
				list.Add(soulItemInfo);
				list2.Remove(soulItemInfo);
				_0024SMB(soulItemInfo, dictionary);
				if (dictionary.Count == 0)
				{
					break;
				}
			}
		}
		return list;
	}

	private SoulItemInfo _0024QMB(List<SoulItemInfo> p1, Dictionary<PropertiesId, int> p2, bool p3)
	{
		int num = _0024rMB(p2, p3);
		int num2 = -1;
		SoulItemInfo result = null;
		foreach (SoulItemInfo item in p1)
		{
			int num3 = _0024RMB(p2, item, p3);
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

	private int _0024rMB(Dictionary<PropertiesId, int> p1, bool p2)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024tMB();
		int num = (p2 ? configDataSoulSuhunConstInfo.AutoPutPropertyMaxCountInSlimMode : configDataSoulSuhunConstInfo.AutoPutPropertyMaxCount);
		bool p3 = p1.Count > num / 2;
		int num2 = 0;
		foreach (KeyValuePair<PropertiesId, int> item in p1)
		{
			num2 += _0024sMB(p3, item.Value, p2);
		}
		return num2;
	}

	private int _0024RMB(Dictionary<PropertiesId, int> p1, SoulItemInfo p2, bool p3)
	{
		int count = p1.Count;
		int num = Enumerable.Count(p2.AdvanceProperties, (CommonPropertyInfo commonPropertyInfo) => p1.ContainsKey(commonPropertyInfo.Id));
		if (num <= 0)
		{
			return 0;
		}
		bool p4 = num > count / 2;
		int num2 = 0;
		foreach (KeyValuePair<PropertiesId, int> item in p1)
		{
			foreach (CommonPropertyInfo advanceProperty in p2.AdvanceProperties)
			{
				if (advanceProperty.Id == item.Key)
				{
					num2 += _0024sMB(p4, item.Value, p3);
				}
			}
		}
		return num2;
	}

	private static int _0024sMB(bool p1, int p2, bool p3)
	{
		ConfigDataSoulSuhunConstInfo configDataSoulSuhunConstInfo = _0024tMB();
		int num = (p3 ? configDataSoulSuhunConstInfo.CanLockPropertyCountInSlimMode : configDataSoulSuhunConstInfo.CanLockPropertyCount);
		if (p1)
		{
			return p2 + 100;
		}
		return num - p2 + 100;
	}

	private static void _0024SMB(SoulItemInfo p1, Dictionary<PropertiesId, int> p2)
	{
		foreach (CommonPropertyInfo advanceProperty in p1.AdvanceProperties)
		{
			if (p2.TryGetValue(advanceProperty.Id, out var value))
			{
				p2.set_Item(advanceProperty.Id, value - 1);
				if (value <= 1)
				{
					p2.Remove(advanceProperty.Id);
				}
			}
		}
	}

	private static ConfigDataSoulSuhunConstInfo _0024tMB()
	{
		return ConfigDataSoulSuhunConstInfo.GetConstInfo();
	}

	private void _0024TMB(List<PropertiesId> p1, List<SoulItemInfo> p2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("lockPropertiesIds:");
		foreach (PropertiesId item in p1)
		{
			stringBuilder.Append($"{(int)item} ");
		}
		stringBuilder.AppendLine("");
		foreach (SoulItemInfo item2 in p2)
		{
			int num = 0;
			stringBuilder.Append($"Ins:{item2.InstanceId} Proper:");
			foreach (CommonPropertyInfo advanceProperty in item2.AdvanceProperties)
			{
				stringBuilder.Append($"{(int)advanceProperty.Id} ");
				if (p1.Contains(advanceProperty.Id))
				{
					num++;
				}
			}
			stringBuilder.Append($"  M:{num} ");
			stringBuilder.AppendLine();
		}
		_0024orB(stringBuilder.ToString());
	}
}
