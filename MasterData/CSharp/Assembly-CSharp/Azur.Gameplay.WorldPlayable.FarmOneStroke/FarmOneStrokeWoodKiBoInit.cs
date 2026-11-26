using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public struct FarmOneStrokeWoodKiBoInit
{
	public int petConfigId;

	public Vector3 spawnLocalOffset;

	public int spawnRotationY;

	public Func<Transform> getSpawnAnchor;

	public Func<Vector3> getTargetWorldPos;

	public Func<EntityHandle> getTargetEntity;

	public Action<GameObject> onFinalSkillStarted;
}
