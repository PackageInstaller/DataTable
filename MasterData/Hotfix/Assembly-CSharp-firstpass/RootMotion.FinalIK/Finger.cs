using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class Finger
{
	[Serializable]
	public enum DOF
	{
		One,
		Three
	}

	[Tooltip("Master Weight for the finger.")]
	[Range(0f, 1f)]
	public float weight = 1f;

	[Tooltip("The weight of rotating the finger tip and bending the finger to the target.")]
	[Range(0f, 1f)]
	public float rotationWeight = 1f;

	[Tooltip("Rotational degrees of freedom. When set to 'One' the fingers will be able to be rotated only around a single axis. When 3, all 3 axes are free to rotate around.")]
	public DOF rotationDOF;

	[Tooltip("If enabled, keeps bone1 twist angle fixed relative to bone2.")]
	public bool fixBone1Twist;

	[Tooltip("The first bone of the finger.")]
	public Transform bone1;

	[Tooltip("The second bone of the finger.")]
	public Transform bone2;

	[Tooltip("The (optional) third bone of the finger. This can be ignored for thumbs.")]
	public Transform bone3;

	[Tooltip("The fingertip object. If your character doesn't have tip bones, you can create an empty GameObject and parent it to the last bone in the finger. Place it to the tip of the finger.")]
	public Transform tip;

	[Tooltip("The IK target (optional, can use IKPosition and IKRotation directly).")]
	public Transform target;

	private IKSolverLimb solver;

	private Quaternion bone3RelativeToTarget;

	private Vector3 bone3DefaultLocalPosition;

	private Quaternion bone3DefaultLocalRotation;

	private Vector3 bone1Axis;

	private Vector3 tipAxis;

	private Vector3 bone1TwistAxis;

	private Vector3 defaultBendNormal;

	public bool initiated { get; private set; }

	public Vector3 IKPosition
	{
		get
		{
			return solver.IKPosition;
		}
		set
		{
			solver.IKPosition = value;
		}
	}

	public Quaternion IKRotation
	{
		get
		{
			return solver.IKRotation;
		}
		set
		{
			solver.IKRotation = value;
		}
	}

	public bool AFFJPPPMDLD(ref string MMIMCGDGAMJ)
	{
		if (bone1 == null || bone2 == null || tip == null)
		{
			MMIMCGDGAMJ = "One of the bones in the Finger Rig is null, can not initiate solvers.";
			return false;
		}
		return true;
	}

	public void KGADBPEOJDC()
	{
		if (initiated && !(weight <= 0f))
		{
			solver.KGADBPEOJDC();
			if (bone3 != null)
			{
				bone3.localPosition = bone3DefaultLocalPosition;
				bone3.localRotation = bone3DefaultLocalRotation;
			}
		}
	}

	public void DIJEBFFMCGA(Transform MFCBCEADHPJ, int JFDBEBMJNEE)
	{
		initiated = false;
		string MMIMCGDGAMJ = string.Empty;
		if (!AFFJPPPMDLD(ref MMIMCGDGAMJ))
		{
			FBGGNGGLJNB.CMHFCBLMKEL(MMIMCGDGAMJ, MFCBCEADHPJ);
			return;
		}
		solver = new IKSolverLimb();
		solver.IKPositionWeight = weight;
		solver.bendModifier = IKSolverLimb.BendModifier.Target;
		solver.bendModifierWeight = 1f;
		defaultBendNormal = -Vector3.Cross(tip.position - bone1.position, bone2.position - bone1.position).normalized;
		solver.bendNormal = defaultBendNormal;
		Vector3 vector = Vector3.Cross(bone2.position - bone1.position, tip.position - bone1.position);
		bone1Axis = Quaternion.Inverse(bone1.rotation) * vector;
		tipAxis = Quaternion.Inverse(tip.rotation) * vector;
		Vector3 normal = bone2.position - bone1.position;
		Vector3 tangent = -Vector3.Cross(tip.position - bone1.position, bone2.position - bone1.position);
		Vector3.OrthoNormalize(ref normal, ref tangent);
		bone1TwistAxis = Quaternion.Inverse(bone1.rotation) * tangent;
		IKPosition = tip.position;
		IKRotation = tip.rotation;
		if (bone3 != null)
		{
			bone3RelativeToTarget = Quaternion.Inverse(IKRotation) * bone3.rotation;
			bone3DefaultLocalPosition = bone3.localPosition;
			bone3DefaultLocalRotation = bone3.localRotation;
		}
		solver.JJGGDAHJEMD(bone1, bone2, tip, MFCBCEADHPJ);
		solver.DIJEBFFMCGA(MFCBCEADHPJ);
		initiated = true;
	}

	public void JFNAPJILEAK()
	{
		if (initiated)
		{
			solver.JFNAPJILEAK();
			if (bone3 != null)
			{
				bone3DefaultLocalPosition = bone3.localPosition;
				bone3DefaultLocalRotation = bone3.localRotation;
			}
		}
	}

	public void Update(float FLIHMLHPCFB)
	{
		if (!initiated)
		{
			return;
		}
		float num = weight * FLIHMLHPCFB;
		if (num <= 0f)
		{
			return;
		}
		solver.target = target;
		if (target != null)
		{
			IKPosition = target.position;
			IKRotation = target.rotation;
		}
		if (rotationDOF == DOF.One)
		{
			Quaternion quaternion = Quaternion.FromToRotation(IKRotation * tipAxis, bone1.rotation * bone1Axis);
			IKRotation = quaternion * IKRotation;
		}
		if (bone3 != null)
		{
			if (num * rotationWeight >= 1f)
			{
				bone3.rotation = IKRotation * bone3RelativeToTarget;
			}
			else
			{
				bone3.rotation = Quaternion.Lerp(bone3.rotation, IKRotation * bone3RelativeToTarget, num * rotationWeight);
			}
		}
		solver.IKPositionWeight = num;
		solver.IKRotationWeight = rotationWeight;
		solver.Update();
		if (fixBone1Twist)
		{
			Quaternion rotation = bone2.rotation;
			Vector3 vector = Quaternion.Inverse(Quaternion.LookRotation(bone1.rotation * bone1TwistAxis, bone2.position - bone1.position)) * solver.bendNormal;
			float angle = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			bone1.rotation = Quaternion.AngleAxis(angle, bone2.position - bone1.position) * bone1.rotation;
			bone2.rotation = rotation;
		}
	}
}
