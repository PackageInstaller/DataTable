using System;
using UnityEngine;

namespace RootMotion;

[Serializable]
public class BipedLimbOrientations
{
	[Serializable]
	public class LimbOrientation
	{
		public Vector3 upperBoneForwardAxis;

		public Vector3 lowerBoneForwardAxis;

		public Vector3 lastBoneLeftAxis;

		public LimbOrientation(Vector3 KFDCKINDCFI, Vector3 BNCLPAMLINC, Vector3 ADIGBAFDCPG)
		{
			upperBoneForwardAxis = KFDCKINDCFI;
			lowerBoneForwardAxis = BNCLPAMLINC;
			lastBoneLeftAxis = ADIGBAFDCPG;
		}
	}

	public LimbOrientation leftArm;

	public LimbOrientation rightArm;

	public LimbOrientation leftLeg;

	public LimbOrientation rightLeg;

	public static BipedLimbOrientations UMA => new BipedLimbOrientations(new LimbOrientation(Vector3.forward, Vector3.forward, Vector3.forward), new LimbOrientation(Vector3.forward, Vector3.forward, Vector3.back), new LimbOrientation(Vector3.forward, Vector3.forward, Vector3.down), new LimbOrientation(Vector3.forward, Vector3.forward, Vector3.down));

	public static BipedLimbOrientations MaxBiped => new BipedLimbOrientations(new LimbOrientation(Vector3.down, Vector3.down, Vector3.down), new LimbOrientation(Vector3.down, Vector3.down, Vector3.up), new LimbOrientation(Vector3.up, Vector3.up, Vector3.back), new LimbOrientation(Vector3.up, Vector3.up, Vector3.back));

	public BipedLimbOrientations(LimbOrientation LGIFAKGFLMJ, LimbOrientation OIGDLPJBBFJ, LimbOrientation EKNHIBBBLFD, LimbOrientation AFGDONHHHJA)
	{
		leftArm = LGIFAKGFLMJ;
		rightArm = OIGDLPJBBFJ;
		leftLeg = EKNHIBBBLFD;
		rightLeg = AFGDONHHHJA;
	}
}
