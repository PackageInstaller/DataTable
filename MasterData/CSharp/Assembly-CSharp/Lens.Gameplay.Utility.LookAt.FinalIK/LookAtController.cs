using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Utility.LookAt.FinalIK;

[ExecuteAlways]
public class LookAtController : MonoBehaviour
{
	private struct SolverTargetOverride
	{
		public ulong id;

		public Transform target;
	}

	public readonly struct SolverTargetOverrideHandle
	{
		private readonly LookAtController m_controller;

		private readonly ulong m_id;

		public bool HasValue => m_id != 0;

		internal SolverTargetOverrideHandle(LookAtController controller, ulong id)
		{
			m_controller = controller;
			m_id = id;
		}

		public void End()
		{
			if (m_controller != null)
			{
				m_controller.EndSolverTargetOverride(m_id);
			}
		}
	}

	public LookAtIK ik;

	public float lookAtAngleLimit = 360f;

	public float rotateAngleLimit = 360f;

	public Transform testTarget;

	[SerializeField]
	private Transform m_target;

	private List<SolverTargetOverride> m_solverTargetOverrides;

	private ulong m_nextSolverTargetOverrideId;

	[Range(0f, 1f)]
	public float weight = 1f;

	public Vector3 offset;

	[Tooltip("The time it takes to switch targets.")]
	public float targetSwitchSmoothTime = 0.3f;

	[Tooltip("The time it takes to blend in/out of LookAtIK weight.")]
	public float weightSmoothTime = 0.3f;

	[Header("Turning Towards The Target")]
	[Tooltip("Enables smooth turning towards the target according to the parameters under this header.")]
	public bool smoothTurnTowardsTarget = true;

	[Tooltip("Speed of turning towards the target using Vector3.RotateTowards.")]
	public float maxRadiansDelta = 3f;

	[Tooltip("Speed of moving towards the target using Vector3.RotateTowards.")]
	public float maxMagnitudeDelta = 3f;

	[Tooltip("Speed of slerping towards the target.")]
	public float slerpSpeed = 3f;

	[Tooltip("The position of the pivot that the look at target is rotated around relative to the root of the character.")]
	public Vector3 pivotOffsetFromRoot = Vector3.up;

	[Tooltip("Minimum distance of looking from the first bone. Keeps the solver from failing if the target is too close.")]
	public float minDistance = 1f;

	[Header("RootRotation")]
	[Tooltip("Character root will be rotate around the Y axis to keep root forward within this angle from the look direction.")]
	[Range(0f, 180f)]
	public float maxRootAngle = 45f;

	public Transform lastTarget;

	private float switchWeight;

	private float switchWeightV;

	private float weightV;

	private Vector3 lastPosition;

	private Vector3 dir;

	private bool lastSmoothTowardsTarget;

	public Transform eyeL;

	public Transform eyeR;

	private Quaternion eyeOriForwardL;

	private Quaternion eyeOriForwardR;

	public Transform newTarget;

	private Transform savedTarget;

	private float m_currentFadeTime;

	private float m_fadeTotalTime;

	private bool m_isFading;

	private bool m_isStopping;

	private float m_startWeight;

	public Transform target
	{
		get
		{
			return m_target;
		}
		set
		{
			m_target = value;
			ik.solver.checkTarget = value;
		}
	}

	private Vector3 pivot => ik.transform.position + ik.transform.rotation * pivotOffsetFromRoot;

	public bool IsStopping => m_isStopping;

	public void SetTarget(Transform target)
	{
		this.target = target;
		RefreshSolverTarget();
	}

	public SolverTargetOverrideHandle BeginSolverTargetOverride(Transform target)
	{
		if (m_solverTargetOverrides == null)
		{
			m_solverTargetOverrides = new List<SolverTargetOverride>();
		}
		ulong id = checked(++m_nextSolverTargetOverrideId);
		m_solverTargetOverrides.Add(new SolverTargetOverride
		{
			id = id,
			target = target
		});
		RefreshSolverTarget();
		return new SolverTargetOverrideHandle(this, id);
	}

