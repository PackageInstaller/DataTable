using System;
using RootMotion.FinalIK;
using UnityEngine;

public static class AFCKNNOMMCC
{
	[Serializable]
	public class Settings
	{
		[Tooltip("Multiplies character scale")]
		public float scaleMlp = 1f;

		[Tooltip("Local axis of the HMD facing forward.")]
		public Vector3 headTrackerForward = Vector3.forward;

		[Tooltip("Local axis of the HMD facing up.")]
		public Vector3 headTrackerUp = Vector3.up;

		[Tooltip("Local axis of the hand trackers pointing from the wrist towards the palm.")]
		public Vector3 handTrackerForward = Vector3.forward;

		[Tooltip("Local axis of the hand trackers pointing in the direction of the surface normal of the back of the hand.")]
		public Vector3 handTrackerUp = Vector3.up;

		[Tooltip("Local axis of the foot trackers towards the player's forward direction.")]
		public Vector3 footTrackerForward = Vector3.forward;

		[Tooltip("Local axis of the foot tracker towards the up direction.")]
		public Vector3 footTrackerUp = Vector3.up;

		[Space(10f)]
		[Tooltip("Offset of the head bone from the HMD in (headTrackerForward, headTrackerUp) space relative to the head tracker.")]
		public Vector3 headOffset;

		[Tooltip("Offset of the hand bones from the hand trackers in (handTrackerForward, handTrackerUp) space relative to the hand trackers.")]
		public Vector3 handOffset;

		[Tooltip("Forward offset of the foot bones from the foot trackers.")]
		public float footForwardOffset;

		[Tooltip("Inward offset of the foot bones from the foot trackers.")]
		public float footInwardOffset;

		[Tooltip("Used for adjusting foot heading relative to the foot trackers.")]
		[Range(-180f, 180f)]
		public float footHeadingOffset;

		[Range(0f, 1f)]
		public float pelvisPositionWeight = 1f;

		[Range(0f, 1f)]
		public float pelvisRotationWeight = 1f;
	}

	[Serializable]
	public class CalibrationData
	{
		[Serializable]
		public class Target
		{
			public bool used;

			public Vector3 localPosition;

			public Quaternion localRotation;

			public Target(Transform GIANBBJADPH)
			{
				used = GIANBBJADPH != null;
				if (used)
				{
					localPosition = GIANBBJADPH.localPosition;
					localRotation = GIANBBJADPH.localRotation;
				}
			}

			public void CKPHOONFIAB(Transform GIANBBJADPH)
			{
				if (used)
				{
					GIANBBJADPH.localPosition = localPosition;
					GIANBBJADPH.localRotation = localRotation;
				}
			}
		}

		public float scale;

		public Target head;

		public Target leftHand;

		public Target rightHand;

		public Target pelvis;

		public Target leftFoot;

		public Target rightFoot;

		public Target leftLegGoal;

		public Target rightLegGoal;

		public Vector3 pelvisTargetRight;

		public float pelvisPositionWeight;

		public float pelvisRotationWeight;

		public CalibrationData()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	public static Vector3 LDKLBNEODAE(Transform MFCBCEADHPJ, Transform DGHMANCBANL)
	{
		if (MFCBCEADHPJ.childCount == 0)
		{
			Debug.LogWarning("Hand " + MFCBCEADHPJ.name + " does not have any fingers, VRIK can not guess the hand bone's orientation. Please assign 'Wrist To Palm Axis' and 'Palm To Thumb Axis' manually for both arms in VRIK settings.", MFCBCEADHPJ);
			return Vector3.zero;
		}
		float num = float.PositiveInfinity;
		int index = 0;
		for (int i = 0; i < MFCBCEADHPJ.childCount; i++)
		{
			float num2 = Vector3.SqrMagnitude(MFCBCEADHPJ.GetChild(i).position - MFCBCEADHPJ.position);
			if (num2 < num)
			{
				num = num2;
				index = i;
			}
		}
		Vector3 vector = Vector3.Cross(Vector3.Cross(MFCBCEADHPJ.position - DGHMANCBANL.position, MFCBCEADHPJ.GetChild(index).position - MFCBCEADHPJ.position), MFCBCEADHPJ.position - DGHMANCBANL.position);
		Vector3 vector2 = GKNJDNFJFOM.DABFGEAIMIC(GKNJDNFJFOM.FFGAMBKKKMK(MFCBCEADHPJ, vector));
		if (Vector3.Dot(vector, MFCBCEADHPJ.rotation * vector2) < 0f)
		{
			vector2 = -vector2;
		}
		return vector2;
	}

