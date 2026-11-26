using System;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Utility.LookAt.FinalIK;

[Serializable]
public class IKSolverLookAt : IKSolver
{
	[Serializable]
	public class LookAtBone : Bone
	{
		public Quaternion oriQ;

		public Vector3 baseForwardOffsetEuler;

		private bool m_Initiated;

		private int m_HeadRootHash;

		private bool isRootNameContains_Hero;

		public Vector3 forward
		{
			get
			{
				if (transform == null || axis.x == -1f || axis.y == -1f || axis.z == -1f)
				{
					axis = new Vector3(0f, 0f, 0f);
				}
				return transform.rotation * axis;
			}
		}

		public LookAtBone()
		{
		}

		public LookAtBone(Transform transform)
		{
			base.transform = transform;
		}

		public void Initiate(Transform root)
		{
			if (!(transform == null) && !m_Initiated)
			{
				axis = Quaternion.Inverse(transform.rotation) * root.forward;
				m_Initiated = true;
			}
		}

		public void LookAt(Vector3 direction, float weight, float dirYWeight = 1f)
		{
			if (transform.gameObject.transform.root.GetHashCode() != m_HeadRootHash)
			{
				m_HeadRootHash = transform.gameObject.transform.root.GetHashCode();
				string name = transform.gameObject.transform.root.name;
				isRootNameContains_Hero = name.Contains("Hero");
			}
			if (isRootNameContains_Hero)
			{
				_ = forward;
				Quaternion quaternion = Quaternion.FromToRotation(forward, direction);
				Quaternion rotation = transform.rotation;
				transform.rotation = Quaternion.Lerp(rotation, quaternion * rotation, weight);
			}
			else
			{
				direction.y *= dirYWeight;
				Vector3 fromDirection = forward;
				fromDirection.y = forward.y * dirYWeight;
				Quaternion quaternion2 = Quaternion.FromToRotation(fromDirection, direction);
				Quaternion rotation2 = transform.rotation;
				transform.rotation = Quaternion.Lerp(rotation2, quaternion2 * rotation2, weight);
			}
		}

		public Quaternion LookAtOut(Vector3 direction, float weight, float dirYWeight = 1f)
		{
			direction.y *= dirYWeight;
			Vector3 fromDirection = forward;
			fromDirection.y = forward.y * dirYWeight;
			Quaternion quaternion = Quaternion.FromToRotation(fromDirection, direction);
			Quaternion rotation = transform.rotation;
			return Quaternion.Lerp(rotation, quaternion * rotation, weight);
		}
	}

	public Transform checkTarget;

	[Range(0f, 1f)]
	public float directionYWeight = 1f;

	public Transform target;

	public LookAtBone[] spine = new LookAtBone[0];

	public LookAtBone head = new LookAtBone();

	public LookAtBone[] eyes = new LookAtBone[0];

	[Range(0f, 1f)]
	public float bodyWeight = 0.5f;

	[Range(0f, 1f)]
	public float headWeight = 0.5f;

	[Range(0f, 1f)]
	public float eyesWeight = 1f;

	[Range(0f, 1f)]
	public float clampWeight = 0.5f;

	[Range(0f, 1f)]
	public float clampWeightHead = 0.5f;

	[Range(0f, 1f)]
	public float clampWeightEyes = 0.5f;

	[Range(0f, 2f)]
	public int clampSmoothing = 2;

	public float eyeAngleLimit = 3.33f;

	public float eyeAngleLimitPitch = 1.5f;

	private float timeElapsed;

	public float lookatIkDistance = 5f;

	public float YAngle = 50f;

	public float bodyRotThreshold = 5f;