	private void EndSolverTargetOverride(ulong id)
	{
		if (m_solverTargetOverrides == null)
		{
			return;
		}
		for (int num = m_solverTargetOverrides.Count - 1; num >= 0; num--)
		{
			if (m_solverTargetOverrides.get_Item(num).id == id)
			{
				m_solverTargetOverrides.RemoveAt(num);
				RefreshSolverTarget();
				break;
			}
		}
	}

	private void RefreshSolverTarget()
	{
		if ((bool)ik && ik.solver != null)
		{
			int num = m_solverTargetOverrides?.Count ?? 0;
			ik.solver.target = ((num > 0) ? m_solverTargetOverrides.get_Item(num - 1).target : null);
		}
	}

	private void Start()
	{
		lastPosition = ik.solver.IKPosition;
		dir = ik.solver.IKPosition - pivot;
		if (rotateAngleLimit > lookAtAngleLimit)
		{
			rotateAngleLimit = lookAtAngleLimit;
		}
		if ((bool)eyeL)
		{
			eyeOriForwardL = eyeL.localRotation;
		}
		if ((bool)eyeR)
		{
			eyeOriForwardR = eyeR.localRotation;
		}
	}

	private void OnEnable()
	{
		WorldProxy.GetInstance()?.RegisterMonoLateUpdate<LookAtController>(OnLateUpdate);
	}

	private void OnDisable()
	{
		WorldProxy.GetInstance()?.DeregisterMonoLateUpdate<LookAtController>(OnLateUpdate);
	}

	private float remap(float x, float t1, float t2, float s1, float s2)
	{
		return (x - t1) / (t2 - t1) * (s2 - s1) + s1;
	}

	public void ChangeTarget()
	{
		target = newTarget;
		newTarget = savedTarget;
		if (newTarget != savedTarget)
		{
			lastTarget = savedTarget;
		}
	}

	private void LateUpdate()
	{
		if (!UseManualUpdatePath())
		{
			LateUpdateFunction();
		}
	}

	private void OnLateUpdate(float dt)
	{
		if (UseManualUpdatePath())
		{
			LateUpdateFunction();
		}
	}

