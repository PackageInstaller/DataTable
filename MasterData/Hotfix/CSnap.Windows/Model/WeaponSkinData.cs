using System.Collections.Generic;
using CSnap.Client;
using cfg;
using cfg.common;

namespace Model;

public class WeaponSkinData : TrialCardItem
{
	public int id;

	public bool isNew;

	public int useVariantIdx = -1;

	public int useVariantType = -1;

	public bool isVariantWeapon;

	public bool isShow;

	public Queue<int> queueShowVariant = new Queue<int>();

	public List<WeaponSkinVariantData> fixVariantList = new List<WeaponSkinVariantData>();

	public List<WeaponSkinVariantData> randomVariantList = new List<WeaponSkinVariantData>();

	public int GetWeaponUsingVariantId()
	{
		if (useVariantIdx <= -1)
		{
			return 0;
		}
		if (useVariantType == 0 && useVariantIdx < fixVariantList.Count)
		{
			return fixVariantList.get_Item(useVariantIdx).variantId;
		}
		if (useVariantType == 1 && useVariantIdx < randomVariantList.Count)
		{
			return randomVariantList.get_Item(useVariantIdx).variantId;
		}
		return 0;
	}

	public bool IsUsingVariant()
	{
		List<WeaponSkinVariantData> list = ((useVariantType == 0) ? fixVariantList : randomVariantList);
		if (useVariantIdx < 0 || useVariantType < 0 || useVariantIdx >= list.Count || !list.get_Item(useVariantIdx).IsAvailable())
		{
			if (fixVariantList.Count <= 0)
			{
				return randomVariantList.Count > 0;
			}
			return true;
		}
		return true;
	}

	public bool TryFindDefaultVariant(out WeaponSkinVariantData data)
	{
		if (fixVariantList.Count > 0)
		{
			data = fixVariantList.get_Item(0);
			return true;
		}
		if (randomVariantList.Count > 0)
		{
			data = randomVariantList.get_Item(0);
			return true;
		}
		data = null;
		return false;
	}