	public AnimationCurve bodyRotCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	public AnimationCurve spineWeightCurve = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(1f, 1f));

	public Vector3 spineTargetOffset;

	private bool m_IsForStory;

	private bool m_UseOverrideEyesWeight;

	private float m_OverrideEyesWeight = 1f;

	private Vector3[] m_TempVector3Array1 = new Vector3[1];

	protected Vector3[] spineForwards = new Vector3[0];

	protected Vector3[] headForwards = new Vector3[1];

	protected Vector3[] eyeForward = new Vector3[1];

	private bool isDirty;

	public bool useBodyWeight;

	private int m_HeadRootHash;

	private bool isRootNameContains_Story;

	[NonSerialized]
	public bool headAngleDetect;

	protected bool spineIsValid
	{
		get
		{
			if (spine == null)
			{
				return false;
			}
			if (spine.Length == 0)
			{
				return true;
			}
			for (int i = 0; i < spine.Length; i++)
			{
				if (spine[i] == null || spine[i].transform == null)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected bool spineIsEmpty => spine.Length == 0;

	protected bool headIsValid
	{
		get
		{
			if (head == null)
			{
				return false;
			}
			return true;
		}
	}

	protected bool headIsEmpty => head.transform == null;

	protected bool eyesIsValid
	{
		get
		{
			if (eyes == null)
			{
				return false;
			}
			if (eyes.Length == 0)
			{
				return true;
			}
			for (int i = 0; i < eyes.Length; i++)
			{
				if (eyes[i] == null || eyes[i].transform == null)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected bool eyesIsEmpty => eyes.Length == 0;

	public void SetLookAtWeight(float weight)
	{
		IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
	}

	public void SetLookAtWeight(float weight, float bodyWeight)
	{
		IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
	}

	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight)
	{
		IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
		this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
	}

	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight)
	{
		IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
		this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
		this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
	}

	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
	{
		IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
		this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
		this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
		this.clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
		clampWeightHead = this.clampWeight;
		clampWeightEyes = this.clampWeight;
	}

	public void SetLookAtWeight(float weight, float bodyWeight = 0f, float headWeight = 1f, float eyesWeight = 0.5f, float clampWeight = 0.5f, float clampWeightHead = 0.5f, float clampWeightEyes = 0.3f)
	{
		IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
		this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
		this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
		this.clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
		this.clampWeightHead = Mathf.Clamp(clampWeightHead, 0f, 1f);
		this.clampWeightEyes = Mathf.Clamp(clampWeightEyes, 0f, 1f);
	}

	public override void InitDefaultLocalState()
	{
		StoreDefaultLocalState();
	}

	public override void StoreDefaultLocalState()
	{
		for (int i = 0; i < spine.Length; i++)
		{
			spine[i].StoreDefaultLocalState();
		}
		for (int j = 0; j < eyes.Length; j++)
		{
			eyes[j].StoreDefaultLocalState();
		}
		if (head != null && head.transform != null)
		{
			head.StoreDefaultLocalState();
		}
	}

	public void SetDirty()
	{
		isDirty = true;
	}

	public override void FixTransforms()
	{
		if (initiated && (!(IKPositionWeight <= 0f) || isDirty))
		{
			for (int i = 0; i < spine.Length; i++)
			{
				spine[2].FixTransform();
			}
			isDirty = false;
		}
	}

	public override bool IsValid(ref string message)
	{
		if (!spineIsValid)
		{
			message = "IKSolverLookAt spine setup is invalid. Can't initiate solver.";
			return false;
		}
		if (!headIsValid)
		{
			message = "IKSolverLookAt head transform is null. Can't initiate solver.";
			return false;
		}
		if (!eyesIsValid)
		{
			message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
			return false;
		}
		if (spineIsEmpty && headIsEmpty && eyesIsEmpty)
		{
			message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
			return false;
		}
		Bone[] bones = spine;
		Transform transform = IKSolver.ContainsDuplicateBone(bones);
		if (transform != null)
		{
			message = transform.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
			return false;
		}
		bones = eyes;
		Transform transform2 = IKSolver.ContainsDuplicateBone(bones);
		if (transform2 != null)
		{
			message = transform2.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
			return false;
		}
		return true;
	}

	public override Point[] GetPoints()
	{
		Point[] array = new Point[spine.Length + eyes.Length + ((head.transform != null) ? 1 : 0)];
		for (int i = 0; i < spine.Length; i++)
		{
			array[i] = spine[i];
		}
		int num = 0;
		for (int j = spine.Length; j < spine.Length + eyes.Length; j++)
		{
			array[j] = eyes[num];
			num++;
		}
		if (head.transform != null)
		{
			array[^1] = head;
		}
		return array;
	}

	public override Point GetPoint(Transform transform)
	{
		LookAtBone[] array = spine;
		foreach (LookAtBone lookAtBone in array)
		{
			if (lookAtBone.transform == transform)
			{
				return lookAtBone;
			}
		}
		array = eyes;
		foreach (LookAtBone lookAtBone2 in array)
		{
			if (lookAtBone2.transform == transform)
			{
				return lookAtBone2;
			}
		}
		if (head.transform == transform)
		{
			return head;
		}
		return null;
	}

	public bool SetChain(Transform[] spine, Transform head, Transform[] eyes, Transform root)
	{
		SetBones(spine, ref this.spine);
		this.head = new LookAtBone(head);
		SetBones(eyes, ref this.eyes);
		Initiate(root);
		return initiated;
	}

	protected override void OnInitiate()
	{
		if (firstInitiation || !Application.isPlaying)
		{
			if (spine.Length != 0)
			{
				IKPosition = spine[spine.Length - 1].transform.position + root.forward * 3f;
			}
			else if (head.transform != null)
			{
				IKPosition = head.transform.position + root.forward * 3f;
			}
			else if (eyes.Length != 0 && eyes[0].transform != null)
			{
				IKPosition = eyes[0].transform.position + root.forward * 3f;
			}
		}
		LookAtBone[] array = spine;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Initiate(root);
		}
		if (head != null)
		{
			head.Initiate(root);
		}
		array = eyes;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Initiate(root);
		}
		if (spineForwards == null || spineForwards.Length != spine.Length)
		{
			spineForwards = new Vector3[spine.Length];
		}
		if (headForwards == null)
		{
			headForwards = new Vector3[1];
		}
		if (eyeForward == null)
		{
			eyeForward = new Vector3[1];
		}
		InitEyeAngleLimit();
	}

	protected override void OnUpdate()
	{
		if (IKPositionWeight <= 0f || head == null || !(head.transform != null) || !(head.transform.root != null))
		{
			return;
		}
		if (head.transform.root.GetHashCode() != m_HeadRootHash)
		{
			m_HeadRootHash = head.transform.root.GetHashCode();
			string name = head.transform.root.name;
			isRootNameContains_Story = name.Contains("Story");
		}
		if (isRootNameContains_Story && head.axis != Vector3.up)
		{
			head.axis = new Vector3(0f, 1f, 0f);
		}
		if (isRootNameContains_Story && head != null && headAngleDetect)
		{
			Vector3 to = IKPosition - head.transform.position;
			float num = Vector3.Angle(head.transform.forward, to);
			float num2 = Mathf.Asin(to.normalized.y) * 57.29578f;
			float num3 = 90f - Vector3.Angle(head.transform.forward, to);
			float num4 = Vector3.Angle(head.transform.up, to);
			bool flag = Mathf.Abs(num3) <= 35f;
			bool flag2 = Mathf.Abs(num4) <= 20f;
			if (flag & flag2)
			{
				for (int i = 0; i < eyes.Length; i++)
				{
					LookAtBone lookAtBone = eyes[i];
					if (lookAtBone != null && lookAtBone.transform != null)
					{
						if (num > 90f)
						{
							Vector3 localPosition = lookAtBone.transform.localPosition;
							localPosition.x = num3 * 0.0002f;
							lookAtBone.transform.localPosition = localPosition;
						}
						if (num < 90f)
						{
							Vector3 localPosition2 = lookAtBone.transform.localPosition;
							localPosition2.x = num3 * 0.0002f;
							lookAtBone.transform.localPosition = localPosition2;
						}
						if (num2 > 0f)
						{
							Vector3 localPosition3 = lookAtBone.transform.localPosition;
							localPosition3.y = (0f - num4) * 8E-05f;
							lookAtBone.transform.localPosition = localPosition3;
						}
						if (num2 < 0f)
						{
							Vector3 localPosition4 = lookAtBone.transform.localPosition;
							localPosition4.y = num4 * 8E-05f;
							lookAtBone.transform.localPosition = localPosition4;
						}
					}
				}
			}
		}
		IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
		if (IKPositionWeight < 0.95f)
		{
			eyesWeight = 0f;
			ResumeDefaultEyes();
		}
		else
		{
			float b;
			if (m_IsForStory)
			{
				b = (m_UseOverrideEyesWeight ? m_OverrideEyesWeight : 0f);
			}
			else
			{
				b = 0.2f;
			}
			eyesWeight = Mathf.Lerp(eyesWeight, b, Time.deltaTime * 8f);
		}
		using (new ProfilerScopeName("if_ControllingHeroEntity"))
		{
			if ((EntityManager.ControllingHeroEntity != null && EntityManager.ControllingHeroEntity.entity.data != null && EntityManager.ControllingHeroEntity.entity.data is HeroData heroData && heroData.catchProperty.heroCatchState != HeroCatchState.None && heroData.selfTimeScale == 0f) || root == null)
			{
				return;
			}
		}
		if (Vector3.Distance(root.position, IKPosition) >= lookatIkDistance)
		{
			timeElapsed += Time.deltaTime;
			IKPositionWeight = Mathf.Lerp(IKPositionWeight, 0f, timeElapsed / 1.5f);
			if ((double)(timeElapsed - 0.5f) >= 1.5)
			{
				IKPositionWeight = 0f;
			}
		}
		else
		{
			timeElapsed = 0f;
		}
		directionYWeight = Mathf.Clamp01(YAngle / 50f);
		if (!(IKPositionWeight <= 0f))
		{
			if (target != null)
			{
				IKPosition = target.position;
			}
			if (checkTarget == null)
			{
				ResumeDefaultEyes();
			}
			SolveSpine();
			SolveHead();
			SolveEyes();
		}
	}

	protected void SolveSpine()
	{
		if (!(bodyWeight <= 0f) && !spineIsEmpty)
		{
			Vector3 normalized = (IKPosition + spineTargetOffset - spine[spine.Length - 1].transform.position).normalized;
			GetForwards(ref spineForwards, spine[0].forward, normalized, spine.Length, clampWeight);
			for (int i = 0; i < spine.Length; i++)
			{
				spine[i].LookAt(spineForwards[i], bodyWeight * IKPositionWeight, directionYWeight);
			}
		}
	}

	protected void SolveHead()
	{
		if (!(headWeight <= 0f) && !headIsEmpty)
		{
			Vector3 vector = ((spine.Length != 0 && spine[spine.Length - 1].transform != null) ? spine[spine.Length - 1].forward : head.forward);
			Vector3 normalized = Vector3.Lerp(vector, (IKPosition - head.transform.position).normalized, headWeight * IKPositionWeight).normalized;
			GetForwards(ref headForwards, vector, normalized, 1, clampWeightHead);
			head.LookAt(headForwards[0], headWeight * IKPositionWeight, directionYWeight);
		}
	}

	protected void InitEyeAngleLimit()
	{
		if (eyes == null || eyes.Length == 0)
		{
			return;
		}
		for (int i = 0; i < eyes.Length; i++)
		{
			eyes[i].StoreDefaultLocalState();
		}
		Transform transform = eyes[0].transform;
		if (transform.parent.childCount >= 3)
		{
			Transform child = transform.parent.GetChild(1);
			Transform child2 = transform.parent.GetChild(2);
			Transform transform2 = null;
			if (transform.parent.childCount > 3)
			{
				transform2 = transform.parent.GetChild(3);
			}
			Vector3 vector = child.position - transform.position;
			Vector3 to = child2.position - transform.position;
			eyeAngleLimit = Vector3.Angle(vector, to) * 0.25f;
			if (transform2 != null)
			{
				Vector3 to2 = transform2.position - transform.position;
				eyeAngleLimitPitch = Vector3.Angle(vector, to2) * 0.25f;
			}
			if (eyeAngleLimit > 6f)
			{
				eyeAngleLimit = 10f;
				eyesWeight = 1f;
			}
		}
	}

	protected void ResumeDefaultEyes()
	{
		for (int i = 0; i < eyes.Length; i++)
		{
			LookAtBone lookAtBone = eyes[i];
			lookAtBone.transform.localRotation = lookAtBone.defaultLocalRotation;
		}
	}

	protected void SolveEyes()
	{
		if (eyesWeight <= 0f || eyesIsEmpty || headWeight <= 0f || headIsEmpty)
		{
			return;
		}
		LookAtBone lookAtBone = head;
		if (lookAtBone == null)
		{
			return;
		}
		for (int i = 0; i < eyes.Length; i++)
		{
			Quaternion rotation = lookAtBone.transform.rotation;
			Vector3 axis = lookAtBone.axis;
			LookAtBone lookAtBone2 = eyes[i];
			Vector3 vector = rotation * axis;
			vector.Normalize();
			Quaternion quaternion = lookAtBone2.LookAtOut(vector, 1f);
			Vector3 targetForward = IKPosition - lookAtBone2.transform.position;
			targetForward.Normalize();
			GetForwards(ref m_TempVector3Array1, vector, targetForward, 1, clampWeightEyes);
			Quaternion b = lookAtBone2.LookAtOut(m_TempVector3Array1[0], eyesWeight * IKPositionWeight);
			if (IKPositionWeight <= 0.95f)
			{
				lookAtBone2.transform.rotation = quaternion;
				continue;
			}
			lookAtBone2.transform.rotation = Quaternion.Slerp(quaternion, b, 0.5f);
			float num = lookAtBone2.transform.localEulerAngles.y;
			float num2 = lookAtBone2.transform.localEulerAngles.x;
			while (num > 180f)
			{
				num -= 360f;
			}
			for (; num < -180f; num += 360f)
			{
			}
			while (num2 > 180f)
			{
				num2 -= 360f;
			}
			for (; num2 < -180f; num2 += 360f)
			{
			}
			Vector3 eulerAngles = lookAtBone2.defaultLocalRotation.eulerAngles;
			float num3 = eulerAngles.y;
			float num4 = eulerAngles.x;
			while (num3 > 180f)
			{
				num3 -= 360f;
			}
			for (; num3 < -180f; num3 += 360f)
			{
			}
			while (num4 > 180f)
			{
				num4 -= 360f;
			}
			for (; num4 < -180f; num4 += 360f)
			{
			}
			num = Mathf.Clamp(num, num3 - eyeAngleLimit, num3 + eyeAngleLimit);
			num2 = Mathf.Clamp(num2, num4 - eyeAngleLimitPitch, num4 + eyeAngleLimitPitch);
			lookAtBone2.transform.localRotation = Quaternion.Euler(num2, num, 0f);
		}
	}

	private float remap(float x, float t1, float t2, float s1, float s2)
	{
		return (x - t1) / (t2 - t1) * (s2 - s1) + s1;
	}

	protected Vector3[] GetForwards(ref Vector3[] forwards, Vector3 baseForward, Vector3 targetForward, int bones, float clamp)
	{
		if (clamp >= 1f || IKPositionWeight <= 0f)
		{
			for (int i = 0; i < forwards.Length; i++)
			{
				forwards[i] = baseForward;
			}
			return forwards;
		}
		float num = Vector3.Angle(baseForward, targetForward);
		float num2 = 1f - num / 180f;
		float num3 = ((clamp > 0f) ? Mathf.Clamp(1f - (clamp - num2) / (1f - num2), 0f, 1f) : 1f);
		float num4 = ((clamp > 0f) ? Mathf.Clamp(num2 / clamp, 0f, 1f) : 1f);
		for (int j = 0; j < clampSmoothing; j++)
		{
			num4 = Mathf.Sin(num4 * MathF.PI * 0.5f);
		}
		if (forwards.Length == 1)
		{
			forwards[0] = Vector3.Slerp(baseForward, targetForward, num4 * num3);
		}
		else
		{
			float num5 = 1f / (float)(forwards.Length - 1);
			for (int k = 0; k < forwards.Length; k++)
			{
				forwards[k] = Vector3.Slerp(baseForward, targetForward, spineWeightCurve.Evaluate(num5 * (float)k) * num4 * num3);
			}
			for (int l = 0; l < forwards.Length; l++)
			{
				float num6 = Mathf.Clamp01(Mathf.Abs(Vector3.Dot(targetForward, Vector3.up)));
				float num7 = (float)l / (float)(forwards.Length - 1);
				float t = Mathf.Lerp(0.2f, 1f, num6 * num7);
				forwards[l].y = Vector3.Slerp(baseForward, targetForward, t).y;
			}
		}
		return forwards;
	}

	protected void SetBones(Transform[] array, ref LookAtBone[] bones)
	{
		if (array == null)
		{
			bones = new LookAtBone[0];
			return;
		}
		if (bones.Length != array.Length)
		{
			bones = new LookAtBone[array.Length];
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (bones[i] == null)
			{
				bones[i] = new LookAtBone(array[i]);
			}
			else
			{
				bones[i].transform = array[i];
			}
		}
	}

	public void SetForStory(bool isForStory)
	{
		m_IsForStory = isForStory;
	}

	public void SetUseOverrideEyesWeight(bool useOverrideEyesWeight)
	{
		m_UseOverrideEyesWeight = useOverrideEyesWeight;
	}

	public void SetOverrideEyesWeight(float overrideEyesWeight)
	{
		m_OverrideEyesWeight = overrideEyesWeight;
	}
}
