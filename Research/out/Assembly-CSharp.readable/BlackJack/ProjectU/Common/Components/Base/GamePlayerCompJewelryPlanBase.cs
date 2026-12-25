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

	protected GamePlayerCompJewelryPlanBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "JewelryPlan";
	}

	public override bool Init()
	{
		base.Init();
		m_dcBase = _0024NrB()._0024dRd();
		m_compCharacter = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBag = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBasic = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public List<JewelryPlanInfo> _0024uCe(int p1)
	{
		return m_dcBase._0024bCE(p1);
	}

	public JewelryPlanInfo _0024UCe(int p1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024vCe(int p1, int p2)
	{
		return m_dcBase._0024cCE(p1, p2);
	}

	public bool _0024VCe(JewelryPlanInfo p1, out int p2)
	{
		if (p1.m_index >= 3)
		{
			p2 = 12502;
			return false;
		}
		JewelryPlanInfo jewelryPlanInfo = m_dcBase._0024cCE(p1.m_charId, p1.m_index);
		if (jewelryPlanInfo != null && jewelryPlanInfo.m_name == p1.m_name.Trim() && jewelryPlanInfo.m_jewelryIds.Equal(p1.m_jewelryIds, p3: false))
		{
			p2 = 12504;
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			if (i != p1.m_index)
			{
				jewelryPlanInfo = m_dcBase._0024cCE(p1.m_charId, i);
				if (jewelryPlanInfo != null && jewelryPlanInfo.m_jewelryIds.Equal(p1.m_jewelryIds, p3: false))
				{
					p2 = 12506;
					return false;
				}
			}
		}
		string text = p1.m_name.Trim();
		int num = 6;
		if (text.Length > num)
		{
			p2 = 12509;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024QDb(m_compBasic._0024pUd(), text))
		{
			p2 = 12508;
			return false;
		}
		List<CharacterEquipType> list = new List<CharacterEquipType>();
		int[] jewelryIds = p1.m_jewelryIds;
		foreach (long num2 in jewelryIds)
		{
			List<InstanceBagItem> list2 = m_compBag._0024MiD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, (int)num2).ToList();
			if (num2 != 0L && list2.Count == 0)
			{
				p2 = 3502;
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
			p2 = 12505;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024wCe(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public bool _0024WCe(int p1, int p2, out int p3)
	{
		JewelryPlanInfo jewelryPlanInfo = m_dcBase._0024cCE(p1, p2);
		if (jewelryPlanInfo == null)
		{
			p3 = 12501;
			return false;
		}
		for (int i = 0; i < jewelryPlanInfo.m_jewelryIds.Length; i++)
		{
			if (jewelryPlanInfo.m_jewelryIds[i] != 0)
			{
				List<InstanceBagItem> list = m_compBag._0024MiD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, jewelryPlanInfo.m_jewelryIds[i]).ToList();
				if (list.Count == 0)
				{
					p3 = 3502;
					return false;
				}
				if (!m_compCharacter._0024ZND(p1, list.get_Item(0).InstanceId, p3: false, out p3))
				{
					return false;
				}
			}
		}
		IStaticActor staticActor = m_compCharacter._0024snD(p1);
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in staticActor._0024hMd())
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
		if (list2.Equal(list3, p3: false))
		{
			p3 = 12510;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected bool _0024vzB(int p1, int p2, out int p3)
	{
		if (!_0024WCe(p1, p2, out p3))
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacter._0024snD(p1);
		List<CharacterEquipType> list = new List<CharacterEquipType>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in staticActor._0024hMd())
		{
			if (item.Value != null)
			{
				list.Add(item.Key);
			}
		}
		foreach (CharacterEquipType item2 in list)
		{
			if (!m_compCharacter._0024AoD(p1, item2, out p3))
			{
				_0024PrB("GamePlayerCompJewelryPlan::ApplyJewelryPlan take down jewelry fail. errCode={0} charId={1} equipType={2}", p3, p1, item2);
				return false;
			}
			m_compCharacter._0024boD(p1, item2);
		}
		JewelryPlanInfo jewelryPlanInfo = m_dcBase._0024cCE(p1, p2);
		for (int i = 0; i < jewelryPlanInfo.m_jewelryIds.Length; i++)
		{
			long num = jewelryPlanInfo.m_jewelryIds[i];
			if (num == 0L)
			{
				continue;
			}
			List<InstanceBagItem> list2 = m_compBag._0024MiD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, jewelryPlanInfo.m_jewelryIds[i]).ToList();
			if (list2.Count == 0)
			{
				p3 = 3502;
				_0024PrB("GamePlayerCompJewelryPlan::ApplyJewelryPlan inlay jewelry fail. errCode={0} charId={1} jewelryId={2} slot={3}", p3, p1, num, i);
				return false;
			}
			long num2 = 0L;
			InstanceBagItem instanceBagItem = _0024XCe(list2);
			if (instanceBagItem != null)
			{
				num2 = instanceBagItem.InstanceId;
			}
			else
			{
				MinBattlePowerCharJewelryInfo minBattlePowerCharJewelryInfo = _0024xCe(list2);
				if (minBattlePowerCharJewelryInfo.JewelryInstanceIdOfMinBattlePowerChar != 0L)
				{
					num2 = minBattlePowerCharJewelryInfo.JewelryInstanceIdOfMinBattlePowerChar;
				}
			}
			if (!m_compCharacter._0024aoD(p1, num2, p3: false, out p3))
			{
				_0024PrB("GamePlayerCompJewelryPlan::ApplyJewelryPlan inlay jewelry fail. errCode={0} charId={1} jewelryInstanceId={2} slot={3}", p3, p1, num2, i);
				return false;
			}
		}
		return true;
	}

	protected void _0024VzB(JewelryPlanInfo p1)
	{
		p1.m_name = p1.m_name.Trim();
		m_dcBase._0024CCE(p1);
	}

	public MinBattlePowerCharJewelryInfo _0024xCe(List<InstanceBagItem> p1)
	{
		MinBattlePowerCharJewelryInfo minBattlePowerCharJewelryInfo = new MinBattlePowerCharJewelryInfo();
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (InstanceBagItem item in p1)
		{
			int value = m_compBag._0024cID(item.InstanceId);
			if (m_compBag._0024cID(item.InstanceId) != 0)
			{
				dictionary.set_Item(item.InstanceId, value);
			}
		}
		int num = int.MaxValue;
		foreach (KeyValuePair<long, int> item2 in dictionary)
		{
			int num2 = m_compCharacter._0024HND(item2.Value);
			if (num2 < num)
			{
				num = num2;
				minBattlePowerCharJewelryInfo.MinBattlePowerChar = item2.Value;
				minBattlePowerCharJewelryInfo.JewelryInstanceIdOfMinBattlePowerChar = item2.Key;
			}
		}
		return minBattlePowerCharJewelryInfo;
	}

	public InstanceBagItem _0024XCe(List<InstanceBagItem> p1)
	{
		foreach (InstanceBagItem item in p1)
		{
			m_compBag._0024cID(item.InstanceId);
			if (m_compBag._0024cID(item.InstanceId) == 0)
			{
				return item;
			}
		}
		return null;
	}
}
