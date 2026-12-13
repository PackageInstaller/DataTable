using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBag : GamePlayerCompBagBase, IGamePlayerCompBag, IGamePlayerBag, IGamePlayerBagBase, IGamePlayerCompBagBase, IGamePlayerComp
{
	protected IBagDataContainer m_dc;

	protected GamePlayerCompCharacter m_compCharacter;

	protected IGamePlayerCompUseItem m_compUseItem;

	public GamePlayerCompBag(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_dc = m_dcBase as IBagDataContainer;
		m_compCharacter = m_compCharacterBase as GamePlayerCompCharacter;
		m_compUseItem = _0024fQB()._0024ypD<IGamePlayerCompUseItem>("UserItem");
		return true;
	}

	public IEnumerable<T> _0024otd<T>(BagType _1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024jte<T>())
		{
			if (BagItemHelper._0024oLB(item.m_type) == _1 && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024Otd<T>(BagType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dcBase._0024jte<T>();
		foreach (T item in enumerable)
		{
			if (BagItemHelper._0024oLB(item.m_type) == _1 && item.m_count > 0)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<T> _0024ptd<T>(ItemFunType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024jte<T>();
		List<T> list = new List<T>();
		foreach (T item in enumerable)
		{
			ItemFunType itemFunType = BagItemHelper._0024iLB(item.m_type, item.m_itemId);
			if (_1 == itemFunType && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024Ptd(IEnumerable<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "", bool _1 = false)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			AddCurrencyRule addCurrencyRule = null;
			if (item.m_type == ItemType.ItemType_Currency && (_1 || _0024VLB((CurrencyType)item.m_itemId, _1)))
			{
				addCurrencyRule = new AddCurrencyRule
				{
					Currency = (CurrencyType)item.m_itemId,
					CanExceedDailyLimit = true
				};
			}
			_0024RHB(item, _1, _1, addCurrencyRule);
		}
	}

	public void _0024qtd(IEnumerable<BagItem> _1, IEnumerable<AddCurrencyRule> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "")
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			AddCurrencyRule addCurrencyRule = null;
			if (item.m_type == ItemType.ItemType_Currency)
			{
				addCurrencyRule = _1.FirstOrDefault((AddCurrencyRule addCurrencyRule2) => addCurrencyRule2.Currency == (CurrencyType)item.m_itemId);
			}
			_0024RHB(item, _1, _1, addCurrencyRule);
		}
	}

	private void _0024RHB(BagItem _1, GameFunctionType _1, string _1, AddCurrencyRule _1 = null)
	{
		if (_0024vLB(_1.m_type))
		{
			_0024sHB(_1);
		}
		else
		{
			switch (_1.m_type)
			{
			case ItemType.ItemType_Character:
				_0024tHB(_1.m_itemId);
				break;
			case ItemType.ItemType_Currency:
			{
				bool flag = false;
				if (_1 != null && _1.Currency == (CurrencyType)_1.m_itemId)
				{
					flag = _1.CanExceedDailyLimit;
				}
				m_compBasicBase._0024eID((CurrencyType)_1.m_itemId, _1.m_count, _1, _1, flag);
				break;
			}
			case ItemType.ItemType_CharacterSkin:
				_0024THB(_1);
				break;
			case ItemType.ItemType_KillEffectSkin:
			{
				if (ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(_1.m_itemId, out var _2))
				{
					for (int i = 0; i < _1.m_count; i++)
					{
						m_compCharacter._0024PnD(_2);
					}
				}
				break;
			}
			case ItemType.ItemType_SkillEffect:
				_0024uHB(_1);
				break;
			}
		}
		m_itemEventManager._0024dLB(_1);
	}

	private void _0024sHB(BagItem _1)
	{
		bool flag = _1.ItemConfig.DirectUse;
		if (_1.ItemConfig.DirectUse && !m_compUseItem._0024iDD(_1.m_type, _1.m_itemId, _1.InstanceId, _1.m_count, _1.ItemConfig.FunParams, _1: true, GameFunctionType.GameFunctionType_None, string.Empty))
		{
			flag = false;
		}
		if (!flag)
		{
			_0024SHB(_1);
			if (_1.m_count > 0)
			{
				_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.AddItem, _1.m_itemId, _1.m_count));
			}
		}
	}

	private bool _0024SHB(BagItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.m_type == ItemType.ItemType_Character)
		{
			return true;
		}
		if (_1 is InstanceBagItem instanceBagItem)
		{
			if (instanceBagItem.m_count > 0)
			{
				_0024WLB(instanceBagItem);
				return true;
			}
			m_dc._0024weD(instanceBagItem.InstanceId);
		}
		else
		{
			if (_1.m_count > 0)
			{
				_0024wLB(_1.m_type, _1.m_itemId, _1.m_count);
				return true;
			}
			m_dc._0024Kte(_1.InstanceId, -_1.m_count);
		}
		return true;
	}

	private void _0024tHB(int _1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterBaseInfo != null)
		{
			CharacterInfo characterInfo = CharacterInfo._0024lgb(configDataCharacterBaseInfo.ID);
			m_compCharacter._0024YmD(characterInfo, GameFunctionType.GameFunctionType_None);
		}
	}

	private void _0024THB(BagItem _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin || configDataItemInfo.FunParams.Count < 1)
		{
			return;
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterShowInfo != null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(configDataCharacterShowInfo.OwnerCharId);
			if (staticActor == null)
			{
				_0024sHB(_1);
			}
			else
			{
				staticActor._0024mld(configDataCharacterShowInfo.ID);
			}
		}
	}

	private void _0024uHB(BagItem _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_SkillEffect || configDataItemInfo.FunParams.Count < 1)
		{
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterSkillEffectInfo != null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(configDataCharacterSkillEffectInfo.CharId);
			if (staticActor == null)
			{
				_0024sHB(_1);
			}
			else
			{
				staticActor._0024Mld(configDataCharacterSkillEffectInfo.ID);
			}
		}
	}

	public int _0024Qtd(int _1, ItemType _1)
	{
		int num = 0;
		foreach (BagItem item in m_dcBase._0024jte<BagItem>())
		{
			if (_1 == item.m_type && _1 == item.m_itemId && item.m_count > 0)
			{
				num += item.m_count;
			}
		}
		return num;
	}

	public int _0024rtd(ItemType _1, int _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_Currency:
			return (int)m_compBasicBase._0024ajD((CurrencyType)_1);
		case ItemType.ItemType_Character:
			if (m_compCharacterBase._0024qmD(_1) != null)
			{
				return 1;
			}
			return 0;
		default:
			return _0024Qtd(_1, _1);
		}
	}

	public IEnumerable<T> _0024Rtd<T>(ItemType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024jte<T>();
		List<T> list = new List<T>();
		foreach (T item in enumerable)
		{
			if (_1 == item.m_type && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024std<T>(ItemType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024jte<T>();
		foreach (T item in enumerable)
		{
			if (_1 == item.m_type && item.m_count > 0)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<T> _0024Std<T>(ItemType _1, int _1) where T : BagItem
	{
		if (BagItemHelper._0024OLB(_1))
		{
			foreach (T item in m_dc._0024jte<T>())
			{
				if (item.m_type == _1 && item.m_itemId == _1)
				{
					yield return item;
				}
			}
		}
		else
		{
			T val = _0024jhD<T>(_1, _1);
			if (val != null)
			{
				yield return val;
			}
		}
	}

	public IEnumerable<int> _0024ttd()
	{
		List<int> list = new List<int>();
		foreach (IStaticActor item in m_compCharacter._0024QmD())
		{
			if (item._0024Fld())
			{
				int num = item._0024MIC();
				ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
				if (_0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, configDataCharacterBaseInfo.FragmentItem_ID) != null)
				{
					list.Add(configDataCharacterBaseInfo.FragmentItem_ID);
				}
			}
		}
		return list;
	}

	public long _0024Ttd(List<int> _1)
	{
		long _2 = 0L;
		int _3 = 0;
		_0024yhD(_1, out var _4, out _2, out _3);
		foreach (BagItem item in _4)
		{
			_0024phD(item, GameFunctionType.GameFunctionType_RecycleCharacterFragments);
		}
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_StarColor, _2, GameFunctionType.GameFunctionType_RecycleCharacterFragments);
		return _2;
	}

	public void _0024utd(SoulItemInfo _1, List<long> _1, List<BagItem> _1)
	{
		m_dc._0024VeD(_1.InstanceId, _1.AdvanceProperties);
		_0024zLB(_1.InstanceId, _1, _1);
	}

	public Fix64 _0024Utd(long _1)
	{
		if (_0024NHD() >= ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value.MaxLuckValue)
		{
			return Fix64.One;
		}
		SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			return Fix64.Zero;
		}
		Dictionary<PropertiesId, Dictionary<int, int>> propertyId2RedefineSuccessPrecent = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(soulItemInfo.Config.BaseTemplateId).PropertyId2RedefineSuccessPrecent;
		PropertiesId redefineId = (PropertiesId)soulItemInfo.m_redefineLockPropertyId;
		int value = soulItemInfo.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == redefineId).Value;
		if (!propertyId2RedefineSuccessPrecent.ContainsKey(redefineId))
		{
			return Fix64.Zero;
		}
		Dictionary<int, int> dictionary = propertyId2RedefineSuccessPrecent.get_Item(redefineId);
		if (!dictionary.ContainsKey(value))
		{
			return Fix64.Zero;
		}
		return new Fix64(dictionary.get_Item(value)) / new Fix64(10000);
	}

	public void _0024vtd(List<long> _1, BagItem _1)
	{
		_0024BmB(_1, _1);
	}

	public void _0024Vtd(long _1)
	{
		_0024cmB(_1);
	}

	public void _0024wtd(long _1, bool _1)
	{
		_0024dmB(_1, _1);
	}

	public int _0024Wtd(SoulItemInfo _1, int _1)
	{
		return _0024BiD(_1, _1);
	}

	public void _0024xtd(int _1, IEnumerable<long> _1)
	{
		foreach (long item in _1)
		{
			SoulItemInfo soulItemInfo = _0024JhD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				soulItemInfo.Label = _1;
			}
		}
	}

	public IEnumerable<int> _0024Xtd()
	{
		return m_dc._0024WeD();
	}

	public int _0024ytd(BagType _1)
	{
		int num = _0024tLB(_1);
		if (num != int.MaxValue)
		{
			return num;
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);
	}

	public void _0024Ytd(int _1, bool _1)
	{
		m_dc._0024xte(_1, _1);
	}

	public void _0024ztd(List<BagItem> _1, List<BagItem> _1)
	{
		foreach (BagItem item in _1)
		{
			_0024phD(item, GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose);
		}
		_0024Ptd(_1);
	}

	public void _0024Ztd(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1)
	{
		_0024emB(_1, _1, _1, _1, null);
	}

	public IEnumerable<int> _0024aTd()
	{
		return m_dc._0024Xte();
	}

	public void _0024ATd(int _1, int _1, long _1)
	{
		BagItem bagItem = _0024jhD<BagItem>(ItemType.ItemType_CharacterFragment, _1);
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount) * _1;
		_0024ohD(bagItem.InstanceId, num, GameFunctionType.GameFunctionType_DustOfTimeShop);
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_DustOfTime, _1, GameFunctionType.GameFunctionType_DustOfTimeShop);
	}
}
