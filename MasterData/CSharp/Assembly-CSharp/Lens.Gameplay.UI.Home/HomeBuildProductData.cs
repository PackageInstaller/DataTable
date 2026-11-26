using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildProductData : IStoreData<HomeBuildProduct>, IStoreData<SpecialProductInfos>
{
	public HomeBuildData parent;

	public uint productId;

	public uint startTime;

	public uint totalCount;

	public uint finishCount;

	public uint guid;

	public uint finishTime;

	public uint state;

	public uint totalFinishTime;

	private bool isTransportByPet;

	public uint specialGuid;

	public List<CommonItem> specialItems = new List<CommonItem>();

	public uint designatedItemId;

	public List<CommonItem> designateCosts = new List<CommonItem>();

	public HomeBuildProductData(HomeBuildData homeBuildData)
	{
		parent = homeBuildData;
	}

	public void SyncStateFromLua()
	{
		WorldAdapter.SetProductInfoFromLua(parent.guid, guid);
	}

	public void Populate(HomeBuildProduct sProduct)
	{
		productId = sProduct.productId;
		startTime = sProduct.startTime;
		totalCount = sProduct.totalCount;
		finishCount = sProduct.finishCount;
		finishTime = sProduct.finishTime;
		uint num = guid;
		guid = sProduct.productGuid;
		state = sProduct.state;
		totalFinishTime = sProduct.totalFinishTime;
		if (StoreManager.GetStore<HomeStore>().IsHomeStoreDatasInit)
		{
			isTransportByPet = true;
		}
		else if (num != guid)
		{
			isTransportByPet = false;
		}
	}

	public void Populate(SpecialProductInfos sSpecial)
	{
		specialGuid = sSpecial.extraGuid;
		specialItems.Clear();
		foreach (Protocal.Cs.CommonItem item in sSpecial.items)
		{
			CommonItem commonItem = new CommonItem();
			commonItem.Populate(item);
			specialItems.Add(commonItem);
		}
		designatedItemId = sSpecial.designateItemId;
		designateCosts.Clear();
		foreach (Protocal.Cs.CommonItem designateCost in sSpecial.designateCosts)
		{
			CommonItem commonItem2 = new CommonItem();
			commonItem2.Populate(designateCost);
			designateCosts.Add(commonItem2);
		}
	}

	public bool GetIsTransportByPet()
	{
		return isTransportByPet;
	}

	public void SetIsTransportByPet()
	{
		isTransportByPet = true;
	}
}
