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

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_dc = m_dcBase as IBagDataContainer;
		m_compCharacter = m_compCharacterBase as GamePlayerCompCharacter;
		m_compUseItem = _0024kPB()._0024ikD<IGamePlayerCompUseItem>("UserItem");
		return true;
	}

	public IEnumerable<T> _0024kOd<T>(BagType _1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024pMe<T>())
		{
			if (BagItemHelper._0024pKB(item.m_type) == _1 && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024KOd<T>(BagType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dcBase._0024pMe<T>();
		foreach (T item in enumerable)
		{
			if (BagItemHelper._0024pKB(item.m_type) == _1 && item.m_count > 0)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<T> _0024lOd<T>(ItemFunType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024pMe<T>();
		List<T> list = new List<T>();
		foreach (T item in enumerable)
		{
			ItemFunType itemFunType = BagItemHelper._0024jKB(item.m_type, item.m_itemId);
			if (_1 == itemFunType && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024LOd(IEnumerable<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "", bool _1 = false)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			AddCurrencyRule addCurrencyRule = null;
			if (item.m_type == ItemType.ItemType_Currency && (_1 || _0024WKB((CurrencyType)item.m_itemId, _1)))
			{
				addCurrencyRule = new AddCurrencyRule
				{
					Currency = (CurrencyType)item.m_itemId,
					CanExceedDailyLimit = true
				};
			}
			_0024ghB(item, _1, _1, addCurrencyRule);
		}
	}

	public void _0024mOd(IEnumerable<BagItem> _1, IEnumerable<AddCurrencyRule> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "")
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
			_0024ghB(item, _1, _1, addCurrencyRule);
		}
	}

	private void _0024ghB(BagItem _1, GameFunctionType _1, string _1, AddCurrencyRule _1 = null)
	{
		if (_0024wKB(_1.m_type))
		{
			_0024GhB(_1);
		}
		else
		{
			switch (_1.m_type)
			{
			case ItemType.ItemType_Character:
				_0024HhB(_1.m_itemId);
				break;
			case ItemType.ItemType_Currency:
			{
				bool flag = false;
				if (_1 != null && _1.Currency == (CurrencyType)_1.m_itemId)
				{
					flag = _1.CanExceedDailyLimit;
				}
				m_compBasicBase._0024FDD((CurrencyType)_1.m_itemId, _1.m_count, _1, _1, flag);
				break;
			}
			case ItemType.ItemType_CharacterSkin:
				_0024ihB(_1);
				break;
			case ItemType.ItemType_KillEffectSkin:
			{
				if (ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(_1.m_itemId, out var _2))
				{
					for (int i = 0; i < _1.m_count; i++)
					{
						m_compCharacter._0024ZHD(_2);
					}
				}
				break;
			}
			case ItemType.ItemType_SkillEffect:
				_0024IhB(_1);
				break;
			}
		}
		m_itemEventManager._0024eKB(_1);
	}

	private void _0024GhB(BagItem _1)
	{
		bool flag = _1.ItemConfig.DirectUse;
		if (_1.ItemConfig.DirectUse && !m_compUseItem._0024KYd(_1.m_type, _1.m_itemId, _1.InstanceId, _1.m_count, _1.ItemConfig.FunParams, _1: true, GameFunctionType.GameFunctionType_None, string.Empty))
		{
			flag = false;
		}
		if (!flag)
		{
			_0024hhB(_1);
			if (_1.m_count > 0)
			{
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.AddItem, _1.m_itemId, _1.m_count));
			}
		}
	}

	private bool _0024hhB(BagItem _1)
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
				_0024XKB(instanceBagItem);
				return true;
			}
			m_dc._0024Yzd(instanceBagItem.InstanceId);
		}
		else
		{
			if (_1.m_count > 0)
			{
				_0024xKB(_1.m_type, _1.m_itemId, _1.m_count);
				return true;
			}
			m_dc._0024QMe(_1.InstanceId, -_1.m_count);
		}
		return true;
	}

	private void _0024HhB(int _1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterBaseInfo != null)
		{
			CharacterInfo characterInfo = CharacterInfo._0024Igb(configDataCharacterBaseInfo.ID);
			m_compCharacter._0024IhD(characterInfo, GameFunctionType.GameFunctionType_None);
		}
	}

	private void _0024ihB(BagItem _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin || configDataItemInfo.FunParams.Count < 1)
		{
			return;
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterShowInfo != null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(configDataCharacterShowInfo.OwnerCharId);
			if (staticActor == null)
			{
				_0024GhB(_1);
			}
			else
			{
				staticActor._0024JGd(configDataCharacterShowInfo.ID);
			}
		}
	}

	private void _0024IhB(BagItem _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_SkillEffect || configDataItemInfo.FunParams.Count < 1)
		{
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterSkillEffectInfo != null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(configDataCharacterSkillEffectInfo.CharId);
			if (staticActor == null)
			{
				_0024GhB(_1);
			}
			else
			{
				staticActor._0024kGd(configDataCharacterSkillEffectInfo.ID);
			}
		}
	}

	public int _0024MOd(int _1, ItemType _1)
	{
		int num = 0;
		foreach (BagItem item in m_dcBase._0024pMe<BagItem>())
		{
			if (_1 == item.m_type && _1 == item.m_itemId && item.m_count > 0)
			{
				num += item.m_count;
			}
		}
		return num;
	}

	public int _0024nOd(ItemType _1, int _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_Currency:
			return (int)m_compBasicBase._0024BeD((CurrencyType)_1);
		case ItemType.ItemType_Character:
			if (m_compCharacterBase._0024ahD(_1) != null)
			{
				return 1;
			}
			return 0;
		default:
			return _0024MOd(_1, _1);
		}
	}

	public IEnumerable<T> _0024NOd<T>(ItemType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024pMe<T>();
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

	public IEnumerable<T> _0024oOd<T>(ItemType _1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024pMe<T>();
		foreach (T item in enumerable)
		{
			if (_1 == item.m_type && item.m_count > 0)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<T> _0024OOd<T>(ItemType _1, int _1) where T : BagItem
	{
		if (BagItemHelper._0024PKB(_1))
		{
			foreach (T item in m_dc._0024pMe<T>())
			{
				if (item.m_type == _1 && item.m_itemId == _1)
				{
					yield return item;
				}
			}
		}
		else
		{
			T val = _0024KcD<T>(_1, _1);
			if (val != null)
			{
				yield return val;
			}
		}
	}

	public IEnumerable<int> _0024pOd()
	{
		List<int> list = new List<int>();
		foreach (IStaticActor item in m_compCharacter._0024AhD())
		{
			if (item._0024dGd())
			{
				int num = item._0024QeC();
				ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
				if (_0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, configDataCharacterBaseInfo.FragmentItem_ID) != null)
				{
					list.Add(configDataCharacterBaseInfo.FragmentItem_ID);
				}
			}
		}
		return list;
	}

	public long _0024POd(List<int> _1)
	{
		long _2 = 0L;
		int _3 = 0;
		_0024ZcD(_1, out var _4, out _2, out _3);
		foreach (BagItem item in _4)
		{
			_0024QcD(item, GameFunctionType.GameFunctionType_RecycleCharacterFragments);
		}
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_StarColor, _2, GameFunctionType.GameFunctionType_RecycleCharacterFragments);
		return _2;
	}

	public void _0024qOd(SoulItemInfo _1, List<long> _1, List<BagItem> _1)
	{
		m_dc._0024yzd(_1.InstanceId, _1.AdvanceProperties);
		_0024alB(_1.InstanceId, _1, _1);
	}

	public Fix64 _0024QOd(long _1)
	{
		if (_0024pCD() >= ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value.MaxLuckValue)
		{
			return Fix64.One;
		}
		SoulItemInfo soulItemInfo = _0024lcD<SoulItemInfo>(_1);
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

	public void _0024rOd(List<long> _1, BagItem _1)
	{
		_0024ClB(_1, _1);
	}

	public void _0024ROd(long _1)
	{
		_0024dlB(_1);
	}

	public void _0024sOd(long _1, bool _1)
	{
		_0024elB(_1, _1);
	}

	public int _0024SOd(SoulItemInfo _1, int _1)
	{
		return _0024ddD(_1, _1);
	}

	public void _0024tOd(int _1, IEnumerable<long> _1)
	{
		foreach (long item in _1)
		{
			SoulItemInfo soulItemInfo = _0024lcD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				soulItemInfo.Label = _1;
			}
		}
	}

	public IEnumerable<int> _0024TOd()
	{
		return m_dc._0024zzd();
	}

	public int _0024uOd(BagType _1)
	{
		int num = _0024uKB(_1);
		if (num != int.MaxValue)
		{
			return num;
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);
	}

	public void _0024UOd(int _1, bool _1)
	{
		m_dc._0024dne(_1, _1);
	}

	public void _0024vOd(List<BagItem> _1, List<BagItem> _1)
	{
		foreach (BagItem item in _1)
		{
			_0024QcD(item, GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose);
		}
		_0024LOd(_1);
	}

	public void _0024VOd(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1)
	{
		_0024flB(_1, _1, _1, _1, null);
	}

	public IEnumerable<int> _0024wOd()
	{
		return m_dc._0024Dne();
	}

	public void _0024WOd(int _1, int _1, long _1)
	{
		BagItem bagItem = _0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, _1);
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount) * _1;
		_0024PcD(bagItem.InstanceId, num, GameFunctionType.GameFunctionType_DustOfTimeShop);
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_DustOfTime, _1, GameFunctionType.GameFunctionType_DustOfTimeShop);
	}
}
