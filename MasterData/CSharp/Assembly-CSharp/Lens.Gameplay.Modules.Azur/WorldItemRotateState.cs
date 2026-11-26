using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemRotateState
{
	public string stateName;

	public EWorldItemRotationType rotateType;

	public float speed;

	public Vector3 rotateAxis = Vector3.up;

	public float rotateAngle;

	public float rotateTime;
}
