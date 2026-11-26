using UnityEngine;

namespace Gameplay.Tools.RailEditor;

public class RailTrackCameraConfigTransition : RailCameraParamTransition
{
	public Vector3 oPathOffset;

	public Vector3 tPathOffset;

	public Vector3 oTrackDamping;

	public Vector3 tTrackDamping;

	public Vector3 oTrackObjectOffset;

	public Vector3 tTrackObjectOffset;

	public float oAimHorizontalDamping;

	public float tAimHorizontalDamping;

	public float oAimVerticalDamping;

	public float tAimVerticalDamping;

	public Vector2 oAimScreen;

	public Vector2 tAimScreen;

	public Vector2 oDeadZone;

	public Vector2 tDeadZone;

	public Vector2 oSoftZone;

	public Vector2 tSoftZone;

	public Vector2 oBias;

	public Vector2 tBias;
}