	private static void MCLGIEJHCFC(VRIK PLCPKFDFEGJ, float BICEJPGHFIF = 1f)
	{
		float num = (PLCPKFDFEGJ.solver.spine.headTarget.position.y - PLCPKFDFEGJ.references.root.position.y) / (PLCPKFDFEGJ.references.head.position.y - PLCPKFDFEGJ.references.root.position.y);
		PLCPKFDFEGJ.references.root.localScale *= num * BICEJPGHFIF;
	}

	public static void HDKALPGDDFK(VRIK PLCPKFDFEGJ, CalibrationData DMLAAAJAFLL, Transform IACGPKLOLAI, Transform DGMJBDHLFIN = null, Transform DILODICJJNB = null, Transform PPOKBHOJADP = null, Transform DEAFICHOCDD = null, Transform MGCAEIEKENA = null)
	{
		if (!PLCPKFDFEGJ.solver.initiated)
		{
			Debug.LogError("Can not calibrate before VRIK has initiated.");
			return;
		}
		if (IACGPKLOLAI == null)
		{
			Debug.LogError("Can not calibrate VRIK without the head tracker.");
			return;
		}
		PLCPKFDFEGJ.solver.KGADBPEOJDC();
		Transform transform = ((PLCPKFDFEGJ.solver.spine.headTarget == null) ? new GameObject("Head Target").transform : PLCPKFDFEGJ.solver.spine.headTarget);
		transform.parent = IACGPKLOLAI;
		DMLAAAJAFLL.head.CKPHOONFIAB(transform);
		PLCPKFDFEGJ.solver.spine.headTarget = transform;
		PLCPKFDFEGJ.references.root.localScale = DMLAAAJAFLL.scale * Vector3.one;
		if (DGMJBDHLFIN != null && DMLAAAJAFLL.pelvis != null)
		{
			Transform transform2 = ((PLCPKFDFEGJ.solver.spine.pelvisTarget == null) ? new GameObject("Pelvis Target").transform : PLCPKFDFEGJ.solver.spine.pelvisTarget);
			transform2.parent = DGMJBDHLFIN;
			DMLAAAJAFLL.pelvis.CKPHOONFIAB(transform2);
			PLCPKFDFEGJ.solver.spine.pelvisTarget = transform2;
			PLCPKFDFEGJ.solver.spine.pelvisPositionWeight = DMLAAAJAFLL.pelvisPositionWeight;
			PLCPKFDFEGJ.solver.spine.pelvisRotationWeight = DMLAAAJAFLL.pelvisRotationWeight;
			PLCPKFDFEGJ.solver.plantFeet = false;
			PLCPKFDFEGJ.solver.spine.maxRootAngle = 180f;
		}
		else if (DEAFICHOCDD != null && MGCAEIEKENA != null)
		{
			PLCPKFDFEGJ.solver.spine.maxRootAngle = 0f;
		}
		if (DILODICJJNB != null)
		{
			Transform transform3 = ((PLCPKFDFEGJ.solver.leftArm.target == null) ? new GameObject("Left Hand Target").transform : PLCPKFDFEGJ.solver.leftArm.target);
			transform3.parent = DILODICJJNB;
			DMLAAAJAFLL.leftHand.CKPHOONFIAB(transform3);
			PLCPKFDFEGJ.solver.leftArm.target = transform3;
			PLCPKFDFEGJ.solver.leftArm.positionWeight = 1f;
			PLCPKFDFEGJ.solver.leftArm.rotationWeight = 1f;
		}
		else
		{
			PLCPKFDFEGJ.solver.leftArm.positionWeight = 0f;
			PLCPKFDFEGJ.solver.leftArm.rotationWeight = 0f;
		}
		if (PPOKBHOJADP != null)
		{
			Transform transform4 = ((PLCPKFDFEGJ.solver.rightArm.target == null) ? new GameObject("Right Hand Target").transform : PLCPKFDFEGJ.solver.rightArm.target);
			transform4.parent = PPOKBHOJADP;
			DMLAAAJAFLL.rightHand.CKPHOONFIAB(transform4);
			PLCPKFDFEGJ.solver.rightArm.target = transform4;
			PLCPKFDFEGJ.solver.rightArm.positionWeight = 1f;
			PLCPKFDFEGJ.solver.rightArm.rotationWeight = 1f;
		}
		else
		{
			PLCPKFDFEGJ.solver.rightArm.positionWeight = 0f;
			PLCPKFDFEGJ.solver.rightArm.rotationWeight = 0f;
		}
		if (DEAFICHOCDD != null)
		{
			NIOGMDDAEBM(DMLAAAJAFLL, DEAFICHOCDD, PLCPKFDFEGJ.solver.leftLeg, (PLCPKFDFEGJ.references.leftToes != null) ? PLCPKFDFEGJ.references.leftToes : PLCPKFDFEGJ.references.leftFoot, PLCPKFDFEGJ.references.root.forward, OCIDBBHAIGP: true);
		}
		if (MGCAEIEKENA != null)
		{
			NIOGMDDAEBM(DMLAAAJAFLL, MGCAEIEKENA, PLCPKFDFEGJ.solver.rightLeg, (PLCPKFDFEGJ.references.rightToes != null) ? PLCPKFDFEGJ.references.rightToes : PLCPKFDFEGJ.references.rightFoot, PLCPKFDFEGJ.references.root.forward, OCIDBBHAIGP: false);
		}
		bool num = DGMJBDHLFIN != null || (DEAFICHOCDD != null && MGCAEIEKENA != null);
		VRIKRootController vRIKRootController = PLCPKFDFEGJ.references.root.GetComponent<VRIKRootController>();
		if (num)
		{
			if (vRIKRootController == null)
			{
				vRIKRootController = PLCPKFDFEGJ.references.root.gameObject.AddComponent<VRIKRootController>();
			}
			vRIKRootController.HDKALPGDDFK(DMLAAAJAFLL);
		}
		else if (vRIKRootController != null)
		{
			UnityEngine.Object.Destroy(vRIKRootController);
		}
		PLCPKFDFEGJ.solver.spine.minHeadHeight = 0f;
		PLCPKFDFEGJ.solver.locomotion.weight = ((DGMJBDHLFIN == null && DEAFICHOCDD == null && MGCAEIEKENA == null) ? 1f : 0f);
	}

