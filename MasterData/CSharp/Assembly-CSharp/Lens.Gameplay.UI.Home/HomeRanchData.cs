using System.Collections.Generic;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeRanchData : IStoreData<HomeRanchPetWorkInfo>
{
	public uint blockId;

	public Dictionary<uint, HomeRanchProductPetInfo> productPets = new Dictionary<uint, HomeRanchProductPetInfo>();

	public ulong harvestPetGuid;

	public Dictionary<uint, HomeRanchDropReward> drops = new Dictionary<uint, HomeRanchDropReward>();

	public Dictionary<uint, PetEggData> eggs = new Dictionary<uint, PetEggData>();

	public List<CommonItem> storeItems = new List<CommonItem>();

	public uint lv;

	public int HomeExp;

	public void Populate(HomeRanchPetWorkInfo data)
	{
		blockId = data.blockId;
		productPets.Clear();
		foreach (Protocal.Cs.HomeRanchProductPetInfo productPet in data.productPets)
		{
			uint slot = productPet.slot;
			if (!productPets.ContainsKey(slot))
			{
				productPets.Add(slot, new HomeRanchProductPetInfo());
			}
			productPets.get_Item(slot).Populate(productPet);
		}
		harvestPetGuid = data.harvestPet;
		drops.Clear();
		foreach (Protocal.Cs.HomeRanchDropReward drop in data.drops)
		{
			drops.Add(drop.guid, new HomeRanchDropReward());
			drops.get_Item(drop.guid).Populate(drop);
		}
		eggs.Clear();
		foreach (PetEggbaseInfo egg in data.eggs)
		{
			eggs.Add(egg.guid, new PetEggData());
			eggs.get_Item(egg.guid).Populate(egg);
		}
		DataUtil.PopulateStoreDataList(storeItems, data.stores);
		HomeExp = (int)HomeUtil.ExtractHomeLevelExp(storeItems);
		lv = data.lv;
	}

	public uint GetEmptySlot(int max)
	{
		for (uint num = 1u; num <= max; num++)
		{
			if (!productPets.ContainsKey(num))
			{
				return num;
			}
		}
		return 0u;
	}

	public uint GetSlotByGuid(ulong guid)
	{
		foreach (KeyValuePair<uint, HomeRanchProductPetInfo> productPet in productPets)
		{
			if (productPet.Value.petGuid == guid)
			{
				return productPet.Value.slot;
			}
		}
		return 0u;
	}

	public bool OnIsHadRanchDropCommon(uint dropId)
	{
		if (drops != null)
		{
			return drops.ContainsKey(dropId);
		}
		return false;
	}

	public bool OnIsHadRanchDropEgg(uint eggId)
	{
		if (eggs != null)
		{
			return eggs.ContainsKey(eggId);
		}
		return false;
	}

	public bool CanReward()
	{
		if (storeItems.Count > 0)
		{
			return HomeExp > 0;
		}
		return false;
	}
}
