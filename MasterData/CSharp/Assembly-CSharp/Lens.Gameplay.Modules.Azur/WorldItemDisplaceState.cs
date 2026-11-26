using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemDisplaceState
{
	public string stateName;

	public EWorldItemDisplaceType displaceType;

	public EWorldItemDisplaceSpeedType speedType;

	public EWorldItemDisplaceTargetType targetType;

	public float speed;

	public Vector3 moveAxis = Vector3.up;

	public float moveDistance;

	public Vector3 targetPosition;
}
