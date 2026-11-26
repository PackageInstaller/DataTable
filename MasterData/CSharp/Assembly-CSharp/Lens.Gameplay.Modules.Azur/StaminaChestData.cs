using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur;

public class StaminaChestData
{
	public uint boxId;

	public uint upCount;

	public uint upTime;

	public uint finishTime;

	public uint totalPauseTime;

	public uint boxCount;

	public uint boxCountTime;

	public bool isDynamicObj;

	public bool needUpdate;

	public int worldGuid;

	public int sceneId;

	public int durationTime;

	public int ownerDungeonId;

	public StaminaBoxSystemType filterType;

	public void PopulateServerData(StaminaBox boxData)
	{
		boxId = boxData.boxId;
		upCount = boxData.upCount;
		upTime = boxData.upTime;
		finishTime = boxData.finishTime;
		boxCount = boxData.boxCount;
		boxCountTime = boxData.boxCountTime;
		totalPauseTime = boxData.totalPauseTime;
	}

	public void PopulateObjData()
	{
		ResetObjData();
		TDStaminaChestDrop data = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData((int)boxId);
		List<int> worldFilter = data.GetWorldFilter();
		filterType = (StaminaBoxSystemType)worldFilter.get_Item(0);
		switch (filterType)
		{
		case StaminaBoxSystemType.SbstBattleCampaign:
		case StaminaBoxSystemType.SbstWorldEnemy:
			PopulateDynamicObjData(data);
			break;
		case StaminaBoxSystemType.SbstCampaign:
		case StaminaBoxSystemType.SbstMultiCampaign:
			PopulateStaticObjData(data);
			ownerDungeonId = worldFilter.get_Item(1);
			break;
		}
	}

	private void PopulateDynamicObjData(TDStaminaChestDrop configData)
	{
		if (configData.spawnerid == 0)
		{
			MJLog.LogError("[{0}] spawnerId没配", boxId, ELogModule.StaminaChest);
			return;
		}
		List<int> worldFilter = configData.GetWorldFilter();
		sceneId = worldFilter.get_Item(1);
		worldGuid = worldFilter.get_Item(2);
		if (sceneId == 0 || worldGuid == 0)
		{
			MJLog.LogError("[{0}] sceneId or objId没配", boxId, ELogModule.StaminaChest);
			return;
		}
		needUpdate = true;
		isDynamicObj = true;
		durationTime = configData.time;
	}

	private void PopulateStaticObjData(TDStaminaChestDrop configData)
	{
		needUpdate = false;
		isDynamicObj = false;
		sceneId = configData.worldmapcityid;
		worldGuid = configData.worldmapid;
		if (sceneId == 0 || worldGuid == 0)
		{
			MJLog.LogError("[{0}] sceneId or objId没配", boxId, ELogModule.StaminaChest);
		}
		durationTime = configData.time;
	}

	private void ResetObjData()
	{
		isDynamicObj = false;
		needUpdate = false;
		worldGuid = 0;
		sceneId = 0;
		durationTime = 0;
	}

	public bool GetIsShow()
	{
		switch (filterType)
		{
		case StaminaBoxSystemType.SbstCampaign:
			if (AzurWorld.DungeonMgr.DungeonID != ownerDungeonId)
			{
				return false;
			}
			break;
		case StaminaBoxSystemType.SbstMultiCampaign:
			if (AzurWorld.MultipleDungeonMgr.GetDungeonID() != ownerDungeonId)
			{
				return false;
			}
			if (AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade())
			{
				if (boxId != 0 && finishTime != 0)
				{
					return AzurWorld.MultipleDungeonMgr.CheckIsWin();
				}
				return false;
			}
			break;
		}
		return GetIsAlive();
	}

	public bool GetIsAlive()
	{
		uint num = ((filterType != StaminaBoxSystemType.SbstWorldEnemy) ? totalPauseTime : 0u);
		if (boxId != 0 && finishTime != 0)
		{
			return (double)(finishTime + num + durationTime) > TimeUtility.NowServer;
		}
		return false;
	}
}