	private static void LKGJMIJJBFG(Transform MFCBCEADHPJ, Transform DGHMANCBANL, Transform IEELGIJIDAL, Transform BFJLIJLCNDM, Vector3 FKGGEELLLPL, Vector3 CFAMCHLGEMI, bool OCIDBBHAIGP)
	{
		if (OCIDBBHAIGP)
		{
			FKGGEELLLPL.x = 0f - FKGGEELLLPL.x;
			CFAMCHLGEMI.y = 0f - CFAMCHLGEMI.y;
			CFAMCHLGEMI.z = 0f - CFAMCHLGEMI.z;
		}
		Vector3 forward = FHKCNGNCAOK(MFCBCEADHPJ, DGHMANCBANL);
		Vector3 upwards = LDKLBNEODAE(MFCBCEADHPJ, DGHMANCBANL);
		Quaternion quaternion = Quaternion.LookRotation(forward, upwards);
		Vector3 vector = MFCBCEADHPJ.position + MFCBCEADHPJ.rotation * quaternion * FKGGEELLLPL;
		Quaternion quaternion2 = Quaternion.Inverse(MFCBCEADHPJ.rotation * quaternion * Quaternion.Euler(CFAMCHLGEMI));
		IEELGIJIDAL.parent = BFJLIJLCNDM;
		IEELGIJIDAL.localPosition = quaternion2 * (MFCBCEADHPJ.position - vector);
		IEELGIJIDAL.localRotation = quaternion2 * MFCBCEADHPJ.rotation;
	}

