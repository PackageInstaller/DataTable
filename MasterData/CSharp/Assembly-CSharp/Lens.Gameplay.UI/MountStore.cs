using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI;

public class MountStore : BaseStore
{
	public enum EMountFastTakeType
	{
		TripleJump = 1,
		LongPress,
		None
	}

	public Dictionary<uint, ulong> mountRouletteDic = new Dictionary<uint, ulong>();

	public Dictionary<uint, ulong> VehicleRouletteDic = new Dictionary<uint, ulong>();

	private List<ulong> mountSaddleFlyPetGuid = new List<ulong>();

	public HashSet<uint> mountSaddleBag = new HashSet<uint>();

	private ulong m_lastFlyableMountId;

	private ulong m_realRideMountId;

	public ulong equipMountId;

	public float mountSatietyPercent;

	private EMountFastTakeType m_mountFastTakeType;

	private Dictionary<ulong, VehicleData> m_VehicleDataDic = new Dictionary<ulong, VehicleData>();

	private LuaTable m_luaMountStore;

	private LuaFunction m_luaFunc_SyncVehicleAttr;

	public ulong LastFlyableMountId => m_lastFlyableMountId;

	public ulong RealRideMountId
	{
		get
		{
			if (RouletteContainId(m_realRideMountId, LastGroundMountType))
			{
				return m_realRideMountId;
			}
			return equipMountId;
		}
	}

	public EMountType LastGroundMountType { get; private set; }

	public EMountType LastFlyMountType { get; private set; }

	public EMountFastTakeType MountFastTakeType => m_mountFastTakeType;

	public Dictionary<ulong, VehicleData> VehicleDataDic => m_VehicleDataDic;

	public override void Initialize()
	{
		for (uint num = 1u; num <= MountDefine.MAX_ROULETTE_COUNT; num++)
		{
			mountRouletteDic.Add(num, 0uL);
		}
		for (uint num2 = 1u; num2 <= MountDefine.MAX_ROULETTE_COUNT; num2++)
		{
			VehicleRouletteDic.Add(num2, 0uL);
		}
	}

	public override void Clear()
	{
		mountRouletteDic.Clear();
		VehicleRouletteDic.Clear();
		mountSaddleBag.Clear();
		mountSaddleFlyPetGuid.Clear();
		m_luaFunc_SyncVehicleAttr?.Dispose();
		m_luaFunc_SyncVehicleAttr = null;
	}

	public void SyncMountRouletteData(uint pos, ulong mountId, EMountType mountType)
	{
		switch (mountType)
		{
		case EMountType.Kibo:
			mountRouletteDic.set_Item(pos, mountId);
			break;
		case EMountType.Vehicle:
			VehicleRouletteDic.set_Item(pos, mountId);
			break;
		}
	}

	public bool RouletteContainId(ulong mountId, EMountType mountType)
	{
		if (mountId == 0)
		{
			return false;
		}
		bool result = false;
		switch (mountType)
		{
		case EMountType.Kibo:
			if (mountRouletteDic == null)
			{
				return false;
			}
			result = mountRouletteDic.ContainsValue(mountId);
			break;
		case EMountType.Vehicle:
			if (VehicleRouletteDic == null)
			{
				return false;
			}
			result = VehicleRouletteDic.ContainsValue(mountId);
			break;
		}
		return result;
	}

	public void JudgeSyncMountPreload()
	{
		if (AzurWorld.Instance.inGame && !GameFlow.inLoading)
		{
			AzurWorld.playerMgr.TriggerEvent(AzurWorld.playerMgr.myPlayerId, EPlayerInternalEvent.PreLoadMount, VarList.Get() < AzurWorld.mountMgr.GetNextFlyableMountID() < 1);
		}
	}

	public void SyncMountSaddleData(uint id)
	{
		mountSaddleBag.Add(id);
	}

	public void SetMountSatietyPercent(float percent)
	{
		mountSatietyPercent = percent;
	}

	public void SyncLastFlyableMountID(ulong mountID)
	{
		m_lastFlyableMountId = mountID;
	}

	public void SyncRealMountID(ulong mountID)
	{
		m_realRideMountId = mountID;
	}

	public void SyncLastGroundMountType(EMountType mountType)
	{
		LastGroundMountType = mountType;
	}

	public void SyncLastFlyMountType(EMountType mountType)
	{
		LastFlyMountType = mountType;
	}

	public void SetMountFastTakeType(EMountFastTakeType type)
	{
		m_mountFastTakeType = type;
	}

	public void SetMountSaddleFlyPetGuid(List<Pet2Guids> pets)
	{
		foreach (Pet2Guids pet in pets)
		{
			mountSaddleFlyPetGuid.Add(pet.petGuids[0]);
		}
	}

	public void ShowMountSaddleFly(bool isEnqueueNoPlay = false)
	{
		if (mountSaddleFlyPetGuid == null || mountSaddleFlyPetGuid.Count <= 0)
		{
			return;
		}
		foreach (ulong item in mountSaddleFlyPetGuid)
		{
			if (!isEnqueueNoPlay)
			{
				AzurWorld.FlymsgManager.Enqueue("mountRidingUnlock_flyMsg", item);
			}
			else
			{
				AzurWorld.FlymsgManager.EnqueueNoPlay("mountRidingUnlock_flyMsg", item);
			}
		}
		mountSaddleFlyPetGuid.Clear();
	}

	public void SyncVehicleData(List<VehicleInfo> vehiclesList)
	{
		if (vehiclesList != null)
		{
			for (int i = 0; i < vehiclesList.Count; i++)
			{
				GetVehicleData(vehiclesList.get_Item(i).guid, isCreate: true).Populate(vehiclesList.get_Item(i));
			}
		}
	}

	public VehicleData GetVehicleData(ulong guid, bool isCreate = false)
	{
		if (m_VehicleDataDic.TryGetValue(guid, out var value))
		{
			return value;
		}
		if (isCreate)
		{
			value = new VehicleData(guid);
			m_VehicleDataDic.set_Item(guid, value);
			return value;
		}
		return null;
	}

	public void SyncVehicleAttrInfo(HeroAttrInfo vehicleInfo)
	{
		if (vehicleInfo != null)
		{
			ulong heroGuid = vehicleInfo.heroGuid;
			GetVehicleData(heroGuid, isCreate: true).SyncAttrInfo(vehicleInfo);
		}
	}
}
