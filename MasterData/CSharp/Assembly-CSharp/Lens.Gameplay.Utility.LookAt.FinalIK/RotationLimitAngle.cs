using UnityEngine;

namespace Lens.Gameplay.Utility.LookAt.FinalIK;

[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
[AddComponentMenu("Scripts/Lens.Gameplay.Battle.View.LookAt.FinalIK/Rotation Limits/Rotation Limit Angle")]
public class RotationLimitAngle : RotationLimit
{
	[Range(0f, 180f)]
	public float limit = 45f;

	[Range(0f, 180f)]
	public float twistLimit = 180f;

	[ContextMenu("User Manual")]
	private void OpenUserManual()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/page14.html");
	}

	[ContextMenu("Scrpt Reference")]
	private void OpenScriptReference()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_angle.html");
	}

	[ContextMenu("Support Group")]
	private void SupportGroup()
	{
		Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
	}

	[ContextMenu("Asset Store Thread")]
	private void ASThread()
	{
		Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
	}

	protected override Quaternion LimitRotation(Quaternion rotation)
	{
		return RotationLimit.LimitTwist(LimitSwing(rotation), axis, secondaryAxis, twistLimit);
	}

	private Quaternion LimitSwing(Quaternion rotation)
	{
		if (axis == Vector3.zero)
		{
			return rotation;
		}
		if (rotation == Quaternion.identity)
		{
			return rotation;
		}
		if (limit >= 180f)
		{
			return rotation;
		}
		Vector3 vector = rotation * axis;
		Quaternion to = Quaternion.FromToRotation(axis, vector);
		Quaternion quaternion = Quaternion.RotateTowards(Quaternion.identity, to, limit);
		return Quaternion.FromToRotation(vector, quaternion * axis) * rotation;
	}
}