	public static CalibrationData HDKALPGDDFK(VRIK PLCPKFDFEGJ, Settings JLGHAFBMMJN, Transform IACGPKLOLAI, Transform DGMJBDHLFIN = null, Transform DILODICJJNB = null, Transform PPOKBHOJADP = null, Transform DEAFICHOCDD = null, Transform MGCAEIEKENA = null)
	{
		if (!PLCPKFDFEGJ.solver.initiated)
		{
			Debug.LogError("Can not calibrate before VRIK has initiated.");
			return null;
		}
		if (IACGPKLOLAI == null)
		{
			Debug.LogError("Can not calibrate VRIK without the head tracker.");
			return null;
		}
		CalibrationData calibrationData = new CalibrationData();
		PLCPKFDFEGJ.solver.KGADBPEOJDC();
		Vector3 position = IACGPKLOLAI.position + IACGPKLOLAI.rotation * Quaternion.LookRotation(JLGHAFBMMJN.headTrackerForward, JLGHAFBMMJN.headTrackerUp) * JLGHAFBMMJN.headOffset;
		PLCPKFDFEGJ.references.root.position = new Vector3(position.x, PLCPKFDFEGJ.references.root.position.y, position.z);
		Vector3 forward = IACGPKLOLAI.rotation * JLGHAFBMMJN.headTrackerForward;
		forward.y = 0f;
		PLCPKFDFEGJ.references.root.rotation = Quaternion.LookRotation(forward);
		Transform transform = ((PLCPKFDFEGJ.solver.spine.headTarget == null) ? new GameObject("Head Target").transform : PLCPKFDFEGJ.solver.spine.headTarget);
		transform.position = position;
		transform.rotation = PLCPKFDFEGJ.references.head.rotation;
		transform.parent = IACGPKLOLAI;
		PLCPKFDFEGJ.solver.spine.headTarget = transform;
		float num = (transform.position.y - PLCPKFDFEGJ.references.root.position.y) / (PLCPKFDFEGJ.references.head.position.y - PLCPKFDFEGJ.references.root.position.y);
		PLCPKFDFEGJ.references.root.localScale *= num * JLGHAFBMMJN.scaleMlp;
		if (DGMJBDHLFIN != null)
		{
			Transform transform2 = ((PLCPKFDFEGJ.solver.spine.pelvisTarget == null) ? new GameObject("Pelvis Target").transform : PLCPKFDFEGJ.solver.spine.pelvisTarget);
			transform2.position = PLCPKFDFEGJ.references.pelvis.position;
			transform2.rotation = PLCPKFDFEGJ.references.pelvis.rotation;
			transform2.parent = DGMJBDHLFIN;
			PLCPKFDFEGJ.solver.spine.pelvisTarget = transform2;
			PLCPKFDFEGJ.solver.spine.pelvisPositionWeight = JLGHAFBMMJN.pelvisPositionWeight;
			PLCPKFDFEGJ.solver.spine.pelvisRotationWeight = JLGHAFBMMJN.pelvisRotationWeight;
			PLCPKFDFEGJ.solver.plantFeet = false;
			PLCPKFDFEGJ.solver.spine.maxRootAngle = 180f;
		}
		else if (DEAFICHOCDD != null && MGCAEIEKENA != null)
		{
			PLCPKFDFEGJ.solver.spine.maxRootAngle = 0f;
		}
		if (DILODICJJNB != null)
		{
			Transform transform3 = ((PLCPKFDFEGJ.solver.leftArm.target == null) ? new GameObject("Left Hand Target").transform : PLCPKFDFEGJ.solver.leftArm.target);
			transform3.position = DILODICJJNB.position + DILODICJJNB.rotation * Quaternion.LookRotation(JLGHAFBMMJN.handTrackerForward, JLGHAFBMMJN.handTrackerUp) * JLGHAFBMMJN.handOffset;
			transform3.rotation = KHMMPHLJJLJ.GJMEKHOCBAB(GFIEDLIHHOG: Vector3.Cross(PLCPKFDFEGJ.solver.leftArm.wristToPalmAxis, PLCPKFDFEGJ.solver.leftArm.palmToThumbAxis), AELNFPKJPCK: DILODICJJNB.rotation * Quaternion.LookRotation(JLGHAFBMMJN.handTrackerForward, JLGHAFBMMJN.handTrackerUp), EGCIBCKKBDL: JLGHAFBMMJN.handTrackerForward, ONFLJLPDFKB: JLGHAFBMMJN.handTrackerUp, BHFMJHEGCJC: PLCPKFDFEGJ.solver.leftArm.wristToPalmAxis);
			transform3.parent = DILODICJJNB;
			PLCPKFDFEGJ.solver.leftArm.target = transform3;
			PLCPKFDFEGJ.solver.leftArm.positionWeight = 1f;
			PLCPKFDFEGJ.solver.leftArm.rotationWeight = 1f;
		}
		else
		{
			PLCPKFDFEGJ.solver.leftArm.positionWeight = 0f;
			PLCPKFDFEGJ.solver.leftArm.rotationWeight = 0f;
		}
		if (PPOKBHOJADP != null)
		{
			Transform transform4 = ((PLCPKFDFEGJ.solver.rightArm.target == null) ? new GameObject("Right Hand Target").transform : PLCPKFDFEGJ.solver.rightArm.target);
			transform4.position = PPOKBHOJADP.position + PPOKBHOJADP.rotation * Quaternion.LookRotation(JLGHAFBMMJN.handTrackerForward, JLGHAFBMMJN.handTrackerUp) * JLGHAFBMMJN.handOffset;
			transform4.rotation = KHMMPHLJJLJ.GJMEKHOCBAB(GFIEDLIHHOG: -Vector3.Cross(PLCPKFDFEGJ.solver.rightArm.wristToPalmAxis, PLCPKFDFEGJ.solver.rightArm.palmToThumbAxis), AELNFPKJPCK: PPOKBHOJADP.rotation * Quaternion.LookRotation(JLGHAFBMMJN.handTrackerForward, JLGHAFBMMJN.handTrackerUp), EGCIBCKKBDL: JLGHAFBMMJN.handTrackerForward, ONFLJLPDFKB: JLGHAFBMMJN.handTrackerUp, BHFMJHEGCJC: PLCPKFDFEGJ.solver.rightArm.wristToPalmAxis);
			transform4.parent = PPOKBHOJADP;
			PLCPKFDFEGJ.solver.rightArm.target = transform4;
			PLCPKFDFEGJ.solver.rightArm.positionWeight = 1f;
			PLCPKFDFEGJ.solver.rightArm.rotationWeight = 1f;
		}
		else
		{
			PLCPKFDFEGJ.solver.rightArm.positionWeight = 0f;
			PLCPKFDFEGJ.solver.rightArm.rotationWeight = 0f;
		}
		if (DEAFICHOCDD != null)
		{
			NIOGMDDAEBM(JLGHAFBMMJN, DEAFICHOCDD, PLCPKFDFEGJ.solver.leftLeg, (PLCPKFDFEGJ.references.leftToes != null) ? PLCPKFDFEGJ.references.leftToes : PLCPKFDFEGJ.references.leftFoot, PLCPKFDFEGJ.references.root.forward, OCIDBBHAIGP: true);
		}
		if (MGCAEIEKENA != null)
		{
			NIOGMDDAEBM(JLGHAFBMMJN, MGCAEIEKENA, PLCPKFDFEGJ.solver.rightLeg, (PLCPKFDFEGJ.references.rightToes != null) ? PLCPKFDFEGJ.references.rightToes : PLCPKFDFEGJ.references.rightFoot, PLCPKFDFEGJ.references.root.forward, OCIDBBHAIGP: false);
		}
		bool num2 = DGMJBDHLFIN != null || (DEAFICHOCDD != null && MGCAEIEKENA != null);
		VRIKRootController vRIKRootController = PLCPKFDFEGJ.references.root.GetComponent<VRIKRootController>();
		if (num2)
		{
			if (vRIKRootController == null)
			{
				vRIKRootController = PLCPKFDFEGJ.references.root.gameObject.AddComponent<VRIKRootController>();
			}
			vRIKRootController.HDKALPGDDFK();
		}
		else if (vRIKRootController != null)
		{
			UnityEngine.Object.Destroy(vRIKRootController);
		}
		PLCPKFDFEGJ.solver.spine.minHeadHeight = 0f;
		PLCPKFDFEGJ.solver.locomotion.weight = ((DGMJBDHLFIN == null && DEAFICHOCDD == null && MGCAEIEKENA == null) ? 1f : 0f);
		calibrationData.scale = PLCPKFDFEGJ.references.root.localScale.y;
		calibrationData.head = new CalibrationData.Target(PLCPKFDFEGJ.solver.spine.headTarget);
		calibrationData.pelvis = new CalibrationData.Target(PLCPKFDFEGJ.solver.spine.pelvisTarget);
		calibrationData.leftHand = new CalibrationData.Target(PLCPKFDFEGJ.solver.leftArm.target);
		calibrationData.rightHand = new CalibrationData.Target(PLCPKFDFEGJ.solver.rightArm.target);
		calibrationData.leftFoot = new CalibrationData.Target(PLCPKFDFEGJ.solver.leftLeg.target);
		calibrationData.rightFoot = new CalibrationData.Target(PLCPKFDFEGJ.solver.rightLeg.target);
		calibrationData.leftLegGoal = new CalibrationData.Target(PLCPKFDFEGJ.solver.leftLeg.bendGoal);
		calibrationData.rightLegGoal = new CalibrationData.Target(PLCPKFDFEGJ.solver.rightLeg.bendGoal);
		calibrationData.pelvisTargetRight = ((vRIKRootController != null) ? vRIKRootController.MILIADLCHGF : Vector3.zero);
		calibrationData.pelvisPositionWeight = PLCPKFDFEGJ.solver.spine.pelvisPositionWeight;
		calibrationData.pelvisRotationWeight = PLCPKFDFEGJ.solver.spine.pelvisRotationWeight;
		return calibrationData;
	}

