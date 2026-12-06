using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CameraRotationController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JAOMBFAHGPC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CameraRotationController _003C_003E4__this;

		private float _003CverticalAngleDiff_003E5__2;

		private float _003ChorizontalAngleDiff_003E5__3;

		private float _003CcurVerticalAngle_003E5__4;

		private float _003CcurHorizontalAngle_003E5__5;

		private float _003Ctimer_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JAOMBFAHGPC(int _003C_003E1__state)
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
			CameraRotationController cameraRotationController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CverticalAngleDiff_003E5__2 = Mathf.DeltaAngle(cameraRotationController.KGAIEDJIIHP, 0f);
				_003ChorizontalAngleDiff_003E5__3 = Mathf.DeltaAngle(cameraRotationController.MNLGGAFDFJD, 0f);
				_003CcurVerticalAngle_003E5__4 = 0f;
				_003CcurHorizontalAngle_003E5__5 = 0f;
				float num2 = 0f;
				_003Ctimer_003E5__6 = 0f;
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctimer_003E5__6 <= 1f)
			{
				_003Ctimer_003E5__6 += Time.deltaTime / cameraRotationController.transitionToOriginTime;
				float num2 = Mathf.Lerp(0f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.SmoothStep(0f, 1f, _003Ctimer_003E5__6)));
				float num3 = Mathf.Lerp(0f, _003CverticalAngleDiff_003E5__2, num2);
				float num4 = num3 - _003CcurVerticalAngle_003E5__4;
				_003CcurVerticalAngle_003E5__4 = num3;
				cameraRotationController.KGAIEDJIIHP += num4;
				float num5 = Mathf.Lerp(0f, _003ChorizontalAngleDiff_003E5__3, num2);
				float num6 = num5 - _003CcurHorizontalAngle_003E5__5;
				_003CcurHorizontalAngle_003E5__5 = num5;
				cameraRotationController.MNLGGAFDFJD += num6;
				Vector3 normalized = (new Vector3(cameraRotationController.transform.position.x, cameraRotationController.target.position.y, cameraRotationController.transform.position.z) - cameraRotationController.target.position).normalized;
				cameraRotationController.transform.RotateAround(cameraRotationController.target.position, Vector3.Cross(normalized, cameraRotationController.target.up), num4);
				cameraRotationController.transform.RotateAround(cameraRotationController.target.position, cameraRotationController.target.up, num6);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			cameraRotationController.transform.eulerAngles = cameraRotationController.targetAngles;
			cameraRotationController.KGAIEDJIIHP = 0f;
			cameraRotationController.MNLGGAFDFJD = 0f;
			cameraRotationController.PJNDPJIMNGH = null;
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
			throw new NotSupportedException();
		}
	}

	public Transform target;

	public Vector3 targetAngles;

	public float speed = 0.5f;

	public bool horizontalEnable = true;

	public Vector2 horizontalRotateAngleRange = new Vector2(-360f, 360f);

	public bool verticalEnable = true;

	public Vector2 verticalRotateAngleRange = new Vector2(-89f, 89f);

	public float transitionToOriginTime = 1f;

	private float MNLGGAFDFJD;

	private float KGAIEDJIIHP;

	private Coroutine PJNDPJIMNGH;

	protected virtual void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (target != null && (horizontalEnable || verticalEnable))
		{
			if (PJNDPJIMNGH != null)
			{
				StopCoroutine(PJNDPJIMNGH);
				PJNDPJIMNGH = null;
			}
			CMHNBBFFCJL.y = 0f - CMHNBBFFCJL.y;
			bool flag = ((Mathf.Abs(CMHNBBFFCJL.x) > Mathf.Abs(CMHNBBFFCJL.y)) ? horizontalEnable : (!verticalEnable));
			float num = (flag ? (CMHNBBFFCJL.x * speed) : (CMHNBBFFCJL.y * speed));
			Vector2 vector = (flag ? horizontalRotateAngleRange : verticalRotateAngleRange);
			Vector3 normalized = (transform.position - target.position).normalized;
			Vector3 normalized2 = (new Vector3(transform.position.x, target.position.y, transform.position.z) - target.position).normalized;
			Vector3 axis = (flag ? target.up : Vector3.Cross(normalized2, target.up));
			float num2 = (flag ? Vector3.SignedAngle(target.forward, normalized2, axis) : Vector3.SignedAngle(normalized2, normalized, axis));
			num = Mathf.Clamp(num2 + num, vector.x, vector.y) - num2;
			if (flag)
			{
				MNLGGAFDFJD = transform.eulerAngles.y - targetAngles.y;
			}
			else
			{
				KGAIEDJIIHP += num;
			}
			if (MNLGGAFDFJD < horizontalRotateAngleRange.x)
			{
				MNLGGAFDFJD = horizontalRotateAngleRange.x;
				num = 0f;
			}
			if (MNLGGAFDFJD > horizontalRotateAngleRange.y)
			{
				MNLGGAFDFJD = horizontalRotateAngleRange.y;
				num = 0f;
			}
			transform.RotateAround(target.position, axis, num);
		}
	}

	protected virtual void BFEFCBICKAE()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nint)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: stloc 0 (out-of-bounds)*/;
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ >= 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000e: Unknown opcode: 0xC8*/;
	}

	private void FDAPANAOIEM(bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += NNLHDFNIOBC;
			Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += MPKFMMPFGBK;
			Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN += BFEFCBICKAE;
		}
		else
		{
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= NNLHDFNIOBC;
			Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= MPKFMMPFGBK;
			Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= BFEFCBICKAE;
		}
	}

	private void OnEnable()
	{
		FDAPANAOIEM(IMBDBDFDNLH: true);
		MNLGGAFDFJD = 0f;
		KGAIEDJIIHP = 0f;
		targetAngles = transform.eulerAngles;
	}

	private void OnDisable()
	{
		FDAPANAOIEM(IMBDBDFDNLH: false);
	}

	protected virtual void MPKFMMPFGBK(Vector2 IGMLPMEPABC)
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nint)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: stloc 0 (out-of-bounds)*/;
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ >= 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000e: Unknown opcode: 0xC8*/;
	}

	[IteratorStateMachine(typeof(JAOMBFAHGPC))]
	private IEnumerator ENAEPDODMON()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JAOMBFAHGPC(0)
		{
			_003C_003E4__this = this
		};
	}

	public void MLCBIPNBJLE(Transform PHNHENOECNH)
	{
	}
}
