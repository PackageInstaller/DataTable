using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraChangeData
{
	public int behaviorIndex;

	public float origionIntData;

	public float targetIntData;

	public Vector3 origionV3Data;

	public Vector3 targetV3Data;

	public float remainTime;

	public float maxTime;

	public MyCurve curves;

	public bool over;

	public Action<bool> callback;

	public bool unscaleTime;
}
