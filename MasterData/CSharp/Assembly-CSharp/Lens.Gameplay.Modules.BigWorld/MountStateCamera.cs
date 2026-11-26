using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MountStateCamera
{
	public string name;

	public EFsmStateType stateType;

	public Vector3 CameraDamping;

	public bool disableRotateX;

	public float RotateX;

	public bool disableRotateY;

	public float RotateY;

	public float Dis;

	public Vector3 Offset;

	public float time;

	public AnimationCurve Curve;

	public MyCurve myCurve;

	public bool disable;

	public float VerticalAxisMinValue = -70f;

	public float VerticalAxisMaxValue = 70f;

	public float m_MinDistance = 1f;

	public float m_MaxDistance = 3.5f;
}