	private bool UseManualUpdatePath()
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			return Application.isPlaying;
		}
		return false;
	}

	private void LateUpdateFunction()
	{
		if (!target)
		{
			if ((bool)eyeL)
			{
				eyeL.localRotation = eyeOriForwardL;
			}
			if ((bool)eyeR)
			{
				eyeR.localRotation = eyeOriForwardR;
			}
		}
		if (target != lastTarget)
		{
			if (lastTarget == null && target != null && ik.solver.IKPositionWeight <= 0f)
			{
				lastPosition = target.position;
				dir = target.position - pivot;
				ik.solver.IKPosition = target.position + offset;
			}
			else
			{
				lastPosition = ik.solver.IKPosition;
				dir = ik.solver.IKPosition - pivot;
			}
			switchWeight = 0f;
			switchWeightV = 0f;
			lastTarget = target;
		}
		float num = ((target != null) ? weight : 0f);
		if (target != null)
		{
			Vector2 vector = (target.position + offset - transform.position).ToVector2XZ();
			Vector2 to = transform.forward.ToVector2XZ();
			if (Vector2.Angle(vector, to) > lookAtAngleLimit / 2f)
			{
				if ((bool)eyeL)
				{
					eyeL.localRotation = eyeOriForwardL;
				}
				if ((bool)eyeR)
				{
					eyeR.localRotation = eyeOriForwardR;
				}
				num = 0f;
			}
		}
		ik.solver.IKPositionWeight = Mathf.SmoothDamp(ik.solver.IKPositionWeight, num, ref weightV, weightSmoothTime);
		if (ik.solver.IKPositionWeight >= 0.999f && num > ik.solver.IKPositionWeight)
		{
			ik.solver.IKPositionWeight = 1f;
		}
		if (ik.solver.IKPositionWeight <= 0.001f && num < ik.solver.IKPositionWeight)
		{
			ik.solver.IKPositionWeight = 0f;
		}
		if (!(ik.solver.IKPositionWeight <= 0f))
		{
			switchWeight = Mathf.SmoothDamp(switchWeight, 1f, ref switchWeightV, targetSwitchSmoothTime);
			if (switchWeight >= 0.999f)
			{
				switchWeight = 1f;
			}
			if (target != null)
			{
				ik.solver.IKPosition = GetFinalPos(switchWeight);
			}
			if (smoothTurnTowardsTarget != lastSmoothTowardsTarget)
			{
				dir = ik.solver.IKPosition - pivot;
				lastSmoothTowardsTarget = smoothTurnTowardsTarget;
			}
			if (smoothTurnTowardsTarget)
			{
				Vector3 b = ik.solver.IKPosition - pivot;
				dir = Vector3.Slerp(dir, b, Time.deltaTime * slerpSpeed);
				dir = Vector3.RotateTowards(dir, b, Time.deltaTime * maxRadiansDelta, maxMagnitudeDelta);
				ik.solver.IKPosition = pivot + dir;
			}
			ApplyMinDistance();
			RootRotation();
		}
	}

	private Vector3 GetFinalPos(float lerpWeight)
	{
		Vector3 vector = Vector3.Lerp(lastPosition, target.position + offset, lerpWeight);
		Vector2 vector2 = (vector - transform.position).ToVector2XZ();
		Vector2 vector3 = transform.forward.ToVector2XZ();
		float value = Vector2.SignedAngle(vector2, vector3);
		value = Mathf.Clamp(value, 0f - rotateAngleLimit, rotateAngleLimit);
		Vector3 vector4 = Quaternion.Euler(0f, value, 0f) * vector3.ToVector3XZ() * vector2.magnitude + transform.position;
		return new Vector3(vector4.x, vector.y, vector4.z);
	}

	public void TurnToTargetImmediately()
	{
		if (!(ik == null) && !(target == null))
		{
			bool flag = smoothTurnTowardsTarget;
			smoothTurnTowardsTarget = false;
			ik.solver.IKPosition = GetFinalPos(1f);
			ik.solver.IKPositionWeight = 1f;
			lastPosition = ik.solver.IKPosition;
			dir = ik.solver.IKPosition - pivot;
			ik.solver.Update();
			lastPosition = ik.solver.IKPosition;
			dir = ik.solver.IKPosition - pivot;
			LateUpdateFunction();
			lastPosition = ik.solver.IKPosition;
			dir = ik.solver.IKPosition - pivot;
			smoothTurnTowardsTarget = flag;
		}
	}

	private void ApplyMinDistance()
	{
		Vector3 vector = pivot;
		Vector3 vector2 = ik.solver.IKPosition - vector;
		vector2 = vector2.normalized * Mathf.Max(vector2.magnitude, minDistance);
		ik.solver.IKPosition = vector + vector2;
	}

	private void RootRotation()
	{
	}

	private void Update()
	{
		if (m_isFading)
		{
			m_currentFadeTime += Time.deltaTime;
			weight = Mathf.Lerp(m_startWeight, 1f, m_currentFadeTime / m_fadeTotalTime);
			if (m_currentFadeTime >= m_fadeTotalTime)
			{
				weight = 1f;
				m_isFading = false;
			}
		}
		if (m_isStopping)
		{
			m_currentFadeTime += Time.deltaTime;
			weight = Mathf.Lerp(m_startWeight, 0f, m_currentFadeTime / m_fadeTotalTime);
			if (m_currentFadeTime >= m_fadeTotalTime)
			{
				weight = 0f;
				m_isStopping = false;
				SetTarget(null);
			}
		}
	}

	public void StartLookingTarget(Transform target, float fadeTime = 0.5f)
	{
		m_startWeight = weight;
		m_currentFadeTime = 0f;
		m_fadeTotalTime = fadeTime;
		SetTarget(target);
		m_isFading = true;
		m_isStopping = false;
	}

	public void ResumeLookingTarget()
	{
		m_isFading = true;
		m_isStopping = false;
	}

	public void StopLookingTarget(float fadeTime = 0.5f)
	{
		m_isStopping = true;
		m_isFading = false;
		m_startWeight = weight;
		m_currentFadeTime = 0f;
		m_fadeTotalTime = fadeTime;
	}
}
