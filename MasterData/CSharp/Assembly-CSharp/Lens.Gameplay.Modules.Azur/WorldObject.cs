using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldObject : IClass, ICommonStateBinder
{
	protected Vector3? m_AOICachePos;

	public int WorldId => ObjData?.worldGuid ?? 0;

	public EWorldObjectType ObjectType => ObjData?.objectType ?? EWorldObjectType.None;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public WorldObjectData ObjData { get; protected set; }

	public bool BindDefaultEntity { get; private set; }

	public double DisappearTime { get; set; }

	public int StateStep { get; private set; }

	public int WorldBlood { get; private set; }

	public bool StateComplete { get; private set; }

	public void Create(WorldObjectData objData, ObjectServerData serverData)
	{
		ObjData = objData;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(ObjData.spawnerId);
		if (data != null)
		{
			DisappearTime = data.disappearTime;
		}
		if (serverData != null)
		{
			SyncStateData(serverData);
		}
		OnCreate();
		BindDefaultEntity = AttachDefaultEntity();
	}

	public virtual int GetEntityId()
	{
		return 0;
	}

	private TDWorldmap GetWorldObjConfig(int worldGuid, int worldId)
	{
		return TDWorldmapTable.GetData(worldGuid, worldId);
	}

	public virtual bool IsCanDisappear()
	{
		return DisappearTime > 0.0;
	}

	public virtual void Disappear()
	{
		double globalTime = AzurWorld.WorldElapseMgr.GlobalTime;
		DisappearTime += globalTime;
	}

	public virtual bool IsDisappearOver()
	{
		double globalTime = AzurWorld.WorldElapseMgr.GlobalTime;
		if (DisappearTime < globalTime)
		{
			return true;
		}
		return false;
	}

	protected virtual void OnCreate()
	{
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public void OnReset()
	{
		Dispose();
	}

	private void Dispose()
	{
		DisappearTime = 0.0;
		StateStep = 0;
		StateComplete = false;
		DetachEntity();
		if (ObjData != null)
		{
			ClassManager.Free(ObjData);
		}
		OnDispose();
	}

	protected virtual void OnDispose()
	{
	}

	protected virtual bool AttachDefaultEntity()
	{
		return false;
	}

	public virtual AliveEntity GetDefaultEntity()
	{
		return null;
	}

	protected virtual void DetachEntity()
	{
	}

	protected WorldEntityCreationData GetDefaultEntityCreationData()
	{
		WorldEntityCreationData result = new WorldEntityCreationData
		{
			guid = WorldId,
			sceneId = ObjData.worldId,
			spawnerId = ObjData.spawnerId,
			position = ObjData.bornPos,
			rotation = ObjData.bornRot,
			scale = ObjData.bornScale,
			worldType = ObjectType,
			overrideAI = ObjData.overrideAI
		};
		TDWorldmap data = TDWorldmapTable.GetData(WorldId, ObjData.worldId);
		result.overrideFSM = data.fsm;
		result.overrideBlueprint = data.blueprint;
		return result;
	}

	public virtual Vector3 GetCurrentPos()
	{
		return ObjData.bornPos;
	}

	protected virtual void SyncStateData(ObjectServerData serverData)
	{
		if (serverData != null)
		{
			SetStep((int)serverData.stateData.step);
			SetWorldBlood((int)serverData.stateData.curHp);
			SetStateComplete(serverData.stateData.complete);
		}
	}

	public virtual void RefreshStateData(ObjectServerData serverData)
	{
	}

	public virtual void SetStep(int step)
	{
		StateStep = step;
	}

	public virtual void SetWorldBlood(int blood)
	{
		WorldBlood = blood;
	}

	public virtual void SetStateComplete(bool complete)
	{
		StateComplete = complete;
	}

	public Entity GetEntity()
	{
		return GetDefaultEntity();
	}
}
