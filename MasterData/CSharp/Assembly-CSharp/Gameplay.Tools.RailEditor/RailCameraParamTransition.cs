using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

public class RailCameraParamTransition
{
	public int behaviorIndex;

	public float remainTime;

	public float maxTime;

	public MyCurve curves;

	public bool over;

	public Action<bool> callback;

	public bool unscaleTime;

	public float oCameraDistance;

	public float tCameraDistance;

	public float oFov;

	public float tFov;

	public Vector3 oFollowOffset;

	public Vector3 tFollowOffset;
}
