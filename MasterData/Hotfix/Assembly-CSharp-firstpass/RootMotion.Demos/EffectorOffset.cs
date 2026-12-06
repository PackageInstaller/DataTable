using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class EffectorOffset : OffsetModifier
{
	[Range(0f, 1f)]
	public float handsMaintainRelativePositionWeight;

	public Vector3 bodyOffset;

	public Vector3 leftShoulderOffset;

	public Vector3 rightShoulderOffset;

	public Vector3 leftThighOffset;

	public Vector3 rightThighOffset;

	public Vector3 leftHandOffset;

	public Vector3 rightHandOffset;

	public Vector3 leftFootOffset;

	public Vector3 rightFootOffset;

	protected override void KHGICOIJGPG()
	{
		ik.solver.leftHandEffector.maintainRelativePositionWeight = handsMaintainRelativePositionWeight;
		ik.solver.rightHandEffector.maintainRelativePositionWeight = handsMaintainRelativePositionWeight;
		ik.solver.bodyEffector.positionOffset += transform.rotation * bodyOffset * weight;
		ik.solver.leftShoulderEffector.positionOffset += transform.rotation * leftShoulderOffset * weight;
		ik.solver.rightShoulderEffector.positionOffset += transform.rotation * rightShoulderOffset * weight;
		ik.solver.leftThighEffector.positionOffset += transform.rotation * leftThighOffset * weight;
		ik.solver.rightThighEffector.positionOffset += transform.rotation * rightThighOffset * weight;
		ik.solver.leftHandEffector.positionOffset += transform.rotation * leftHandOffset * weight;
		ik.solver.rightHandEffector.positionOffset += transform.rotation * rightHandOffset * weight;
		ik.solver.leftFootEffector.positionOffset += transform.rotation * leftFootOffset * weight;
		ik.solver.rightFootEffector.positionOffset += transform.rotation * rightFootOffset * weight;
	}
}