	public static void LIMEECJNNDC(VRIK PLCPKFDFEGJ, CalibrationData DMLAAAJAFLL, Settings JLGHAFBMMJN)
	{
		LIMEECJNNDC(PLCPKFDFEGJ, DMLAAAJAFLL, JLGHAFBMMJN.scaleMlp);
	}

	public static void HJFINDDGCFF(VRIK PLCPKFDFEGJ, Transform BNCFNKBJBFE, Vector3 OOOJCMMCJNA, Vector3 IOONMGLAOOJ)
	{
		if (PLCPKFDFEGJ.solver.spine.pelvisTarget == null)
		{
			PLCPKFDFEGJ.solver.spine.pelvisTarget = new GameObject("Pelvis IK Target").transform;
		}
		PLCPKFDFEGJ.solver.spine.pelvisTarget.position = PLCPKFDFEGJ.references.pelvis.position + PLCPKFDFEGJ.references.root.rotation * OOOJCMMCJNA;
		PLCPKFDFEGJ.solver.spine.pelvisTarget.rotation = PLCPKFDFEGJ.references.root.rotation * Quaternion.Euler(IOONMGLAOOJ);
		PLCPKFDFEGJ.solver.spine.pelvisTarget.parent = BNCFNKBJBFE;
	}

	private static void NIOGMDDAEBM(Settings JLGHAFBMMJN, Transform GJIDCODKJDI, IKSolverVR.Leg BFDBKEPPBJN, Transform HCCIDPBNPJM, Vector3 AMDOMIDJELK, bool OCIDBBHAIGP)
	{
		string text = (OCIDBBHAIGP ? "Left" : "Right");
		Transform transform = ((BFDBKEPPBJN.target == null) ? new GameObject(text + " Foot Target").transform : BFDBKEPPBJN.target);
		Quaternion quaternion = GJIDCODKJDI.rotation * Quaternion.LookRotation(JLGHAFBMMJN.footTrackerForward, JLGHAFBMMJN.footTrackerUp);
		Vector3 vector = quaternion * Vector3.forward;
		vector.y = 0f;
		quaternion = Quaternion.LookRotation(vector);
		float x = (OCIDBBHAIGP ? JLGHAFBMMJN.footInwardOffset : (0f - JLGHAFBMMJN.footInwardOffset));
		transform.position = GJIDCODKJDI.position + quaternion * new Vector3(x, 0f, JLGHAFBMMJN.footForwardOffset);
		transform.position = new Vector3(transform.position.x, HCCIDPBNPJM.position.y, transform.position.z);
		transform.rotation = HCCIDPBNPJM.rotation;
		Vector3 vector2 = GKNJDNFJFOM.FGEIKKHLOJJ(HCCIDPBNPJM, AMDOMIDJELK);
		if (Vector3.Dot(HCCIDPBNPJM.rotation * vector2, AMDOMIDJELK) < 0f)
		{
			vector2 = -vector2;
		}
		Vector3 vector3 = Quaternion.Inverse(Quaternion.LookRotation(transform.rotation * vector2)) * vector;
		float num = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
		float num2 = (OCIDBBHAIGP ? JLGHAFBMMJN.footHeadingOffset : (0f - JLGHAFBMMJN.footHeadingOffset));
		transform.rotation = Quaternion.AngleAxis(num + num2, Vector3.up) * transform.rotation;
		transform.parent = GJIDCODKJDI;
		BFDBKEPPBJN.target = transform;
		BFDBKEPPBJN.positionWeight = 1f;
		BFDBKEPPBJN.rotationWeight = 1f;
		Transform transform2 = ((BFDBKEPPBJN.bendGoal == null) ? new GameObject(text + " Leg Bend Goal").transform : BFDBKEPPBJN.bendGoal);
		transform2.position = HCCIDPBNPJM.position + quaternion * Vector3.forward + quaternion * Vector3.up;
		transform2.parent = GJIDCODKJDI;
		BFDBKEPPBJN.bendGoal = transform2;
		BFDBKEPPBJN.bendGoalWeight = 1f;
	}

