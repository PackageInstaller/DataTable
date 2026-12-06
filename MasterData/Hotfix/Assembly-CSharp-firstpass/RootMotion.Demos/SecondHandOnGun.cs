using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class SecondHandOnGun : MonoBehaviour
{
	public AimIK aim;

	public LimbIK leftArmIK;

	public Transform leftHand;

	public Transform rightHand;

	public Vector3 leftHandPositionOffset;

	public Vector3 leftHandRotationOffset;

	private Vector3 LFCBNGOKKCC;

	private Quaternion KOLKLGMNDPM;

	private void Start()
	{
		aim.enabled = false;
		leftArmIK.enabled = false;
	}

	private void LateUpdate()
	{
		LFCBNGOKKCC = rightHand.InverseTransformPoint(leftHand.position);
		KOLKLGMNDPM = Quaternion.Inverse(rightHand.rotation) * leftHand.rotation;
		aim.solver.Update();
		leftArmIK.solver.IKPosition = rightHand.TransformPoint(LFCBNGOKKCC + leftHandPositionOffset);
		leftArmIK.solver.IKRotation = rightHand.rotation * Quaternion.Euler(leftHandRotationOffset) * KOLKLGMNDPM;
		leftArmIK.solver.Update();
	}
}
