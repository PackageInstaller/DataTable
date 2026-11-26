using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class BSBlinkEye : MonoBehaviour
{
	[Serializable]
	public class BSShakeEyes
	{
		public bool enableShake = true;

		public float intervalMin = 0.6f;

		public float intervalMax = 1.2f;

		public float duration = 0.02f;

		public float amplitudeMin = 0.06f;

		public float amplitudeMax = 0.12f;

		public AnimationCurve shakeCurve;

		public bool setMode;

		public Transform leftEyeBone;

		public Transform rightEyeBone;

		private bool m_HasInit;

		private float m_ChildCountWhileInitFailed;

		private bool m_IsShaking;

		private float m_Timer;

		private Quaternion m_StartRotation = Quaternion.identity;

		private Quaternion m_TargetRotation = Quaternion.identity;

		private Quaternion m_LastLeftRotation = Quaternion.identity;

		private Quaternion m_LastRightRotation = Quaternion.identity;

		private Quaternion m_RealLeftRotation = Quaternion.identity;

		private Quaternion m_RealRightRotation = Quaternion.identity;

		public BSBlinkEye mono { get; private set; }

		public void Init(BSBlinkEye mono)
		{
			this.mono = mono;
			InitEyeBones();
		}

		private void InitEyeBones()
		{
			if (!(mono == null))
			{
				Transform transform = mono.transform;
				if (leftEyeBone == null)
				{
					leftEyeBone = FindChild(transform, "LeftHeadEyeA01");
				}
				if (rightEyeBone == null)
				{
					rightEyeBone = FindChild(transform, "RightHeadEyeA01");
				}
				m_HasInit = transform.childCount > 0;
				m_ChildCountWhileInitFailed = transform.childCount;
			}
		}

		public void Reset()
		{
			enableShake = false;
			m_IsShaking = false;
			m_Timer = 0f;
			ResetRotation();
		}

		public void ResetRotation()
		{
			m_StartRotation = Quaternion.identity;
			m_TargetRotation = Quaternion.identity;
			m_LastLeftRotation = Quaternion.identity;
			m_LastRightRotation = Quaternion.identity;
			m_RealLeftRotation = Quaternion.identity;
			m_RealRightRotation = Quaternion.identity;
		}

		private void SetBoneRotation(Quaternion rotation)
		{
			if ((leftEyeBone != null && m_LastLeftRotation != leftEyeBone.localRotation) || (rightEyeBone != null && m_LastRightRotation != rightEyeBone.localRotation))
			{
				if (leftEyeBone != null)
				{
					m_RealLeftRotation = leftEyeBone.localRotation;
				}
				if (rightEyeBone != null)
				{
					m_RealRightRotation = rightEyeBone.localRotation;
				}
			}
			Quaternion quaternion = rotation;
			Quaternion quaternion2 = rotation;
			if (!setMode)
			{
				quaternion = m_RealLeftRotation * rotation;
				quaternion2 = m_RealRightRotation * rotation;
			}
			if (leftEyeBone != null)
			{
				leftEyeBone.localRotation = quaternion;
				m_LastLeftRotation = quaternion;
			}
			if (rightEyeBone != null)
			{
				rightEyeBone.localRotation = quaternion2;
				m_LastRightRotation = quaternion2;
			}
		}

		private static Transform FindChild(Transform tran, string name)
		{
			for (int i = 0; i < tran.childCount; i++)
			{
				Transform child = tran.GetChild(i);
				if (child.name == name)
				{
					return child;
				}
				Transform transform = FindChild(child, name);
				if (transform != null)
				{
					return transform;
				}
			}
			return null;
		}

		public void LateUpdate()
		{
			if (!enableShake || duration <= 0f)
			{
				return;
			}
			if (leftEyeBone == null && rightEyeBone == null)
			{
				if (m_HasInit)
				{
					if (m_ChildCountWhileInitFailed != (float)mono.transform.childCount)
					{
						InitEyeBones();
					}
					return;
				}
				InitEyeBones();
				if (leftEyeBone == null && rightEyeBone == null)
				{
					return;
				}
			}
			if (m_IsShaking)
			{
				m_Timer += Time.deltaTime;
				float num = Mathf.Clamp01(m_Timer / duration);
				float t = Mathf.Clamp01((shakeCurve != null) ? shakeCurve.Evaluate(num) : num);
				Quaternion boneRotation = Quaternion.Lerp(m_StartRotation, m_TargetRotation, t);
				SetBoneRotation(boneRotation);
				if (m_Timer >= duration)
				{
					m_IsShaking = false;
					m_Timer = UnityEngine.Random.Range(intervalMin, intervalMax);
				}
			}
			else
			{
				m_Timer -= Time.deltaTime;
				SetBoneRotation(m_TargetRotation);
				if (m_Timer <= 0f)
				{
					TriggerOneShake();
				}
			}
		}

		public void TriggerOneShake()
		{
			m_IsShaking = true;
			m_Timer = 0f;
			float num = UnityEngine.Random.Range(amplitudeMin, amplitudeMax);
			float f = UnityEngine.Random.Range(0f, MathF.PI * 2f);
			float x = Mathf.Cos(f) * num;
			float y = Mathf.Sin(f) * num;
			m_StartRotation = m_TargetRotation;
			m_TargetRotation = Quaternion.Euler(x, y, 0f);
		}
	}

	public bool enableBlink = true;

	public bool resetToOpen;

	public bool resetToClose;

	public float minBlink;

	public float maxBlink = 3f;

	public float blinkDuration = 0.3f;

	private float forcedClosedTimer;

	private bool isForcedClosed;

	private SkinnedMeshRenderer[] meshRenderers;

	private float closeEyeWeight = 100f;

	private float openEyeWeight;

	[NonSerialized]
	public float[] eyeWeightLimitMin = new float[2];

	[NonSerialized]
	public float[] eyeWeightLimitMax = new float[2] { 100f, 100f };

	private float blinkTimer;

	private float blinkTime;

	private float blinkSpeed;

	private bool closing = true;

	private bool blinking = true;

	private bool m_IsPause;

	public bool isEyeBlinkEnabled = true;

	public bool pairEyeMove = true;

	public Transform leftEyeBone;

	public Transform rightEyeBone;

	public float XMove;

	public float YMove;

	private float yMoveAmount;

	private float xMoveAmount;

	private float originalY;

	private float originalX;

	public BSShakeEyes shakeEyes = new BSShakeEyes();

	private List<SkinnedMeshRenderer> m_EyelashList = new List<SkinnedMeshRenderer>();

	private Action<Transform, Transform, float, float> m_OnSetEyeMove;

	private Action m_OnCloseEyeMove;

	private bool m_IsCallSetEyeMove;

	public float runtimeBlinkSpeed { get; private set; } = 1f;

	public float currentEyeWeight { get; private set; }

	private void OnEnable()
	{
		Init();
		shakeEyes.Init(this);
	}

	public void Init()
	{
		meshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
		InitMeshEyelash();
	}

	public void Reset()
	{
		meshRenderers = new SkinnedMeshRenderer[0];
		m_EyelashList.Clear();
	}

	public void SetBlinkSpeed(float speed)
	{
		if (speed > 0f && !Mathf.Approximately(speed, runtimeBlinkSpeed))
		{
			runtimeBlinkSpeed = speed;
		}
	}

	public void ResetBlinking()
	{
		blinking = true;
	}

	public void SetPause(bool isPause)
	{
		m_IsPause = isPause;
	}

	public void ResetToOpenStatus()
	{
		blinking = true;
		closing = false;
		resetToOpen = false;
		resetToClose = false;
		currentEyeWeight = 0f;
	}

	private void InitMeshEyelash()
	{
		m_EyelashList.Clear();
		SkinnedMeshRenderer[] array = meshRenderers;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			if (!(skinnedMeshRenderer.sharedMesh == null) && (skinnedMeshRenderer.name.Contains("mesh_eyelash") || skinnedMeshRenderer.name.Contains("mesh_head")) && skinnedMeshRenderer.sharedMesh.blendShapeCount != 0)
			{
				_ = skinnedMeshRenderer.sharedMesh.blendShapeCount;
				m_EyelashList.Add(skinnedMeshRenderer);
			}
		}
	}

	private void LateUpdate()
	{
		if (meshRenderers.Length == 0)
		{
			Init();
		}
		if (m_IsPause)
		{
			if (!isEyeBlinkEnabled)
			{
				return;
			}
			{
				foreach (SkinnedMeshRenderer eyelash in m_EyelashList)
				{
					SetEyelashBlendShapeWeight(eyelash, 0, currentEyeWeight);
					SetEyelashBlendShapeWeight(eyelash, 1, currentEyeWeight);
				}
				return;
			}
		}
		if (isEyeBlinkEnabled)
		{
			foreach (SkinnedMeshRenderer eyelash2 in m_EyelashList)
			{
				if (eyelash2.GetBlendShapeWeight(0) >= 99f && eyelash2.GetBlendShapeWeight(1) >= 99f && !blinking)
				{
					SetEyelashBlendShapeWeight(eyelash2, 0, 100f);
					SetEyelashBlendShapeWeight(eyelash2, 1, 100f);
					enableBlink = false;
				}
				else if (eyelash2.sharedMesh.blendShapeCount > 0)
				{
					SetEyelashBlendShapeWeight(eyelash2, 0, currentEyeWeight);
					SetEyelashBlendShapeWeight(eyelash2, 1, currentEyeWeight);
					enableBlink = true;
				}
				if (!enableBlink)
				{
					continue;
				}
				if (blinking && eyelash2.sharedMesh.blendShapeCount > 0)
				{
					float num = ((blinkDuration == 0f) ? 0.3f : blinkDuration);
					blinkSpeed = (closeEyeWeight - openEyeWeight) / num;
					blinkSpeed *= runtimeBlinkSpeed;
					if (blinkDuration == 0f && (resetToOpen || resetToClose))
					{
						currentEyeWeight = (resetToOpen ? openEyeWeight : closeEyeWeight);
					}
					else if (closing)
					{
						currentEyeWeight += Time.deltaTime * blinkSpeed;
					}
					else
					{
						currentEyeWeight -= Time.deltaTime * blinkSpeed;
					}
					if (currentEyeWeight < openEyeWeight)
					{
						closing = true;
						currentEyeWeight = openEyeWeight;
						blinking = false;
						blinkTime = UnityEngine.Random.Range(minBlink, maxBlink);
						blinkTimer = 0f;
					}
					if (currentEyeWeight > closeEyeWeight)
					{
						closing = false;
						currentEyeWeight = closeEyeWeight;
					}
					SetEyelashBlendShapeWeight(eyelash2, 0, currentEyeWeight);
					SetEyelashBlendShapeWeight(eyelash2, 1, currentEyeWeight);
				}
				else if (eyelash2.sharedMesh.blendShapeCount > 0)
				{
					SetEyelashBlendShapeWeight(eyelash2, 0, currentEyeWeight);
					SetEyelashBlendShapeWeight(eyelash2, 1, currentEyeWeight);
				}
				if (resetToClose && currentEyeWeight == 100f)
				{
					closing = true;
					SetEyelashBlendShapeWeight(eyelash2, 0, 100f);
					SetEyelashBlendShapeWeight(eyelash2, 1, 100f);
				}
				if (resetToOpen)
				{
					if (currentEyeWeight < openEyeWeight)
					{
						currentEyeWeight = 0f;
						SetEyelashBlendShapeWeight(eyelash2, 0, 0f);
						SetEyelashBlendShapeWeight(eyelash2, 1, 0f);
					}
				}
				else if (blinkTimer > blinkTime)
				{
					blinking = true;
				}
				else
				{
					blinkTimer += Time.deltaTime * runtimeBlinkSpeed;
				}
			}
		}
		if (pairEyeMove && leftEyeBone != null && rightEyeBone != null)
		{
			if (m_OnSetEyeMove != null)
			{
				m_IsCallSetEyeMove = true;
				m_OnSetEyeMove(leftEyeBone, rightEyeBone, XMove, YMove);
			}
			else
			{
				XMove = Mathf.Clamp(XMove, -1f, 1f);
				YMove = Mathf.Clamp(YMove, -1f, 1f);
				originalX = XMove * 0.0085f;
				originalY = YMove * 0.0085f;
				leftEyeBone.localPosition = new Vector3(originalX, originalY, leftEyeBone.localPosition.z);
				rightEyeBone.localPosition = new Vector3(originalX, originalY, rightEyeBone.localPosition.z);
			}
		}
		else if (m_IsCallSetEyeMove)
		{
			m_IsCallSetEyeMove = false;
			m_OnCloseEyeMove?.Invoke();
		}
		shakeEyes.LateUpdate();
	}

	private void SetEyelashBlendShapeWeight(SkinnedMeshRenderer eyelashRenderer, int index, float weight)
	{
		if (weight < eyeWeightLimitMin[index])
		{
			weight = eyeWeightLimitMin[index];
		}
		if (weight > eyeWeightLimitMax[index])
		{
			weight = eyeWeightLimitMax[index];
		}
		eyelashRenderer?.SetBlendShapeWeight(index, weight);
	}

	public void ResetEyeWeightLimit()
	{
		for (int i = 0; i < eyeWeightLimitMin.Length; i++)
		{
			eyeWeightLimitMin[i] = 0f;
		}
		for (int j = 0; j < eyeWeightLimitMax.Length; j++)
		{
			eyeWeightLimitMax[j] = 100f;
		}
	}

	public void SetEyeMoveCallback(Action<Transform, Transform, float, float> setEyeMove, Action closeEyeMove)
	{
		m_OnSetEyeMove = setEyeMove;
		m_OnCloseEyeMove = closeEyeMove;
	}
}