	public static void LIMEECJNNDC(VRIK PLCPKFDFEGJ, CalibrationData DMLAAAJAFLL, float BICEJPGHFIF)
	{
		MCLGIEJHCFC(PLCPKFDFEGJ, BICEJPGHFIF);
		DMLAAAJAFLL.scale = PLCPKFDFEGJ.references.root.localScale.y;
	}

	public static void KMHIBNBOFIO(VRIK PLCPKFDFEGJ, Transform IPPFLEELHAD, Vector3 PNKBBLNCLNM, Vector3 JELBGCHCOBO)
	{
		if (PLCPKFDFEGJ.solver.spine.headTarget == null)
		{
			PLCPKFDFEGJ.solver.spine.headTarget = new GameObject("Head IK Target").transform;
		}
		Vector3 forward = Quaternion.Inverse(PLCPKFDFEGJ.references.head.rotation) * PLCPKFDFEGJ.references.root.forward;
		Vector3 upwards = Quaternion.Inverse(PLCPKFDFEGJ.references.head.rotation) * PLCPKFDFEGJ.references.root.up;
		Quaternion quaternion = Quaternion.LookRotation(forward, upwards);
		Vector3 vector = PLCPKFDFEGJ.references.head.position + PLCPKFDFEGJ.references.head.rotation * quaternion * PNKBBLNCLNM;
		Quaternion quaternion2 = Quaternion.Inverse(PLCPKFDFEGJ.references.head.rotation * quaternion * Quaternion.Euler(JELBGCHCOBO));
		PLCPKFDFEGJ.solver.spine.headTarget.parent = IPPFLEELHAD;
		PLCPKFDFEGJ.solver.spine.headTarget.localPosition = quaternion2 * (PLCPKFDFEGJ.references.head.position - vector);
		PLCPKFDFEGJ.solver.spine.headTarget.localRotation = quaternion2 * PLCPKFDFEGJ.references.head.rotation;
	}

