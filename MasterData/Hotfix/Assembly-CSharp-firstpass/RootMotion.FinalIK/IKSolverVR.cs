using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace RootMotion.FinalIK;

[Serializable]
public class IKSolverVR : IKSolver
{
	[Serializable]
	public class Arm : BodyPart
	{
		[Serializable]
		public enum ShoulderRotationMode
		{
			YawPitch,
			FromTo
		}

		[Tooltip("The hand target. This should not be the hand controller itself, but a child GameObject parented to it so you could adjust it's position/rotation to match the orientation of the hand bone. The best practice for setup would be to move the hand controller to the avatar's hand as it it was held by the avatar, duplicate the avatar's hand bone and parent it to the hand controller. Then assign the duplicate to this slot.")]
		public Transform target;

		[Tooltip("The elbow will be bent towards this Transform if 'Bend Goal Weight' > 0.")]
		public Transform bendGoal;

		[Range(0f, 1f)]
		[Tooltip("Positional weight of the hand target. Note that if you have nulled the target, the hand will still be pulled to the last position of the target until you set this value to 0.")]
		public float positionWeight = 1f;

		[Tooltip("Rotational weight of the hand target. Note that if you have nulled the target, the hand will still be rotated to the last rotation of the target until you set this value to 0.")]
		[Range(0f, 1f)]
		public float rotationWeight = 1f;

		[Tooltip("Different techniques for shoulder bone rotation.")]
		public ShoulderRotationMode shoulderRotationMode;

		[Tooltip("The weight of shoulder rotation")]
		[Range(0f, 1f)]
		public float shoulderRotationWeight = 1f;

		[Tooltip("The weight of twisting the shoulders backwards when arms are lifted up.")]
		[Range(0f, 1f)]
		public float shoulderTwistWeight = 1f;

		[Tooltip("If greater than 0, will bend the elbow towards the 'Bend Goal' Transform.")]
		[Range(0f, 1f)]
		public float bendGoalWeight;

		[Tooltip("Angular offset of the elbow bending direction.")]
		[Range(-180f, 180f)]
		public float swivelOffset;

		[Tooltip("Local axis of the hand bone that points from the wrist towards the palm. Used for defining hand bone orientation. If you have copied VRIK component from another avatar that has different bone orientations, right-click on VRIK header and select 'Guess Hand Orientations' from the context menu.")]
		public Vector3 wristToPalmAxis = Vector3.zero;

		[Tooltip("Local axis of the hand bone that points from the palm towards the thumb. Used for defining hand bone orientation. If you have copied VRIK component from another avatar that has different bone orientations, right-click on VRIK header and select 'Guess Hand Orientations' from the context menu.")]
		public Vector3 palmToThumbAxis = Vector3.zero;

		[Tooltip("Use this to make the arm shorter/longer. Works by displacement of hand and forearm localPosition.")]
		[Range(0.01f, 2f)]
		public float armLengthMlp = 1f;

		[Tooltip("Evaluates stretching of the arm by target distance relative to arm length. Value at time 1 represents stretching amount at the point where distance to the target is equal to arm length. Value at time 2 represents stretching amount at the point where distance to the target is double the arm length. Value represents the amount of stretching. Linear stretching would be achieved with a linear curve going up by 45 degrees. Increase the range of stretching by moving the last key up and right at the same amount. Smoothing in the curve can help reduce elbow snapping (start stretching the arm slightly before target distance reaches arm length). To get a good optimal value for this curve, please go to the 'VRIK (Basic)' demo scene and copy the stretch curve over from the Pilot character.")]
		public AnimationCurve stretchCurve = new AnimationCurve();

		[NonSerialized]
		[HideInInspector]
		public Vector3 IKPosition;

		[NonSerialized]
		[HideInInspector]
		public Quaternion IKRotation = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Vector3 bendDirection = Vector3.back;

		[NonSerialized]
		[HideInInspector]
		public Vector3 handPositionOffset;

		private bool hasShoulder;

		private Vector3 chestForwardAxis;

		private Vector3 chestUpAxis;

		private Quaternion chestRotation = Quaternion.identity;

		private Vector3 chestForward;

		private Vector3 chestUp;

		private Quaternion forearmRelToUpperArm = Quaternion.identity;

		private Vector3 upperArmBendAxis;

		private const float yawOffsetAngle = 45f;

		private const float pitchOffsetAngle = -30f;

		public Vector3 position { get; private set; }

		public Quaternion rotation { get; private set; }

		private VirtualBone shoulder
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0002: ldarg 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
		}

		private VirtualBone upperArm => bones[hasShoulder ? 1 : 0];

		private VirtualBone forearm => bones[(!hasShoulder) ? 1 : 2];

		private VirtualBone hand => bones[hasShoulder ? 3 : 2];

		private Vector3 PNMKEIDAKAL(Vector3 ACCPPFCJFKG)
		{
			if (bendGoal != null)
			{
				bendDirection = bendGoal.position - bones[1].solverPosition;
			}
			Vector3 vector = bones[0].solverRotation * bones[0].axis;
			Vector3 down = Vector3.down;
			Vector3 toDirection = Quaternion.Inverse(chestRotation) * ACCPPFCJFKG.normalized + Vector3.forward;
			Vector3 vector2 = Quaternion.FromToRotation(down, toDirection) * Vector3.back;
			Vector3 fromDirection = Quaternion.Inverse(chestRotation) * vector;
			toDirection = Quaternion.Inverse(chestRotation) * ACCPPFCJFKG;
			vector2 = Quaternion.FromToRotation(fromDirection, toDirection) * vector2;
			vector2 = chestRotation * vector2;
			vector2 += vector;
			vector2 -= rotation * wristToPalmAxis;
			vector2 -= rotation * palmToThumbAxis * 0.5f;
			if (bendGoalWeight > 0f)
			{
				vector2 = Vector3.Slerp(vector2, bendDirection, bendGoalWeight);
			}
			if (swivelOffset != 0f)
			{
				vector2 = Quaternion.AngleAxis(swivelOffset, -ACCPPFCJFKG) * vector2;
			}
			return Vector3.Cross(vector2, ACCPPFCJFKG);
		}

		public override void PEIBLNFLPCH(float NLEPJEHDPIN)
		{
			position += handPositionOffset;
		}

		public void JBAIHBCCAKG(bool OCIDBBHAIGP)
		{
			chestRotation = Quaternion.LookRotation(rootRotation * chestForwardAxis, rootRotation * chestUpAxis);
			chestForward = chestRotation * Vector3.forward;
			chestUp = chestRotation * Vector3.up;
			Vector3 vector = Vector3.zero;
			if (hasShoulder && shoulderRotationWeight > 0f && LOD < 1)
			{
				switch (shoulderRotationMode)
				{
				case ShoulderRotationMode.YawPitch:
				{
					Vector3 normalized = (position - shoulder.solverPosition).normalized;
					float num3 = (OCIDBBHAIGP ? 45f : (-45f));
					Quaternion quaternion2 = Quaternion.AngleAxis((OCIDBBHAIGP ? (-90f) : 90f) + num3, chestUp) * chestRotation;
					Vector3 lhs = Quaternion.Inverse(quaternion2) * normalized;
					float num4 = Mathf.Atan2(lhs.x, lhs.z) * 57.29578f;
					float f = Vector3.Dot(lhs, Vector3.up);
					f = 1f - Mathf.Abs(f);
					num4 *= f;
					num4 -= num3;
					float num5 = (OCIDBBHAIGP ? (-20f) : (-50f));
					float num6 = (OCIDBBHAIGP ? 50f : 20f);
					num4 = DJENGDKLFOM(num4, num5 - num3, num6 - num3, 0.7f);
					Vector3 fromDirection = shoulder.solverRotation * shoulder.axis;
					Vector3 toDirection = quaternion2 * (Quaternion.AngleAxis(num4, Vector3.up) * Vector3.forward);
					Quaternion quaternion3 = Quaternion.FromToRotation(fromDirection, toDirection);
					quaternion2 = Quaternion.AngleAxis(OCIDBBHAIGP ? (-90f) : 90f, chestUp) * chestRotation;
					quaternion2 = Quaternion.AngleAxis(OCIDBBHAIGP ? (-30f) : 30f, chestForward) * quaternion2;
					normalized = position - (shoulder.solverPosition + chestRotation * (OCIDBBHAIGP ? Vector3.right : Vector3.left) * mag);
					lhs = Quaternion.Inverse(quaternion2) * normalized;
					float num7 = Mathf.Atan2(lhs.y, lhs.z) * 57.29578f;
					num7 -= -30f;
					num7 = DJENGDKLFOM(num7, -15f, 75f);
					Quaternion quaternion4 = Quaternion.AngleAxis(0f - num7, quaternion2 * Vector3.right) * quaternion3;
					if (shoulderRotationWeight * positionWeight < 1f)
					{
						quaternion4 = Quaternion.Lerp(Quaternion.identity, quaternion4, shoulderRotationWeight * positionWeight);
					}
					VirtualBone.BMIHCKMIAML(bones, quaternion4);
					CCIIAAAHFOG();
					vector = PNMKEIDAKAL(position - upperArm.solverPosition);
					VirtualBone.ICKPDNIEKHL(bones, 1, 2, 3, position, vector, positionWeight);
					float angle = Mathf.Clamp(num7 * positionWeight * shoulderRotationWeight * shoulderTwistWeight * 2f, 0f, 180f);
					shoulder.solverRotation = Quaternion.AngleAxis(angle, shoulder.solverRotation * (OCIDBBHAIGP ? shoulder.axis : (-shoulder.axis))) * shoulder.solverRotation;
					upperArm.solverRotation = Quaternion.AngleAxis(angle, upperArm.solverRotation * (OCIDBBHAIGP ? upperArm.axis : (-upperArm.axis))) * upperArm.solverRotation;
					break;
				}
				case ShoulderRotationMode.FromTo:
				{
					Quaternion solverRotation = shoulder.solverRotation;
					Quaternion b = Quaternion.FromToRotation((upperArm.solverPosition - shoulder.solverPosition).normalized + chestForward, position - shoulder.solverPosition);
					b = Quaternion.Slerp(Quaternion.identity, b, 0.5f * shoulderRotationWeight * positionWeight);
					VirtualBone.BMIHCKMIAML(bones, b);
					CCIIAAAHFOG();
					VirtualBone.ICKPDNIEKHL(bones, 0, 2, 3, position, Vector3.Cross(forearm.solverPosition - shoulder.solverPosition, hand.solverPosition - shoulder.solverPosition), 0.5f * shoulderRotationWeight * positionWeight);
					vector = PNMKEIDAKAL(position - upperArm.solverPosition);
					VirtualBone.ICKPDNIEKHL(bones, 1, 2, 3, position, vector, positionWeight);
					Quaternion quaternion = Quaternion.Inverse(Quaternion.LookRotation(chestUp, chestForward));
					Vector3 vector2 = quaternion * (solverRotation * shoulder.axis);
					Vector3 vector3 = quaternion * (shoulder.solverRotation * shoulder.axis);
					float current = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
					float num = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
					float num2 = Mathf.DeltaAngle(current, num);
					if (OCIDBBHAIGP)
					{
						num2 = 0f - num2;
					}
					num2 = Mathf.Clamp(num2 * shoulderRotationWeight * shoulderTwistWeight * 2f * positionWeight, 0f, 180f);
					shoulder.solverRotation = Quaternion.AngleAxis(num2, shoulder.solverRotation * (OCIDBBHAIGP ? shoulder.axis : (-shoulder.axis))) * shoulder.solverRotation;
					upperArm.solverRotation = Quaternion.AngleAxis(num2, upperArm.solverRotation * (OCIDBBHAIGP ? upperArm.axis : (-upperArm.axis))) * upperArm.solverRotation;
					break;
				}
				}
			}
			else
			{
				if (LOD < 1)
				{
					CCIIAAAHFOG();
				}
				vector = PNMKEIDAKAL(position - upperArm.solverPosition);
				if (hasShoulder)
				{
					VirtualBone.ICKPDNIEKHL(bones, 1, 2, 3, position, vector, positionWeight);
				}
				else
				{
					VirtualBone.ICKPDNIEKHL(bones, 0, 1, 2, position, vector, positionWeight);
				}
			}
			if (LOD < 1 && positionWeight > 0f)
			{
				Vector3 vector4 = Quaternion.Inverse(Quaternion.LookRotation(upperArm.solverRotation * upperArmBendAxis, forearm.solverPosition - upperArm.solverPosition)) * vector;
				float num8 = Mathf.Atan2(vector4.x, vector4.z) * 57.29578f;
				upperArm.solverRotation = Quaternion.AngleAxis(num8 * positionWeight, forearm.solverPosition - upperArm.solverPosition) * upperArm.solverRotation;
				Quaternion quaternion5 = upperArm.solverRotation * forearmRelToUpperArm;
				Quaternion quaternion6 = Quaternion.FromToRotation(quaternion5 * forearm.axis, hand.solverPosition - forearm.solverPosition);
				BPDALEJBNMO(forearm, quaternion6 * quaternion5, positionWeight);
			}
			if (rotationWeight >= 1f)
			{
				hand.solverRotation = rotation;
			}
			else if (rotationWeight > 0f)
			{
				hand.solverRotation = Quaternion.Lerp(hand.solverRotation, rotation, rotationWeight);
			}
		}

		public override void HCIPKFHDOHL()
		{
			handPositionOffset = Vector3.zero;
		}

		private void CCIIAAAHFOG()
		{
			float num = upperArm.length + forearm.length;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			if (armLengthMlp != 1f)
			{
				num *= armLengthMlp;
				zero = (forearm.solverPosition - upperArm.solverPosition) * (armLengthMlp - 1f);
				zero2 = (hand.solverPosition - forearm.solverPosition) * (armLengthMlp - 1f);
				forearm.solverPosition += zero;
				hand.solverPosition += zero + zero2;
			}
			float time = Vector3.Distance(upperArm.solverPosition, position) / num;
			float num2 = stretchCurve.Evaluate(time);
			num2 *= positionWeight;
			zero = (forearm.solverPosition - upperArm.solverPosition) * num2;
			zero2 = (hand.solverPosition - forearm.solverPosition) * num2;
			forearm.solverPosition += zero;
			hand.solverPosition += zero + zero2;
		}

		private void EHFLFMAAHCL(VirtualBone JCCCJEAEHCB, VirtualBone OJDHCJHCAAJ, VirtualBone FHDBLHCPBDL, Color DEMILDDLMBN)
		{
			Debug.DrawLine(JCCCJEAEHCB.solverPosition, OJDHCJHCAAJ.solverPosition, DEMILDDLMBN);
			Debug.DrawLine(OJDHCJHCAAJ.solverPosition, FHDBLHCPBDL.solverPosition, DEMILDDLMBN);
		}

		public override void KKOFLOEDLCF(ref Vector3[] DLNDDBDHHJE, ref Quaternion[] CLAABICDPFI)
		{
			if (hasShoulder)
			{
				DLNDDBDHHJE[index] = shoulder.solverPosition;
				CLAABICDPFI[index] = shoulder.solverRotation;
			}
			DLNDDBDHHJE[index + 1] = upperArm.solverPosition;
			DLNDDBDHHJE[index + 2] = forearm.solverPosition;
			DLNDDBDHHJE[index + 3] = hand.solverPosition;
			CLAABICDPFI[index + 1] = upperArm.solverRotation;
			CLAABICDPFI[index + 2] = forearm.solverRotation;
			CLAABICDPFI[index + 3] = hand.solverRotation;
		}

		private float DJENGDKLFOM(float IMBDBDFDNLH, float AHODKMPDNEP, float HIDMHKCBMGC, float HKBKMKOIBMD = 1f)
		{
			float num = HIDMHKCBMGC - AHODKMPDNEP;
			if (HKBKMKOIBMD < 1f)
			{
				float num2 = HIDMHKCBMGC - num * 0.5f;
				float num3 = IMBDBDFDNLH - num2;
				num3 *= 0.5f;
				IMBDBDFDNLH = num2 + num3;
			}
			IMBDBDFDNLH -= AHODKMPDNEP;
			float t = BCGPHILMBND.MAGMGALDGAJ(Mathf.Clamp(IMBDBDFDNLH / num, 0f, 1f), InterpolationMode.InOutQuintic);
			return Mathf.Lerp(AHODKMPDNEP, HIDMHKCBMGC, t);
		}