	public WeaponSkinVariantData GetWeaponVariantData(int variantId = 0)
	{
		if (variantId == 0)
		{
			if (useVariantIdx >= 0)
			{
				List<WeaponSkinVariantData> list = ((useVariantType == 0) ? fixVariantList : randomVariantList);
				if (useVariantIdx >= list.Count)
				{
					return null;
				}
				return list.get_Item(useVariantIdx);
			}
			if (fixVariantList.Count > 0)
			{
				return fixVariantList.get_Item(0);
			}
			if (randomVariantList.Count > 0)
			{
				return randomVariantList.get_Item(0);
			}
		}
		WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(variantId);
		if (weaponSkinVariant == null)
		{
			return null;
		}
		List<WeaponSkinVariantData> list2 = ((weaponSkinVariant.Type == 0) ? fixVariantList : randomVariantList);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2.get_Item(i).variantId == variantId)
			{
				return list2.get_Item(i);
			}
		}
		return null;
	}

	public string GetWeaponSkinTrialAddedTimeString(int variantId = 0)
	{
		if (variantId == 0 && IsInTrial())
		{
			return GetAddTimeString();
		}
		if (variantId == 0)
		{
			for (int i = 0; i < fixVariantList.Count; i++)
			{
				if (fixVariantList.get_Item(i).IsInTrial())
				{
					return fixVariantList.get_Item(i).GetAddTimeString();
				}
			}
			for (int j = 0; j < randomVariantList.Count; j++)
			{
				if (randomVariantList.get_Item(j).IsInTrial())
				{
					return randomVariantList.get_Item(j).GetAddTimeString();
				}
			}
		}
		else
		{
			WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(variantId);
			if (weaponSkinVariant == null)
			{
				return null;
			}
			List<WeaponSkinVariantData> list = ((weaponSkinVariant.Type == 0) ? fixVariantList : randomVariantList);
			for (int k = 0; k < list.Count; k++)
			{
				if (list.get_Item(k).variantId == variantId && list.get_Item(k).IsInTrial())
				{
					return list.get_Item(k).GetAddTimeString();
				}
			}
		}
		return null;
	}

	public string GetWeaponSkinExpiredString(int variantId = 0)
	{
		if (variantId == 0 && IsInTrial())
		{
			return GetTrialTime();
		}
		if (variantId == 0)
		{
			for (int i = 0; i < fixVariantList.Count; i++)
			{
				if (fixVariantList.get_Item(i).IsInTrial())
				{
					return fixVariantList.get_Item(i).GetTrialTime();
				}
			}
			for (int j = 0; j < randomVariantList.Count; j++)
			{
				if (randomVariantList.get_Item(j).IsInTrial())
				{
					return randomVariantList.get_Item(j).GetTrialTime();
				}
			}
		}
		else
		{
			WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(variantId);
			if (weaponSkinVariant == null)
			{
				return null;
			}
			List<WeaponSkinVariantData> list = ((weaponSkinVariant.Type == 0) ? fixVariantList : randomVariantList);
			for (int k = 0; k < list.Count; k++)
			{
				if (list.get_Item(k).variantId == variantId && list.get_Item(k).IsInTrial())
				{
					return list.get_Item(k).GetTrialTime();
				}
			}
		}
		return null;
	}

	public void SetWeaponExpired(int variantId = 0, ulong guid = 0uL)
	{
		if (variantId == 0)
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(id);
			SetTrialExpired(weaponSkin.VariantList.Count == 0);
			return;
		}
		WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(variantId);
		if (weaponSkinVariant == null || guid == 0L)
		{
			return;
		}
		List<WeaponSkinVariantData> list = ((weaponSkinVariant.Type == 0) ? fixVariantList : randomVariantList);
		for (int i = 0; i < list.Count; i++)
		{
			if (variantId == list.get_Item(i).variantId)
			{
				if (weaponSkinVariant.Type == useVariantType && i == useVariantIdx)
				{
					useVariantIdx = -1;
					useVariantType = -1;
				}
				if (guid == list.get_Item(i).guid)
				{
					list.get_Item(i).SetTrialExpired();
					list.RemoveAt(i);
				}
			}
		}
	}

	public bool IsWeaponSkinInTrial(int variantId = 0)
	{
		if (fixVariantList.Count == 0 && randomVariantList.Count == 0 && IsInTrial())
		{
			return true;
		}
		if (variantId == 0)
		{
			for (int i = 0; i < fixVariantList.Count; i++)
			{
				if (fixVariantList.get_Item(i).IsInTrial())
				{
					return true;
				}
			}
			for (int j = 0; j < randomVariantList.Count; j++)
			{
				if (randomVariantList.get_Item(j).IsInTrial())
				{
					return true;
				}
			}
			return false;
		}
		WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(variantId);
		if (weaponSkinVariant == null)
		{
			return false;
		}
		List<WeaponSkinVariantData> list = ((weaponSkinVariant.Type == 0) ? fixVariantList : randomVariantList);
		for (int k = 0; k < list.Count; k++)
		{
			if (list.get_Item(k).variantId == variantId && list.get_Item(k).IsInTrial())
			{
				return true;
			}
		}
		return false;
	}

	public void GetSkinVariantList(ref List<WeaponVariantData> list, bool onlyOwned = false)
	{
		Tables tables = PbConfigManager.GetTables();
		foreach (int variant in tables.TbWeaponSkin.Get(id).VariantList)
		{
			WeaponSkinVariant weaponSkinVariant = tables.TbWeaponSkinVariant.Get(variant);
			WeaponVariantData weaponVariantData = new WeaponVariantData();
			weaponVariantData.weaponId = id;
			weaponVariantData.tbVariant = weaponSkinVariant;
			List<WeaponSkinVariantData> list2 = ((weaponSkinVariant.Type == 0) ? fixVariantList : randomVariantList);
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < list2.Count; i++)
			{
				if (variant == list2.get_Item(i).variantId)
				{
					WeaponSkinVariantData weaponSkinVariantData = list2.get_Item(i);
					weaponVariantData.variantIdx = i;
					weaponVariantData.variantType = weaponSkinVariant.Type;
					weaponVariantData.tbVariant = weaponSkinVariant;
					weaponVariantData.bUnlock = true;
					weaponVariantData.variantPlan.Clear();
					if (weaponSkinVariant.Type == 1)
					{
						weaponVariantData.variantPlan.AddRange(weaponSkinVariantData.variantPlan);
					}
					flag = true;
					flag2 = list2.get_Item(i).IsInTrial();
				}
			}
			if (onlyOwned)
			{
				if (flag && !flag2)
				{
					list.Add(weaponVariantData);
				}
				continue;
			}
			if (!flag)
			{
				weaponVariantData.bUnlock = false;
				weaponVariantData.variantIdx = 0;
			}
			list.Add(weaponVariantData);
		}
	}
}
