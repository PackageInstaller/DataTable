using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildCropData : IStoreData<WorldMapBuildCrop>
{
	public uint oldSeedId;

	public uint seedId;

	public TDHomeSeeds tdHomeSeeds;

	public HomeCropState state;

	public uint stateStartTime;

	public uint waterNum;

	public uint waterMax;

	public uint finishTime;

	public uint petGuid;

	public bool isPlayerWatering;

	public HomeBuildData parent;

	public uint growTime;

	public uint preTime;

	public bool isFixed;

	public uint harvestSeedId;

	public List<uint> dropIdList;

	public HomeBuildCropTreeData homeBuildCropTreeData;

	public HomeBuildCropNxNData homeBuildCropNxNData;

	public HomeBuildCropData(HomeBuildData homeBuildData)
	{
		parent = homeBuildData;
	}

	public void Populate(WorldMapBuildCrop data)
	{
		if (data == null)
		{
			_Reset();
			return;
		}
		oldSeedId = seedId;
		seedId = data.seedId;
		tdHomeSeeds = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)seedId);
		HomeCropState homeCropState = state;
		state = (HomeCropState)data.state;
		stateStartTime = data.stateStartTime;
		waterNum = data.waterNum;
		waterMax = data.waterMax;
		petGuid = (uint)data.waterPet;
		growTime = data.growCostTime;
		preTime = data.preCostTime;
		isFixed = data.isFixed;
		if (state == HomeCropState.GROW1)
		{
			finishTime = data.stateFinishTime + data.preCostTime;
		}
		else if (state == HomeCropState.GROW2)
		{
			finishTime = data.stateFinishTime;
		}
		else if (state == HomeCropState.HARVEST)
		{
			finishTime = data.stateFinishTime;
		}
		else
		{
			finishTime = 0u;
		}
		if (isPlayerWatering != data.isPlayerWater)
		{
			isPlayerWatering = data.isPlayerWater;
			if (AzurWorld.HomeMgr.isInHome)
			{
				AzurWorld.HomeMgr.InteractModule.buildGuildOfWaterInteract = (isPlayerWatering ? parent.guid : 0u);
			}
			else
			{
				AzurWorld.HomeMgr.InteractModule.buildGuildOfWaterInteract = 0u;
				if (isPlayerWatering)
				{
					Req_StopWater();
				}
			}
		}
		if (dropIdList == null)
		{
			dropIdList = new List<uint>();
		}
		dropIdList.Clear();
		if (data.dropResult?.dropIds != null)
		{
			dropIdList.AddRange(data.dropResult.dropIds);
		}
		if (tdHomeSeeds.cropType == 3)
		{
			if (homeBuildCropTreeData == null)
			{
				homeBuildCropTreeData = ClassManager.Get<HomeBuildCropTreeData>();
			}
			homeBuildCropTreeData.Populate(this, data);
		}
		else
		{
			ClassManager.Free(homeBuildCropTreeData);
			homeBuildCropTreeData = null;
		}
		if (homeBuildCropNxNData == null)
		{
			homeBuildCropNxNData = ClassManager.Get<HomeBuildCropNxNData>();
		}
		homeBuildCropNxNData.Populate(this, data);
		if (homeCropState != state)
		{
			AzurWorld.HomeMgr.Dispatch(EHomeEvents.CropBuildChange);
		}
	}

	private void _Reset()
	{
		oldSeedId = 0u;
		seedId = 0u;
		tdHomeSeeds = default;
		state = HomeCropState.NONE;
		stateStartTime = 0u;
		waterNum = 0u;
		waterMax = 0u;
		finishTime = 0u;
		petGuid = 0u;
		isPlayerWatering = false;
		growTime = 0u;
		preTime = 0u;
		harvestSeedId = 0u;
		dropIdList.Clear();
		dropIdList = null;
		if (homeBuildCropTreeData != null)
		{
			ClassManager.Free(homeBuildCropTreeData);
		}
		homeBuildCropTreeData = null;
		if (homeBuildCropNxNData != null)
		{
			ClassManager.Free(homeBuildCropNxNData);
		}
		homeBuildCropNxNData = null;
	}

	public TDHomeSeeds GetSeedTable()
	{
		return TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData((int)seedId);
	}

	public int GetObjId()
	{
		if (seedId == 0)
		{
			return 0;
		}
		TDHomeSeeds seedTable = GetSeedTable();
		switch (GetState())
		{
		case HomeCropState.SEED:
			return seedTable.seedParam;
		case HomeCropState.GROW1:
		{
			double num = TimeUtility.NowServer - (double)stateStartTime;
			List<int> list = AzurCollectionPool<List<int>, int>.Get();
			list.Clear();
			List<int> growObjId = AzurCollectionPool<List<int>, int>.Get();
			growObjId.Clear();
			seedTable.OnGetGrowData(ref growObjId, ref list);
			for (int i = 0; i < list.Count; i++)
			{
				if (num < (double)list.get_Item(i))
				{
					return growObjId.get_Item(i);
				}
				num -= (double)list.get_Item(i);
			}
			AzurCollectionPool<List<int>, int>.Release(list);
			AzurCollectionPool<List<int>, int>.Release(growObjId);
			return growObjId.SafeGetData(growObjId.Count - 1);
		}
		case HomeCropState.GROW2:
			return seedTable.OnGetGrow2ObjId();
		case HomeCropState.HARVEST:
			if (GetIsGolden())
			{
				return seedTable.goldHarvestParam;
			}
			return seedTable.harvestParam;
		default:
			return 0;
		}
	}

	public HomeCropState GetState()
	{
		if (seedId == 0)
		{
			return HomeCropState.NONE;
		}
		if (finishTime == 0)
		{
			return HomeCropState.SEED;
		}
		if ((double)finishTime <= TimeUtility.NowServer)
		{
			return HomeCropState.HARVEST;
		}
		return state;
	}

	public int GetStateInt()
	{
		return (int)GetState();
	}

	public void Req_Plant(uint seedId, bool isPet = false, List<uint> followerBuildGuidList = null)
	{
		CSCropPlantReq cSCropPlantReq = ProtoFactory.Get<CSCropPlantReq>();
		CSCropPlant cSCropPlant = ProtoFactory.Get<CSCropPlant>();
		cSCropPlant.seedId = seedId;
		cSCropPlant.buildGuid = parent.guid;
		cSCropPlant.followerBuildGuids = followerBuildGuidList?.ToArray();
		cSCropPlantReq.plantInfoes.Add(cSCropPlant);
		cSCropPlantReq.isPet = isPet;
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldPlant, cSCropPlantReq, null, isMask: false);
	}

	public void Req_Water(bool isPet = false)
	{
		CSWaterField cSWaterField = ProtoFactory.Get<CSWaterField>();
		cSWaterField.buildGuid = parent.guid;
		cSWaterField.isPet = isPet;
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldWater, cSWaterField, (int errorCode, object rspData) =>
		{
			if (errorCode != 0)
			{
				_ = homeBuildCropTreeData;
			}
			else if (isPet && !GetIsNeedWater())
			{
				AzurWorld.HomeMgr.Dispatch(EHomeEvents.CropBuildChange);
			}
		}, isMask: false);
	}

	public void Req_StopWater()
	{
		CSWaterField cSWaterField = ProtoFactory.Get<CSWaterField>();
		cSWaterField.buildGuid = parent.guid;
		cSWaterField.isPet = false;
		NetManager.SendMessage(CSProtoIDType.CSProtoWaterFinish, cSWaterField);
	}

	public void Req_Harvest(OnNetMsgCallback callback = null, bool isPet = false)
	{
		harvestSeedId = seedId;
		CSHomeHarvest cSHomeHarvest = ProtoFactory.Get<CSHomeHarvest>();
		cSHomeHarvest.buildGuid = parent.guid;
		cSHomeHarvest.isPet = isPet;
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldHarvest, cSHomeHarvest, (int errorCode, object rspData) =>
		{
			if (errorCode == 0 && rspData is CSHomeHarvestResult csHomeHarvestResult)
			{
				if (!isPet)
				{
					OnHarvest(csHomeHarvestResult);
				}
				callback?.Invoke(errorCode, rspData);
			}
		});
	}

	private void OnHarvest(CSHomeHarvestResult csHomeHarvestResult)
	{
		uint buildGuid = csHomeHarvestResult.buildGuid;
		if (!(AzurWorld.HomeMgr.BuildModule.GetHomeBuild(buildGuid) is HomeCropBuild homeCropBuild))
		{
			MJLog.LogError("[家园种植] 收获失败，没有找到对应的HomCropBuild,buildGuid:{0}", buildGuid, ELogModule.Home);
		}
		else
		{
			homeCropBuild.OnHarvest(csHomeHarvestResult);
		}
	}

	public void Req_Delete(Action callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = parent.guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoFieldUnplant, cSUint, (int errCode, object o) =>
		{
			HomeUtil.OnHandleShowHomeReward(errCode, o);
			if (errCode == 0)
			{
				HomeModule_Crop.RecordEradicateCrop(parent.guid);
				if (homeBuildCropNxNData != null && homeBuildCropNxNData.followedBuildGuidList != null)
				{
					for (int i = 0; i < homeBuildCropNxNData.followedBuildGuidList.Count; i++)
					{
						HomeModule_Crop.RecordEradicateCrop(homeBuildCropNxNData.followedBuildGuidList.get_Item(i));
					}
				}
			}
			callback?.Invoke();
		}, isMask: false);
	}

	public bool GetIsNeedWater()
	{
		if (state == HomeCropState.SEED)
		{
			return true;
		}
		if (state == HomeCropState.GROW2 && homeBuildCropTreeData != null)
		{
			return homeBuildCropTreeData.IsNeedWater();
		}
		return false;
	}

	public bool GetIsGolden()
	{
		bool result = false;
		foreach (uint dropId in dropIdList)
		{
			TDHomeDrop data = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData((int)dropId);
			if (data == null)
			{
				MJLog.LogError("[家园种植] 家园收获 home_drop表数据不存在 dropId:{0}", dropId, ELogModule.Home);
			}
			else if (data.isSurprise == 1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool GetIsDnaTree()
	{
		TDHomeDnatree data = TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>.GetData((int)seedId);
		if (data == null)
		{
			return false;
		}
		return data.treeType == 1;
	}
}
