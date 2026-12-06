using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class KissingRig : MonoBehaviour
{
	[Serializable]
	public class Partner
	{
		public FullBodyBipedIK ik;

		public Transform mouth;

		public Transform mouthTarget;

		public Transform touchTargetLeftHand;

		public Transform touchTargetRightHand;

		public float bodyWeightHorizontal = 0.4f;

		public float bodyWeightVertical = 1f;

		public float neckRotationWeight = 0.3f;

		public float headTiltAngle = 10f;

		public Vector3 headTiltAxis;

		private Quaternion neckRotation;

		private Transform neck => ik.solver.spineMapping.spineBones[ik.solver.spineMapping.spineBones.Length - 1];

		public void DIJEBFFMCGA()
		{
			ik.enabled = false;
		}

		private void GLDNJCHHNPP(FullBodyBipedEffector EFOLGKFBGPC, Transform IEELGIJIDAL, Vector3 AIKBEILBMJH, float HKBKMKOIBMD)
		{
			Vector3 vector = ik.solver.MFLOGMKLINF(EFOLGKFBGPC).bone.position - IEELGIJIDAL.position;
			ik.solver.MFLOGMKLINF(EFOLGKFBGPC).position = Vector3.Lerp(ik.solver.MFLOGMKLINF(EFOLGKFBGPC).bone.position, AIKBEILBMJH + vector, HKBKMKOIBMD);
		}

		public void Update(float HKBKMKOIBMD)
		{
			ik.solver.leftShoulderEffector.positionWeight = HKBKMKOIBMD;
			ik.solver.rightShoulderEffector.positionWeight = HKBKMKOIBMD;
			ik.solver.leftHandEffector.positionWeight = HKBKMKOIBMD;
			ik.solver.rightHandEffector.positionWeight = HKBKMKOIBMD;
			ik.solver.leftHandEffector.rotationWeight = HKBKMKOIBMD;
			ik.solver.rightHandEffector.rotationWeight = HKBKMKOIBMD;
			ik.solver.bodyEffector.positionWeight = HKBKMKOIBMD;
			GLDNJCHHNPP(FullBodyBipedEffector.LeftShoulder, mouth, mouthTarget.position, HKBKMKOIBMD);
			GLDNJCHHNPP(FullBodyBipedEffector.RightShoulder, mouth, mouthTarget.position, HKBKMKOIBMD);
			GLDNJCHHNPP(FullBodyBipedEffector.Body, mouth, mouthTarget.position, HKBKMKOIBMD);
			ik.solver.bodyEffector.position = Vector3.Lerp(new Vector3(ik.solver.bodyEffector.position.x, ik.solver.bodyEffector.bone.position.y, ik.solver.bodyEffector.position.z), ik.solver.bodyEffector.position, bodyWeightVertical * HKBKMKOIBMD);
			ik.solver.bodyEffector.position = Vector3.Lerp(new Vector3(ik.solver.bodyEffector.bone.position.x, ik.solver.bodyEffector.position.y, ik.solver.bodyEffector.bone.position.z), ik.solver.bodyEffector.position, bodyWeightHorizontal * HKBKMKOIBMD);
			ik.solver.leftHandEffector.position = touchTargetLeftHand.position;
			ik.solver.rightHandEffector.position = touchTargetRightHand.position;
			ik.solver.leftHandEffector.rotation = touchTargetLeftHand.rotation;
			ik.solver.rightHandEffector.rotation = touchTargetRightHand.rotation;
			neckRotation = neck.rotation;
			ik.solver.Update();
			neck.rotation = Quaternion.Slerp(neck.rotation, neckRotation, neckRotationWeight * HKBKMKOIBMD);
			ik.references.head.localRotation = Quaternion.AngleAxis(headTiltAngle * HKBKMKOIBMD, headTiltAxis) * ik.references.head.localRotation;
		}
	}

	public Partner partner1;

	public Partner partner2;

	public float weight;

	public int iterations = 3;

	private void Start()
	{
		partner1.DIJEBFFMCGA();
		partner2.DIJEBFFMCGA();
	}

	private void LateUpdate()
	{
		for (int i = 0; i < iterations; i++)
		{
			partner1.Update(weight);
			partner2.Update(weight);
		}
	}
}
