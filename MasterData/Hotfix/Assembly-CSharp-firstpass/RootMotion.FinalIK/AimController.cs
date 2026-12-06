using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public class AimController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GGCFNBNHMEH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AimController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ < 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ < 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GGCFNBNHMEH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AimController aimController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				aimController.KEJFNBJLKOM = true;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (aimController.DONEAEOOCHF > 0f)
			{
				aimController.DONEAEOOCHF = Mathf.SmoothDamp(aimController.DONEAEOOCHF, 0f, ref aimController.FMJLILBILNA, aimController.turnToTargetTime);
				if (aimController.DONEAEOOCHF < 0.01f)
				{
					aimController.DONEAEOOCHF = 0f;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			aimController.DONEAEOOCHF = 1f;
			aimController.KEJFNBJLKOM = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Tooltip("Reference to the AimIK component.")]
	public AimIK ik;

	[Range(0f, 1f)]
	[Tooltip("Master weight of the IK solver.")]
	public float weight = 1f;

	[Header("Target Smoothing")]
	[Tooltip("The target to aim at. Do not use the Target transform that is assigned to AimIK. Set to null if you wish to stop aiming.")]
	public Transform target;

	[Tooltip("The time it takes to switch targets.")]
	public float targetSwitchSmoothTime = 0.3f;

	[Tooltip("The time it takes to blend in/out of AimIK weight.")]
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

	[Tooltip("Smoothing time for turning towards the yaw and pitch of the target using Mathf.SmoothDampAngle. Value of 0 means smooth damping is disabled.")]
	public float smoothDampTime;

	[Tooltip("The position of the pivot that the aim target is rotated around relative to the root of the character.")]
	public Vector3 pivotOffsetFromRoot = Vector3.up;

	[Tooltip("Minimum distance of aiming from the first bone. Keeps the solver from failing if the target is too close.")]
	public float minDistance = 1f;

	[Tooltip("Offset applied to the target in world space. Convenient for scripting aiming inaccuracy.")]
	public Vector3 offset;

	[Header("RootRotation")]
	[Tooltip("Character root will be rotate around the Y axis to keep root forward within this angle from the aiming direction.")]
	[Range(0f, 180f)]
	public float maxRootAngle = 45f;

	[Tooltip("If enabled, aligns the root forward to target direction after 'Max Root Angle' has been exceeded.")]
	public bool turnToTarget;

	[Tooltip("The time of turning towards the target direction if 'Max Root Angle has been exceeded and 'Turn To Target' is enabled.")]
	public float turnToTargetTime = 0.2f;

	[Header("Mode")]
	[Tooltip("If true, AimIK will consider whatever the current direction of the weapon to be the forward aiming direction and work additively on top of that. This enables you to use recoil and reloading animations seamlessly with AimIK. Adjust the Vector3 value below if the weapon is not aiming perfectly forward in the aiming animation clip.")]
	public bool useAnimatedAimDirection;

	[Tooltip("The direction of the animated weapon aiming in character space. Tweak this value to adjust the aiming. 'Use Animated Aim Direction' must be enabled for this property to work.")]
	public Vector3 animatedAimDirection = Vector3.forward;

	private Transform PGADMHBOFOM;

	private float AEKKKEBEIHK;

	private float COPKLCGMGOL;

	private float DGCBFOBEEIC;

	private Vector3 HOIOOMJHBJL;

	private Vector3 ACCPPFCJFKG;

	private bool EEEEGPABAEC;

	private bool KEJFNBJLKOM;

	private float DONEAEOOCHF = 1f;

	private float FMJLILBILNA;

	private float AGDADBHJCOC;

	private float PMKIKPFLALM;

	private float DNJINIPMCID;

	private Vector3 MOMKFFADDKH => ik.transform.position + ik.transform.rotation * pivotOffsetFromRoot;

	private void CGLGIACOCPG()
	{
		Vector3 vector = MOMKFFADDKH;
		Vector3 vector2 = ik.solver.IKPosition - vector;
		vector2 = vector2.normalized * Mathf.Max(vector2.magnitude, minDistance);
		ik.solver.IKPosition = vector + vector2;
	}

	private void Start()
	{
		HOIOOMJHBJL = ik.solver.IKPosition;
		ACCPPFCJFKG = ik.solver.IKPosition - MOMKFFADDKH;
		ik.solver.target = null;
	}

	private void GAPHFAKLOKK()
	{
		float num = Mathf.Lerp(180f, maxRootAngle * DONEAEOOCHF, ik.solver.IKPositionWeight);
		if (!(num < 180f))
		{
			return;
		}
		Vector3 vector = Quaternion.Inverse(ik.transform.rotation) * (ik.solver.IKPosition - MOMKFFADDKH);
		float num2 = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		float angle = 0f;
		if (num2 > num)
		{
			angle = num2 - num;
			if (!KEJFNBJLKOM && turnToTarget)
			{
				StartCoroutine(MPHHJLLBNJI());
			}
		}
		if (num2 < 0f - num)
		{
			angle = num2 + num;
			if (!KEJFNBJLKOM && turnToTarget)
			{
				StartCoroutine(MPHHJLLBNJI());
			}
		}
		ik.transform.rotation = Quaternion.AngleAxis(angle, ik.transform.up) * ik.transform.rotation;
	}

	private void LateUpdate()
	{
		if (target != PGADMHBOFOM)
		{
			if (PGADMHBOFOM == null && target != null && ik.solver.IKPositionWeight <= 0f)
			{
				HOIOOMJHBJL = target.position;
				ACCPPFCJFKG = target.position - MOMKFFADDKH;
				ik.solver.IKPosition = target.position + offset;
			}
			else
			{
				HOIOOMJHBJL = ik.solver.IKPosition;
				ACCPPFCJFKG = ik.solver.IKPosition - MOMKFFADDKH;
			}
			AEKKKEBEIHK = 0f;
			PGADMHBOFOM = target;
		}
		float num = ((target != null) ? weight : 0f);
		ik.solver.IKPositionWeight = Mathf.SmoothDamp(ik.solver.IKPositionWeight, num, ref DGCBFOBEEIC, weightSmoothTime);
		if (ik.solver.IKPositionWeight >= 0.999f && num > ik.solver.IKPositionWeight)
		{
			ik.solver.IKPositionWeight = 1f;
		}
		if (ik.solver.IKPositionWeight <= 0.001f && num < ik.solver.IKPositionWeight)
		{
			ik.solver.IKPositionWeight = 0f;
		}
		if (ik.solver.IKPositionWeight <= 0f)
		{
			return;
		}
		AEKKKEBEIHK = Mathf.SmoothDamp(AEKKKEBEIHK, 1f, ref COPKLCGMGOL, targetSwitchSmoothTime);
		if (AEKKKEBEIHK >= 0.999f)
		{
			AEKKKEBEIHK = 1f;
		}
		if (target != null)
		{
			ik.solver.IKPosition = Vector3.Lerp(HOIOOMJHBJL, target.position + offset, AEKKKEBEIHK);
		}
		if (smoothTurnTowardsTarget != EEEEGPABAEC)
		{
			ACCPPFCJFKG = ik.solver.IKPosition - MOMKFFADDKH;
			EEEEGPABAEC = smoothTurnTowardsTarget;
		}
		if (smoothTurnTowardsTarget)
		{
			Vector3 vector = ik.solver.IKPosition - MOMKFFADDKH;
			if (slerpSpeed > 0f)
			{
				ACCPPFCJFKG = Vector3.Slerp(ACCPPFCJFKG, vector, Time.deltaTime * slerpSpeed);
			}
			if (maxRadiansDelta > 0f || maxMagnitudeDelta > 0f)
			{
				ACCPPFCJFKG = Vector3.RotateTowards(ACCPPFCJFKG, vector, Time.deltaTime * maxRadiansDelta, maxMagnitudeDelta);
			}
			if (smoothDampTime > 0f)
			{
				float current = GABLKEBLHNF.NDJBMGOBEKI(ACCPPFCJFKG);
				float num2 = GABLKEBLHNF.NDJBMGOBEKI(vector);
				float y = Mathf.SmoothDampAngle(current, num2, ref AGDADBHJCOC, smoothDampTime);
				float current2 = GABLKEBLHNF.EFPMFLIDMKL(ACCPPFCJFKG);
				float num3 = GABLKEBLHNF.EFPMFLIDMKL(vector);
				float x = Mathf.SmoothDampAngle(current2, num3, ref PMKIKPFLALM, smoothDampTime);
				float num4 = Mathf.SmoothDamp(ACCPPFCJFKG.magnitude, vector.magnitude, ref DNJINIPMCID, smoothDampTime);
				ACCPPFCJFKG = Quaternion.Euler(x, y, 0f) * Vector3.forward * num4;
			}
			ik.solver.IKPosition = MOMKFFADDKH + ACCPPFCJFKG;
		}
		CGLGIACOCPG();
		GAPHFAKLOKK();
		if (useAnimatedAimDirection)
		{
			ik.solver.axis = ik.solver.transform.InverseTransformVector(ik.transform.rotation * animatedAimDirection);
		}
	}

	[IteratorStateMachine(typeof(GGCFNBNHMEH))]
	private IEnumerator MPHHJLLBNJI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GGCFNBNHMEH(0)
		{
			_003C_003E4__this = this
		};
	}
}
