using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using UnityEngine;

namespace Azur.Gameplay.Units;

public class WorldUnitCreateData
{
	public int worldmapId;

	public int worldmapTemplateId;

	public int spawnerId;

	public WorldItemServerCreateContext serverCreateContext;

	public int expandId;

	public int dynamicRefreshPosId;

	public Vector3 pos;

	public Quaternion rot;

	public Vector3 scale;

	public int aiId;

	public int blueprintId;

	public int fsmId;

	public bool alwaysShow;

	public string initAction;

	public bool manualGenAoiObjectData;

	public bool isFromServerSync;

	public bool isTaskCreate;

	public bool isTaskCreateAndFadeIn;

	public bool noFadeIn;

	private static Queue<WorldUnitCreateData> s_Queue = new Queue<WorldUnitCreateData>();

	public static WorldUnitCreateData Get()
	{
		if (s_Queue.Count <= 0)
		{
			return new WorldUnitCreateData();
		}
		return s_Queue.Dequeue();
	}

	public void Dispose()
	{
		Reset();
		s_Queue.Enqueue(this);
	}

	private void Reset()
	{
		worldmapId = 0;
		worldmapTemplateId = 0;
		spawnerId = 0;
		serverCreateContext = default;
		expandId = 0;
		dynamicRefreshPosId = 0;
		pos = Vector3.zero;
		rot = Quaternion.identity;
		scale = Vector3.zero;
		aiId = 0;
		blueprintId = 0;
		fsmId = 0;
		initAction = string.Empty;
		manualGenAoiObjectData = false;
		isFromServerSync = false;
		isTaskCreate = false;
		isTaskCreateAndFadeIn = false;
		noFadeIn = false;
	}

	public WorldInstanceCreationData ParseEntityCreateData()
	{
		return new WorldInstanceCreationData
		{
			guid = worldmapId,
			spawnerId = spawnerId,
			pos = pos,
			rot = rot,
			scale = scale,
			aiId = aiId,
			blueprintId = blueprintId,
			fsmId = fsmId,
			initAction = initAction,
			isTaskCreate = isTaskCreate,
			isTaskCreateAndFadeIn = isTaskCreateAndFadeIn,
			noFadeIn = noFadeIn
		};
	}
}