		public override void JJLEEIADGNJ()
		{
			if (target != null)
			{
				IKPosition = target.position;
				IKRotation = target.rotation;
			}
			position = GABLKEBLHNF.AFNKAFAGNIB(hand.solverPosition, IKPosition, positionWeight);
			rotation = KHMMPHLJJLJ.AFNKAFAGNIB(hand.solverRotation, IKRotation, rotationWeight);
			shoulder.axis = shoulder.axis.normalized;
			forearmRelToUpperArm = Quaternion.Inverse(upperArm.solverRotation) * forearm.solverRotation;
		}

		protected override void LPLEDKMLCDE(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool IGFKPBJPEDH, bool IHFFHBBBMEI, bool NBLIMGCGGLG, bool GDEONNALMDM, bool JHIEDLGHHBA, int MBHCAICCNGL, int JFDBEBMJNEE)
		{
			Vector3 oPADFCOKLIM = OGJPBPCGEEF[JFDBEBMJNEE];
			Quaternion lLKOLAIIBDB = NJOPPBAJANG[JFDBEBMJNEE];
			Vector3 vector = OGJPBPCGEEF[JFDBEBMJNEE + 1];
			Quaternion quaternion = NJOPPBAJANG[JFDBEBMJNEE + 1];
			Vector3 vector2 = OGJPBPCGEEF[JFDBEBMJNEE + 2];
			Quaternion lLKOLAIIBDB2 = NJOPPBAJANG[JFDBEBMJNEE + 2];
			Vector3 vector3 = OGJPBPCGEEF[JFDBEBMJNEE + 3];
			Quaternion quaternion2 = NJOPPBAJANG[JFDBEBMJNEE + 3];
			if (!initiated)
			{
				IKPosition = vector3;
				IKRotation = quaternion2;
				rotation = IKRotation;
				hasShoulder = NBLIMGCGGLG;
				bones = new VirtualBone[hasShoulder ? 4 : 3];
				if (hasShoulder)
				{
					bones[0] = new VirtualBone(oPADFCOKLIM, lLKOLAIIBDB);
					bones[1] = new VirtualBone(vector, quaternion);
					bones[2] = new VirtualBone(vector2, lLKOLAIIBDB2);
					bones[3] = new VirtualBone(vector3, quaternion2);
				}
				else
				{
					bones[0] = new VirtualBone(vector, quaternion);
					bones[1] = new VirtualBone(vector2, lLKOLAIIBDB2);
					bones[2] = new VirtualBone(vector3, quaternion2);
				}
				Vector3 vector4 = NJOPPBAJANG[0] * Vector3.forward;
				chestForwardAxis = Quaternion.Inverse(rootRotation) * vector4;
				chestUpAxis = Quaternion.Inverse(rootRotation) * (NJOPPBAJANG[0] * Vector3.up);
				Vector3 vector5 = GKNJDNFJFOM.FGEIKKHLOJJ(quaternion, vector4);
				if (Vector3.Dot(quaternion * vector5, vector4) < 0f)
				{
					vector5 = -vector5;
				}
				upperArmBendAxis = Vector3.Cross(Quaternion.Inverse(quaternion) * (vector2 - vector), vector5);
				if (upperArmBendAxis == Vector3.zero)
				{
					Debug.LogWarning("VRIK can not calculate which way to bend the arms because the arms are perfectly straight. Please rotate the elbow bones slightly in their natural bending direction in the Editor.");
				}
			}
			if (hasShoulder)
			{
				bones[0].DIIELFEDCEA(oPADFCOKLIM, lLKOLAIIBDB);
				bones[1].DIIELFEDCEA(vector, quaternion);
				bones[2].DIIELFEDCEA(vector2, lLKOLAIIBDB2);
				bones[3].DIIELFEDCEA(vector3, quaternion2);
			}
			else
			{
				bones[0].DIIELFEDCEA(vector, quaternion);
				bones[1].DIIELFEDCEA(vector2, lLKOLAIIBDB2);
				bones[2].DIIELFEDCEA(vector3, quaternion2);
			}
		}
	}

	[Serializable]
	public abstract class BodyPart
	{
		[HideInInspector]
		public VirtualBone[] bones = new VirtualBone[0];

		protected bool initiated;

		protected Vector3 rootPosition;

		protected Quaternion rootRotation = Quaternion.identity;

		protected int index = -1;

		protected int LOD;

		public float sqrMag { get; private set; }

		public float mag { get; private set; }

		public void BKCHJNBADJM(Vector3 OPADFCOKLIM)
		{
			Vector3 vector = OPADFCOKLIM - bones[0].solverPosition;
			VirtualBone[] array = bones;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].solverPosition += vector;
			}
		}

		public void NKGOGMGADBH(Vector3 FHJBBIODKPE, Quaternion OOBDGPIMIPA)
		{
			Vector3 vector = FHJBBIODKPE - rootPosition;
			rootPosition = FHJBBIODKPE;
			VirtualBone[] array = bones;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].solverPosition += vector;
			}
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(rootRotation, OOBDGPIMIPA);
			rootRotation = OOBDGPIMIPA;
			VirtualBone.DCHGAFEAKIJ(bones, 0, FHJBBIODKPE, lLKOLAIIBDB);
		}

		protected abstract void LPLEDKMLCDE(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool IGFKPBJPEDH, bool IHFFHBBBMEI, bool NBLIMGCGGLG, bool GDEONNALMDM, bool JHIEDLGHHBA, int MBHCAICCNGL, int JFDBEBMJNEE);

		public abstract void KKOFLOEDLCF(ref Vector3[] DLNDDBDHHJE, ref Quaternion[] CLAABICDPFI);

		public void BPDALEJBNMO(VirtualBone AJLOLMHNIPN, Quaternion LLKOLAIIBDB, float HKBKMKOIBMD = 1f)
		{
			if (HKBKMKOIBMD <= 0f)
			{
				return;
			}
			Quaternion quaternion = KHMMPHLJJLJ.BOBLJGPKCMG(AJLOLMHNIPN.solverRotation, LLKOLAIIBDB);
			if (HKBKMKOIBMD < 1f)
			{
				quaternion = Quaternion.Slerp(Quaternion.identity, quaternion, HKBKMKOIBMD);
			}
			for (int i = 0; i < bones.Length; i++)
			{
				if (bones[i] == AJLOLMHNIPN)
				{
					VirtualBone.DCHGAFEAKIJ(bones, i, bones[i].solverPosition, quaternion);
					break;
				}
			}
		}

		public void EBPDBGGJCOE(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
		{
			BKCHJNBADJM(OPADFCOKLIM);
			FLHLAONFJFJ(LLKOLAIIBDB);
		}

		public abstract void JJLEEIADGNJ();

		public abstract void PEIBLNFLPCH(float NLEPJEHDPIN);

		public void DIIELFEDCEA(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool IGFKPBJPEDH, bool IHFFHBBBMEI, bool NBLIMGCGGLG, bool GDEONNALMDM, bool JHIEDLGHHBA, int MBHCAICCNGL, int JFDBEBMJNEE)
		{
			index = JFDBEBMJNEE;
			rootPosition = OGJPBPCGEEF[MBHCAICCNGL];
			rootRotation = NJOPPBAJANG[MBHCAICCNGL];
			LPLEDKMLCDE(OGJPBPCGEEF, NJOPPBAJANG, IGFKPBJPEDH, IHFFHBBBMEI, NBLIMGCGGLG, GDEONNALMDM, JHIEDLGHHBA, MBHCAICCNGL, JFDBEBMJNEE);
			mag = VirtualBone.JJLEEIADGNJ(ref bones);
			sqrMag = mag * mag;
			initiated = true;
		}

		public abstract void HCIPKFHDOHL();

		public void EHFLFMAAHCL()
		{
			EHFLFMAAHCL(Color.white);
		}

		public void EHFLFMAAHCL(Color DEMILDDLMBN)
		{
			for (int i = 0; i < bones.Length - 1; i++)
			{
				Debug.DrawLine(bones[i].solverPosition, bones[i + 1].solverPosition, DEMILDDLMBN);
			}
		}

		public void ONFJGNOANJG(int ONAKLFIPKCC)
		{
			LOD = ONAKLFIPKCC;
		}

		public void FLHLAONFJFJ(Quaternion LLKOLAIIBDB)
		{
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(bones[0].solverRotation, LLKOLAIIBDB);
			VirtualBone.DCHGAFEAKIJ(bones, 0, bones[0].solverPosition, lLKOLAIIBDB);
		}
	}

	[Serializable]
	public class Footstep
	{
		public float stepSpeed = 3f;

		public Vector3 characterSpaceOffset;

		public Vector3 position;

		public Quaternion rotation = Quaternion.identity;

		public Quaternion stepToRootRot = Quaternion.identity;

		public bool isSupportLeg;

		public bool relaxFlag;

		public Vector3 stepFrom;

		public Vector3 stepTo;

		public Quaternion stepFromRot = Quaternion.identity;

		public Quaternion stepToRot = Quaternion.identity;

		private Quaternion footRelativeToRoot = Quaternion.identity;

		private float supportLegW;

		private float supportLegWV;

		public bool isStepping => stepProgress < 1f;

		public float stepProgress { get; private set; }

		public void Update(InterpolationMode CCKBFADLANL, UnityEvent EGHIPCOPFHA)
		{
			float target = (isSupportLeg ? 1f : 0f);
			supportLegW = Mathf.SmoothDamp(supportLegW, target, ref supportLegWV, 0.2f);
			if (isStepping)
			{
				stepProgress = Mathf.MoveTowards(stepProgress, 1f, Time.deltaTime * stepSpeed);
				if (stepProgress >= 1f)
				{
					EGHIPCOPFHA.Invoke();
				}
				float t = BCGPHILMBND.MAGMGALDGAJ(stepProgress, CCKBFADLANL);
				position = Vector3.Lerp(stepFrom, stepTo, t);
				rotation = Quaternion.Lerp(stepFromRot, stepToRot, t);
			}
		}

		public Footstep(Quaternion LAFIAJOKKEL, Vector3 PNLFDIMNJIP, Quaternion OGHGCELIDEB, Vector3 MPKFKGFCJCC)
		{
			characterSpaceOffset = MPKFKGFCJCC;
			GGMBBFPLMHH(LAFIAJOKKEL, PNLFDIMNJIP, OGHGCELIDEB);
			footRelativeToRoot = Quaternion.Inverse(LAFIAJOKKEL) * rotation;
		}

		public void EKMDKHDOFGG(Vector3 PDHMIFOADMN, Quaternion LAFIAJOKKEL, float GMLNMKJCLGK)
		{
			stepTo = Vector3.Lerp(stepTo, PDHMIFOADMN, Time.deltaTime * GMLNMKJCLGK);
			stepToRot = Quaternion.Lerp(stepToRot, LAFIAJOKKEL * footRelativeToRoot, Time.deltaTime * GMLNMKJCLGK);
			stepToRootRot = stepToRot * Quaternion.Inverse(footRelativeToRoot);
		}

		public void GGMBBFPLMHH(Quaternion LAFIAJOKKEL, Vector3 PNLFDIMNJIP, Quaternion OGHGCELIDEB)
		{
			position = PNLFDIMNJIP;
			rotation = OGHGCELIDEB;
			stepFrom = position;
			stepTo = position;
			stepFromRot = rotation;
			stepToRot = rotation;
			stepToRootRot = LAFIAJOKKEL;
			stepProgress = 1f;
		}

		public void MMFMFGKDIGI(Quaternion LAFIAJOKKEL, float FFCLNGOPBKB, float GMLNMKJCLGK)
		{
			if (!(GMLNMKJCLGK <= 0f) && !(FFCLNGOPBKB >= 180f))
			{
				Quaternion quaternion = LAFIAJOKKEL * footRelativeToRoot;
				float num = Quaternion.Angle(rotation, quaternion);
				if (num > FFCLNGOPBKB)
				{
					rotation = Quaternion.RotateTowards(rotation, quaternion, Mathf.Min(Time.deltaTime * GMLNMKJCLGK * (1f - supportLegW), num - FFCLNGOPBKB));
				}
			}
		}

		public void NFOPGPGNAMD(Vector3 PDHMIFOADMN, Quaternion LAFIAJOKKEL, float LHDDKFEHGBO)
		{
			if (relaxFlag)
			{
				LHDDKFEHGBO = 0f;
				relaxFlag = false;
			}
			if (!(Vector3.Magnitude(PDHMIFOADMN - stepTo) < LHDDKFEHGBO) || !(Quaternion.Angle(LAFIAJOKKEL, stepToRootRot) < 25f))
			{
				stepFrom = position;
				stepTo = PDHMIFOADMN;
				stepFromRot = rotation;
				stepToRootRot = LAFIAJOKKEL;
				stepToRot = LAFIAJOKKEL * footRelativeToRoot;
				stepProgress = 0f;
			}
		}
	}

	[Serializable]
	public class Leg : BodyPart
	{
		[Tooltip("The foot/toe target. This should not be the foot tracker itself, but a child GameObject parented to it so you could adjust it's position/rotation to match the orientation of the foot/toe bone. If a toe bone is assigned in the References, the solver will match the toe bone to this target. If no toe bone assigned, foot bone will be used instead.")]
		public Transform target;

		[Tooltip("The knee will be bent towards this Transform if 'Bend Goal Weight' > 0.")]
		public Transform bendGoal;

		[Tooltip("Positional weight of the toe/foot target. Note that if you have nulled the target, the foot will still be pulled to the last position of the target until you set this value to 0.")]
		[Range(0f, 1f)]
		public float positionWeight;

		[Range(0f, 1f)]
		[Tooltip("Rotational weight of the toe/foot target. Note that if you have nulled the target, the foot will still be rotated to the last rotation of the target until you set this value to 0.")]
		public float rotationWeight;

		[Tooltip("If greater than 0, will bend the knee towards the 'Bend Goal' Transform.")]
		[Range(0f, 1f)]
		public float bendGoalWeight;

		[Tooltip("Angular offset of knee bending direction.")]
		[Range(-180f, 180f)]
		public float swivelOffset;

		[Range(0f, 1f)]
		[Tooltip("If 0, the bend plane will be locked to the rotation of the pelvis and rotating the foot will have no effect on the knee direction. If 1, to the target rotation of the leg so that the knee will bend towards the forward axis of the foot. Values in between will be slerped between the two.")]
		public float bendToTargetWeight = 0.5f;

		[Range(0.01f, 2f)]
		[Tooltip("Use this to make the leg shorter/longer. Works by displacement of foot and calf localPosition.")]
		public float legLengthMlp = 1f;

		[Tooltip("Evaluates stretching of the leg by target distance relative to leg length. Value at time 1 represents stretching amount at the point where distance to the target is equal to leg length. Value at time 1 represents stretching amount at the point where distance to the target is double the leg length. Value represents the amount of stretching. Linear stretching would be achieved with a linear curve going up by 45 degrees. Increase the range of stretching by moving the last key up and right at the same amount. Smoothing in the curve can help reduce knee snapping (start stretching the arm slightly before target distance reaches leg length). To get a good optimal value for this curve, please go to the 'VRIK (Basic)' demo scene and copy the stretch curve over from the Pilot character.")]
		public AnimationCurve stretchCurve = new AnimationCurve();

		[NonSerialized]
		[HideInInspector]
		public Vector3 IKPosition;

		[NonSerialized]
		[HideInInspector]
		public Quaternion IKRotation = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Vector3 footPositionOffset;

		[NonSerialized]
		[HideInInspector]
		public Vector3 heelPositionOffset;

		[NonSerialized]
		[HideInInspector]
		public Quaternion footRotationOffset = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public float currentMag;

		[HideInInspector]
		public bool useAnimatedBendNormal;

		private Vector3 footPosition;

		private Quaternion footRotation = Quaternion.identity;

		private Vector3 bendNormal;

		private Quaternion calfRelToThigh = Quaternion.identity;

		private Quaternion thighRelToFoot = Quaternion.identity;

		private Vector3 bendNormalRelToPelvis;

		private Vector3 bendNormalRelToTarget;

		public Vector3 position { get; private set; }

		public Quaternion rotation { get; private set; }

		public bool hasToes { get; private set; }

		public VirtualBone thigh
		{
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0002: ldarg 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2;
				/*Error: End of method reached without returning.*/;
			}
		}

		private VirtualBone calf => bones[1];

		private VirtualBone foot => bones[2];

		private VirtualBone toes => bones[3];

		public VirtualBone lastBone => bones[bones.Length - 1];

		public Vector3 thighRelativeToPelvis { get; private set; }

		public override void PEIBLNFLPCH(float NLEPJEHDPIN)
		{
			GKMIJFCOANL(footPositionOffset, 1f);
			FKEIMBCJKHA(footRotationOffset, 1f);
			Quaternion quaternion = Quaternion.FromToRotation(footPosition - position, footPosition + heelPositionOffset - position);
			footPosition = position + quaternion * (footPosition - position);
			footRotation = quaternion * footRotation;
			float num = 0f;
			if (bendGoal != null && bendGoalWeight > 0f)
			{
				Vector3 vector = Vector3.Cross(bendGoal.position - thigh.solverPosition, position - thigh.solverPosition);
				Vector3 vector2 = Quaternion.Inverse(Quaternion.LookRotation(bendNormal, thigh.solverPosition - foot.solverPosition)) * vector;
				num = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f * bendGoalWeight;
			}
			float num2 = swivelOffset + num;
			if (num2 != 0f)
			{
				bendNormal = Quaternion.AngleAxis(num2, thigh.solverPosition - lastBone.solverPosition) * bendNormal;
				thigh.solverRotation = Quaternion.AngleAxis(0f - num2, thigh.solverRotation * thigh.axis) * thigh.solverRotation;
			}
		}

		public void JBAIHBCCAKG(bool BPFEHOBBNEF)
		{
			if (BPFEHOBBNEF && LOD < 1)
			{
				CCIIAAAHFOG();
			}
			VirtualBone.ICKPDNIEKHL(bones, 0, 1, 2, footPosition, bendNormal, 1f);
			BPDALEJBNMO(foot, footRotation);
			if (!hasToes)
			{
				IGPEHHFGLLO();
				return;
			}
			Vector3 normalized = Vector3.Cross(foot.solverPosition - thigh.solverPosition, toes.solverPosition - foot.solverPosition).normalized;
			VirtualBone.ICKPDNIEKHL(bones, 0, 2, 3, position, normalized, 1f);
			IGPEHHFGLLO();
			toes.solverRotation = rotation;
		}

		public override void KKOFLOEDLCF(ref Vector3[] DLNDDBDHHJE, ref Quaternion[] CLAABICDPFI)
		{
			CLAABICDPFI[index] = thigh.solverRotation;
			CLAABICDPFI[index + 1] = calf.solverRotation;
			CLAABICDPFI[index + 2] = foot.solverRotation;
			DLNDDBDHHJE[index] = thigh.solverPosition;
			DLNDDBDHHJE[index + 1] = calf.solverPosition;
			DLNDDBDHHJE[index + 2] = foot.solverPosition;
			if (hasToes)
			{
				CLAABICDPFI[index + 3] = toes.solverRotation;
				DLNDDBDHHJE[index + 3] = toes.solverPosition;
			}
		}

		private void FKEIMBCJKHA(Quaternion MKEMAJFGGCH, float HKBKMKOIBMD)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				if (HKBKMKOIBMD < 1f)
				{
					MKEMAJFGGCH = Quaternion.Lerp(Quaternion.identity, MKEMAJFGGCH, HKBKMKOIBMD);
				}
				footRotation = MKEMAJFGGCH * footRotation;
				rotation = MKEMAJFGGCH * rotation;
				bendNormal = MKEMAJFGGCH * bendNormal;
				footPosition = position + MKEMAJFGGCH * (footPosition - position);
			}
		}

		protected override void LPLEDKMLCDE(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool IGFKPBJPEDH, bool IHFFHBBBMEI, bool NBLIMGCGGLG, bool GDEONNALMDM, bool JHIEDLGHHBA, int MBHCAICCNGL, int JFDBEBMJNEE)
		{
			Vector3 vector = OGJPBPCGEEF[JFDBEBMJNEE];
			Quaternion lLKOLAIIBDB = NJOPPBAJANG[JFDBEBMJNEE];
			Vector3 vector2 = OGJPBPCGEEF[JFDBEBMJNEE + 1];
			Quaternion lLKOLAIIBDB2 = NJOPPBAJANG[JFDBEBMJNEE + 1];
			Vector3 vector3 = OGJPBPCGEEF[JFDBEBMJNEE + 2];
			Quaternion quaternion = NJOPPBAJANG[JFDBEBMJNEE + 2];
			Vector3 vector4 = OGJPBPCGEEF[JFDBEBMJNEE + 3];
			Quaternion quaternion2 = NJOPPBAJANG[JFDBEBMJNEE + 3];
			if (!initiated)
			{
				hasToes = GDEONNALMDM;
				bones = new VirtualBone[GDEONNALMDM ? 4 : 3];
				if (GDEONNALMDM)
				{
					bones[0] = new VirtualBone(vector, lLKOLAIIBDB);
					bones[1] = new VirtualBone(vector2, lLKOLAIIBDB2);
					bones[2] = new VirtualBone(vector3, quaternion);
					bones[3] = new VirtualBone(vector4, quaternion2);
					IKPosition = vector4;
					IKRotation = quaternion2;
				}
				else
				{
					bones[0] = new VirtualBone(vector, lLKOLAIIBDB);
					bones[1] = new VirtualBone(vector2, lLKOLAIIBDB2);
					bones[2] = new VirtualBone(vector3, quaternion);
					IKPosition = vector3;
					IKRotation = quaternion;
				}
				bendNormal = Vector3.Cross(vector2 - vector, vector3 - vector2);
				bendNormalRelToPelvis = Quaternion.Inverse(rootRotation) * bendNormal;
				bendNormalRelToTarget = Quaternion.Inverse(IKRotation) * bendNormal;
				rotation = IKRotation;
			}
			if (GDEONNALMDM)
			{
				bones[0].DIIELFEDCEA(vector, lLKOLAIIBDB);
				bones[1].DIIELFEDCEA(vector2, lLKOLAIIBDB2);
				bones[2].DIIELFEDCEA(vector3, quaternion);
				bones[3].DIIELFEDCEA(vector4, quaternion2);
			}
			else
			{
				bones[0].DIIELFEDCEA(vector, lLKOLAIIBDB);
				bones[1].DIIELFEDCEA(vector2, lLKOLAIIBDB2);
				bones[2].DIIELFEDCEA(vector3, quaternion);
			}
		}

		private void GKMIJFCOANL(Vector3 MKEMAJFGGCH, float HKBKMKOIBMD)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				MKEMAJFGGCH *= HKBKMKOIBMD;
				footPosition += MKEMAJFGGCH;
				position += MKEMAJFGGCH;
			}
		}

		private void CCIIAAAHFOG()
		{
			float num = thigh.length + calf.length;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			if (legLengthMlp != 1f)
			{
				num *= legLengthMlp;
				zero = (calf.solverPosition - thigh.solverPosition) * (legLengthMlp - 1f) * positionWeight;
				zero2 = (foot.solverPosition - calf.solverPosition) * (legLengthMlp - 1f) * positionWeight;
				calf.solverPosition += zero;
				foot.solverPosition += zero + zero2;
				if (hasToes)
				{
					toes.solverPosition += zero + zero2;
				}
			}
			float time = Vector3.Distance(thigh.solverPosition, footPosition) / num;
			float num2 = stretchCurve.Evaluate(time) * positionWeight;
			zero = (calf.solverPosition - thigh.solverPosition) * num2;
			zero2 = (foot.solverPosition - calf.solverPosition) * num2;
			calf.solverPosition += zero;
			foot.solverPosition += zero + zero2;
			if (hasToes)
			{
				toes.solverPosition += zero + zero2;
			}
		}

		public override void JJLEEIADGNJ()
		{
			if (target != null)
			{
				IKPosition = target.position;
				IKRotation = target.rotation;
			}
			footPosition = foot.solverPosition;
			footRotation = foot.solverRotation;
			position = lastBone.solverPosition;
			rotation = lastBone.solverRotation;
			if (rotationWeight > 0f)
			{
				FKEIMBCJKHA(KHMMPHLJJLJ.BOBLJGPKCMG(rotation, IKRotation), rotationWeight);
			}
			if (positionWeight > 0f)
			{
				GKMIJFCOANL(IKPosition - position, positionWeight);
			}
			thighRelativeToPelvis = Quaternion.Inverse(rootRotation) * (thigh.solverPosition - rootPosition);
			calfRelToThigh = Quaternion.Inverse(thigh.solverRotation) * calf.solverRotation;
			thighRelToFoot = Quaternion.Inverse(lastBone.solverRotation) * thigh.solverRotation;
			if (useAnimatedBendNormal)
			{
				bendNormal = Vector3.Cross(calf.solverPosition - thigh.solverPosition, foot.solverPosition - calf.solverPosition);
			}
			else if (bendToTargetWeight <= 0f)
			{
				bendNormal = rootRotation * bendNormalRelToPelvis;
			}
			else if (bendToTargetWeight >= 1f)
			{
				bendNormal = rotation * bendNormalRelToTarget;
			}
			else
			{
				bendNormal = Vector3.Slerp(rootRotation * bendNormalRelToPelvis, rotation * bendNormalRelToTarget, bendToTargetWeight);
			}
			bendNormal = bendNormal.normalized;
		}

		private void IGPEHHFGLLO()
		{
			if (LOD >= 1)
			{
				return;
			}
			if (bendToTargetWeight > 0f)
			{
				Quaternion quaternion = rotation * thighRelToFoot;
				Quaternion quaternion2 = Quaternion.FromToRotation(quaternion * thigh.axis, calf.solverPosition - thigh.solverPosition);
				if (bendToTargetWeight < 1f)
				{
					thigh.solverRotation = Quaternion.Slerp(thigh.solverRotation, quaternion2 * quaternion, bendToTargetWeight);
				}
				else
				{
					thigh.solverRotation = quaternion2 * quaternion;
				}
			}
			Quaternion quaternion3 = thigh.solverRotation * calfRelToThigh;
			Quaternion quaternion4 = Quaternion.FromToRotation(quaternion3 * calf.axis, foot.solverPosition - calf.solverPosition);
			calf.solverRotation = quaternion4 * quaternion3;
		}

		public override void HCIPKFHDOHL()
		{
			footPositionOffset = Vector3.zero;
			footRotationOffset = Quaternion.identity;
			heelPositionOffset = Vector3.zero;
		}
	}

	[Serializable]
	public class Locomotion
	{
		[Tooltip("Used for blending in/out of procedural locomotion.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		[Tooltip("Tries to maintain this distance between the legs.")]
		public float footDistance = 0.3f;

		[Tooltip("Makes a step only if step target position is at least this far from the current footstep or the foot does not reach the current footstep anymore or footstep angle is past the 'Angle Threshold'.")]
		public float stepThreshold = 0.4f;

		[Tooltip("Makes a step only if step target position is at least 'Step Threshold' far from the current footstep or the foot does not reach the current footstep anymore or footstep angle is past this value.")]
		public float angleThreshold = 60f;

		[Tooltip("Multiplies angle of the center of mass - center of pressure vector. Larger value makes the character step sooner if losing balance.")]
		public float comAngleMlp = 1f;

		[Tooltip("Maximum magnitude of head/hand target velocity used in prediction.")]
		public float maxVelocity = 0.4f;

		[Tooltip("The amount of head/hand target velocity prediction.")]
		public float velocityFactor = 0.4f;

		[Tooltip("How much can a leg be extended before it is forced to step to another position? 1 means fully stretched.")]
		[Range(0.9f, 1f)]
		public float maxLegStretch = 1f;

		[Tooltip("The speed of lerping the root of the character towards the horizontal mid-point of the footsteps.")]
		public float rootSpeed = 20f;

		[Tooltip("The speed of moving a foot to the next position.")]
		public float stepSpeed = 3f;

		[Tooltip("The height of the foot by normalized step progress (0 - 1).")]
		public AnimationCurve stepHeight;

		[Tooltip("Reduce this value if locomotion makes the head bob too much.")]
		public float maxBodyYOffset = 0.05f;

		[Tooltip("The height offset of the heel by normalized step progress (0 - 1).")]
		public AnimationCurve heelHeight;

		[Tooltip("Rotates the foot while the leg is not stepping to relax the twist rotation of the leg if ideal rotation is past this angle.")]
		[Range(0f, 180f)]
		public float relaxLegTwistMinAngle = 20f;

		[Tooltip("The speed of rotating the foot while the leg is not stepping to relax the twist rotation of the leg.")]
		public float relaxLegTwistSpeed = 400f;

		[Tooltip("Interpolation mode of the step.")]
		public InterpolationMode stepInterpolation = InterpolationMode.InOutSine;

		[Tooltip("Offset for the approximated center of mass.")]
		public Vector3 offset;

		[HideInInspector]
		public bool blockingEnabled;

		[HideInInspector]
		public LayerMask blockingLayers;

		[HideInInspector]
		public float raycastRadius = 0.2f;

		[HideInInspector]
		public float raycastHeight = 0.2f;

		[Tooltip("Called when the left foot has finished a step.")]
		public UnityEvent onLeftFootstep = new UnityEvent();

		[Tooltip("Called when the right foot has finished a step")]
		public UnityEvent onRightFootstep = new UnityEvent();

		private Footstep[] footsteps = new Footstep[0];

		private Vector3 lastComPosition;

		private Vector3 comVelocity;

		private int leftFootIndex;

		private int rightFootIndex;

		public Vector3 centerOfMass { get; private set; }

		public Vector3 leftFootstepPosition => footsteps[0].position;

		public Vector3 rightFootstepPosition => footsteps[1].position;

		public Quaternion leftFootstepRotation => footsteps[0].rotation;

		public Quaternion rightFootstepRotation => footsteps[1].rotation;

		public void JLCCKJEOPEF()
		{
			footsteps[0].relaxFlag = true;
			footsteps[1].relaxFlag = true;
		}

		public void DIJEBFFMCGA(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool GDEONNALMDM, float NLEPJEHDPIN)
		{
			leftFootIndex = (GDEONNALMDM ? 17 : 16);
			rightFootIndex = (GDEONNALMDM ? 21 : 20);
			footsteps = new Footstep[2]
			{
				new Footstep(NJOPPBAJANG[0], OGJPBPCGEEF[leftFootIndex], NJOPPBAJANG[leftFootIndex], footDistance * NLEPJEHDPIN * Vector3.left),
				new Footstep(NJOPPBAJANG[0], OGJPBPCGEEF[rightFootIndex], NJOPPBAJANG[rightFootIndex], footDistance * NLEPJEHDPIN * Vector3.right)
			};
		}

		public void GGMBBFPLMHH(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG)
		{
			lastComPosition = Vector3.Lerp(OGJPBPCGEEF[1], OGJPBPCGEEF[5], 0.25f) + NJOPPBAJANG[0] * offset;
			comVelocity = Vector3.zero;
			footsteps[0].GGMBBFPLMHH(NJOPPBAJANG[0], OGJPBPCGEEF[leftFootIndex], NJOPPBAJANG[leftFootIndex]);
			footsteps[1].GGMBBFPLMHH(NJOPPBAJANG[0], OGJPBPCGEEF[rightFootIndex], NJOPPBAJANG[rightFootIndex]);
		}

		public void ONNMOKKIACO(Vector3 LNMBPJHDCHD)
		{
			lastComPosition += LNMBPJHDCHD;
			Footstep[] array = footsteps;
			foreach (Footstep obj in array)
			{
				obj.position += LNMBPJHDCHD;
				obj.stepFrom += LNMBPJHDCHD;
				obj.stepTo += LNMBPJHDCHD;
			}
		}

		private bool GKGINGKKFCB()
		{
			Footstep[] array = footsteps;
			foreach (Footstep footstep in array)
			{
				if (footstep.isStepping && footstep.stepProgress < 0.8f)
				{
					return false;
				}
			}
			return true;
		}

		public void DBOJKPOHLFE(Quaternion LNMBPJHDCHD, Vector3 MOMKFFADDKH)
		{
			Vector3 vector = lastComPosition - MOMKFFADDKH;
			lastComPosition = MOMKFFADDKH + LNMBPJHDCHD * vector;
			Footstep[] array = footsteps;
			foreach (Footstep footstep in array)
			{
				footstep.rotation = LNMBPJHDCHD * footstep.rotation;
				footstep.stepFromRot = LNMBPJHDCHD * footstep.stepFromRot;
				footstep.stepToRot = LNMBPJHDCHD * footstep.stepToRot;
				footstep.stepToRootRot = LNMBPJHDCHD * footstep.stepToRootRot;
				Vector3 vector2 = footstep.position - MOMKFFADDKH;
				footstep.position = MOMKFFADDKH + LNMBPJHDCHD * vector2;
				Vector3 vector3 = footstep.stepFrom - MOMKFFADDKH;
				footstep.stepFrom = MOMKFFADDKH + LNMBPJHDCHD * vector3;
				Vector3 vector4 = footstep.stepTo - MOMKFFADDKH;
				footstep.stepTo = MOMKFFADDKH + LNMBPJHDCHD * vector4;
			}
		}

		public void JBAIHBCCAKG(VirtualBone LCHNDONNAPB, Spine ENLMGGLOEFO, Leg EKNHIBBBLFD, Leg AFGDONHHHJA, Arm LGIFAKGFLMJ, Arm OIGDLPJBBFJ, int MLHJDHJJJAJ, out Vector3 GBDEKABFKOE, out Vector3 FIPEINPAIOB, out Quaternion DDIIGLKEDEK, out Quaternion LCGLOPBKCKD, out float LCKIJEOAMID, out float IHPHLLHFMGG, out float AANJIPGBECF, out float FGOGEAJBNHK, float NLEPJEHDPIN)
		{
			if (weight <= 0f)
			{
				GBDEKABFKOE = Vector3.zero;
				FIPEINPAIOB = Vector3.zero;
				DDIIGLKEDEK = Quaternion.identity;
				LCGLOPBKCKD = Quaternion.identity;
				LCKIJEOAMID = 0f;
				IHPHLLHFMGG = 0f;
				AANJIPGBECF = 0f;
				FGOGEAJBNHK = 0f;
				return;
			}
			Vector3 vector = LCHNDONNAPB.solverRotation * Vector3.up;
			Vector3 vector2 = ENLMGGLOEFO.pelvis.solverPosition + ENLMGGLOEFO.pelvis.solverRotation * EKNHIBBBLFD.thighRelativeToPelvis;
			Vector3 vector3 = ENLMGGLOEFO.pelvis.solverPosition + ENLMGGLOEFO.pelvis.solverRotation * AFGDONHHHJA.thighRelativeToPelvis;
			footsteps[0].characterSpaceOffset = footDistance * Vector3.left * NLEPJEHDPIN;
			footsteps[1].characterSpaceOffset = footDistance * Vector3.right * NLEPJEHDPIN;
			Vector3 faceDirection = ENLMGGLOEFO.faceDirection;
			Vector3 vector4 = GABLKEBLHNF.KGPBPOKPDNF(faceDirection, vector, 1f);
			Quaternion quaternion = Quaternion.LookRotation(faceDirection - vector4, vector);
			if (ENLMGGLOEFO.rootHeadingOffset != 0f)
			{
				quaternion = Quaternion.AngleAxis(ENLMGGLOEFO.rootHeadingOffset, vector) * quaternion;
			}
			float num = 1f;
			float num2 = 1f;
			float num3 = 0.2f;
			float num4 = num + num2 + 2f * num3;
			centerOfMass = Vector3.zero;
			centerOfMass += ENLMGGLOEFO.pelvis.solverPosition * num;
			centerOfMass += ENLMGGLOEFO.head.solverPosition * num2;
			centerOfMass += LGIFAKGFLMJ.position * num3;
			centerOfMass += OIGDLPJBBFJ.position * num3;
			centerOfMass /= num4;
			centerOfMass += LCHNDONNAPB.solverRotation * offset;
			comVelocity = ((Time.deltaTime > 0f) ? ((centerOfMass - lastComPosition) / Time.deltaTime) : Vector3.zero);
			lastComPosition = centerOfMass;
			comVelocity = Vector3.ClampMagnitude(comVelocity, maxVelocity) * velocityFactor * NLEPJEHDPIN;
			Vector3 vector5 = centerOfMass + comVelocity;
			Vector3 vector6 = GABLKEBLHNF.EKNKKNAGJLN(ENLMGGLOEFO.pelvis.solverPosition, LCHNDONNAPB.solverPosition, vector);
			Vector3 vector7 = GABLKEBLHNF.EKNKKNAGJLN(vector5, LCHNDONNAPB.solverPosition, vector);
			Vector3 vector8 = Vector3.Lerp(footsteps[0].position, footsteps[1].position, 0.5f);
			float num5 = Vector3.Angle(vector5 - vector8, LCHNDONNAPB.solverRotation * Vector3.up) * comAngleMlp;
			for (int i = 0; i < footsteps.Length; i++)
			{
				footsteps[i].isSupportLeg = MLHJDHJJJAJ == i;
			}
			for (int j = 0; j < footsteps.Length; j++)
			{
				if (footsteps[j].isStepping)
				{
					Vector3 vector9 = vector7 + LCHNDONNAPB.solverRotation * footsteps[j].characterSpaceOffset;
					if (!OIFKHECGLND(footsteps[j].stepFrom, vector9, LCHNDONNAPB.solverPosition))
					{
						footsteps[j].EKMDKHDOFGG(vector9, quaternion, 10f);
					}
				}
				else
				{
					footsteps[j].MMFMFGKDIGI(quaternion, relaxLegTwistMinAngle, relaxLegTwistSpeed);
				}
			}
			if (GKGINGKKFCB())
			{
				int num6 = -1;
				float num7 = float.NegativeInfinity;
				for (int k = 0; k < footsteps.Length; k++)
				{
					if (footsteps[k].isStepping)
					{
						continue;
					}
					Vector3 vector10 = vector7 + LCHNDONNAPB.solverRotation * footsteps[k].characterSpaceOffset;
					float num8 = ((k == 0) ? EKNHIBBBLFD.mag : AFGDONHHHJA.mag);
					Vector3 b = ((k == 0) ? vector2 : vector3);
					float num9 = Vector3.Distance(footsteps[k].position, b);
					bool flag = false;
					if (num9 >= num8 * maxLegStretch)
					{
						vector10 = vector6 + LCHNDONNAPB.solverRotation * footsteps[k].characterSpaceOffset;
						flag = true;
					}
					bool flag2 = false;
					for (int l = 0; l < footsteps.Length; l++)
					{
						if (l != k && !flag)
						{
							if (!(Vector3.Distance(footsteps[k].position, footsteps[l].position) < 0.25f * NLEPJEHDPIN) || !((footsteps[k].position - vector10).sqrMagnitude < (footsteps[l].position - vector10).sqrMagnitude))
							{
								flag2 = FCIOGBIOCDD(footsteps[k].position, vector10, footsteps[l].position, 0.25f * NLEPJEHDPIN);
							}
							if (flag2)
							{
								break;
							}
						}
					}
					float num10 = Quaternion.Angle(quaternion, footsteps[k].stepToRootRot);
					if (flag2 && !(num10 > angleThreshold))
					{
						continue;
					}
					float num11 = Vector3.Distance(footsteps[k].position, vector10);
					float num12 = stepThreshold * NLEPJEHDPIN;
					if (footsteps[k].relaxFlag)
					{
						num12 = 0f;
					}
					float num13 = Mathf.Lerp(num12, num12 * 0.1f, num5 * 0.015f);
					if (flag)
					{
						num13 *= 0.5f;
					}
					if (k == 0)
					{
						num13 *= 0.9f;
					}
					if (!OIFKHECGLND(footsteps[k].position, vector10, LCHNDONNAPB.solverPosition) && (num11 > num13 || num10 > angleThreshold))
					{
						float num14 = 0f;
						num14 -= num11;
						if (num14 > num7)
						{
							num6 = k;
							num7 = num14;
						}
					}
				}
				if (num6 != -1)
				{
					Vector3 pDHMIFOADMN = vector7 + LCHNDONNAPB.solverRotation * footsteps[num6].characterSpaceOffset;
					footsteps[num6].stepSpeed = UnityEngine.Random.Range(stepSpeed, stepSpeed * 1.5f);
					footsteps[num6].NFOPGPGNAMD(pDHMIFOADMN, quaternion, stepThreshold * NLEPJEHDPIN);
				}
			}
			footsteps[0].Update(stepInterpolation, onLeftFootstep);
			footsteps[1].Update(stepInterpolation, onRightFootstep);
			GBDEKABFKOE = footsteps[0].position;
			FIPEINPAIOB = footsteps[1].position;
			GBDEKABFKOE = GABLKEBLHNF.EKNKKNAGJLN(GBDEKABFKOE, EKNHIBBBLFD.lastBone.readPosition, vector);
			FIPEINPAIOB = GABLKEBLHNF.EKNKKNAGJLN(FIPEINPAIOB, AFGDONHHHJA.lastBone.readPosition, vector);
			LCKIJEOAMID = stepHeight.Evaluate(footsteps[0].stepProgress) * NLEPJEHDPIN;
			IHPHLLHFMGG = stepHeight.Evaluate(footsteps[1].stepProgress) * NLEPJEHDPIN;
			AANJIPGBECF = heelHeight.Evaluate(footsteps[0].stepProgress) * NLEPJEHDPIN;
			FGOGEAJBNHK = heelHeight.Evaluate(footsteps[1].stepProgress) * NLEPJEHDPIN;
			DDIIGLKEDEK = footsteps[0].rotation;
			LCGLOPBKCKD = footsteps[1].rotation;
		}

		private static bool FCIOGBIOCDD(Vector3 KDBNEJJLEJH, Vector3 GLHAHEGCOED, Vector3 OJDLEKNDBOP, float AANGCEMNFOI)
		{
			Vector3 forward = GLHAHEGCOED - KDBNEJJLEJH;
			Vector3 vector = OJDLEKNDBOP - KDBNEJJLEJH;
			float num = vector.magnitude - AANGCEMNFOI;
			if (num > forward.magnitude)
			{
				return false;
			}
			Vector3 vector2 = Quaternion.Inverse(Quaternion.LookRotation(forward, vector)) * vector;
			if (vector2.z < 0f)
			{
				return num < 0f;
			}
			return vector2.y - AANGCEMNFOI < 0f;
		}

		private bool OIFKHECGLND(Vector3 LBMBKJEJAMC, Vector3 BDMOIAEEAGD, Vector3 DFMPIPGAKKI)
		{
			if ((int)blockingLayers == -1 || !blockingEnabled)
			{
				return false;
			}
			Vector3 vector = LBMBKJEJAMC;
			vector.y = DFMPIPGAKKI.y + raycastHeight + raycastRadius;
			Vector3 direction = BDMOIAEEAGD - vector;
			direction.y = 0f;
			RaycastHit hitInfo;
			if (raycastRadius <= 0f)
			{
				return Physics.Raycast(vector, direction, out hitInfo, direction.magnitude, blockingLayers);
			}
			return Physics.SphereCast(vector, raycastRadius, direction, out hitInfo, direction.magnitude, blockingLayers);
		}
	}

	[Serializable]
	public class Spine : BodyPart
	{
		[Tooltip("The head target. This should not be the camera Transform itself, but a child GameObject parented to it so you could adjust it's position/rotation  to match the orientation of the head bone. The best practice for setup would be to move the camera to the avatar's eyes, duplicate the avatar's head bone and parent it to the camera. Then assign the duplicate to this slot.")]
		public Transform headTarget;

		[Tooltip("The pelvis target (optional), useful for seated rigs or if you had an additional tracker on the backpack or belt are. The best practice for setup would be to duplicate the avatar's pelvis bone and parenting it to the pelvis tracker. Then assign the duplicate to this slot.")]
		public Transform pelvisTarget;

		[Tooltip("Positional weight of the head target. Note that if you have nulled the headTarget, the head will still be pulled to the last position of the headTarget until you set this value to 0.")]
		[Range(0f, 1f)]
		public float positionWeight = 1f;

		[Range(0f, 1f)]
		[Tooltip("Rotational weight of the head target. Note that if you have nulled the headTarget, the head will still be rotated to the last rotation of the headTarget until you set this value to 0.")]
		public float rotationWeight = 1f;

		[Range(0f, 1f)]
		[Tooltip("Positional weight of the pelvis target. Note that if you have nulled the pelvisTarget, the pelvis will still be pulled to the last position of the pelvisTarget until you set this value to 0.")]
		public float pelvisPositionWeight;

		[Tooltip("Rotational weight of the pelvis target. Note that if you have nulled the pelvisTarget, the pelvis will still be rotated to the last rotation of the pelvisTarget until you set this value to 0.")]
		[Range(0f, 1f)]
		public float pelvisRotationWeight;

		[Tooltip("If 'Chest Goal Weight' is greater than 0, the chest will be turned towards this Transform.")]
		public Transform chestGoal;

		[Range(0f, 1f)]
		[Tooltip("Weight of turning the chest towards the 'Chest Goal'.")]
		public float chestGoalWeight;

		[Tooltip("Minimum height of the head from the root of the character.")]
		public float minHeadHeight = 0.8f;

		[Tooltip("Determines how much the body will follow the position of the head.")]
		[Range(0f, 1f)]
		public float bodyPosStiffness = 0.55f;

		[Tooltip("Determines how much the body will follow the rotation of the head.")]
		[Range(0f, 1f)]
		public float bodyRotStiffness = 0.1f;

		[Tooltip("Determines how much the chest will rotate to the rotation of the head.")]
		[FormerlySerializedAs("chestRotationWeight")]
		[Range(0f, 1f)]
		public float neckStiffness = 0.2f;

		[Tooltip("The amount of rotation applied to the chest based on hand positions.")]
		[Range(0f, 1f)]
		public float rotateChestByHands = 1f;

		[Tooltip("Clamps chest rotation. Value of 0.5 allows 90 degrees of rotation for the chest relative to the head. Value of 0 allows 180 degrees and value of 1 means the chest will be locked relative to the head.")]
		[Range(0f, 1f)]
		public float chestClampWeight = 0.5f;

		[Tooltip("Clamps head rotation. Value of 0.5 allows 90 degrees of rotation for the head relative to the headTarget. Value of 0 allows 180 degrees and value of 1 means head rotation will be locked to the target.")]
		[Range(0f, 1f)]
		public float headClampWeight = 0.6f;

		[Tooltip("Moves the body horizontally along -character.forward axis by that value when the player is crouching.")]
		public float moveBodyBackWhenCrouching = 0.5f;

		[Range(0f, 1f)]
		[Tooltip("How much will the pelvis maintain it's animated position?")]
		public float maintainPelvisPosition = 0.2f;

		[Tooltip("Will automatically rotate the root of the character if the head target has turned past this angle.")]
		[Range(0f, 180f)]
		public float maxRootAngle = 25f;

		[Range(-180f, 180f)]
		[Tooltip("Angular offset for root heading. Adjust this value to turn the root relative to the HMD around the vertical axis. Usefulf for fighting or shooting games where you would sometimes want the avatar to stand at an angled stance.")]
		public float rootHeadingOffset;

		[NonSerialized]
		[HideInInspector]
		public Vector3 IKPositionHead;

		[NonSerialized]
		[HideInInspector]
		public Quaternion IKRotationHead = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Vector3 IKPositionPelvis;

		[NonSerialized]
		[HideInInspector]
		public Quaternion IKRotationPelvis = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Vector3 goalPositionChest;

		[NonSerialized]
		[HideInInspector]
		public Vector3 pelvisPositionOffset;

		[NonSerialized]
		[HideInInspector]
		public Vector3 chestPositionOffset;

		[NonSerialized]
		[HideInInspector]
		public Vector3 headPositionOffset;

		[NonSerialized]
		[HideInInspector]
		public Quaternion pelvisRotationOffset = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Quaternion chestRotationOffset = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Quaternion headRotationOffset = Quaternion.identity;

		[NonSerialized]
		[HideInInspector]
		public Vector3 faceDirection;

		[NonSerialized]
		[HideInInspector]
		public Vector3 locomotionHeadPositionOffset;

		[NonSerialized]
		[HideInInspector]
		public Vector3 headPosition;

		private Quaternion headRotation = Quaternion.identity;

		private Quaternion pelvisRotation = Quaternion.identity;

		private Quaternion anchorRelativeToPelvis = Quaternion.identity;

		private Quaternion pelvisRelativeRotation = Quaternion.identity;

		private Quaternion chestRelativeRotation = Quaternion.identity;

		private Vector3 headDeltaPosition;

		private Quaternion pelvisDeltaRotation = Quaternion.identity;

		private Quaternion chestTargetRotation = Quaternion.identity;

		private int pelvisIndex;

		private int spineIndex = 1;

		private int chestIndex = -1;

		private int neckIndex = -1;

		private int headIndex = -1;

		private float length;

		private bool hasChest;

		private bool hasNeck;

		private bool hasLegs;

		private float headHeight;

		private float sizeMlp;

		private Vector3 chestForward;

		public VirtualBone pelvis => bones[pelvisIndex];

		public VirtualBone firstSpineBone => bones[spineIndex];

		public VirtualBone chest
		{
			get
			{
				if (hasChest)
				{
					return bones[chestIndex];
				}
				return bones[spineIndex];
			}
		}

		private VirtualBone neck => bones[neckIndex];

		public VirtualBone head => bones[headIndex];

		public Quaternion anchorRotation { get; private set; }

		public Quaternion anchorRelativeToHead { get; private set; }

		protected override void LPLEDKMLCDE(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool IGFKPBJPEDH, bool IHFFHBBBMEI, bool NBLIMGCGGLG, bool GDEONNALMDM, bool JHIEDLGHHBA, int MBHCAICCNGL, int JFDBEBMJNEE)
		{
			Vector3 vector = OGJPBPCGEEF[JFDBEBMJNEE];
			Quaternion quaternion = NJOPPBAJANG[JFDBEBMJNEE];
			Vector3 vector2 = OGJPBPCGEEF[JFDBEBMJNEE + 1];
			Quaternion quaternion2 = NJOPPBAJANG[JFDBEBMJNEE + 1];
			Vector3 vector3 = OGJPBPCGEEF[JFDBEBMJNEE + 2];
			Quaternion quaternion3 = NJOPPBAJANG[JFDBEBMJNEE + 2];
			Vector3 oPADFCOKLIM = OGJPBPCGEEF[JFDBEBMJNEE + 3];
			Quaternion lLKOLAIIBDB = NJOPPBAJANG[JFDBEBMJNEE + 3];
			Vector3 vector4 = OGJPBPCGEEF[JFDBEBMJNEE + 4];
			Quaternion quaternion4 = NJOPPBAJANG[JFDBEBMJNEE + 4];
			hasLegs = JHIEDLGHHBA;
			if (!IGFKPBJPEDH)
			{
				vector3 = vector2;
				quaternion3 = quaternion2;
			}
			if (!initiated)
			{
				hasChest = IGFKPBJPEDH;
				hasNeck = IHFFHBBBMEI;
				headHeight = GABLKEBLHNF.KGPBPOKPDNF(vector4 - OGJPBPCGEEF[0], NJOPPBAJANG[0] * Vector3.up, 1f).magnitude;
				int num = 3;
				if (IGFKPBJPEDH)
				{
					num++;
				}
				if (IHFFHBBBMEI)
				{
					num++;
				}
				bones = new VirtualBone[num];
				chestIndex = ((!IGFKPBJPEDH) ? 1 : 2);
				neckIndex = 1;
				if (IGFKPBJPEDH)
				{
					neckIndex++;
				}
				if (IHFFHBBBMEI)
				{
					neckIndex++;
				}
				headIndex = 2;
				if (IGFKPBJPEDH)
				{
					headIndex++;
				}
				if (IHFFHBBBMEI)
				{
					headIndex++;
				}
				bones[0] = new VirtualBone(vector, quaternion);
				bones[1] = new VirtualBone(vector2, quaternion2);
				if (IGFKPBJPEDH)
				{
					bones[chestIndex] = new VirtualBone(vector3, quaternion3);
				}
				if (IHFFHBBBMEI)
				{
					bones[neckIndex] = new VirtualBone(oPADFCOKLIM, lLKOLAIIBDB);
				}
				bones[headIndex] = new VirtualBone(vector4, quaternion4);
				pelvisRotationOffset = Quaternion.identity;
				chestRotationOffset = Quaternion.identity;
				headRotationOffset = Quaternion.identity;
				anchorRelativeToHead = Quaternion.Inverse(quaternion4) * NJOPPBAJANG[0];
				anchorRelativeToPelvis = Quaternion.Inverse(quaternion) * NJOPPBAJANG[0];
				faceDirection = NJOPPBAJANG[0] * Vector3.forward;
				IKPositionHead = vector4;
				IKRotationHead = quaternion4;
				IKPositionPelvis = vector;
				IKRotationPelvis = quaternion;
				goalPositionChest = vector3 + NJOPPBAJANG[0] * Vector3.forward;
			}
			pelvisRelativeRotation = Quaternion.Inverse(quaternion4) * quaternion;
			chestRelativeRotation = Quaternion.Inverse(quaternion4) * quaternion3;
			chestForward = Quaternion.Inverse(quaternion3) * (NJOPPBAJANG[0] * Vector3.forward);
			bones[0].DIIELFEDCEA(vector, quaternion);
			bones[1].DIIELFEDCEA(vector2, quaternion2);
			if (IGFKPBJPEDH)
			{
				bones[chestIndex].DIIELFEDCEA(vector3, quaternion3);
			}
			if (IHFFHBBBMEI)
			{
				bones[neckIndex].DIIELFEDCEA(oPADFCOKLIM, lLKOLAIIBDB);
			}
			bones[headIndex].DIIELFEDCEA(vector4, quaternion4);
			float num2 = Vector3.Distance(vector, vector4);
			sizeMlp = num2 / 0.7f;
		}

		private void OKIILKHCINN(Leg[] NFMJKLOOJEA, Vector3 APFNHKFLFMG, Quaternion KNAPLIAGEJJ, float NLEPJEHDPIN)
		{
			Vector3 solverPosition = head.solverPosition;
			KNAPLIAGEJJ = KHMMPHLJJLJ.ECOOKIMEMOB(KNAPLIAGEJJ, chestClampWeight, 2);
			Quaternion a = Quaternion.Slerp(Quaternion.identity, KNAPLIAGEJJ, bodyRotStiffness * rotationWeight);
			a = Quaternion.Slerp(a, KHMMPHLJJLJ.BOBLJGPKCMG(pelvis.solverRotation, IKRotationPelvis), pelvisRotationWeight);
			VirtualBone.DCHGAFEAKIJ(bones, 0, pelvis.solverPosition, pelvisRotationOffset * a);
			APFNHKFLFMG -= head.solverPosition - solverPosition;
			Vector3 vector = rootRotation * Vector3.forward;
			float num = GABLKEBLHNF.KGPBPOKPDNF(APFNHKFLFMG, rootRotation * Vector3.up, 1f).magnitude;
			if (NLEPJEHDPIN > 0f)
			{
				num /= NLEPJEHDPIN;
			}
			float num2 = num * (0f - moveBodyBackWhenCrouching) * headHeight;
			APFNHKFLFMG += vector * num2;
			BKCHJNBADJM(BDFFPGJGLDF(NFMJKLOOJEA, pelvis.solverPosition + APFNHKFLFMG * bodyPosStiffness * positionWeight, CLMLEDKPABF: false));
		}

		public void KLADNBPMKEM(Leg[] NFMJKLOOJEA, bool HEFKPBIKNBA, bool CLMLEDKPABF, Vector3 MKEMAJFGGCH, float IEPEBCKJHKF)
		{
			Vector3 vector = (headPosition + MKEMAJFGGCH - head.solverPosition) * IEPEBCKJHKF;
			Vector3 vector2 = pelvis.solverPosition + vector;
			BKCHJNBADJM(HEFKPBIKNBA ? BDFFPGJGLDF(NFMJKLOOJEA, vector2, CLMLEDKPABF) : vector2);
		}

		public override void JJLEEIADGNJ()
		{
			if (headTarget != null)
			{
				IKPositionHead = headTarget.position;
				IKRotationHead = headTarget.rotation;
			}
			if (chestGoal != null)
			{
				goalPositionChest = chestGoal.position;
			}
			if (pelvisTarget != null)
			{
				IKPositionPelvis = pelvisTarget.position;
				IKRotationPelvis = pelvisTarget.rotation;
			}
			headPosition = GABLKEBLHNF.AFNKAFAGNIB(head.solverPosition, IKPositionHead, positionWeight);
			headRotation = KHMMPHLJJLJ.AFNKAFAGNIB(head.solverRotation, IKRotationHead, rotationWeight);
			pelvisRotation = KHMMPHLJJLJ.AFNKAFAGNIB(pelvis.solverRotation, IKRotationPelvis, rotationWeight);
		}

		private void NMCFEJMJADC(VirtualBone LCHNDONNAPB, Arm[] HLCALNNNEJE)
		{
			chestTargetRotation = headRotation * chestRelativeRotation;
			PPJJBBAHEMM(ref chestTargetRotation, HLCALNNNEJE);
			faceDirection = Vector3.Cross(anchorRotation * Vector3.right, LCHNDONNAPB.readRotation * Vector3.up) + anchorRotation * Vector3.forward;
		}

		private void IMCKNIPHILC(VirtualBone[] MNDEJEILIJC, int FNAOEBKCKEC, int EGFILAMMODB, Quaternion AELNFPKJPCK, Quaternion CFAMCHLGEMI, float FNDDFPIMMFK, bool EMDNNJEGOJA, float IEPEBCKJHKF)
		{
			if (IEPEBCKJHKF <= 0f || MNDEJEILIJC.Length == 0)
			{
				return;
			}
			int num = EGFILAMMODB + 1 - FNAOEBKCKEC;
			if (num < 1)
			{
				return;
			}
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(MNDEJEILIJC[EGFILAMMODB].solverRotation, AELNFPKJPCK);
			lLKOLAIIBDB = KHMMPHLJJLJ.ECOOKIMEMOB(lLKOLAIIBDB, FNDDFPIMMFK, 2);
			float num2 = (EMDNNJEGOJA ? (1f / (float)num) : 0f);
			for (int i = FNAOEBKCKEC; i < EGFILAMMODB + 1; i++)
			{
				if (!EMDNNJEGOJA)
				{
					if (num == 1)
					{
						num2 = 1f;
					}
					else if (num == 2)
					{
						num2 = ((i == 0) ? 0.2f : 0.8f);
					}
					else if (num == 3)
					{
						num2 = i switch
						{
							0 => 0.15f, 
							1 => 0.4f, 
							_ => 0.45f, 
						};
					}
					else if (num > 3)
					{
						num2 = 1f / (float)num;
					}
				}
				VirtualBone.DCHGAFEAKIJ(MNDEJEILIJC, i, MNDEJEILIJC[i].solverPosition, Quaternion.Slerp(Quaternion.Slerp(Quaternion.identity, CFAMCHLGEMI, num2), lLKOLAIIBDB, num2 * IEPEBCKJHKF));
			}
		}

		public void JBAIHBCCAKG(VirtualBone LCHNDONNAPB, Leg[] NFMJKLOOJEA, Arm[] HLCALNNNEJE, float NLEPJEHDPIN)
		{
			NMCFEJMJADC(LCHNDONNAPB, HLCALNNNEJE);
			if (maxRootAngle < 180f)
			{
				Vector3 vector = faceDirection;
				if (rootHeadingOffset != 0f)
				{
					vector = Quaternion.AngleAxis(rootHeadingOffset, Vector3.up) * vector;
				}
				Vector3 vector2 = Quaternion.Inverse(LCHNDONNAPB.solverRotation) * vector;
				float num = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
				float angle = 0f;
				float num2 = maxRootAngle;
				if (num > num2)
				{
					angle = num - num2;
				}
				if (num < 0f - num2)
				{
					angle = num + num2;
				}
				LCHNDONNAPB.solverRotation = Quaternion.AngleAxis(angle, LCHNDONNAPB.readRotation * Vector3.up) * LCHNDONNAPB.solverRotation;
			}
			Vector3 solverPosition = pelvis.solverPosition;
			Vector3 mFKNBNIPHIP = LCHNDONNAPB.solverRotation * Vector3.up;
			OKIILKHCINN(NFMJKLOOJEA, headDeltaPosition, pelvisDeltaRotation, NLEPJEHDPIN);
			LFMKLMBACAN(solverPosition, mFKNBNIPHIP, positionWeight);
			IMCKNIPHILC(bones, pelvisIndex, chestIndex, chestTargetRotation, chestRotationOffset, chestClampWeight, EMDNNJEGOJA: false, neckStiffness * rotationWeight);
			if (LOD < 1 && chestGoalWeight > 0f)
			{
				Quaternion aELNFPKJPCK = Quaternion.FromToRotation(bones[chestIndex].solverRotation * chestForward, goalPositionChest - bones[chestIndex].solverPosition) * bones[chestIndex].solverRotation;
				IMCKNIPHILC(bones, pelvisIndex, chestIndex, aELNFPKJPCK, chestRotationOffset, chestClampWeight, EMDNNJEGOJA: false, chestGoalWeight * rotationWeight);
			}
			KLADNBPMKEM(NFMJKLOOJEA, HEFKPBIKNBA: false, CLMLEDKPABF: false, Vector3.zero, positionWeight);
			if (LOD < 1)
			{
				LFMKLMBACAN(solverPosition, mFKNBNIPHIP, positionWeight);
			}
			IMCKNIPHILC(bones, neckIndex, headIndex, headRotation, headClampWeight, EMDNNJEGOJA: true, rotationWeight);
			FKBMLCBAMHO();
		}

		private void LFMKLMBACAN(Vector3 IKGDPNBJLED, Vector3 MFKNBNIPHIP, float HKBKMKOIBMD)
		{
			Vector3 kBMIOPOODDH = Vector3.Lerp(pelvis.solverPosition, IKGDPNBJLED, maintainPelvisPosition) + pelvisPositionOffset;
			Vector3 aIKBEILBMJH = headPosition - chestPositionOffset;
			Vector3 zero = Vector3.zero;
			float jKGKBGCPPDN = Vector3.Distance(bones[0].solverPosition, bones[bones.Length - 1].solverPosition);
			VirtualBone.ONCJKLFKJFI(bones, kBMIOPOODDH, aIKBEILBMJH, HKBKMKOIBMD, 1f, 1, jKGKBGCPPDN, zero);
		}

		public override void PEIBLNFLPCH(float NLEPJEHDPIN)
		{
			headPosition += headPositionOffset;
			float num = minHeadHeight * NLEPJEHDPIN;
			Vector3 vector = rootRotation * Vector3.up;
			if (vector == Vector3.up)
			{
				headPosition.y = Math.Max(rootPosition.y + num, headPosition.y);
			}
			else
			{
				Vector3 vector2 = headPosition - rootPosition;
				Vector3 vector3 = GABLKEBLHNF.LJFPOOKIIOM(vector2, vector, 1f);
				Vector3 vector4 = vector2 - vector3;
				if (Vector3.Dot(vector4, vector) > 0f)
				{
					if (vector4.magnitude < num)
					{
						vector4 = vector4.normalized * num;
					}
				}
				else
				{
					vector4 = -vector4.normalized * num;
				}
				headPosition = rootPosition + vector3 + vector4;
			}
			headRotation = headRotationOffset * headRotation;
			headDeltaPosition = headPosition - head.solverPosition;
			pelvisDeltaRotation = KHMMPHLJJLJ.BOBLJGPKCMG(pelvis.solverRotation, headRotation * pelvisRelativeRotation);
			if (pelvisRotationWeight <= 0f)
			{
				anchorRotation = headRotation * anchorRelativeToHead;
			}
			else if (pelvisRotationWeight > 0f && pelvisRotationWeight < 1f)
			{
				anchorRotation = Quaternion.Lerp(headRotation * anchorRelativeToHead, pelvisRotation * anchorRelativeToPelvis, pelvisRotationWeight);
			}
			else if (pelvisRotationWeight >= 1f)
			{
				anchorRotation = pelvisRotation * anchorRelativeToPelvis;
			}
		}

		private void IMCKNIPHILC(VirtualBone[] MNDEJEILIJC, int FNAOEBKCKEC, int EGFILAMMODB, Quaternion AELNFPKJPCK, float FNDDFPIMMFK, bool EMDNNJEGOJA, float IEPEBCKJHKF)
		{
			if (IEPEBCKJHKF <= 0f || MNDEJEILIJC.Length == 0)
			{
				return;
			}
			int num = EGFILAMMODB + 1 - FNAOEBKCKEC;
			if (num < 1)
			{
				return;
			}
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(MNDEJEILIJC[EGFILAMMODB].solverRotation, AELNFPKJPCK);
			lLKOLAIIBDB = KHMMPHLJJLJ.ECOOKIMEMOB(lLKOLAIIBDB, FNDDFPIMMFK, 2);
			float num2 = (EMDNNJEGOJA ? (1f / (float)num) : 0f);
			for (int i = FNAOEBKCKEC; i < EGFILAMMODB + 1; i++)
			{
				if (!EMDNNJEGOJA)
				{
					num2 = Mathf.Clamp((i - FNAOEBKCKEC + 1) / num, 0f, 1f);
				}
				VirtualBone.DCHGAFEAKIJ(MNDEJEILIJC, i, MNDEJEILIJC[i].solverPosition, Quaternion.Slerp(Quaternion.identity, lLKOLAIIBDB, num2 * IEPEBCKJHKF));
			}
		}

		private Vector3 BDFFPGJGLDF(Leg[] NFMJKLOOJEA, Vector3 COOANPFGIGB, bool CLMLEDKPABF, int PMFCDEBFDEF = 2)
		{
			if (!hasLegs)
			{
				return COOANPFGIGB;
			}
			if (CLMLEDKPABF)
			{
				Leg[] array = NFMJKLOOJEA;
				foreach (Leg leg in array)
				{
					leg.currentMag = Vector3.Distance(leg.thigh.solverPosition, leg.lastBone.solverPosition);
				}
			}
			for (int j = 0; j < PMFCDEBFDEF; j++)
			{
				Leg[] array = NFMJKLOOJEA;
				foreach (Leg leg2 in array)
				{
					Vector3 vector = COOANPFGIGB - pelvis.solverPosition;
					Vector3 vector2 = leg2.thigh.solverPosition + vector;
					Vector3 vector3 = vector2 - leg2.position;
					float maxLength = (CLMLEDKPABF ? leg2.currentMag : leg2.mag);
					Vector3 vector4 = leg2.position + Vector3.ClampMagnitude(vector3, maxLength);
					COOANPFGIGB += vector4 - vector2;
				}
			}
			return COOANPFGIGB;
		}

		public override void HCIPKFHDOHL()
		{
			pelvisPositionOffset = Vector3.zero;
			chestPositionOffset = Vector3.zero;
			headPositionOffset = locomotionHeadPositionOffset;
			pelvisRotationOffset = Quaternion.identity;
			chestRotationOffset = Quaternion.identity;
			headRotationOffset = Quaternion.identity;
		}

		private void FKBMLCBAMHO()
		{
			if (pelvisPositionWeight > 0f)
			{
				Quaternion solverRotation = head.solverRotation;
				Vector3 vector = (IKPositionPelvis + pelvisPositionOffset - pelvis.solverPosition) * pelvisPositionWeight;
				VirtualBone[] array = bones;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].solverPosition += vector;
				}
				Vector3 oPIHLELLJLC = anchorRotation * Vector3.right;
				if (hasChest && hasNeck)
				{
					VirtualBone.ICKPDNIEKHL(bones, spineIndex, chestIndex, headIndex, headPosition, oPIHLELLJLC, pelvisPositionWeight * 0.9f);
					VirtualBone.ICKPDNIEKHL(bones, chestIndex, neckIndex, headIndex, headPosition, oPIHLELLJLC, pelvisPositionWeight);
				}
				else if (hasChest && !hasNeck)
				{
					VirtualBone.ICKPDNIEKHL(bones, spineIndex, chestIndex, headIndex, headPosition, oPIHLELLJLC, pelvisPositionWeight);
				}
				else if (!hasChest && hasNeck)
				{
					VirtualBone.ICKPDNIEKHL(bones, spineIndex, neckIndex, headIndex, headPosition, oPIHLELLJLC, pelvisPositionWeight);
				}
				else if (!hasNeck && !hasChest)
				{
					VirtualBone.ICKPDNIEKHL(bones, pelvisIndex, spineIndex, headIndex, headPosition, oPIHLELLJLC, pelvisPositionWeight);
				}
				head.solverRotation = solverRotation;
			}
		}

		public override void KKOFLOEDLCF(ref Vector3[] DLNDDBDHHJE, ref Quaternion[] CLAABICDPFI)
		{
			DLNDDBDHHJE[index] = bones[0].solverPosition;
			CLAABICDPFI[index] = bones[0].solverRotation;
			CLAABICDPFI[index + 1] = bones[1].solverRotation;
			if (hasChest)
			{
				CLAABICDPFI[index + 2] = bones[chestIndex].solverRotation;
			}
			if (hasNeck)
			{
				CLAABICDPFI[index + 3] = bones[neckIndex].solverRotation;
			}
			CLAABICDPFI[index + 4] = bones[headIndex].solverRotation;
		}

		private void PPJJBBAHEMM(ref Quaternion FLAEDLKABAI, Arm[] HLCALNNNEJE)
		{
			if (LOD <= 0)
			{
				Quaternion quaternion = Quaternion.Inverse(anchorRotation);
				Vector3 vector = quaternion * (HLCALNNNEJE[0].position - headPosition) / sizeMlp;
				Vector3 vector2 = quaternion * (HLCALNNNEJE[1].position - headPosition) / sizeMlp;
				Vector3 forward = Vector3.forward;
				forward.x += vector.x * Mathf.Abs(vector.x);
				forward.x += vector.z * Mathf.Abs(vector.z);
				forward.x += vector2.x * Mathf.Abs(vector2.x);
				forward.x -= vector2.z * Mathf.Abs(vector2.z);
				forward.x *= 5f * rotateChestByHands;
				Quaternion quaternion2 = Quaternion.AngleAxis(Mathf.Atan2(forward.x, forward.z) * 57.29578f, rootRotation * Vector3.up);
				FLAEDLKABAI = quaternion2 * FLAEDLKABAI;
				Vector3 up = Vector3.up;
				up.x += vector.y;
				up.x -= vector2.y;
				up.x *= 0.5f * rotateChestByHands;
				quaternion2 = Quaternion.AngleAxis(Mathf.Atan2(up.x, up.y) * 57.29578f, rootRotation * Vector3.back);
				FLAEDLKABAI = quaternion2 * FLAEDLKABAI;
			}
		}
	}

	[Serializable]
	public enum PositionOffset
	{
		Pelvis,
		Chest,
		Head,
		LeftHand,
		RightHand,
		LeftFoot,
		RightFoot,
		LeftHeel,
		RightHeel
	}

	[Serializable]
	public enum RotationOffset
	{
		Pelvis,
		Chest,
		Head
	}

	[Serializable]
	public class VirtualBone
	{
		public Vector3 readPosition;

		public Quaternion readRotation;

		public Vector3 solverPosition;

		public Quaternion solverRotation;

		public float length;

		public float sqrMag;

		public Vector3 axis;

		public static void ONCJKLFKJFI(VirtualBone[] MNDEJEILIJC, Vector3 KBMIOPOODDH, Vector3 AIKBEILBMJH, float HKBKMKOIBMD, float DACDECGBGDO, int CGGKIDFEOPB, float JKGKBGCPPDN, Vector3 JIHGANFCKMH)
		{
			if (HKBKMKOIBMD <= 0f)
			{
				return;
			}
			if (DACDECGBGDO > 0f)
			{
				Vector3 vector = AIKBEILBMJH - KBMIOPOODDH;
				float magnitude = vector.magnitude;
				Vector3 b = KBMIOPOODDH + vector / magnitude * Mathf.Max(JKGKBGCPPDN * DACDECGBGDO, magnitude);
				AIKBEILBMJH = Vector3.Lerp(AIKBEILBMJH, b, HKBKMKOIBMD);
			}
			for (int i = 0; i < CGGKIDFEOPB; i++)
			{
				MNDEJEILIJC[MNDEJEILIJC.Length - 1].solverPosition = Vector3.Lerp(MNDEJEILIJC[MNDEJEILIJC.Length - 1].solverPosition, AIKBEILBMJH, HKBKMKOIBMD);
				for (int num = MNDEJEILIJC.Length - 2; num > -1; num--)
				{
					MNDEJEILIJC[num].solverPosition = ONPCFLBJPBM(MNDEJEILIJC[num].solverPosition, MNDEJEILIJC[num + 1].solverPosition, MNDEJEILIJC[num].length);
				}
				if (i == 0)
				{
					for (int j = 0; j < MNDEJEILIJC.Length; j++)
					{
						MNDEJEILIJC[j].solverPosition += JIHGANFCKMH;
					}
				}
				MNDEJEILIJC[0].solverPosition = KBMIOPOODDH;
				for (int k = 1; k < MNDEJEILIJC.Length; k++)
				{
					MNDEJEILIJC[k].solverPosition = ONPCFLBJPBM(MNDEJEILIJC[k].solverPosition, MNDEJEILIJC[k - 1].solverPosition, MNDEJEILIJC[k - 1].length);
				}
			}
			for (int l = 0; l < MNDEJEILIJC.Length - 1; l++)
			{
				BGDPNMOKDBA(MNDEJEILIJC, l, MNDEJEILIJC[l + 1].solverPosition);
			}
		}

		public static float JJLEEIADGNJ(ref VirtualBone[] MNDEJEILIJC)
		{
			float num = 0f;
			for (int i = 0; i < MNDEJEILIJC.Length; i++)
			{
				if (i < MNDEJEILIJC.Length - 1)
				{
					MNDEJEILIJC[i].sqrMag = (MNDEJEILIJC[i + 1].solverPosition - MNDEJEILIJC[i].solverPosition).sqrMagnitude;
					MNDEJEILIJC[i].length = Mathf.Sqrt(MNDEJEILIJC[i].sqrMag);
					num += MNDEJEILIJC[i].length;
					MNDEJEILIJC[i].axis = Quaternion.Inverse(MNDEJEILIJC[i].solverRotation) * (MNDEJEILIJC[i + 1].solverPosition - MNDEJEILIJC[i].solverPosition);
				}
				else
				{
					MNDEJEILIJC[i].sqrMag = 0f;
					MNDEJEILIJC[i].length = 0f;
				}
			}
			return num;
		}

		public static void BPDALEJBNMO(VirtualBone[] MNDEJEILIJC, int JFDBEBMJNEE, Quaternion LLKOLAIIBDB)
		{
			Quaternion lLKOLAIIBDB = KHMMPHLJJLJ.BOBLJGPKCMG(MNDEJEILIJC[JFDBEBMJNEE].solverRotation, LLKOLAIIBDB);
			DCHGAFEAKIJ(MNDEJEILIJC, JFDBEBMJNEE, MNDEJEILIJC[JFDBEBMJNEE].solverPosition, lLKOLAIIBDB);
		}

		private static Vector3 ENKGLHIIHLA(Vector3 MAFGBGEHLBJ, float KJINAOGAFHF, Vector3 MONIADGKGIK, float HIJHAOPDCHD, float MFNIOBDKFAA)
		{
			//IL_0039: Invalid comparison between Unknown and I4
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_0009: Invalid comparison between Unknown and I4
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I8
			//IL_0048: Invalid comparison between Unknown and I4
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between F8 and I4
			//IL_001c: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				if ((int)/*Error near IL_0008: Stack underflow*/ >= (int)(short)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000b: Stack underflow*/ >= 1)
				{
					if (/*Error near IL_000d: Stack underflow*/ != /*Error near IL_000d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((long)/*Error near IL_0010: Stack underflow*/ <= (long)/*Error near IL_000e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0012: Stack underflow*/ == /*Error near IL_0012: Stack underflow*/)
					{
						if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
						{
							if ((double)(int)/*Error near IL_0015: Stack underflow*/ < -1.0 || /*Error near IL_001b: Stack underflow*/< /*Error near IL_001b: Stack underflow*/)
							{
								goto IL_004c;
							}
							if ((int)/*Error near IL_001e: Stack underflow*/ >= 1)
							{
								/*Error near IL_001e: Unknown opcode: 0xB0*/;
							}
						}
						else if ((int)/*Error near IL_0057: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_0057;
					}
					if ((int)/*Error near IL_004a: Stack underflow*/ != 4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004c: Stack underflow*/ < /*Error near IL_004c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					goto IL_004c;
				}
				_ = /*Error near IL_0044: Stack underflow*/>> 7;
				/*Error near IL_0044: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003b: Stack underflow*/ > 6)
			{
				/*Error near IL_003b: Not a type handle*/;
			}
			if (/*Error near IL_004d: Stack underflow*/ < /*Error near IL_004d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004f: Stack underflow*/ >= /*Error near IL_004f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_004f: Unknown opcode: 0xE7*/;
			IL_0057:
			if (/*Error near IL_0058: Stack underflow*/ > /*Error near IL_0058: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
			IL_004c:
			if (/*Error near IL_004e: Stack underflow*/ >= /*Error near IL_004e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0053: Stack underflow*/ > /*Error near IL_0053: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0057: Stack underflow*/ != (/*Error near IL_0055: Stack underflow*/ & 2))
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_0057;
		}

		public VirtualBone(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
		{
			DIIELFEDCEA(OPADFCOKLIM, LLKOLAIIBDB);
		}

		public static void BGDPNMOKDBA(VirtualBone[] MNDEJEILIJC, int JFDBEBMJNEE, Vector3 LMKIOJCJNDA, float HKBKMKOIBMD = 1f)
		{
			if (!(HKBKMKOIBMD <= 0f))
			{
				Quaternion quaternion = Quaternion.FromToRotation(MNDEJEILIJC[JFDBEBMJNEE].solverRotation * MNDEJEILIJC[JFDBEBMJNEE].axis, LMKIOJCJNDA - MNDEJEILIJC[JFDBEBMJNEE].solverPosition);
				if (HKBKMKOIBMD < 1f)
				{
					quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD);
				}
				for (int i = JFDBEBMJNEE; i < MNDEJEILIJC.Length; i++)
				{
					MNDEJEILIJC[i].solverRotation = quaternion * MNDEJEILIJC[i].solverRotation;
				}
			}
		}

		public static void BMIHCKMIAML(VirtualBone[] MNDEJEILIJC, int JFDBEBMJNEE, Quaternion LLKOLAIIBDB)
		{
			for (int i = JFDBEBMJNEE; i < MNDEJEILIJC.Length; i++)
			{
				if (MNDEJEILIJC[i] != null)
				{
					Vector3 vector = MNDEJEILIJC[i].solverPosition - MNDEJEILIJC[JFDBEBMJNEE].solverPosition;
					MNDEJEILIJC[i].solverPosition = MNDEJEILIJC[JFDBEBMJNEE].solverPosition + LLKOLAIIBDB * vector;
					MNDEJEILIJC[i].solverRotation = LLKOLAIIBDB * MNDEJEILIJC[i].solverRotation;
				}
			}
		}

		public static void EEGBGIEKLPI(VirtualBone[] MNDEJEILIJC, Vector3 AIKBEILBMJH, float HKBKMKOIBMD, int CGGKIDFEOPB)
		{
			if (HKBKMKOIBMD <= 0f)
			{
				return;
			}
			for (int i = 0; i < CGGKIDFEOPB; i++)
			{
				for (int num = MNDEJEILIJC.Length - 2; num > -1; num--)
				{
					Vector3 fromDirection = MNDEJEILIJC[MNDEJEILIJC.Length - 1].solverPosition - MNDEJEILIJC[num].solverPosition;
					Vector3 toDirection = AIKBEILBMJH - MNDEJEILIJC[num].solverPosition;
					Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection);
					if (HKBKMKOIBMD >= 1f)
					{
						BMIHCKMIAML(MNDEJEILIJC, num, quaternion);
					}
					else
					{
						BMIHCKMIAML(MNDEJEILIJC, num, Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD));
					}
				}
			}
		}

		public void DIIELFEDCEA(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
		{
			readPosition = OPADFCOKLIM;
			readRotation = LLKOLAIIBDB;
			solverPosition = OPADFCOKLIM;
			solverRotation = LLKOLAIIBDB;
		}

		public static void BMIHCKMIAML(VirtualBone[] MNDEJEILIJC, Quaternion LLKOLAIIBDB)
		{
			for (int i = 0; i < MNDEJEILIJC.Length; i++)
			{
				if (MNDEJEILIJC[i] != null)
				{
					if (i > 0)
					{
						Vector3 vector = MNDEJEILIJC[i].solverPosition - MNDEJEILIJC[0].solverPosition;
						MNDEJEILIJC[i].solverPosition = MNDEJEILIJC[0].solverPosition + LLKOLAIIBDB * vector;
					}
					MNDEJEILIJC[i].solverRotation = LLKOLAIIBDB * MNDEJEILIJC[i].solverRotation;
				}
			}
		}

		public static void DCHGAFEAKIJ(VirtualBone[] MNDEJEILIJC, int JFDBEBMJNEE, Vector3 PLBJLNMMDCI, Quaternion LLKOLAIIBDB)
		{
			for (int i = JFDBEBMJNEE; i < MNDEJEILIJC.Length; i++)
			{
				if (MNDEJEILIJC[i] != null)
				{
					Vector3 vector = MNDEJEILIJC[i].solverPosition - PLBJLNMMDCI;
					MNDEJEILIJC[i].solverPosition = PLBJLNMMDCI + LLKOLAIIBDB * vector;
					MNDEJEILIJC[i].solverRotation = LLKOLAIIBDB * MNDEJEILIJC[i].solverRotation;
				}
			}
		}

		private static Vector3 ONPCFLBJPBM(Vector3 IFGBNJHLALG, Vector3 PDGHBPFFIJB, float JKGKBGCPPDN)
		{
			return PDGHBPFFIJB + (IFGBNJHLALG - PDGHBPFFIJB).normalized * JKGKBGCPPDN;
		}

		public static void ICKPDNIEKHL(VirtualBone[] MNDEJEILIJC, int LAPECPONGPF, int HDONKAAPFGN, int GMHDEKFFAEH, Vector3 AIKBEILBMJH, Vector3 OPIHLELLJLC, float HKBKMKOIBMD)
		{
			if (HKBKMKOIBMD <= 0f)
			{
				return;
			}
			AIKBEILBMJH = Vector3.Lerp(MNDEJEILIJC[GMHDEKFFAEH].solverPosition, AIKBEILBMJH, HKBKMKOIBMD);
			Vector3 vector = AIKBEILBMJH - MNDEJEILIJC[LAPECPONGPF].solverPosition;
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude != 0f)
			{
				float kJINAOGAFHF = Mathf.Sqrt(sqrMagnitude);
				float sqrMagnitude2 = (MNDEJEILIJC[HDONKAAPFGN].solverPosition - MNDEJEILIJC[LAPECPONGPF].solverPosition).sqrMagnitude;
				float sqrMagnitude3 = (MNDEJEILIJC[GMHDEKFFAEH].solverPosition - MNDEJEILIJC[HDONKAAPFGN].solverPosition).sqrMagnitude;
				Vector3 mONIADGKGIK = Vector3.Cross(vector, OPIHLELLJLC);
				Vector3 toDirection = ENKGLHIIHLA(vector, kJINAOGAFHF, mONIADGKGIK, sqrMagnitude2, sqrMagnitude3);
				Quaternion quaternion = Quaternion.FromToRotation(MNDEJEILIJC[HDONKAAPFGN].solverPosition - MNDEJEILIJC[LAPECPONGPF].solverPosition, toDirection);
				if (HKBKMKOIBMD < 1f)
				{
					quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, HKBKMKOIBMD);
				}
				DCHGAFEAKIJ(MNDEJEILIJC, LAPECPONGPF, MNDEJEILIJC[LAPECPONGPF].solverPosition, quaternion);
				Quaternion quaternion2 = Quaternion.FromToRotation(MNDEJEILIJC[GMHDEKFFAEH].solverPosition - MNDEJEILIJC[HDONKAAPFGN].solverPosition, AIKBEILBMJH - MNDEJEILIJC[HDONKAAPFGN].solverPosition);
				if (HKBKMKOIBMD < 1f)
				{
					quaternion2 = Quaternion.Lerp(Quaternion.identity, quaternion2, HKBKMKOIBMD);
				}
				DCHGAFEAKIJ(MNDEJEILIJC, HDONKAAPFGN, MNDEJEILIJC[HDONKAAPFGN].solverPosition, quaternion2);
			}
		}
	}

	private Transform[] solverTransforms = new Transform[0];

	private bool hasChest;

	private bool hasNeck;

	private bool hasShoulders;

	private bool hasToes;

	private bool hasLegs;

	private Vector3[] readPositions = new Vector3[0];

	private Quaternion[] readRotations = new Quaternion[0];

	private Vector3[] solvedPositions = new Vector3[22];

	private Quaternion[] solvedRotations = new Quaternion[22];

	private Quaternion[] defaultLocalRotations = new Quaternion[21];

	private Vector3[] defaultLocalPositions = new Vector3[21];

	private Vector3 rootV;

	private Vector3 rootVelocity;

	private Vector3 bodyOffset;

	private int supportLegIndex;

	private int lastLOD;

	[Tooltip("LOD 0: Full quality solving. LOD 1: Shoulder solving, stretching plant feet disabled, spine solving quality reduced. This provides about 30% of performance gain. LOD 2: Culled, but updating root position and rotation if locomotion is enabled.")]
	[Range(0f, 2f)]
	public int LOD;

	[Tooltip("Scale of the character. Value of 1 means normal adult human size.")]
	public float scale = 1f;

	[Tooltip("If true, will keep the toes planted even if head target is out of reach, so this can cause the camera to exit the head if it is too high for the model to reach. Enabling this increases the cost of the solver as the legs will have to be solved multiple times.")]
	public bool plantFeet = true;

	[Tooltip("The spine solver.")]
	public Spine spine = new Spine();

	[Tooltip("The left arm solver.")]
	public Arm leftArm = new Arm();

	[Tooltip("The right arm solver.")]
	public Arm rightArm = new Arm();

	[Tooltip("The left leg solver.")]
	public Leg leftLeg = new Leg();

	[Tooltip("The right leg solver.")]
	public Leg rightLeg = new Leg();

	[Tooltip("Procedural leg shuffling for stationary VR games. Not designed for roomscale and thumbstick locomotion. For those it would be better to use a strafing locomotion blend tree to make the character follow the horizontal direction towards the HMD by root motion or script.")]
	public Locomotion locomotion = new Locomotion();

	private Leg[] legs = new Leg[2];

	private Arm[] arms = new Arm[2];

	private Vector3 headPosition;

	private Vector3 headDeltaPosition;

	private Vector3 raycastOriginPelvis;

	private Vector3 lastOffset;

	private Vector3 debugPos1;

	private Vector3 debugPos2;

	private Vector3 debugPos3;

	private Vector3 debugPos4;

	[HideInInspector]
	public VirtualBone rootBone { get; private set; }

	public void JOKGPCIJMEE(Vector3 APFNHKFLFMG, Quaternion KNAPLIAGEJJ, Vector3 INIEOAEGCGK)
	{
		locomotion.ONNMOKKIACO(APFNHKFLFMG);
		raycastOriginPelvis += APFNHKFLFMG;
		locomotion.DBOJKPOHLFE(KNAPLIAGEJJ, INIEOAEGCGK);
		spine.faceDirection = KNAPLIAGEJJ * spine.faceDirection;
	}

	public override bool AFFJPPPMDLD(ref string DKMPBDOFJNA)
	{
		if (solverTransforms == null || solverTransforms.Length == 0)
		{
			DKMPBDOFJNA = "Trying to initiate IKSolverVR with invalid bone references.";
			return false;
		}
		if (leftArm.wristToPalmAxis == Vector3.zero)
		{
			DKMPBDOFJNA = "Left arm 'Wrist To Palm Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the wrist towards the palm. If the arrow points away from the palm, axis must be negative.";
			return false;
		}
		if (rightArm.wristToPalmAxis == Vector3.zero)
		{
			DKMPBDOFJNA = "Right arm 'Wrist To Palm Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the wrist towards the palm. If the arrow points away from the palm, axis must be negative.";
			return false;
		}
		if (leftArm.palmToThumbAxis == Vector3.zero)
		{
			DKMPBDOFJNA = "Left arm 'Palm To Thumb Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the palm towards the thumb. If the arrow points away from the thumb, axis must be negative.";
			return false;
		}
		if (rightArm.palmToThumbAxis == Vector3.zero)
		{
			DKMPBDOFJNA = "Right arm 'Palm To Thumb Axis' needs to be set in VRIK. Please select the hand bone, set it to the axis that points from the palm towards the thumb. If the arrow points away from the thumb, axis must be negative.";
			return false;
		}
		return true;
	}

	public void JDAOOOLAIND(RotationOffset CFAMCHLGEMI, Quaternion IMBDBDFDNLH)
	{
		switch (CFAMCHLGEMI)
		{
		case RotationOffset.Pelvis:
			spine.pelvisRotationOffset = IMBDBDFDNLH * spine.pelvisRotationOffset;
			break;
		case RotationOffset.Chest:
			spine.chestRotationOffset = IMBDBDFDNLH * spine.chestRotationOffset;
			break;
		case RotationOffset.Head:
			spine.headRotationOffset = IMBDBDFDNLH * spine.headRotationOffset;
			break;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		if (IKPositionWeight > 0f)
		{
			if (LOD < 2)
			{
				bool flag = false;
				if (lastLOD != LOD && lastLOD == 2)
				{
					spine.faceDirection = rootBone.readRotation * Vector3.forward;
					if (hasLegs)
					{
						if (locomotion.weight > 0f)
						{
							root.position = new Vector3(spine.headTarget.position.x, root.position.y, spine.headTarget.position.z);
							Vector3 faceDirection = spine.faceDirection;
							faceDirection.y = 0f;
							root.rotation = Quaternion.LookRotation(faceDirection, root.up);
							JLIFAODOMEI();
							DIIELFEDCEA(readPositions, readRotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs);
							flag = true;
							locomotion.GGMBBFPLMHH(readPositions, readRotations);
						}
						raycastOriginPelvis = spine.pelvis.readPosition;
					}
				}
				if (!flag)
				{
					JLIFAODOMEI();
					DIIELFEDCEA(readPositions, readRotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs);
				}
				JBAIHBCCAKG();
				KKOFLOEDLCF();
				GHMALAGABDM();
			}
			else if (locomotion.weight > 0f)
			{
				root.position = new Vector3(spine.headTarget.position.x, root.position.y, spine.headTarget.position.z);
				Vector3 forward = spine.headTarget.rotation * spine.anchorRelativeToHead * Vector3.forward;
				forward.y = 0f;
				root.rotation = Quaternion.LookRotation(forward, root.up);
			}
		}
		lastLOD = LOD;
	}

	public void BFKEAAKHPGA(VRIK.References OMAPICLAIFM)
	{
		if (!OMAPICLAIFM.isFilled)
		{
			Debug.LogError("Invalid references, one or more Transforms are missing.");
			return;
		}
		solverTransforms = OMAPICLAIFM.CAIAOFOCAED();
		hasChest = solverTransforms[3] != null;
		hasNeck = solverTransforms[4] != null;
		hasShoulders = solverTransforms[6] != null && solverTransforms[10] != null;
		hasToes = solverTransforms[17] != null && solverTransforms[21] != null;
		hasLegs = solverTransforms[14] != null;
		readPositions = new Vector3[solverTransforms.Length];
		readRotations = new Quaternion[solverTransforms.Length];
		MGBDHPFNECB();
		BMEDCMIAKKI(OMAPICLAIFM, MALDGNKABHF: true);
	}

	private void KKOFLOEDLCF()
	{
		solvedPositions[0] = rootBone.solverPosition;
		solvedRotations[0] = rootBone.solverRotation;
		spine.KKOFLOEDLCF(ref solvedPositions, ref solvedRotations);
		if (hasLegs)
		{
			Leg[] array = legs;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].KKOFLOEDLCF(ref solvedPositions, ref solvedRotations);
			}
		}
		Arm[] array2 = arms;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].KKOFLOEDLCF(ref solvedPositions, ref solvedRotations);
		}
	}

	protected override void DFFODAOPDON()
	{
		JLIFAODOMEI();
		DIIELFEDCEA(readPositions, readRotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs);
	}

	private void JBAIHBCCAKG()
	{
		if (scale <= 0f)
		{
			Debug.LogError("VRIK solver scale <= 0, can not solve!");
			return;
		}
		spine.ONFJGNOANJG(LOD);
		Arm[] array = arms;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ONFJGNOANJG(LOD);
		}
		if (hasLegs)
		{
			Leg[] array2 = legs;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].ONFJGNOANJG(LOD);
			}
		}
		spine.JJLEEIADGNJ();
		array = arms;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].JJLEEIADGNJ();
		}
		if (hasLegs)
		{
			Leg[] array2 = legs;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].JJLEEIADGNJ();
			}
		}
		array = arms;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].PEIBLNFLPCH(scale);
		}
		spine.PEIBLNFLPCH(scale);
		spine.JBAIHBCCAKG(rootBone, legs, arms, scale);
		if (hasLegs && spine.pelvisPositionWeight > 0f && plantFeet)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("If VRIK 'Pelvis Position Weight' is > 0, 'Plant Feet' should be disabled to improve performance and stability.", root);
		}
		if (hasLegs && locomotion.weight > 0f)
		{
			Vector3 GBDEKABFKOE = Vector3.zero;
			Vector3 FIPEINPAIOB = Vector3.zero;
			Quaternion DDIIGLKEDEK = Quaternion.identity;
			Quaternion LCGLOPBKCKD = Quaternion.identity;
			float LCKIJEOAMID = 0f;
			float IHPHLLHFMGG = 0f;
			float AANJIPGBECF = 0f;
			float FGOGEAJBNHK = 0f;
			locomotion.JBAIHBCCAKG(rootBone, spine, leftLeg, rightLeg, leftArm, rightArm, supportLegIndex, out GBDEKABFKOE, out FIPEINPAIOB, out DDIIGLKEDEK, out LCGLOPBKCKD, out LCKIJEOAMID, out IHPHLLHFMGG, out AANJIPGBECF, out FGOGEAJBNHK, scale);
			GBDEKABFKOE += root.up * LCKIJEOAMID;
			FIPEINPAIOB += root.up * IHPHLLHFMGG;
			leftLeg.footPositionOffset += (GBDEKABFKOE - leftLeg.lastBone.solverPosition) * IKPositionWeight * (1f - leftLeg.positionWeight) * locomotion.weight;
			rightLeg.footPositionOffset += (FIPEINPAIOB - rightLeg.lastBone.solverPosition) * IKPositionWeight * (1f - rightLeg.positionWeight) * locomotion.weight;
			leftLeg.heelPositionOffset += root.up * AANJIPGBECF * locomotion.weight;
			rightLeg.heelPositionOffset += root.up * FGOGEAJBNHK * locomotion.weight;
			Quaternion b = KHMMPHLJJLJ.BOBLJGPKCMG(leftLeg.lastBone.solverRotation, DDIIGLKEDEK);
			Quaternion b2 = KHMMPHLJJLJ.BOBLJGPKCMG(rightLeg.lastBone.solverRotation, LCGLOPBKCKD);
			b = Quaternion.Lerp(Quaternion.identity, b, IKPositionWeight * (1f - leftLeg.rotationWeight) * locomotion.weight);
			b2 = Quaternion.Lerp(Quaternion.identity, b2, IKPositionWeight * (1f - rightLeg.rotationWeight) * locomotion.weight);
			leftLeg.footRotationOffset = b * leftLeg.footRotationOffset;
			rightLeg.footRotationOffset = b2 * rightLeg.footRotationOffset;
			Vector3 pLBJLNMMDCI = Vector3.Lerp(leftLeg.position + leftLeg.footPositionOffset, rightLeg.position + rightLeg.footPositionOffset, 0.5f);
			pLBJLNMMDCI = GABLKEBLHNF.EKNKKNAGJLN(pLBJLNMMDCI, rootBone.solverPosition, root.up);
			Vector3 a = rootBone.solverPosition + rootVelocity * Time.deltaTime * 2f * locomotion.weight;
			a = Vector3.Lerp(a, pLBJLNMMDCI, Time.deltaTime * locomotion.rootSpeed * locomotion.weight);
			rootBone.solverPosition = a;
			rootVelocity += (pLBJLNMMDCI - rootBone.solverPosition) * Time.deltaTime * 10f;
			Vector3 vector = GABLKEBLHNF.KGPBPOKPDNF(rootVelocity, root.up, 1f);
			rootVelocity -= vector;
			float num = Mathf.Min(LCKIJEOAMID + IHPHLLHFMGG, locomotion.maxBodyYOffset * scale);
			bodyOffset = Vector3.Lerp(bodyOffset, root.up * num, Time.deltaTime * 3f);
			bodyOffset = Vector3.Lerp(Vector3.zero, bodyOffset, locomotion.weight);
		}
		if (hasLegs)
		{
			Leg[] array2 = legs;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].PEIBLNFLPCH(scale);
			}
			if (!plantFeet || LOD > 0)
			{
				spine.KLADNBPMKEM(legs, HEFKPBIKNBA: false, CLMLEDKPABF: false, bodyOffset, 1f);
				array2 = legs;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].NKGOGMGADBH(spine.pelvis.solverPosition, spine.pelvis.solverRotation);
				}
				array2 = legs;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].JBAIHBCCAKG(BPFEHOBBNEF: true);
				}
			}
			else
			{
				for (int j = 0; j < 2; j++)
				{
					spine.KLADNBPMKEM(legs, HEFKPBIKNBA: true, CLMLEDKPABF: true, bodyOffset, 1f);
					array2 = legs;
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i].NKGOGMGADBH(spine.pelvis.solverPosition, spine.pelvis.solverRotation);
					}
					array2 = legs;
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i].JBAIHBCCAKG(j == 0);
					}
				}
			}
		}
		else
		{
			spine.KLADNBPMKEM(legs, HEFKPBIKNBA: false, CLMLEDKPABF: false, bodyOffset, 1f);
		}
		for (int k = 0; k < arms.Length; k++)
		{
			arms[k].NKGOGMGADBH(spine.chest.solverPosition, spine.chest.solverRotation);
		}
		for (int l = 0; l < arms.Length; l++)
		{
			arms[l].JBAIHBCCAKG(l == 0);
		}
		spine.HCIPKFHDOHL();
		if (hasLegs)
		{
			Leg[] array2 = legs;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].HCIPKFHDOHL();
			}
		}
		array = arms;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].HCIPKFHDOHL();
		}
		if (hasLegs)
		{
			spine.pelvisPositionOffset += AHAOHJDDEGF();
			spine.chestPositionOffset += spine.pelvisPositionOffset;
		}
		KKOFLOEDLCF();
		if (!hasLegs)
		{
			return;
		}
		supportLegIndex = -1;
		float num2 = float.PositiveInfinity;
		for (int m = 0; m < legs.Length; m++)
		{
			float num3 = Vector3.SqrMagnitude(legs[m].lastBone.solverPosition - legs[m].bones[0].solverPosition);
			if (num3 < num2)
			{
				supportLegIndex = m;
				num2 = num3;
			}
		}
	}

	private void JLIFAODOMEI()
	{
		for (int i = 0; i < solverTransforms.Length; i++)
		{
			if (solverTransforms[i] != null)
			{
				readPositions[i] = solverTransforms[i].position;
				readRotations[i] = solverTransforms[i].rotation;
			}
		}
	}

	public override void KGADBPEOJDC()
	{
		if (!initiated || LOD >= 2)
		{
			return;
		}
		for (int i = 1; i < solverTransforms.Length; i++)
		{
			if (solverTransforms[i] != null)
			{
				bool flag = i == 1;
				bool flag2 = i == 8 || i == 9 || i == 12 || i == 13;
				bool flag3 = (i >= 15 && i <= 17) || (i >= 19 && i <= 21);
				if (flag | flag2 | flag3)
				{
					solverTransforms[i].localPosition = defaultLocalPositions[i - 1];
				}
				solverTransforms[i].localRotation = defaultLocalRotations[i - 1];
			}
		}
	}

	private Vector3 AHAOHJDDEGF()
	{
		if (locomotion.weight <= 0f)
		{
			return Vector3.zero;
		}
		if ((int)locomotion.blockingLayers == -1)
		{
			return Vector3.zero;
		}
		Vector3 vector = raycastOriginPelvis;
		vector.y = spine.pelvis.solverPosition.y;
		Vector3 vector2 = spine.pelvis.readPosition;
		vector2.y = spine.pelvis.solverPosition.y;
		Vector3 direction = vector2 - vector;
		RaycastHit hitInfo;
		if (locomotion.raycastRadius <= 0f)
		{
			if (Physics.Raycast(vector, direction, out hitInfo, direction.magnitude * 1.1f, locomotion.blockingLayers))
			{
				vector2 = hitInfo.point;
			}
		}
		else if (Physics.SphereCast(vector, locomotion.raycastRadius * 1.1f, direction, out hitInfo, direction.magnitude, locomotion.blockingLayers))
		{
			vector2 = vector + direction.normalized * hitInfo.distance / 1.1f;
		}
		Vector3 vector3 = spine.pelvis.solverPosition;
		direction = vector3 - vector2;
		if (locomotion.raycastRadius <= 0f)
		{
			if (Physics.Raycast(vector2, direction, out hitInfo, direction.magnitude, locomotion.blockingLayers))
			{
				vector3 = hitInfo.point;
			}
		}
		else if (Physics.SphereCast(vector2, locomotion.raycastRadius, direction, out hitInfo, direction.magnitude, locomotion.blockingLayers))
		{
			vector3 = vector2 + direction.normalized * hitInfo.distance;
		}
		lastOffset = Vector3.Lerp(lastOffset, Vector3.zero, Time.deltaTime * 3f);
		vector3 += Vector3.ClampMagnitude(lastOffset, 0.75f);
		vector3.y = spine.pelvis.solverPosition.y;
		lastOffset = Vector3.Lerp(lastOffset, vector3 - spine.pelvis.solverPosition, Time.deltaTime * 15f);
		return lastOffset;
	}

	public void BMEDCMIAKKI(VRIK.References OMAPICLAIFM, bool MALDGNKABHF)
	{
		if (!OMAPICLAIFM.isFilled)
		{
			Debug.LogWarning("VRIK References are not filled in, can not guess hand orientations. Right-click on VRIK header and slect 'Guess Hand Orientations' when you have filled in the References.", OMAPICLAIFM.root);
			return;
		}
		if (leftArm.wristToPalmAxis == Vector3.zero || !MALDGNKABHF)
		{
			leftArm.wristToPalmAxis = AFCKNNOMMCC.FHKCNGNCAOK(OMAPICLAIFM.leftHand, OMAPICLAIFM.leftForearm);
		}
		if (leftArm.palmToThumbAxis == Vector3.zero || !MALDGNKABHF)
		{
			leftArm.palmToThumbAxis = AFCKNNOMMCC.LDKLBNEODAE(OMAPICLAIFM.leftHand, OMAPICLAIFM.leftForearm);
		}
		if (rightArm.wristToPalmAxis == Vector3.zero || !MALDGNKABHF)
		{
			rightArm.wristToPalmAxis = AFCKNNOMMCC.FHKCNGNCAOK(OMAPICLAIFM.rightHand, OMAPICLAIFM.rightForearm);
		}
		if (rightArm.palmToThumbAxis == Vector3.zero || !MALDGNKABHF)
		{
			rightArm.palmToThumbAxis = AFCKNNOMMCC.LDKLBNEODAE(OMAPICLAIFM.rightHand, OMAPICLAIFM.rightForearm);
		}
	}

	private void GHMALAGABDM()
	{
		for (int i = 0; i < solverTransforms.Length; i++)
		{
			if (!(solverTransforms[i] != null))
			{
				continue;
			}
			bool flag = i < 2;
			bool flag2 = i == 8 || i == 9 || i == 12 || i == 13;
			bool flag3 = (i >= 15 && i <= 17) || (i >= 19 && i <= 21);
			if (LOD > 0)
			{
				flag2 = false;
				flag3 = false;
			}
			if (flag)
			{
				solverTransforms[i].position = GABLKEBLHNF.AFNKAFAGNIB(solverTransforms[i].position, DIGBPALPCIE(i), IKPositionWeight);
			}
			if (flag2 | flag3)
			{
				if (IKPositionWeight < 1f)
				{
					Vector3 localPosition = solverTransforms[i].localPosition;
					solverTransforms[i].position = GABLKEBLHNF.AFNKAFAGNIB(solverTransforms[i].position, DIGBPALPCIE(i), IKPositionWeight);
					solverTransforms[i].localPosition = Vector3.Project(solverTransforms[i].localPosition, localPosition);
				}
				else
				{
					solverTransforms[i].position = GABLKEBLHNF.AFNKAFAGNIB(solverTransforms[i].position, DIGBPALPCIE(i), IKPositionWeight);
				}
			}
			solverTransforms[i].rotation = KHMMPHLJJLJ.AFNKAFAGNIB(solverTransforms[i].rotation, AJDEBIJLBLE(i), IKPositionWeight);
		}
	}

	private Vector3 MBBHFJMCAAP(Transform[] NINHNGHMLKN)
	{
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		for (int i = 0; i < NINHNGHMLKN.Length; i++)
		{
			zero2 += NINHNGHMLKN[i].position;
		}
		zero2 /= (float)NINHNGHMLKN.Length;
		for (int j = 0; j < NINHNGHMLKN.Length - 1; j++)
		{
			zero += Vector3.Cross(NINHNGHMLKN[j].position - zero2, NINHNGHMLKN[j + 1].position - zero2).normalized;
		}
		return zero;
	}

	private static Keyframe[] CCOJGNJNLNP(float MLJDBDNEJLB)
	{
		Keyframe[] array = new Keyframe[3];
		array[0].time = 0f;
		array[0].value = 0f;
		array[1].time = 0.5f;
		array[1].value = MLJDBDNEJLB;
		array[2].time = 1f;
		array[2].value = 0f;
		return array;
	}

	private Quaternion AJDEBIJLBLE(int JFDBEBMJNEE)
	{
		return solvedRotations[JFDBEBMJNEE];
	}

	public override Point GNGLOGNENCG(Transform PPJGFEAOAKE)
	{
		Debug.LogError("GetPoint is not applicable to IKSolverVR.");
		return null;
	}

	public void MGBDHPFNECB()
	{
		if (locomotion.stepHeight == null)
		{
			locomotion.stepHeight = new AnimationCurve();
		}
		if (locomotion.heelHeight == null)
		{
			locomotion.heelHeight = new AnimationCurve();
		}
		if (locomotion.stepHeight.keys.Length == 0)
		{
			locomotion.stepHeight.keys = CCOJGNJNLNP(0.03f);
		}
		if (locomotion.heelHeight.keys.Length == 0)
		{
			locomotion.heelHeight.keys = CCOJGNJNLNP(0.03f);
		}
	}

	public void JDAOOOLAIND(RotationOffset CFAMCHLGEMI, Vector3 IMBDBDFDNLH)
	{
		JDAOOOLAIND(CFAMCHLGEMI, Quaternion.Euler(IMBDBDFDNLH));
	}

	public void NGJIEFNDJEA(PositionOffset FKGGEELLLPL, Vector3 IMBDBDFDNLH)
	{
		switch (FKGGEELLLPL)
		{
		case PositionOffset.Pelvis:
			spine.pelvisPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.Chest:
			spine.chestPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.Head:
			spine.headPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.LeftHand:
			leftArm.handPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.RightHand:
			rightArm.handPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.LeftFoot:
			leftLeg.footPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.RightFoot:
			rightLeg.footPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.LeftHeel:
			leftLeg.heelPositionOffset += IMBDBDFDNLH;
			break;
		case PositionOffset.RightHeel:
			rightLeg.heelPositionOffset += IMBDBDFDNLH;
			break;
		}
	}

	public void GGMBBFPLMHH()
	{
		if (initiated)
		{
			JLIFAODOMEI();
			DIIELFEDCEA(readPositions, readRotations, hasChest, hasNeck, hasShoulders, hasToes, hasLegs);
			spine.faceDirection = rootBone.readRotation * Vector3.forward;
			if (hasLegs)
			{
				locomotion.GGMBBFPLMHH(readPositions, readRotations);
				raycastOriginPelvis = spine.pelvis.readPosition;
			}
		}
	}

	public override void JFNAPJILEAK()
	{
		for (int i = 1; i < solverTransforms.Length; i++)
		{
			if (solverTransforms[i] != null)
			{
				defaultLocalPositions[i - 1] = solverTransforms[i].localPosition;
				defaultLocalRotations[i - 1] = solverTransforms[i].localRotation;
			}
		}
	}

	public override Point[] EGIGNBIDGBN()
	{
		Debug.LogError("GetPoints() is not applicable to IKSolverVR.");
		return null;
	}

	private Vector3 DIGBPALPCIE(int JFDBEBMJNEE)
	{
		return solvedPositions[JFDBEBMJNEE];
	}

	private void DIIELFEDCEA(Vector3[] OGJPBPCGEEF, Quaternion[] NJOPPBAJANG, bool IGFKPBJPEDH, bool IHFFHBBBMEI, bool NBLIMGCGGLG, bool GDEONNALMDM, bool JHIEDLGHHBA)
	{
		if (rootBone == null)
		{
			rootBone = new VirtualBone(OGJPBPCGEEF[0], NJOPPBAJANG[0]);
		}
		else
		{
			rootBone.DIIELFEDCEA(OGJPBPCGEEF[0], NJOPPBAJANG[0]);
		}
		spine.DIIELFEDCEA(OGJPBPCGEEF, NJOPPBAJANG, IGFKPBJPEDH, IHFFHBBBMEI, NBLIMGCGGLG, GDEONNALMDM, JHIEDLGHHBA, 0, 1);
		leftArm.DIIELFEDCEA(OGJPBPCGEEF, NJOPPBAJANG, IGFKPBJPEDH, IHFFHBBBMEI, NBLIMGCGGLG, GDEONNALMDM, JHIEDLGHHBA, IGFKPBJPEDH ? 3 : 2, 6);
		rightArm.DIIELFEDCEA(OGJPBPCGEEF, NJOPPBAJANG, IGFKPBJPEDH, IHFFHBBBMEI, NBLIMGCGGLG, GDEONNALMDM, JHIEDLGHHBA, IGFKPBJPEDH ? 3 : 2, 10);
		if (JHIEDLGHHBA)
		{
			leftLeg.DIIELFEDCEA(OGJPBPCGEEF, NJOPPBAJANG, IGFKPBJPEDH, IHFFHBBBMEI, NBLIMGCGGLG, GDEONNALMDM, JHIEDLGHHBA, 1, 14);
			rightLeg.DIIELFEDCEA(OGJPBPCGEEF, NJOPPBAJANG, IGFKPBJPEDH, IHFFHBBBMEI, NBLIMGCGGLG, GDEONNALMDM, JHIEDLGHHBA, 1, 18);
		}
		for (int i = 0; i < NJOPPBAJANG.Length; i++)
		{
			solvedPositions[i] = OGJPBPCGEEF[i];
			solvedRotations[i] = NJOPPBAJANG[i];
		}
		if (!initiated)
		{
			if (JHIEDLGHHBA)
			{
				legs = new Leg[2] { leftLeg, rightLeg };
			}
			arms = new Arm[2] { leftArm, rightArm };
			if (JHIEDLGHHBA)
			{
				locomotion.DIJEBFFMCGA(OGJPBPCGEEF, NJOPPBAJANG, GDEONNALMDM, scale);
			}
			raycastOriginPelvis = spine.pelvis.readPosition;
			spine.faceDirection = readRotations[0] * Vector3.forward;
		}
	}
}
