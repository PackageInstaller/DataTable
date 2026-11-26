using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.ScreenUI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Rogue;

public class TransferComponent : BaseComponent
{
	private readonly List<ulong> m_TransferUnitIdList = new List<ulong>();

	private WorldMapComponent m_WorldMapComponent => m_Entity.GetComponent<WorldMapComponent>();

	protected override void OnCreate()
	{
		m_RogueMgr.RegisterEvent(ERogueEvent.CurRoomCompleted, OnCurRoomCompleted);
	}

	protected override void OnDispose()
	{
		m_RogueMgr.UnregisterEvent(ERogueEvent.CurRoomCompleted, OnCurRoomCompleted);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		for (int i = 0; i < m_TransferUnitIdList.Count; i++)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_TransferUnitIdList.get_Item(i));
			if (worldUnit != null)
			{
				WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
				if (instance != null)
				{
					AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(instance.data.entityId);
				}
				AzurWorld.worldUnitMgr.DestroyWorldUnit(worldUnit, immediately: true);
			}
		}
		m_TransferUnitIdList?.Clear();
	}

	protected override void OnReadyForPlayLogic()
	{
		if (m_Data.roomMapData.state == ERogueRoomStatus.Completed)
		{
			CreateTransferObject();
		}
	}

	private void CreateTransferObject()
	{
		if (!m_Data.alreadyLoadPlay)
		{
			return;
		}
		List<uint> nextNodeList = m_Data.roomMapData.nextNodeList;
		if (nextNodeList == null)
		{
			return;
		}
		int count = nextNodeList.Count;
		if (count == 0)
		{
			return;
		}
		List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_Data.sceneId, 300);
		if (allDataByTagId == null)
		{
			MJLog.LogError("[传送门组件][{0}场景未查询到传送门配置]", m_Data.sceneId, ELogModule.Rogue);
			return;
		}
		if (allDataByTagId.Count < 3)
		{
			MJLog.LogError("[传送门组件][{0}场景传送门配置数量不足3个]", m_Data.sceneId, ELogModule.Rogue);
			return;
		}
		allDataByTagId.Sort((TDWorldmap a, TDWorldmap b) =>
		{
			int.TryParse(a.interactOverrideParams.Split('#')[1].Split(',')[0], out var result);
			int.TryParse(b.interactOverrideParams.Split('#')[1].Split(',')[0], out var result2);
			return result.CompareTo(result2);
		});
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldUnitGameObjectChange);
		m_TransferUnitIdList.Clear();
		nextNodeList.Sort((uint roomIdA, uint roomIdB) =>
		{
			RogueRoom roomByID = GetRoomByID(roomIdA);
			RogueRoom roomByID2 = GetRoomByID(roomIdB);
			bool flag = roomByID != null;
			bool flag2 = roomByID2 != null;
			if (!flag && !flag2)
			{
				return 0;
			}
			if (!flag)
			{
				return -1;
			}
			return (!flag2) ? 1 : roomByID.nodeSort.CompareTo(roomByID2.nodeSort);
		});
		switch (count)
		{
		case 1:
			m_WorldMapComponent.CreateWorldObject(allDataByTagId.get_Item(1));
			CreateTransferSpawnerObject(allDataByTagId.get_Item(1), nextNodeList.get_Item(0));
			break;
		case 2:
			m_WorldMapComponent.CreateWorldObject(allDataByTagId.get_Item(0));
			m_WorldMapComponent.CreateWorldObject(allDataByTagId.get_Item(2));
			CreateTransferSpawnerObject(allDataByTagId.get_Item(0), nextNodeList.get_Item(0));
			CreateTransferSpawnerObject(allDataByTagId.get_Item(2), nextNodeList.get_Item(1));
			break;
		case 3:
			m_WorldMapComponent.CreateWorldObject(allDataByTagId.get_Item(0));
			m_WorldMapComponent.CreateWorldObject(allDataByTagId.get_Item(1));
			m_WorldMapComponent.CreateWorldObject(allDataByTagId.get_Item(2));
			CreateTransferSpawnerObject(allDataByTagId.get_Item(0), nextNodeList.get_Item(0));
			CreateTransferSpawnerObject(allDataByTagId.get_Item(1), nextNodeList.get_Item(1));
			CreateTransferSpawnerObject(allDataByTagId.get_Item(2), nextNodeList.get_Item(2));
			break;
		}
	}

	private RogueRoom GetRoomByID(uint id)
	{
		RogueRoom value = null;
		RogueRunTimeData rogueRuntimeData = AzurWorld.rogueMgr.rogueRuntimeData;
		if (rogueRuntimeData != null && rogueRuntimeData.roomMapData?.TryGetValue(id, out value) == true)
		{
			return value;
		}
		return null;
	}

	private bool CreateTransferSpawnerObject(TDWorldmap worldMap, uint roomGuid)
	{
		RogueUtil.GetRoomTypeConfigData(roomGuid);
		int spawnerId = 0;
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.spawnerId = spawnerId;
		worldUnitCreateData.pos = worldMap.Position;
		worldUnitCreateData.rot = worldMap.Rotation;
		if (!WorldHelper.SingleEquals(worldMap.scale, 0f))
		{
			worldUnitCreateData.scale = worldMap.Scale;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
		m_TransferUnitIdList.Add(worldUnit.id);
		return true;
	}

	private void OnWorldUnitGameObjectChange(EWorldObjectEvent type, VarList args)
	{
		ulong num = args.GetUlong(0);
		if (!args.GetBool(2) || !m_TransferUnitIdList.Contains(num))
		{
			return;
		}
		WorldEntity instance = AzurWorld.worldUnitMgr.GetWorldUnit(num).GetInstance<WorldEntity>();
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		int index = m_TransferUnitIdList.IndexOf(num);
		uint value = m_Data.roomMapData.nextNodeList.get_Item(index);
		EntityHandle bindHandle = instance.BindHandle;
		if (bindHandle != null)
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(bindHandle, ScreenUIDefine.EHideType.Common);
		}
		commonArgs.SetValue("roomGuid", value);
		instance.Transmit(ETransmitType.RogueTransferHud, commonArgs);
	}

	private void OnCurRoomCompleted(ERogueEvent type, VarList args)
	{
		CreateTransferObject();
	}
}