	private static void NIOGMDDAEBM(CalibrationData DMLAAAJAFLL, Transform GJIDCODKJDI, IKSolverVR.Leg BFDBKEPPBJN, Transform HCCIDPBNPJM, Vector3 AMDOMIDJELK, bool OCIDBBHAIGP)
	{
		if ((!OCIDBBHAIGP || DMLAAAJAFLL.leftFoot != null) && (OCIDBBHAIGP || DMLAAAJAFLL.rightFoot != null))
		{
			string text = (OCIDBBHAIGP ? "Left" : "Right");
			Transform transform = ((BFDBKEPPBJN.target == null) ? new GameObject(text + " Foot Target").transform : BFDBKEPPBJN.target);
			transform.parent = GJIDCODKJDI;
			if (OCIDBBHAIGP)
			{
				DMLAAAJAFLL.leftFoot.CKPHOONFIAB(transform);
			}
			else
			{
				DMLAAAJAFLL.rightFoot.CKPHOONFIAB(transform);
			}
			BFDBKEPPBJN.target = transform;
			BFDBKEPPBJN.positionWeight = 1f;
			BFDBKEPPBJN.rotationWeight = 1f;
			Transform transform2 = ((BFDBKEPPBJN.bendGoal == null) ? new GameObject(text + " Leg Bend Goal").transform : BFDBKEPPBJN.bendGoal);
			transform2.parent = GJIDCODKJDI;
			if (OCIDBBHAIGP)
			{
				DMLAAAJAFLL.leftLegGoal.CKPHOONFIAB(transform2);
			}
			else
			{
				DMLAAAJAFLL.rightLegGoal.CKPHOONFIAB(transform2);
			}
			BFDBKEPPBJN.bendGoal = transform2;
			BFDBKEPPBJN.bendGoalWeight = 1f;
		}
	}

