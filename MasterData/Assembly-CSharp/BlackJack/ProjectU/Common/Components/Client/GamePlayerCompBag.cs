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

	public GamePlayerCompBag(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_dc = m_dcBase as IBagDataContainer;
		m_compCharacter = m_compCharacterBase as GamePlayerCompCharacter;
		m_compUseItem = _0024NrB()._0024aQD<IGamePlayerCompUseItem>("UserItem");
		return true;
	}

	public IEnumerable<T> _0024qud<T>(BagType p1) where T : BagItem
	{
		List<T> list = new List<T>();
		foreach (T item in m_dcBase._0024yue<T>())
		{
			if (BagItemHelper._0024WmB(item.m_type) == p1 && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024Qud<T>(BagType p1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dcBase._0024yue<T>();
		foreach (T item in enumerable)
		{
			if (BagItemHelper._0024WmB(item.m_type) == p1 && item.m_count > 0)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<T> _0024rud<T>(ItemFunType p1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024yue<T>();
		List<T> list = new List<T>();
		foreach (T item in enumerable)
		{
			ItemFunType itemFunType = BagItemHelper._0024QmB(item.m_type, item.m_itemId);
			if (p1 == itemFunType && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024Rud(IEnumerable<BagItem> p1, GameFunctionType p2 = GameFunctionType.GameFunctionType_None, string p3 = "", bool p4 = false)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BagItem item in p1)
		{
			AddCurrencyRule p5 = null;
			if (item.m_type == ItemType.ItemType_Currency && (p4 || _0024eMB((CurrencyType)item.m_itemId, p2)))
			{
				p5 = new AddCurrencyRule
				{
					Currency = (CurrencyType)item.m_itemId,
					CanExceedDailyLimit = true
				};
			}
			_0024aIB(item, p2, p3, p5);
		}
	}

	public void _0024sud(IEnumerable<BagItem> p1, IEnumerable<AddCurrencyRule> p2, GameFunctionType p3 = GameFunctionType.GameFunctionType_None, string p4 = "")
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BagItem item in p1)
		{
			AddCurrencyRule p5 = null;
			if (item.m_type == ItemType.ItemType_Currency)
			{
				p5 = p2.FirstOrDefault((AddCurrencyRule addCurrencyRule) => addCurrencyRule.Currency == (CurrencyType)item.m_itemId);
			}
			_0024aIB(item, p3, p4, p5);
		}
	}

	private void _0024aIB(BagItem p1, GameFunctionType p2, string p3, AddCurrencyRule p4 = null)
	{
		if (_0024DMB(p1.m_type))
		{
			_0024AIB(p1);
		}
		else
		{
			switch (p1.m_type)
			{
			case ItemType.ItemType_Character:
				_0024BIB(p1.m_itemId);
				break;
			case ItemType.ItemType_Currency:
			{
				bool p6 = false;
				if (p4 != null && p4.Currency == (CurrencyType)p1.m_itemId)
				{
					p6 = p4.CanExceedDailyLimit;
				}
				m_compBasicBase._0024gJD((CurrencyType)p1.m_itemId, p1.m_count, p2, p3, p6);
				break;
			}
			case ItemType.ItemType_CharacterSkin:
				_0024cIB(p1);
				break;
			case ItemType.ItemType_KillEffectSkin:
			{
				if (ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(p1.m_itemId, out var p5))
				{
					for (int i = 0; i < p1.m_count; i++)
					{
						m_compCharacter._0024RoD(p5);
					}
				}
				break;
			}
			case ItemType.ItemType_SkillEffect:
				_0024CIB(p1);
				break;
			}
		}
		m_itemEventManager._0024LmB(p1);
	}

	private void _0024AIB(BagItem p1)
	{
		bool flag = p1.ItemConfig.DirectUse;
		if (p1.ItemConfig.DirectUse && !m_compUseItem._0024kED(p1.m_type, p1.m_itemId, p1.InstanceId, p1.m_count, p1.ItemConfig.FunParams, p6: true, GameFunctionType.GameFunctionType_None, string.Empty))
		{
			flag = false;
		}
		if (!flag)
		{
			_0024bIB(p1);
			if (p1.m_count > 0)
			{
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.AddItem, p1.m_itemId, p1.m_count));
			}
		}
	}

	private bool _0024bIB(BagItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.m_type == ItemType.ItemType_Character)
		{
			return true;
		}
		if (p1 is InstanceBagItem instanceBagItem)
		{
			if (instanceBagItem.m_count > 0)
			{
				_0024fMB(instanceBagItem);
				return true;
			}
			m_dc._0024yfD(instanceBagItem.InstanceId);
		}
		else
		{
			if (p1.m_count > 0)
			{
				_0024EMB(p1.m_type, p1.m_itemId, p1.m_count);
				return true;
			}
			m_dc._0024Zue(p1.InstanceId, -p1.m_count);
		}
		return true;
	}

	private void _0024BIB(int p1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterBaseInfo != null)
		{
			CharacterInfo p2 = CharacterInfo._0024rGb(configDataCharacterBaseInfo.ID);
			m_compCharacter._0024AND(p2, GameFunctionType.GameFunctionType_None);
		}
	}

	private void _0024cIB(BagItem p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin || configDataItemInfo.FunParams.Count < 1)
		{
			return;
		}
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterShowInfo != null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(configDataCharacterShowInfo.OwnerCharId);
			if (staticActor == null)
			{
				_0024AIB(p1);
			}
			else
			{
				staticActor._0024omd(configDataCharacterShowInfo.ID);
			}
		}
	}

	private void _0024CIB(BagItem p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_SkillEffect || configDataItemInfo.FunParams.Count < 1)
		{
			return;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterSkillEffectInfo != null)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(configDataCharacterSkillEffectInfo.CharId);
			if (staticActor == null)
			{
				_0024AIB(p1);
			}
			else
			{
				staticActor._0024Omd(configDataCharacterSkillEffectInfo.ID);
			}
		}
	}

	public int _0024Sud(int p1, ItemType p2)
	{
		int num = 0;
		foreach (BagItem item in m_dcBase._0024yue<BagItem>())
		{
			if (p2 == item.m_type && p1 == item.m_itemId && item.m_count > 0)
			{
				num += item.m_count;
			}
		}
		return num;
	}

	public int _0024tud(ItemType p1, int p2)
	{
		switch (p1)
		{
		case ItemType.ItemType_Currency:
			return (int)m_compBasicBase._0024ckD((CurrencyType)p2);
		case ItemType.ItemType_Character:
			if (m_compCharacterBase._0024snD(p2) != null)
			{
				return 1;
			}
			return 0;
		default:
			return _0024Sud(p2, p1);
		}
	}

	public IEnumerable<T> _0024Tud<T>(ItemType p1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024yue<T>();
		List<T> list = new List<T>();
		foreach (T item in enumerable)
		{
			if (p1 == item.m_type && item.m_count > 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024uud<T>(ItemType p1) where T : BagItem
	{
		IEnumerable<T> enumerable = m_dc._0024yue<T>();
		foreach (T item in enumerable)
		{
			if (p1 == item.m_type && item.m_count > 0)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<T> _0024Uud<T>(ItemType p1, int p2) where T : BagItem
	{
		if (BagItemHelper._0024xmB(p1))
		{
			foreach (T item in m_dc._0024yue<T>())
			{
				if (item.m_type == p1 && item.m_itemId == p2)
				{
					yield return item;
				}
			}
		}
		else
		{
			T val = _0024liD<T>(p1, p2);
			if (val != null)
			{
				yield return val;
			}
		}
	}

	public IEnumerable<int> _0024vud()
	{
		List<int> list = new List<int>();
		foreach (IStaticActor item in m_compCharacter._0024SnD())
		{
			if (item._0024Hmd())
			{
				int p = item._0024IJC();
				ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p);
				if (_0024liD<BagItem>(ItemType.ItemType_CharacterFragment, configDataCharacterBaseInfo.FragmentItem_ID) != null)
				{
					list.Add(configDataCharacterBaseInfo.FragmentItem_ID);
				}
			}
		}
		return list;
	}

	public long _0024Vud(List<int> p1)
	{
		long p2 = 0L;
		int p3 = 0;
		_0024aID(p1, out var p4, out p2, out p3);
		foreach (BagItem item in p4)
		{
			_0024riD(item, GameFunctionType.GameFunctionType_RecycleCharacterFragments);
		}
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_StarColor, p2, GameFunctionType.GameFunctionType_RecycleCharacterFragments);
		return p2;
	}

	public void _0024wud(SoulItemInfo p1, List<long> p2, List<BagItem> p3)
	{
		m_dc._0024XfD(p1.InstanceId, p1.AdvanceProperties);
		_0024HMB(p1.InstanceId, p2, p3);
	}

	public Fix64 _0024Wud(long p1)
	{
		if (_0024PID() >= ConfigDataLoader.Instance.GetAllConfigDataSoulRedefineInfo().FirstOrDefault().Value.MaxLuckValue)
		{
			return Fix64.One;
		}
		SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(p1);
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

	public void _0024xud(List<long> p1, BagItem p2)
	{
		_0024kMB(p1, p2);
	}

	public void _0024Xud(long p1)
	{
		_0024KMB(p1);
	}

	public void _0024yud(long p1, bool p2)
	{
		_0024LMB(p1, p2);
	}

	public int _0024Yud(SoulItemInfo p1, int p2)
	{
		return _0024DjD(p1, p2);
	}

	public void _0024zud(int p1, IEnumerable<long> p2)
	{
		foreach (long item in p2)
		{
			SoulItemInfo soulItemInfo = _0024LiD<SoulItemInfo>(item);
			if (soulItemInfo != null)
			{
				soulItemInfo.Label = p1;
			}
		}
	}

	public IEnumerable<int> _0024Zud()
	{
		return m_dc._0024YfD();
	}

	public int _0024aUd(BagType p1)
	{
		int num = _0024BMB(p1);
		if (num != int.MaxValue)
		{
			return num;
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);
	}

	public void _0024AUd(int p1, bool p2)
	{
		m_dc._0024mUe(p1, p2);
	}

	public void _0024bUd(List<BagItem> p1, List<BagItem> p2)
	{
		foreach (BagItem item in p1)
		{
			_0024riD(item, GameFunctionType.GameFunctionType_TreasureBoxAutoDecompose);
		}
		_0024Rud(p2);
	}

	public void _0024BUd(List<long> p1, List<ItemInfo> p2, BagItem p3, int p4)
	{
		_0024MMB(p1, p2, p3, p4, null);
	}

	public IEnumerable<int> _0024cUd()
	{
		return m_dc._0024MUe();
	}

	public void _0024CUd(int p1, int p2, long p3)
	{
		BagItem bagItem = _0024liD<BagItem>(ItemType.ItemType_CharacterFragment, p1);
		int p4 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount) * p2;
		_0024qiD(bagItem.InstanceId, p4, GameFunctionType.GameFunctionType_DustOfTimeShop);
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_DustOfTime, p3, GameFunctionType.GameFunctionType_DustOfTimeShop);
	}
}
