using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public struct StarCalibrationData
{
	public float showTime;

	public Vector3 showRotation;

	public float unshowTime;

	public Vector3 unshowRotation;

	public bool useFixRotation;

	public float height;

	public float scale;
}