	public static Vector3 FHKCNGNCAOK(Transform MFCBCEADHPJ, Transform DGHMANCBANL)
	{
		Vector3 vector = DGHMANCBANL.position - MFCBCEADHPJ.position;
		Vector3 vector2 = GKNJDNFJFOM.DABFGEAIMIC(GKNJDNFJFOM.FFGAMBKKKMK(MFCBCEADHPJ, vector));
		if (Vector3.Dot(vector, MFCBCEADHPJ.rotation * vector2) > 0f)
		{
			vector2 = -vector2;
		}
		return vector2;
	}

	public static CalibrationData HDKALPGDDFK(VRIK PLCPKFDFEGJ, Transform IPPFLEELHAD, Transform BCFFIKDEAGD, Transform PHJNFOJKHFF, Vector3 FLLNEKHPDDE, Vector3 IKHHMNANNHF, Vector3 IBOLMEFPILL, Vector3 HILNLILJJNJ, float BICEJPGHFIF = 1f)
	{
		KMHIBNBOFIO(PLCPKFDFEGJ, IPPFLEELHAD, FLLNEKHPDDE, IKHHMNANNHF);
		PHJEHGKDFIH(PLCPKFDFEGJ, BCFFIKDEAGD, PHJNFOJKHFF, IBOLMEFPILL, HILNLILJJNJ);
		MCLGIEJHCFC(PLCPKFDFEGJ, BICEJPGHFIF);
		return new CalibrationData
		{
			scale = PLCPKFDFEGJ.references.root.localScale.y,
			head = new CalibrationData.Target(PLCPKFDFEGJ.solver.spine.headTarget),
			leftHand = new CalibrationData.Target(PLCPKFDFEGJ.solver.leftArm.target),
			rightHand = new CalibrationData.Target(PLCPKFDFEGJ.solver.rightArm.target)
		};
	}

	private static void MCLGIEJHCFC(VRIK PLCPKFDFEGJ, Settings JLGHAFBMMJN)
	{
		MCLGIEJHCFC(PLCPKFDFEGJ, JLGHAFBMMJN.scaleMlp);
	}

	public static void PHJEHGKDFIH(VRIK PLCPKFDFEGJ, Transform BCFFIKDEAGD, Transform PHJNFOJKHFF, Vector3 PNKBBLNCLNM, Vector3 JELBGCHCOBO)
	{
		if (PLCPKFDFEGJ.solver.leftArm.target == null)
		{
			PLCPKFDFEGJ.solver.leftArm.target = new GameObject("Left Hand IK Target").transform;
		}
		if (PLCPKFDFEGJ.solver.rightArm.target == null)
		{
			PLCPKFDFEGJ.solver.rightArm.target = new GameObject("Right Hand IK Target").transform;
		}
		LKGJMIJJBFG(PLCPKFDFEGJ.references.leftHand, PLCPKFDFEGJ.references.leftForearm, PLCPKFDFEGJ.solver.leftArm.target, BCFFIKDEAGD, PNKBBLNCLNM, JELBGCHCOBO, OCIDBBHAIGP: true);
		LKGJMIJJBFG(PLCPKFDFEGJ.references.rightHand, PLCPKFDFEGJ.references.rightForearm, PLCPKFDFEGJ.solver.rightArm.target, PHJNFOJKHFF, PNKBBLNCLNM, JELBGCHCOBO, OCIDBBHAIGP: false);
	}
}
