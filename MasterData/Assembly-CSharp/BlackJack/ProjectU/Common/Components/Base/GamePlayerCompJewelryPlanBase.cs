using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompJewelryPlanBase : GamePlayerCompBase, IGamePlayerCompJewelryPlanBase, IGamePlayerJewelryPlanBase, IGamePlayerComp
{
	protected IJewelryPlanDataContainerBase m_dcBase;

	protected IGamePlayerCompCharacterBase m_compCharacter;

	protected IGamePlayerCompBagBase m_compBag;

	protected IGamePlayerCompBasicCtxBase m_compBasic;

	protected GamePlayerCompJewelryPlanBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "JewelryPlan";
	}

	public override bool Init()
	{
		base.Init();
		m_dcBase = _0024fQB()._0024bQd();
		m_compCharacter = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBag = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBasic = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public List<JewelryPlanInfo> _0024sBe(int _1)
	{
		return m_dcBase._0024mbE(_1);
	}

	public JewelryPlanInfo _0024SBe(int _1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024tBe(int _1, int _1)
	{
		return m_dcBase._0024nbE(_1, _1);
	}

	public bool _0024TBe(JewelryPlanInfo _1, out int _1)
	{
		if (_1.m_index >= 3)
		{
			_1 = 12502;
			return false;
		}
		JewelryPlanInfo jewelryPlanInfo = m_dcBase._0024nbE(_1.m_charId, _1.m_index);
		if (jewelryPlanInfo != null && jewelryPlanInfo.m_name == _1.m_name.Trim() && jewelryPlanInfo.m_jewelryIds.Equal(_1.m_jewelryIds, _1: false))
		{
			_1 = 12504;
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			if (i != _1.m_index)
			{
				jewelryPlanInfo = m_dcBase._0024nbE(_1.m_charId, i);
				if (jewelryPlanInfo != null && jewelryPlanInfo.m_jewelryIds.Equal(_1.m_jewelryIds, _1: false))
				{
					_1 = 12506;
					return false;
				}
			}
		}
		string text = _1.m_name.Trim();
		int num = 6;
		if (text.Length > num)
		{
			_1 = 12509;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024ldb(m_compBasic._0024nTd(), text))
		{
			_1 = 12508;
			return false;
		}
		List<CharacterEquipType> list = new List<CharacterEquipType>();
		int[] jewelryIds = _1.m_jewelryIds;
		foreach (long num2 in jewelryIds)
		{
			List<InstanceBagItem> list2 = m_compBag._0024KhD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, (int)num2).ToList();
			if (num2 != 0L && list2.Count == 0)
			{
				_1 = 3502;
				return false;
			}
			if (num2 != 0L)
			{
				ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo((int)num2);
				list.Add(configDataEnchantmentScrollInfo.Equip);
			}
		}
		if (list.Count != list.Distinct().Count())
		{
			_1 = 12505;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024uBe(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024UBe(int _1, int _1, out int _1)
	{
		JewelryPlanInfo jewelryPlanInfo = m_dcBase._0024nbE(_1, _1);
		if (jewelryPlanInfo == null)
		{
			_1 = 12501;
			return false;
		}
		for (int i = 0; i < jewelryPlanInfo.m_jewelryIds.Length; i++)
		{
			if (jewelryPlanInfo.m_jewelryIds[i] != 0)
			{
				List<InstanceBagItem> list = m_compBag._0024KhD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, jewelryPlanInfo.m_jewelryIds[i]).ToList();
				if (list.Count == 0)
				{
					_1 = 3502;
					return false;
				}
				if (!m_compCharacter._0024XMD(_1, list.get_Item(0).InstanceId, _1: false, out _1))
				{
					return false;
				}
			}
		}
		IStaticActor staticActor = m_compCharacter._0024qmD(_1);
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in staticActor._0024fLd())
		{
			if (item.Value != null)
			{
				list2.Add(item.Value.m_itemId);
			}
		}
		List<int> list3 = new List<int>();
		int[] jewelryIds = jewelryPlanInfo.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0)
			{
				list3.Add(num);
			}
		}
		if (list2.Equal(list3, _1: false))
		{
			_1 = 12510;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024JYB(int _1, int _1, out int _1)
	{
		if (!_0024UBe(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacter._0024qmD(_1);
		List<CharacterEquipType> list = new List<CharacterEquipType>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in staticActor._0024fLd())
		{
			if (item.Value != null)
			{
				list.Add(item.Key);
			}
		}
		foreach (CharacterEquipType item2 in list)
		{
			if (!m_compCharacter._0024YMD(_1, item2, out _1))
			{
				_0024hQB("GamePlayerCompJewelryPlan::ApplyJewelryPlan take down jewelry fail. errCode={0} charId={1} equipType={2}", _1, _1, item2);
				return false;
			}
			m_compCharacter._0024zMD(_1, item2);
		}
		JewelryPlanInfo jewelryPlanInfo = m_dcBase._0024nbE(_1, _1);
		for (int i = 0; i < jewelryPlanInfo.m_jewelryIds.Length; i++)
		{
			long num = jewelryPlanInfo.m_jewelryIds[i];
			if (num == 0L)
			{
				continue;
			}
			List<InstanceBagItem> list2 = m_compBag._0024KhD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, jewelryPlanInfo.m_jewelryIds[i]).ToList();
			if (list2.Count == 0)
			{
				_1 = 3502;
				_0024hQB("GamePlayerCompJewelryPlan::ApplyJewelryPlan inlay jewelry fail. errCode={0} charId={1} jewelryId={2} slot={3}", _1, _1, num, i);
				return false;
			}
			long num2 = 0L;
			InstanceBagItem instanceBagItem = _0024VBe(list2);
			if (instanceBagItem != null)
			{
				num2 = instanceBagItem.InstanceId;
			}
			else
			{
				MinBattlePowerCharJewelryInfo minBattlePowerCharJewelryInfo = _0024vBe(list2);
				if (minBattlePowerCharJewelryInfo.JewelryInstanceIdOfMinBattlePowerChar != 0L)
				{
					num2 = minBattlePowerCharJewelryInfo.JewelryInstanceIdOfMinBattlePowerChar;
				}
			}
			if (!m_compCharacter._0024yMD(_1, num2, _1: false, out _1))
			{
				_0024hQB("GamePlayerCompJewelryPlan::ApplyJewelryPlan inlay jewelry fail. errCode={0} charId={1} jewelryInstanceId={2} slot={3}", _1, _1, num2, i);
				return false;
			}
		}
		return true;
	}

	protected void _0024kYB(JewelryPlanInfo _1)
	{
		_1.m_name = _1.m_name.Trim();
		m_dcBase._0024NbE(_1);
	}

	public MinBattlePowerCharJewelryInfo _0024vBe(List<InstanceBagItem> _1)
	{
		MinBattlePowerCharJewelryInfo minBattlePowerCharJewelryInfo = new MinBattlePowerCharJewelryInfo();
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (InstanceBagItem item in _1)
		{
			int value = m_compBag._0024aHD(item.InstanceId);
			if (m_compBag._0024aHD(item.InstanceId) != 0)
			{
				dictionary.set_Item(item.InstanceId, value);
			}
		}
		int num = int.MaxValue;
		foreach (KeyValuePair<long, int> item2 in dictionary)
		{
			int num2 = m_compCharacter._0024FMD(item2.Value);
			if (num2 < num)
			{
				num = num2;
				minBattlePowerCharJewelryInfo.MinBattlePowerChar = item2.Value;
				minBattlePowerCharJewelryInfo.JewelryInstanceIdOfMinBattlePowerChar = item2.Key;
			}
		}
		return minBattlePowerCharJewelryInfo;
	}

	public InstanceBagItem _0024VBe(List<InstanceBagItem> _1)
	{
		foreach (InstanceBagItem item in _1)
		{
			m_compBag._0024aHD(item.InstanceId);
			if (m_compBag._0024aHD(item.InstanceId) == 0)
			{
				return item;
			}
		}
		return null;
	}
}
