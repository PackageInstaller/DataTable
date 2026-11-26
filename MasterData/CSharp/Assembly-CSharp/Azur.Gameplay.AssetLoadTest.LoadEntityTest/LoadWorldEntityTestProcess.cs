using System.Diagnostics;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.AssetLoadTest.LoadEntityTest;

public class LoadWorldEntityTestProcess : BaseLoadEntityTestProcess, IWorldInstanceCreatedCallback
{
	private int m_SpawnerID;

	private LoadEntityInfoRecorder m_Recorder;

	private int m_EntityID;

	private Stopwatch m_Stopwatch;

	public static LoadWorldEntityTestProcess GetProcess(int spawnerId, LoadEntityInfoRecorder recorder)
	{
		LoadWorldEntityTestProcess loadWorldEntityTestProcess = ClassManager.Get<LoadWorldEntityTestProcess>();
		loadWorldEntityTestProcess.m_SpawnerID = spawnerId;
		loadWorldEntityTestProcess.m_Recorder = recorder;
		loadWorldEntityTestProcess.Init();
		return loadWorldEntityTestProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnWorldEntityCreateEnd(worldInstance);
	}

	private void OnWorldEntityCreateEnd(IWorldInstance worldInstance)
	{
		WorldEntity worldEntity = worldInstance as WorldEntity;
		m_Stopwatch.Stop();
		m_Recorder.RecordLoadInfo(new LoadEntityTestInfo
		{
			type = "World",
			configId = m_SpawnerID,
			costTime = m_Stopwatch.ElapsedMilliseconds,
			entityId = worldEntity.data.entityId,
			processInfo = m_ProcessInfo
		});
		End();
	}

	private WorldInstanceCreationData GetWorldInstanceCreationData()
	{
		Vector3 position = EntityManager.ControllingEntity.entity.data.GetPosition();
		Quaternion rotation = EntityManager.ControllingEntity.entity.data.GetRotation();
		Vector3 pos = position + rotation * (Vector3.one * 5f);
		Quaternion identity = Quaternion.identity;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_SpawnerID);
		return new WorldInstanceCreationData
		{
			guid = 0,
			worldUnitId = 0uL,
			spawnerId = m_SpawnerID,
			pos = pos,
			rot = identity,
			basicType = data.BasicType,
			objectType = data.ObjectType,
			dynamic = true,
			callback = this
		};
	}
}
