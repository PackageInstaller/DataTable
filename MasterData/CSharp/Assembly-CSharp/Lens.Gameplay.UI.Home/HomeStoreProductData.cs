using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreProductData : BaseStoreData
{
	private Dictionary<int, FastProductData> productGuid2FastProductDataDic = new Dictionary<int, FastProductData>();

	private List<Rewards> fastProductRewardsList = new List<Rewards>();

	public override void Initialize()
	{
		NetManager.AddListener<SCSimpleProductInfo>(CSProtoIDType.CSProtoSimpleProductFinish, OnSyncFastProductData);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	public override void Clear()
	{
		productGuid2FastProductDataDic.Clear();
		fastProductRewardsList.Clear();
		NetManager.RemoveListener<SCSimpleProductInfo>(CSProtoIDType.CSProtoSimpleProductFinish, OnSyncFastProductData);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		productGuid2FastProductDataDic?.Clear();
		fastProductRewardsList?.Clear();
	}

	private void OnSyncFastProductData(int errorCode, SCSimpleProductInfo scSimpleProductInfo)
	{
		if (errorCode != 0)
		{
			return;
		}
		foreach (BagSimpleProduct product in scSimpleProductInfo.products)
		{
			FastProductData fastProductData = new FastProductData();
			fastProductData.Populate(product);
			uint productGuid = product.productGuid;
			if (productGuid2FastProductDataDic.ContainsKey((int)productGuid))
			{
				productGuid2FastProductDataDic.set_Item((int)productGuid, fastProductData);
			}
			else
			{
				productGuid2FastProductDataDic.Add((int)productGuid, fastProductData);
			}
		}
		foreach (uint item in (scSimpleProductInfo.dels != null) ? new List<uint>(scSimpleProductInfo.dels) : new List<uint>())
		{
			productGuid2FastProductDataDic.Remove((int)item);
		}
		Rewards reward = scSimpleProductInfo.reward;
		if (reward != null)
		{
			fastProductRewardsList.Add(reward);
		}
		Rewards specialReward = scSimpleProductInfo.specialReward;
		if (specialReward != null)
		{
			fastProductRewardsList.Add(specialReward);
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductFastProductRefresh);
		LuaShitManager.L_ProductStore.DoAction("call", "productStore_refreshFastProduct");
		StoreManager.GetStore<HomeStore>().ProductModule.OnShowAllFastProductRewards();
	}

	public FastProductData GetFastProductDataByIndex(int index)
	{
		productGuid2FastProductDataDic.TryGetValue(index, out var value);
		return value;
	}

	public Dictionary<int, FastProductData> GetProductGuid2FastProductDataDic()
	{
		return productGuid2FastProductDataDic;
	}

	public List<Rewards> GetFastProductRewardsList()
	{
		for (int num = fastProductRewardsList.Count - 1; num >= 0; num--)
		{
			List<Protocal.Cs.CommonItem> rewards = fastProductRewardsList.get_Item(num).rewards;
			if (rewards != null)
			{
				for (int num2 = rewards.Count - 1; num2 >= 0; num2--)
				{
					Protocal.Cs.CommonItem commonItem = rewards.get_Item(num2);
					if (commonItem.itemtype == 15 && AzurWorld.AccessoryMgr.getAccessory((int)commonItem.guid) == null)
					{
						rewards.RemoveAt(num2);
					}
				}
			}
			if (rewards == null || rewards.Count == 0)
			{
				fastProductRewardsList.RemoveAt(num);
			}
		}
		return fastProductRewardsList;
	}

	public void ClearFastProductRewardsList()
	{
		fastProductRewardsList.Clear();
	}
}
