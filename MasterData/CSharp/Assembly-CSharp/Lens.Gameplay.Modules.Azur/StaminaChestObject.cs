using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class StaminaChestObject
{
	private uint m_BoxId;

	private bool m_IsListeningWorldObjChange;

	private WorldUnit m_Unit;

	public StaminaChestData data => AzurWorld.StaminaChestMgr.GetStaminaChestData(m_BoxId);

	public bool IsSpawning => StaminaChestSpawnController.IsSpawning(m_BoxId);

	public void Spawn(uint boxId, bool playPerformance = true)
	{
		m_BoxId = boxId;
		if (data != null && !IsEntityPresent())
		{
			StaminaChestSpawnController.Spawn(data, SpawnEntity, playPerformance);
		}
	}

	private void SpawnEntity()
	{
		if (data == null || IsEntityPresent())
		{
			return;
		}
		TDStaminaChestDrop tDStaminaChestDrop = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData((int)m_BoxId);
		if (data.isDynamicObj)
		{
			TDWorldmap tDWorldmap = TDWorldmapTable.GetData(data.worldGuid, data.sceneId);
			WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
			worldUnitCreateData.worldmapId = 0;
			worldUnitCreateData.spawnerId = tDStaminaChestDrop.spawnerid;
			worldUnitCreateData.pos = tDWorldmap.Position;
			worldUnitCreateData.rot = tDWorldmap.Rotation;
			if (!WorldHelper.SingleEquals(tDWorldmap.scale, 0f))
			{
				worldUnitCreateData.scale = tDWorldmap.Scale;
			}
			m_Unit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
			EnsureWorldObjChangeListener();
		}
		else
		{
			MarkStaticMapActive(isActive: true, immediately: false);
			EnsureWorldObjChangeListener();
			TrySyncChestVisualIfReady();
		}
		MultipleCampaignRewardComponent.RefreshRewardStage();
	}

	private void MarkStaticMapActive(bool isActive, bool immediately)
	{
		if (data != null)
		{
			AzurWorld.service.map.MarkObjectActiveState(data.worldGuid, isActive, immediately);
		}
	}

	public void EnsureDynamicUnit()
	{
		if (data != null && data.isDynamicObj && m_Unit == null && !IsSpawning)
		{
			SpawnEntity();
		}
	}

	public void ActivateStaticMapObject()
	{
		if (data != null && !data.isDynamicObj && !IsSpawning)
		{
			EnsureWorldObjChangeListener();
			MarkStaticMapActive(isActive: false, immediately: true);
			MarkStaticMapActive(isActive: true, immediately: true);
			TrySyncChestVisualIfReady();
		}
	}

	public int GetSelfEntityId()
	{
		if (data == null)
		{
			return 0;
		}
		if (data.isDynamicObj)
		{
			if (m_Unit == null)
			{
				return 0;
			}
			return m_Unit.TryGetEntityId();
		}
		return 0;
	}

	public bool GetNeedUpdate()
	{
		if (data != null)
		{
			return data.needUpdate;
		}
		return false;
	}

	public void Dispose()
	{
		StaminaChestSpawnController.Cancel(m_BoxId);
		CancelWorldObjChangeListener();
		if (data == null)
		{
			return;
		}
		if (data.isDynamicObj)
		{
			if (m_Unit != null)
			{
				AzurWorld.worldUnitMgr.DestroyWorldUnit(m_Unit, immediately: true);
			}
		}
		else
		{
			MarkStaticMapActive(isActive: false, immediately: false);
		}
	}

	private bool IsEntityPresent()
	{
		if (data == null)
		{
			return false;
		}
		if (data.isDynamicObj)
		{
			return m_Unit != null;
		}
		return AzurWorld.service.map.IsObjectActive(data.worldGuid);
	}

	private void EnsureWorldObjChangeListener()
	{
		if (!m_IsListeningWorldObjChange)
		{
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
			m_IsListeningWorldObjChange = true;
		}
	}

	private void CancelWorldObjChangeListener()
	{
		if (m_IsListeningWorldObjChange)
		{
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.WorldUnitGameObjectChange, OnWorldObjChange);
			m_IsListeningWorldObjChange = false;
		}
	}

	private void TrySyncChestVisualIfReady()
	{
		if (data != null && AzurWorld.WorldMapMgr.TryGetEntity(data.worldGuid) != null)
		{
			MultipleCampaignRewardComponent.TrySyncChestVisualAfterSpawn(m_BoxId);
		}
	}

	private void OnWorldObjChange(EWorldObjectEvent id, VarList args)
	{
		ulong num = args.GetUlong(0);
		int num2 = args.GetInt(1);
		if (!args.GetBool(2) || data == null)
		{
			return;
		}
		if (data.isDynamicObj)
		{
			if (m_Unit == null || num != m_Unit.id)
			{
				return;
			}
			if (data.needUpdate)
			{
				WorldEntity instance = m_Unit.GetInstance<WorldEntity>();
				CountdownArgs countdownArgs = ClassManager.Get<CountdownArgs>();
				countdownArgs.endTime = data.finishTime + data.durationTime;
				instance.Transmit(ETransmitType.StaminaBoxCountdown, countdownArgs);
				countdownArgs.Free();
			}
		}
		else if (num2 != data.worldGuid)
		{
			return;
		}
		MultipleCampaignRewardComponent.TrySyncChestVisualAfterSpawn(m_BoxId);
	}
}
