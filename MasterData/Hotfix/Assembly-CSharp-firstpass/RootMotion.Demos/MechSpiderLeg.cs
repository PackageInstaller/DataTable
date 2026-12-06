using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class MechSpiderLeg : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NHCFKNKMJNK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MechSpiderLeg _003C_003E4__this;

		public Vector3 stepStartPosition;

		public Vector3 targetPosition;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEB*/;
			}
		}

		[DebuggerHidden]
		public NHCFKNKMJNK(int _003C_003E1__state)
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
			MechSpiderLeg mechSpiderLeg = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				mechSpiderLeg.EMCMJHLLHPL = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (mechSpiderLeg.EMCMJHLLHPL < 1f)
			{
				mechSpiderLeg.EMCMJHLLHPL += Time.deltaTime * mechSpiderLeg.stepSpeed;
				mechSpiderLeg.OPADFCOKLIM = Vector3.Lerp(stepStartPosition, targetPosition, mechSpiderLeg.EMCMJHLLHPL);
				mechSpiderLeg.OPADFCOKLIM += mechSpiderLeg.mechSpider.transform.up * mechSpiderLeg.yOffset.Evaluate(mechSpiderLeg.EMCMJHLLHPL) * mechSpiderLeg.mechSpider.scale;
				mechSpiderLeg.BAPGNDIJMPA = mechSpiderLeg.OPADFCOKLIM;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			mechSpiderLeg.OPADFCOKLIM = targetPosition;
			mechSpiderLeg.BAPGNDIJMPA = mechSpiderLeg.OPADFCOKLIM;
			if (mechSpiderLeg.sand != null)
			{
				mechSpiderLeg.sand.transform.position = mechSpiderLeg.OPADFCOKLIM - mechSpiderLeg.mechSpider.transform.up * mechSpiderLeg.footHeight * mechSpiderLeg.mechSpider.scale;
				mechSpiderLeg.sand.Emit(20);
			}
			mechSpiderLeg.AGGMCHNBJEL = Time.time;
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

	public MechSpider mechSpider;

	public MechSpiderLeg unSync;

	public Vector3 offset;

	public float minDelay = 0.2f;

	public float maxOffset = 1f;

	public float stepSpeed = 5f;

	public float footHeight = 0.15f;

	public float velocityPrediction = 0.2f;

	public float raycastFocus = 0.1f;

	public AnimationCurve yOffset;

	public Transform foot;

	public Vector3 footUpAxis;

	public float footRotationSpeed = 10f;

	public ParticleSystem sand;

	private IK PLCPKFDFEGJ;

	private float EMCMJHLLHPL = 1f;

	private float AGGMCHNBJEL;

	private Vector3 NBBJGIPKCJN;

	private RaycastHit HCAMKFEPJJI;

	private Quaternion PLCCOKHKHAD;

	private Vector3 OKICMHMGHHP = Vector3.up;

	private Vector3 BAPGNDIJMPA;

	public bool PHDNOMIKPIO => EMCMJHLLHPL < 1f;

	public Vector3 OPADFCOKLIM
	{
		get
		{
			return PLCPKFDFEGJ.DHGJKKAFHDN().JEIECADFLNO();
		}
		set
		{
			PLCPKFDFEGJ.DHGJKKAFHDN().KJFMAGFJALF(value);
		}
	}

	private void PKCIKMMAODB(float MEEPBPJJGMN)
	{
		Vector3 up = mechSpider.transform.up;
		if (Physics.Raycast(BAPGNDIJMPA + up * mechSpider.raycastHeight * mechSpider.scale, -up, out HCAMKFEPJJI, mechSpider.raycastHeight * mechSpider.scale + MEEPBPJJGMN, mechSpider.raycastLayers))
		{
			OPADFCOKLIM = HCAMKFEPJJI.point + HCAMKFEPJJI.normal * footHeight * mechSpider.scale;
		}
	}

	private void Update()
	{
		PKCIKMMAODB(mechSpider.raycastDistance * mechSpider.scale);
		if (!PHDNOMIKPIO && !(Time.time < AGGMCHNBJEL + minDelay) && (!(unSync != null) || !unSync.PHDNOMIKPIO))
		{
			bool BJKEEHDDFGM = false;
			Vector3 vector = ONHOLHDNLJM(out BJKEEHDDFGM, raycastFocus, mechSpider.raycastDistance * mechSpider.scale);
			if (!BJKEEHDDFGM)
			{
				vector = ONHOLHDNLJM(out BJKEEHDDFGM, 0f - raycastFocus, mechSpider.raycastDistance * 3f * mechSpider.scale);
			}
			if (BJKEEHDDFGM && !(Vector3.Distance(OPADFCOKLIM, vector) < maxOffset * mechSpider.scale * UnityEngine.Random.Range(0.9f, 1.2f)))
			{
				StopAllCoroutines();
				StartCoroutine(DNGKFEIIPPF(OPADFCOKLIM, vector));
			}
		}
	}

	private void GGIIMLOLOEH()
	{
		if (!(foot == null))
		{
			foot.localRotation = PLCCOKHKHAD;
			OKICMHMGHHP = Vector3.Slerp(OKICMHMGHHP, HCAMKFEPJJI.normal, Time.deltaTime * footRotationSpeed);
			Quaternion quaternion = Quaternion.FromToRotation(foot.rotation * footUpAxis, OKICMHMGHHP);
			foot.rotation = quaternion * foot.rotation;
		}
	}

	private void Awake()
	{
		PLCPKFDFEGJ = GetComponent<IK>();
		if (foot != null)
		{
			if (footUpAxis == Vector3.zero)
			{
				footUpAxis = Quaternion.Inverse(foot.rotation) * Vector3.up;
			}
			PLCCOKHKHAD = foot.localRotation;
			IKSolver iKSolver = PLCPKFDFEGJ.DHGJKKAFHDN();
			iKSolver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(iKSolver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(GGIIMLOLOEH));
		}
	}

	private void Start()
	{
		EMCMJHLLHPL = 1f;
		HCAMKFEPJJI = default;
		IKSolver.Point[] array = PLCPKFDFEGJ.DHGJKKAFHDN().EGIGNBIDGBN();
		OPADFCOKLIM = array[array.Length - 1].transform.position;
		BAPGNDIJMPA = OPADFCOKLIM;
		HCAMKFEPJJI.point = OPADFCOKLIM;
		NBBJGIPKCJN = mechSpider.transform.InverseTransformPoint(OPADFCOKLIM + offset * mechSpider.scale);
		StartCoroutine(DNGKFEIIPPF(OPADFCOKLIM, OPADFCOKLIM));
	}

	private Vector3 ONHOLHDNLJM(out bool BJKEEHDDFGM, float FACMABGMPMI, float MEEPBPJJGMN)
	{
		BJKEEHDDFGM = false;
		Vector3 vector = mechSpider.transform.TransformPoint(NBBJGIPKCJN) + mechSpider.BIMLBBMNGDF * velocityPrediction;
		Vector3 up = mechSpider.transform.up;
		Vector3 rhs = mechSpider.body.position - OPADFCOKLIM;
		Vector3 axis = Vector3.Cross(up, rhs);
		up = Quaternion.AngleAxis(FACMABGMPMI, axis) * up;
		if (Physics.Raycast(vector + up * mechSpider.raycastHeight * mechSpider.scale, -up, out HCAMKFEPJJI, mechSpider.raycastHeight * mechSpider.scale + MEEPBPJJGMN, mechSpider.raycastLayers))
		{
			BJKEEHDDFGM = true;
		}
		return HCAMKFEPJJI.point + HCAMKFEPJJI.normal * footHeight * mechSpider.scale;
	}

	[IteratorStateMachine(typeof(NHCFKNKMJNK))]
	private IEnumerator DNGKFEIIPPF(Vector3 GALNMALBIFB, Vector3 AIKBEILBMJH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NHCFKNKMJNK(0)
		{
			_003C_003E4__this = this,
			stepStartPosition = GALNMALBIFB,
			targetPosition = AIKBEILBMJH
		};
	}
}
