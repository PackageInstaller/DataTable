using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class VRIKCalibrationBasic : MonoBehaviour
{
	[Tooltip("The VRIK component.")]
	public VRIK ik;

	[Header("Head")]
	[Tooltip("HMD.")]
	public Transform centerEyeAnchor;

	[Tooltip("Position offset of the camera from the head bone (root space).")]
	public Vector3 headAnchorPositionOffset;

	[Tooltip("Rotation offset of the camera from the head bone (root space).")]
	public Vector3 headAnchorRotationOffset;

	[Header("Hands")]
	[Tooltip("Left Hand Controller")]
	public Transform leftHandAnchor;

	[Tooltip("Right Hand Controller")]
	public Transform rightHandAnchor;

	[Tooltip("Position offset of the hand controller from the hand bone (controller space).")]
	public Vector3 handAnchorPositionOffset;

	[Tooltip("Rotation offset of the hand controller from the hand bone (controller space).")]
	public Vector3 handAnchorRotationOffset;

	[Tooltip("Multiplies the scale of the root.")]
	[Header("Scale")]
	public float scaleMlp = 1f;

	[Header("Data stored by Calibration")]
	public AFCKNNOMMCC.CalibrationData data = new AFCKNNOMMCC.CalibrationData();

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.C))
		{
			data = AFCKNNOMMCC.HDKALPGDDFK(ik, centerEyeAnchor, leftHandAnchor, rightHandAnchor, headAnchorPositionOffset, headAnchorRotationOffset, handAnchorPositionOffset, handAnchorRotationOffset, scaleMlp);
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			if (data.scale == 0f)
			{
				Debug.LogError("No Calibration Data to calibrate to, please calibrate with 'C' first.");
			}
			else
			{
				AFCKNNOMMCC.HDKALPGDDFK(ik, data, centerEyeAnchor, null, leftHandAnchor, rightHandAnchor);
			}
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			if (data.scale == 0f)
			{
				Debug.LogError("Avatar needs to be calibrated before RecalibrateScale is called.");
			}
			AFCKNNOMMCC.LIMEECJNNDC(ik, data, scaleMlp);
		}
	}
}
