using System;
using UnityEngine;

namespace com.csnap.framework.Vehicle;

[Serializable]
public class AxleInfo
{
	public WheelCollider leftWheel;

	public WheelCollider rightWheel;

	public Transform leftWheelTransform;

	public Transform rightWheelTransform;

	public bool motor;

	public bool steering;
}
