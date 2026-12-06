using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using RootMotion.FinalIK;
using UniRx;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class BarrackCharacterTouchController : CharacterCameraScaleController
{
	public enum BOGKDABGELE
	{
		Left = -1,
		Default,
		Right,
		UpsideDown
	}

	public struct IBCHPHGDMBH
	{
		public float DEFOAMHMDLH;

		public float ICLEKPNHJIH;

		public float JOIDIJOGHOB;

		public float EMEOIDHKHAC;

		public Vector3 NLGELOCPHJD;

		public Vector3 CCPHPEKCAOP;

		public float OOIEJDNNFBN;

		public Vector3 DHPIMCBDLHM;

		public Vector3 MJCMFLMCPIL;

		public float OMIAMIPOGAK;
	}

	[CompilerGenerated]
	private sealed class OFDIBABBOPN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BarrackCharacterTouchController _003C_003E4__this;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((byte)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((byte)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OFDIBABBOPN(int _003C_003E1__state)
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
			BarrackCharacterTouchController barrackCharacterTouchController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (barrackCharacterTouchController.JGKFCPJJMGG)
			{
				barrackCharacterTouchController.GELHCKHFBNI(0f - barrackCharacterTouchController.KABHKFJCAGK);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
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

	[CompilerGenerated]
	private sealed class LEJEECCBEFO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BarrackCharacterTouchController _003C_003E4__this;

		public float to;

		private float _003Cfrom_003E5__2;

		private float _003Ctime_003E5__3;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((int)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((int)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LEJEECCBEFO(int _003C_003E1__state)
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
			BarrackCharacterTouchController barrackCharacterTouchController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cfrom_003E5__2 = barrackCharacterTouchController.JAFJKMHJDCG;
				_003Ctime_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctime_003E5__3 <= barrackCharacterTouchController.lookAtToInteractiveDuration)
			{
				_003Ctime_003E5__3 += Time.deltaTime;
				float t = Mathf.Clamp((_003Ctime_003E5__3 + Time.deltaTime) / barrackCharacterTouchController.lookAtToInteractiveDuration, 0f, 1f);
				barrackCharacterTouchController.OOOPCHCNONO(Mathf.Lerp(_003Cfrom_003E5__2, to, t));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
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

	[CompilerGenerated]
	private sealed class MAPEFDMGNKG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BarrackCharacterTouchController _003C_003E4__this;

		private CinemachineVirtualCameraBase _003CbaseCamera_003E5__2;

		private Vector3 _003CbaseTargetXZPos_003E5__3;

		private float _003CcurVerticalAngle_003E5__4;

		private float _003CverticalAngleDiff_003E5__5;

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
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
			}
		}

		[DebuggerHidden]
		public MAPEFDMGNKG(int _003C_003E1__state)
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
			BarrackCharacterTouchController barrackCharacterTouchController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				barrackCharacterTouchController.CDGBDNNFGLB = true;
				_003CbaseCamera_003E5__2 = barrackCharacterTouchController.KENCAHHFCJN.BDDFHKIHCLP("Base");
				Vector3 position = barrackCharacterTouchController.KNDBJGOJMAN.transform.position;
				_003CbaseTargetXZPos_003E5__3 = new Vector3(position.x, 0f, position.z);
				float x = barrackCharacterTouchController.KENCAHHFCJN.EHFIHEJFLIC("Base").eulerAngles.x;
				_003CcurVerticalAngle_003E5__4 = 0f;
				_003CverticalAngleDiff_003E5__5 = Mathf.DeltaAngle(x, barrackCharacterTouchController.BaseToLookAtStartAngleX);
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
				_003Ctimer_003E5__6 += Time.deltaTime / barrackCharacterTouchController.BaseToLookAtTransitionTime;
				float num2 = Mathf.Lerp(0f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.SmoothStep(0f, 1f, _003Ctimer_003E5__6)));
				float num3 = Mathf.Lerp(0f, _003CverticalAngleDiff_003E5__5, num2);
				float dHGMFPJDFNG = num3 - _003CcurVerticalAngle_003E5__4;
				_003CcurVerticalAngle_003E5__4 = num3;
				Vector3 finalPosition = _003CbaseCamera_003E5__2.State.FinalPosition;
				finalPosition.y = 0f;
				Vector3 aINAKKLMPEA = Vector3.Cross((finalPosition - _003CbaseTargetXZPos_003E5__3).normalized, barrackCharacterTouchController.MIAKBLINDKC.transform.up);
				barrackCharacterTouchController.GCCCKLLNOHH(aINAKKLMPEA, dHGMFPJDFNG, EBIJOMFBNKF: false, LECJCGIPBHM: true, KHLCFICIFJC: false);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			barrackCharacterTouchController.LLKHGHECKBL?.Invoke();
			barrackCharacterTouchController.KENCAHHFCJN.PKMCADKMLAF("LookAt");
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = barrackCharacterTouchController.KENCAHHFCJN.BDDFHKIHCLP("CharacterNear");
			barrackCharacterTouchController.CAALKDGIABB = cinemachineVirtualCameraBase.transform.eulerAngles;
			barrackCharacterTouchController.EBFOMOPHEPI = true;
			barrackCharacterTouchController.CDGBDNNFGLB = false;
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

	[CompilerGenerated]
	private sealed class HJJAIPDJLHK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BarrackCharacterTouchController _003C_003E4__this;

		private CinemachineVirtualCameraBase _003CbaseCamera_003E5__2;

		private Vector3 _003CbaseTargetXZPos_003E5__3;

		private float _003CverticalAngleDiff_003E5__4;

		private float _003CcurVerticalAngle_003E5__5;

		private float _003CcurHorizontalAngle_003E5__6;

		private float _003ChorizontalAngleDiff_003E5__7;

		private float _003CstartLookAtCameraLerpWeight_003E5__8;

		private float _003Ctimer_003E5__9;

		private float _003CbackToBaseTime_003E5__10;

		private float _003CstartGlobalYOffset_003E5__11;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public HJJAIPDJLHK(int _003C_003E1__state)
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
			BarrackCharacterTouchController barrackCharacterTouchController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				barrackCharacterTouchController.CDGBDNNFGLB = true;
				barrackCharacterTouchController.GJIEOKEBCDF(IMBDBDFDNLH: false);
				_003CbaseCamera_003E5__2 = barrackCharacterTouchController.KENCAHHFCJN.BDDFHKIHCLP("Base");
				if (barrackCharacterTouchController.KNDBJGOJMAN == null)
				{
					LoggerHelper.Error("模型资源缺失！");
				}
				Vector3 position = barrackCharacterTouchController.KNDBJGOJMAN.transform.position;
				_003CbaseTargetXZPos_003E5__3 = new Vector3(position.x, 0f, position.z);
				_003CverticalAngleDiff_003E5__4 = Mathf.DeltaAngle(barrackCharacterTouchController.KGAIEDJIIHP, 0f);
				_003CcurVerticalAngle_003E5__5 = 0f;
				_003CcurHorizontalAngle_003E5__6 = 0f;
				_003ChorizontalAngleDiff_003E5__7 = Mathf.DeltaAngle(barrackCharacterTouchController.MNLGGAFDFJD, 0f);
				_003CstartLookAtCameraLerpWeight_003E5__8 = barrackCharacterTouchController.JAFJKMHJDCG;
				float num2 = 0f;
				_003Ctimer_003E5__9 = 0f;
				_003CbackToBaseTime_003E5__10 = Mathf.Max(Mathf.Abs(_003CverticalAngleDiff_003E5__4) / Mathf.Max(Mathf.Abs(barrackCharacterTouchController.VerticalRotateAngleRange.x), Mathf.Abs(barrackCharacterTouchController.VerticalRotateAngleRange.y)), Mathf.Max(1f - barrackCharacterTouchController.JAFJKMHJDCG, Mathf.Abs(_003ChorizontalAngleDiff_003E5__7) / 180f)) * barrackCharacterTouchController.LookAtToBaseTransitionTime;
				_003CstartGlobalYOffset_003E5__11 = barrackCharacterTouchController.globalLookAtCameraYOffset;
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctimer_003E5__9 <= 1f)
			{
				float num2;
				if (barrackCharacterTouchController.UseLookAtToBaseCurve)
				{
					_003Ctimer_003E5__9 += Time.deltaTime / _003CbackToBaseTime_003E5__10;
					num2 = Mathf.Lerp(0f, 1f, barrackCharacterTouchController.LookAtToBaseCurve.Evaluate(_003Ctimer_003E5__9));
				}
				else
				{
					_003Ctimer_003E5__9 += Time.deltaTime / _003CbackToBaseTime_003E5__10;
					num2 = Mathf.Lerp(0f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.SmoothStep(0f, 1f, _003Ctimer_003E5__9)));
				}
				barrackCharacterTouchController.globalLookAtCameraYOffset = Mathf.Lerp(_003CstartGlobalYOffset_003E5__11, 0f, num2);
				float num3 = Mathf.Lerp(0f, _003CverticalAngleDiff_003E5__4, num2);
				float dHGMFPJDFNG = num3 - _003CcurVerticalAngle_003E5__5;
				_003CcurVerticalAngle_003E5__5 = num3;
				Vector3 finalPosition = _003CbaseCamera_003E5__2.State.FinalPosition;
				finalPosition.y = 0f;
				Vector3 aINAKKLMPEA = Vector3.Cross((finalPosition - _003CbaseTargetXZPos_003E5__3).normalized, barrackCharacterTouchController.MIAKBLINDKC.transform.up);
				barrackCharacterTouchController.GCCCKLLNOHH(aINAKKLMPEA, dHGMFPJDFNG, EBIJOMFBNKF: false, LECJCGIPBHM: true, KHLCFICIFJC: false);
				float num4 = Mathf.Lerp(0f, _003ChorizontalAngleDiff_003E5__7, num2);
				float dHGMFPJDFNG2 = num4 - _003CcurHorizontalAngle_003E5__6;
				_003CcurHorizontalAngle_003E5__6 = num4;
				barrackCharacterTouchController.GCCCKLLNOHH(barrackCharacterTouchController.MIAKBLINDKC.transform.up, dHGMFPJDFNG2, EBIJOMFBNKF: true, LECJCGIPBHM: true, KHLCFICIFJC: false);
				barrackCharacterTouchController.FEONDOLDJHH(Mathf.Lerp(_003CstartLookAtCameraLerpWeight_003E5__8, 1f, num2));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			barrackCharacterTouchController.AOOGFJKHNFI?.Invoke();
			barrackCharacterTouchController.JHPBCEBBOJJ();
			barrackCharacterTouchController.KENCAHHFCJN.PKMCADKMLAF("Base");
			barrackCharacterTouchController.MNHFGGICCCB = 0f;
			barrackCharacterTouchController.BKJIIJGMHHL = false;
			barrackCharacterTouchController.CAALKDGIABB = Vector3.zero;
			if (barrackCharacterTouchController.ICOEMLMFECF != null)
			{
				barrackCharacterTouchController.ICOEMLMFECF.ADNGDECPLIP = false;
			}
			barrackCharacterTouchController.CDGBDNNFGLB = false;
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

	[CompilerGenerated]
	private sealed class FNMHGFLJLBH
	{
		public BarrackCharacterTouchController _003C_003E4__this;

		public IBCHPHGDMBH savedCameraState;

		internal void EMGNDBMCPNE(object o)
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = _003C_003E4__this.KENCAHHFCJN.BDDFHKIHCLP("Base");
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = _003C_003E4__this.KENCAHHFCJN.BDDFHKIHCLP("CharacterNear");
			if (cinemachineVirtualCameraBase != null && cinemachineVirtualCameraBase2 != null)
			{
				CinemachineVirtualCamera cinemachineVirtualCamera = cinemachineVirtualCameraBase as CinemachineVirtualCamera;
				cinemachineVirtualCameraBase.transform.position = savedCameraState.NLGELOCPHJD;
				cinemachineVirtualCameraBase.transform.eulerAngles = savedCameraState.CCPHPEKCAOP;
				cinemachineVirtualCamera.m_Lens.FieldOfView = savedCameraState.OOIEJDNNFBN;
				CinemachineVirtualCamera cinemachineVirtualCamera2 = cinemachineVirtualCameraBase2 as CinemachineVirtualCamera;
				cinemachineVirtualCameraBase2.transform.position = savedCameraState.DHPIMCBDLHM;
				cinemachineVirtualCameraBase2.transform.eulerAngles = savedCameraState.MJCMFLMCPIL;
				cinemachineVirtualCamera2.m_Lens.FieldOfView = savedCameraState.OMIAMIPOGAK;
				_003C_003E4__this.MNLGGAFDFJD = savedCameraState.ICLEKPNHJIH;
				_003C_003E4__this.KGAIEDJIIHP = savedCameraState.JOIDIJOGHOB;
				_003C_003E4__this.globalLookAtCameraYOffset = savedCameraState.EMEOIDHKHAC;
				_003C_003E4__this.JLKLCLJAJKC.transform.position = _003C_003E4__this.ECFIFFLJFPI + _003C_003E4__this.LKLDDHPAPHA + new Vector3(0f, _003C_003E4__this.globalLookAtCameraYOffset, 0f);
				_003C_003E4__this.FEONDOLDJHH(savedCameraState.DEFOAMHMDLH);
				_003C_003E4__this.GJIEOKEBCDF(_003C_003E4__this.JAFJKMHJDCG - _003C_003E4__this.LookAtThreshold < Mathf.Epsilon);
			}
		}

		public FNMHGFLJLBH()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private BOGKDABGELE OAKBADJMEPB;

	private bool CFEKHIHADLJ;

	private bool LGAFPJGFOOP;

	private bool NMMKPBDGKKM;

	private float GMDLFHGPMKJ;

	public float smoothDampDuration = 0.3f;

	private float CCDCIMHALHM;

	private float JJIAEJPLDKJ;

	private float OPHOLGKLAGC;

	private float GEDJNCKJLGI = 1f;

	private float GFJKDJLCOIM = 1f;

	private float JCMJEFLHFIN = 1f;

	private ScreenOrientation LOLDOAFEJJA = ScreenOrientation.LandscapeLeft;

	public Vector3 nearCameraOffset = new Vector3(0f, 0.03f, 0f);

	private Vector3 ECFIFFLJFPI;

	private Vector3 LKLDDHPAPHA;

	private Vector3 NDJFKMPGMPB;

	private Vector3 EEOOEPGADAI;

	private CinemachineOrientation ENICNICEEMA;

	public float NearestDistance = 1f;

	public float FarthestDistance = 10f;

	public float NearestFOV = 60f;

	public float FarthestFOV = 60f;

	public float NearestEulerAngleX = 15f;

	public float FarthestEulerAngleX = 5f;

	public AnimationCurve EulerAngleXTransitionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public float DampingFadeTime = 0.2f;

	public bool DebugMode;

	[Range(0f, 1f)]
	public float TransitionProgress;

	public Vector2 HorizontalRotateAngleRange = new Vector2(-360f, 360f);

	public Vector2 VerticalRotateAngleRange = new Vector2(-89f, 89f);

	public float BaseToLookAtTransitionTime = 0.5f;

	public float LookAtToBaseTransitionTime = 1f;

	public bool UseLookAtToBaseCurve;

	public AnimationCurve LookAtToBaseCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[Range(0f, 1f)]
	public float LookAtThreshold;

	public float BaseToLookAtStartAngleX = 2f;

	[Range(0f, 1f)]
	public float LookAtFollowDuration = 0.4f;

	[Range(0f, 1f)]
	public float LookAtRange;

	public float transitionFadeTime = 0.3f;

	public float lookAtToInteractiveDuration = 0.3f;

	public float globalVerticalMoveSpeed = 0.01f;

	public float globalLookAtCameraYOffset;

	public float minCharacterNearTargetHeight = 0.2f;

	public bool enableCharacterNearEulerXRotate;

	public float minCharacterNearCamEulerX = -20f;

	public float characterNearRotateSpeed = 0.2f;

	[HideInInspector]
	public bool needAnglesInterpolation;

	private float EPKFLBIEBGG;

	private float OOFGHBKDEKJ;

	private float MNLGGAFDFJD;

	private float KGAIEDJIIHP;

	private GameObject NHEDLOKHMLG;

	private GameObject KNDBJGOJMAN;

	private GameObject JLKLCLJAJKC;

	private GameObject NOAPAPDMBEN;

	private GameObject KBNFHBDPGMF;

	private LookAtIK PAFJKMAEENJ;

	private LookAtIKFixer ICOEMLMFECF;

	private LimbIK JKBLLHNDHBM;

	private FixLookAtInitialPosition[] MADODMJGIJN;

	private float JAFJKMHJDCG = 1f;

	private Vector3 CAALKDGIABB = Vector3.zero;

	private bool BKJIIJGMHHL;

	private float MNHFGGICCCB;

	private Action ABGMAFOLEKP;

	private Action EDCFHGGPNBP;

	private Action<float> GJMDELOBJLN;

	private Action NCDLNKMHONG;

	private Action LLKHGHECKBL;

	private Action AOOGFJKHNFI;

	[NonSerialized]
	public float maxFocalLength = 1f;

	private float KABHKFJCAGK = 0.5f;

	private bool JGKFCPJJMGG;

	private bool LHGJODMEICO;

	private bool CDGBDNNFGLB;

	[CompilerGenerated]
	private BarrackCharacterCameraCtrl LNLIMIHDPMK__BackingField;

	private NOKEEPBGACP GPDGKGPIAIC;

	private bool AOCGIIHLKEN = true;

	private List<RaycastResult> FDNOOOFLMBC = new List<RaycastResult>();

	public BOGKDABGELE EFEEGKAABGN
	{
		get
		{
			return OAKBADJMEPB;
		}
		set
		{
			if (OAKBADJMEPB != value)
			{
				MAGKKIDDMGI(OAKBADJMEPB, value);
				OAKBADJMEPB = value;
				NMMKPBDGKKM = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(31003u, this, (int)OAKBADJMEPB);
			}
		}
	}

	public bool EBHIPOKHGBC
	{
		get
		{
			return LGAFPJGFOOP;
		}
		set
		{
			if (LGAFPJGFOOP != value)
			{
				if (value)
				{
					AAGAJGLGNMK();
				}
				LGAFPJGFOOP = value;
			}
		}
	}

	public BarrackCharacterCameraCtrl KENCAHHFCJN
	{
		[CompilerGenerated]
		get
		{
			return LNLIMIHDPMK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LNLIMIHDPMK__BackingField = value;
		}
	}

	public float OMFEHFCOJCD
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	public float DGOFOFLAFAM => MNLGGAFDFJD;

	public float AFENMFDENPK => KGAIEDJIIHP;

	public void BEOBMAFHMNH()
	{
		EBFOMOPHEPI = false;
		StartCoroutine(EPEEGKMIBBP());
		EBHIPOKHGBC = false;
	}

	private float BAPHNPFPFDE(BOGKDABGELE PLCFFDLGPCK)
	{
		return (float)PLCFFDLGPCK * 90f;
	}

	private bool KKHJNPOKAMG()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = GFInput.mousePosition;
		EventSystem.current.RaycastAll(pointerEventData, FDNOOOFLMBC);
		foreach (RaycastResult item in FDNOOOFLMBC)
		{
			ClickResponseComponent component = item.gameObject.GetComponent<ClickResponseComponent>();
			if (!component)
			{
				continue;
			}
			Transform parent = component.transform.parent;
			if (!(parent == null))
			{
				ScrollRect component2 = parent.GetComponent<ScrollRect>();
				if (!(component2 == null) && RectTransformUtility.RectangleContainsScreenPoint(component2.viewport, pointerEventData.position, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<Canvas>().worldCamera))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void COANNFJCFBF()
	{
		float a = Mathf.Abs(Mathf.DeltaAngle(OPHOLGKLAGC, JJIAEJPLDKJ));
		float num = Mathf.Abs(Mathf.DeltaAngle(GMDLFHGPMKJ, JJIAEJPLDKJ));
		float t = Mathf.Clamp01(1f - num / Mathf.Max(a, 0.001f));
		GEDJNCKJLGI = Mathf.Lerp(JCMJEFLHFIN, GFJKDJLCOIM, t);
		LKLDDHPAPHA = Vector3.Lerp(EEOOEPGADAI, NDJFKMPGMPB, t);
	}

	private void CNIINHAPDAN()
	{
		float num = Mathf.DeltaAngle(GMDLFHGPMKJ, JJIAEJPLDKJ);
		GMDLFHGPMKJ = JJIAEJPLDKJ - num;
		GMDLFHGPMKJ = Mathf.SmoothDampAngle(GMDLFHGPMKJ, JJIAEJPLDKJ, ref CCDCIMHALHM, smoothDampDuration);
		if (Mathf.Abs(CCDCIMHALHM) < 0.1f && Mathf.Abs(num) < 0.05f)
		{
			NMMKPBDGKKM = false;
			CCDCIMHALHM = 0f;
			GMDLFHGPMKJ = JJIAEJPLDKJ;
		}
		COANNFJCFBF();
		HHHJFOGNPCD();
		if (!BarrackHelper.JPDJAOLLJPE.HNOBPEFKMDE())
		{
			FEONDOLDJHH(JAFJKMHJDCG);
		}
	}

	private void GMNNGJCJMAD(Vector3 NHLPKFFGLCK)
	{
		if (!(KENCAHHFCJN != null) || !(KENCAHHFCJN.MBFJIJAIOIO != "LookAt") || !(KENCAHHFCJN.MBFJIJAIOIO != "Interact"))
		{
			Light light = KENCAHHFCJN.POICMICFKOE;
			if (light != null)
			{
				Vector3 vector = KENCAHHFCJN.CPGJLIEKLAF;
				Vector3 eulerAngles = BarrackCharacterCameraCtrl.FGCKBAEJHIM;
				eulerAngles.y = NHLPKFFGLCK.y + vector.y;
				light.transform.eulerAngles = eulerAngles;
			}
		}
	}

	private void AAGAJGLGNMK()
	{
		LOLDOAFEJJA = Screen.orientation;
		Screen.autorotateToLandscapeLeft = false;
		Screen.autorotateToLandscapeRight = false;
		Screen.autorotateToPortrait = false;
		Screen.autorotateToPortraitUpsideDown = false;
		CFEKHIHADLJ = true;
	}

	private float HADMFJLPCAI(BOGKDABGELE PLCFFDLGPCK)
	{
		if (PLCFFDLGPCK != BOGKDABGELE.Default && PLCFFDLGPCK != BOGKDABGELE.UpsideDown)
		{
			return (float)Screen.height / (float)Screen.width;
		}
		return 1f;
	}

	public new static BarrackCharacterTouchController GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		BarrackCharacterTouchController barrackCharacterTouchController = PJIBLJBPEAO.GetComponent<BarrackCharacterTouchController>();
		if (barrackCharacterTouchController == null)
		{
			barrackCharacterTouchController = PJIBLJBPEAO.AddComponent<BarrackCharacterTouchController>();
		}
		return barrackCharacterTouchController;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (KNDBJGOJMAN != null)
		{
			UnityEngine.Object.Destroy(KNDBJGOJMAN);
		}
		if (JLKLCLJAJKC != null)
		{
			UnityEngine.Object.Destroy(JLKLCLJAJKC);
		}
		if (NOAPAPDMBEN != null)
		{
			UnityEngine.Object.Destroy(NOAPAPDMBEN);
		}
		if (KBNFHBDPGMF != null)
		{
			UnityEngine.Object.Destroy(KBNFHBDPGMF);
		}
	}

	private void LHMHHHDINAB()
	{
		GMDLFHGPMKJ = 0f;
		JJIAEJPLDKJ = GMDLFHGPMKJ;
		OPHOLGKLAGC = GMDLFHGPMKJ;
		GEDJNCKJLGI = 1f;
		GFJKDJLCOIM = GEDJNCKJLGI;
		JCMJEFLHFIN = GEDJNCKJLGI;
		ECFIFFLJFPI = Vector3.zero;
		LKLDDHPAPHA = Vector3.zero;
		NDJFKMPGMPB = Vector3.zero;
		EEOOEPGADAI = Vector3.zero;
	}

	[IteratorStateMachine(typeof(LEJEECCBEFO))]
	private IEnumerator GHFNLGIMPDA(float BHPNAHLMIHE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LEJEECCBEFO(0)
		{
			_003C_003E4__this = this,
			to = BHPNAHLMIHE
		};
	}

	private static float2x2 MOJNGJOFPMH(float MJGBDJGDBIC)
	{
		math.sincos(0f - MJGBDJGDBIC, out var s, out var c);
		return new float2x2(c, s, 0f - s, c);
	}

	public void OOOPCHCNONO(float HKBKMKOIBMD)
	{
		if (!Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC)
		{
			DepthOfField depthOfField = KENCAHHFCJN.PNFALOFNNMG();
			if (depthOfField != null)
			{
				depthOfField.focalLength.Override(Mathf.Lerp(maxFocalLength, 1f, HKBKMKOIBMD));
			}
		}
	}

	public void KLNLLBEIKJM(Vector3 OPADFCOKLIM)
	{
		NOAPAPDMBEN.transform.position = OPADFCOKLIM;
	}

	public void FBPEIJJDBHN(Action EKKHGACDHMG)
	{
		AOOGFJKHNFI = EKKHGACDHMG;
	}

	public void OMMNFFANBKE()
	{
		if (JLKLCLJAJKC != null && NHEDLOKHMLG != null && MIAKBLINDKC != null)
		{
			FEONDOLDJHH(JAFJKMHJDCG);
		}
	}

	public void OMALPNELCPH(Action<float> MEEPBPJJGMN)
	{
		GJMDELOBJLN = MEEPBPJJGMN;
	}

	public void EGFMAICCGBN(IBCHPHGDMBH LGJCJCCHMNA, bool HNDPEKOFOPB = false)
	{
		FNMHGFLJLBH CS_0024_003C_003E8__locals25 = new FNMHGFLJLBH();
		CS_0024_003C_003E8__locals25._003C_003E4__this = this;
		CS_0024_003C_003E8__locals25.savedCameraState = LGJCJCCHMNA;
		if (!(MIAKBLINDKC != null))
		{
			return;
		}
		BarrackHelper.JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.LookAt);
		KENCAHHFCJN.NKJGKHAJDBN(IMBDBDFDNLH: true, BBBNMHJHDJO.LookAt);
		KENCAHHFCJN.FIKFNJKJCHM(IMBDBDFDNLH: false);
		if (ICOEMLMFECF != null)
		{
			ICOEMLMFECF.ADNGDECPLIP = true;
		}
		KENCAHHFCJN.EBFODONGMPD(KNDBJGOJMAN.transform);
		DGOIPFDIOOP();
		EIKLIMGAOKP = HNDPEKOFOPB;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = CS_0024_003C_003E8__locals25._003C_003E4__this.KENCAHHFCJN.BDDFHKIHCLP("Base");
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = CS_0024_003C_003E8__locals25._003C_003E4__this.KENCAHHFCJN.BDDFHKIHCLP("CharacterNear");
			if (cinemachineVirtualCameraBase != null && cinemachineVirtualCameraBase2 != null)
			{
				CinemachineVirtualCamera cinemachineVirtualCamera = cinemachineVirtualCameraBase as CinemachineVirtualCamera;
				cinemachineVirtualCameraBase.transform.position = CS_0024_003C_003E8__locals25.savedCameraState.NLGELOCPHJD;
				cinemachineVirtualCameraBase.transform.eulerAngles = CS_0024_003C_003E8__locals25.savedCameraState.CCPHPEKCAOP;
				cinemachineVirtualCamera.m_Lens.FieldOfView = CS_0024_003C_003E8__locals25.savedCameraState.OOIEJDNNFBN;
				CinemachineVirtualCamera cinemachineVirtualCamera2 = cinemachineVirtualCameraBase2 as CinemachineVirtualCamera;
				cinemachineVirtualCameraBase2.transform.position = CS_0024_003C_003E8__locals25.savedCameraState.DHPIMCBDLHM;
				cinemachineVirtualCameraBase2.transform.eulerAngles = CS_0024_003C_003E8__locals25.savedCameraState.MJCMFLMCPIL;
				cinemachineVirtualCamera2.m_Lens.FieldOfView = CS_0024_003C_003E8__locals25.savedCameraState.OMIAMIPOGAK;
				CS_0024_003C_003E8__locals25._003C_003E4__this.MNLGGAFDFJD = CS_0024_003C_003E8__locals25.savedCameraState.ICLEKPNHJIH;
				CS_0024_003C_003E8__locals25._003C_003E4__this.KGAIEDJIIHP = CS_0024_003C_003E8__locals25.savedCameraState.JOIDIJOGHOB;
				CS_0024_003C_003E8__locals25._003C_003E4__this.globalLookAtCameraYOffset = CS_0024_003C_003E8__locals25.savedCameraState.EMEOIDHKHAC;
				CS_0024_003C_003E8__locals25._003C_003E4__this.JLKLCLJAJKC.transform.position = CS_0024_003C_003E8__locals25._003C_003E4__this.ECFIFFLJFPI + CS_0024_003C_003E8__locals25._003C_003E4__this.LKLDDHPAPHA + new Vector3(0f, CS_0024_003C_003E8__locals25._003C_003E4__this.globalLookAtCameraYOffset, 0f);
				CS_0024_003C_003E8__locals25._003C_003E4__this.FEONDOLDJHH(CS_0024_003C_003E8__locals25.savedCameraState.DEFOAMHMDLH);
				CS_0024_003C_003E8__locals25._003C_003E4__this.GJIEOKEBCDF(CS_0024_003C_003E8__locals25._003C_003E4__this.JAFJKMHJDCG - CS_0024_003C_003E8__locals25._003C_003E4__this.LookAtThreshold < Mathf.Epsilon);
			}
		});
	}

	public void DGOIPFDIOOP()
	{
		if (MIAKBLINDKC != null)
		{
			if (KNDBJGOJMAN == null)
			{
				KNDBJGOJMAN = new GameObject("BaseVirtualCameraTarget");
			}
			if (JLKLCLJAJKC == null)
			{
				JLKLCLJAJKC = new GameObject("CharNearVirtualCameraTarget");
			}
			if (NOAPAPDMBEN == null)
			{
				NOAPAPDMBEN = new GameObject("StageUpVirtualCameraTarget");
			}
			if (NHEDLOKHMLG == null)
			{
				NHEDLOKHMLG = new GameObject("CurModelHead");
			}
			PHIMJLHCJGA();
			KENCAHHFCJN.HNKPEIIIPOO(JLKLCLJAJKC.transform);
			KENCAHHFCJN.FMOPOMHKFEK(JLKLCLJAJKC.transform);
			KENCAHHFCJN.GCJHLDDGKDE(NHEDLOKHMLG.transform);
			KENCAHHFCJN.EPBNCIMOIOO(NHEDLOKHMLG.transform);
			Vector3 position = MIAKBLINDKC.transform.position;
			Vector3 vector = KENCAHHFCJN.GBCBKJPJOMA("Base");
			Vector3 vector2 = KENCAHHFCJN.EHFIHEJFLIC("Base") * Vector3.forward;
			float num = 0f;
			if (Mathf.Abs(vector2.x) > Mathf.Epsilon)
			{
				num = (position.x - vector.x) / vector2.x;
			}
			else if (Mathf.Abs(vector2.z) > Mathf.Epsilon)
			{
				num = (position.z - vector.z) / vector2.z;
			}
			position.y = vector.y + vector2.y * num;
			KNDBJGOJMAN.transform.position = position;
			KENCAHHFCJN.IKKALOLDCMJ("StageUp", NOAPAPDMBEN.transform);
			LHGJODMEICO = true;
		}
	}

	public override void IFIMHCALEOC()
	{
		base.IFIMHCALEOC();
		KENCAHHFCJN.EBFODONGMPD(null);
	}

	public void FHPBAMNPLPF(Vector3 OPADFCOKLIM)
	{
		KENCAHHFCJN.ABEMMACPGNN("StageUp", OPADFCOKLIM);
	}

	private void MAGKKIDDMGI(BOGKDABGELE FEJNILNCPEL, BOGKDABGELE BHPNAHLMIHE)
	{
		OPHOLGKLAGC = GMDLFHGPMKJ;
		JCMJEFLHFIN = GEDJNCKJLGI;
		EEOOEPGADAI = LKLDDHPAPHA;
		JJIAEJPLDKJ = BAPHNPFPFDE(BHPNAHLMIHE);
		GFJKDJLCOIM = HADMFJLPCAI(BHPNAHLMIHE);
		NDJFKMPGMPB = FKNLKGMCLHE(BHPNAHLMIHE);
	}

	private void PHIMJLHCJGA()
	{
		MADODMJGIJN = MIAKBLINDKC.GetComponentsInChildren<FixLookAtInitialPosition>();
		if (MADODMJGIJN.Length != 0)
		{
			if (ICOEMLMFECF != null)
			{
				ICOEMLMFECF.idleHeadForward = -MADODMJGIJN[0].idleHeadForward;
				ICOEMLMFECF.idleChestForward = -MADODMJGIJN[0].idleChestForward;
			}
			ECFIFFLJFPI = MADODMJGIJN[0].idleHeadPos;
			ECFIFFLJFPI.x = 0f - ECFIFFLJFPI.x;
			ECFIFFLJFPI.z = 0f - ECFIFFLJFPI.z;
		}
		if (MADODMJGIJN.Length != 0)
		{
			Vector3 zero = Vector3.zero;
			FixLookAtInitialPosition[] mADODMJGIJN = MADODMJGIJN;
			foreach (FixLookAtInitialPosition fixLookAtInitialPosition in mADODMJGIJN)
			{
				zero += fixLookAtInitialPosition.idleHeadPos;
			}
			NHEDLOKHMLG.transform.position = zero / MADODMJGIJN.Length;
		}
	}

	protected override void LateUpdate()
	{
		Camera camera = KENCAHHFCJN.HCLHKANHJGB;
		if (camera != null)
		{
			GMNNGJCJMAD(camera.transform.eulerAngles);
		}
	}

	public float DEBHKDMEPLI()
	{
		return GMDLFHGPMKJ;
	}

	public void CGCJAJOBDBP()
	{
		KENCAHHFCJN.NKJGKHAJDBN(IMBDBDFDNLH: true, BBBNMHJHDJO.LookAt);
		KENCAHHFCJN.FIKFNJKJCHM(IMBDBDFDNLH: false);
		OOOPCHCNONO(JAFJKMHJDCG);
		globalLookAtCameraYOffset = 0f;
		StartCoroutine(CKGHJBLMLHJ());
		EBHIPOKHGBC = true;
		if (ICOEMLMFECF != null)
		{
			ICOEMLMFECF.ADNGDECPLIP = true;
		}
	}

	public void OKENIGKMFAC(NOKEEPBGACP NJLELAOLJLP, bool AIKFJPOFFHH = true)
	{
		AOCGIIHLKEN = AIKFJPOFFHH;
		if (NJLELAOLJLP != null)
		{
			GPDGKGPIAIC = NJLELAOLJLP;
			GPDGKGPIAIC.JCODFFEKMNA = NNLHDFNIOBC;
			GPDGKGPIAIC.FLCPEOIGPIP = GELHCKHFBNI;
			GPDGKGPIAIC.MANDOPDKCMK(OLNJLCGMCGL: true);
			GPDGKGPIAIC.JHPBPHNNDNB();
		}
		else if (GPDGKGPIAIC != null)
		{
			GPDGKGPIAIC.ILLIIPANEOH();
			GPDGKGPIAIC.MANDOPDKCMK(OLNJLCGMCGL: false);
			GPDGKGPIAIC.FKBEHNIDJED();
			GPDGKGPIAIC = null;
		}
	}

	private void PINPJKILHDO(DeviceOrientation PLCEGNLDOPO)
	{
		bool flag = Screen.orientation == ScreenOrientation.LandscapeRight;
		switch (PLCEGNLDOPO)
		{
		case DeviceOrientation.Portrait:
			EFEEGKAABGN = (flag ? BOGKDABGELE.Right : BOGKDABGELE.Left);
			break;
		case DeviceOrientation.PortraitUpsideDown:
			EFEEGKAABGN = ((!flag) ? BOGKDABGELE.Right : BOGKDABGELE.Left);
			break;
		case DeviceOrientation.LandscapeLeft:
			EFEEGKAABGN = (flag ? BOGKDABGELE.UpsideDown : BOGKDABGELE.Default);
			break;
		case DeviceOrientation.LandscapeRight:
			EFEEGKAABGN = ((!flag) ? BOGKDABGELE.UpsideDown : BOGKDABGELE.Default);
			break;
		case DeviceOrientation.Unknown:
		case DeviceOrientation.FaceUp:
		case DeviceOrientation.FaceDown:
			break;
		}
	}

	[IteratorStateMachine(typeof(MAPEFDMGNKG))]
	private IEnumerator CKGHJBLMLHJ()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MAPEFDMGNKG(0)
		{
			_003C_003E4__this = this
		};
	}

	[CompilerGenerated]
	private void CANPHDFGPKF(float LMOJOLOLOCJ)
	{
		GJMDELOBJLN?.Invoke(LMOJOLOLOCJ);
	}

	private void MNBFMCCOEEH(ref CameraState ALAJIPDGMHM, ref CameraState AAHJIFNHCMM)
	{
		LensSettings lens = ALAJIPDGMHM.Lens;
		float fieldOfView = lens.FieldOfView;
		lens.FieldOfView = fieldOfView * GEDJNCKJLGI;
		lens.Dutch = GMDLFHGPMKJ;
		ALAJIPDGMHM.Lens = lens;
		LensSettings lens2 = AAHJIFNHCMM.Lens;
		float fieldOfView2 = lens2.FieldOfView;
		lens2.FieldOfView = fieldOfView2 * GEDJNCKJLGI;
		lens2.Dutch = GMDLFHGPMKJ;
		AAHJIFNHCMM.Lens = lens2;
	}

	public Vector2 FDHLPFFKFLA()
	{
		return new Vector2(MNLGGAFDFJD, KGAIEDJIIHP);
	}

	public float ACNALMOOGHF()
	{
		return EEEDLOICNLL();
	}

	public override void DPFICIBAILK(GameObject PJIBLJBPEAO)
	{
		PLDJEJPNAMB pLDJEJPNAMB = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<PLDJEJPNAMB>();
		if (pLDJEJPNAMB != null && pLDJEJPNAMB.NFPCBJLKFBL)
		{
			MIAKBLINDKC = PJIBLJBPEAO;
			DGOIPFDIOOP();
			FKCBMADAKNM();
			base.DPFICIBAILK(PJIBLJBPEAO);
		}
	}

	private void HHHJFOGNPCD()
	{
		if (ENICNICEEMA == null)
		{
			ENICNICEEMA = KENCAHHFCJN.BDDFHKIHCLP("Interact").GetComponentInChildren<CinemachineOrientation>();
		}
		ENICNICEEMA.m_Dutch = GMDLFHGPMKJ;
		ENICNICEEMA.m_FovyMultiplier = GEDJNCKJLGI;
	}

	protected override void GELHCKHFBNI(float EIKCADFNADP)
	{
		if (AOCGIIHLKEN && !KKHJNPOKAMG() && !CDGBDNNFGLB && KENCAHHFCJN.MBFJIJAIOIO == "LookAt" && EIKLIMGAOKP)
		{
			float num = Sensity * EIKCADFNADP;
			bool flag = false;
			JAFJKMHJDCG = Mathf.Clamp01(0f - num + JAFJKMHJDCG);
			if (Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC)
			{
				JAFJKMHJDCG = Mathf.Max(JAFJKMHJDCG, 0.4f);
			}
			FEONDOLDJHH(JAFJKMHJDCG);
			GJIEOKEBCDF(JAFJKMHJDCG - LookAtThreshold < Mathf.Epsilon);
			bool flag2 = Mathf.Abs(JAFJKMHJDCG - 1f) < Mathf.Epsilon;
			flag = JAFJKMHJDCG < Mathf.Epsilon;
			if (flag2)
			{
				ABGMAFOLEKP?.Invoke();
				ABGMAFOLEKP = null;
				JGKFCPJJMGG = false;
			}
			if (flag)
			{
				EDCFHGGPNBP?.Invoke();
				EDCFHGGPNBP = null;
			}
		}
	}

	public void DGCELFCAHAH()
	{
		KENCAHHFCJN.NKJGKHAJDBN(IMBDBDFDNLH: false, BBBNMHJHDJO.LookAt);
	}

	public void FEONDOLDJHH(float HKBKMKOIBMD)
	{
		JAFJKMHJDCG = HKBKMKOIBMD;
		CinemachineBrain brain = KENCAHHFCJN.brain;
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = KENCAHHFCJN.BDDFHKIHCLP("Base");
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = KENCAHHFCJN.BDDFHKIHCLP("CharacterNear");
		BarrackMixingCamera barrackMixingCamera = KENCAHHFCJN.BDDFHKIHCLP("LookAt") as BarrackMixingCamera;
		if (brain != null && cinemachineVirtualCameraBase != null && cinemachineVirtualCameraBase2 != null && barrackMixingCamera != null)
		{
			cinemachineVirtualCameraBase.UpdateCameraState(brain.DefaultWorldUp, Time.deltaTime);
			cinemachineVirtualCameraBase2.UpdateCameraState(brain.DefaultWorldUp, Time.deltaTime);
			CameraState ALAJIPDGMHM = cinemachineVirtualCameraBase2.State;
			CameraState AAHJIFNHCMM = cinemachineVirtualCameraBase.State;
			MNBFMCCOEEH(ref ALAJIPDGMHM, ref AAHJIFNHCMM);
			barrackMixingCamera.LBIMFMMJGML(ALAJIPDGMHM, AAHJIFNHCMM, HKBKMKOIBMD);
			barrackMixingCamera.enabled = true;
			GMNNGJCJMAD(barrackMixingCamera.State.RawOrientation.eulerAngles);
		}
		OOOPCHCNONO(HKBKMKOIBMD);
	}

	public void JHPBCEBBOJJ()
	{
		JAFJKMHJDCG = 1f;
		MNLGGAFDFJD = 0f;
		KGAIEDJIIHP = 0f;
		KENCAHHFCJN.NKJGKHAJDBN(IMBDBDFDNLH: false, BBBNMHJHDJO.LookAt);
		KENCAHHFCJN.FIKFNJKJCHM(IMBDBDFDNLH: true);
	}

	private void NGDKCEEFDAL()
	{
		Singleton<FBMILMFLJFI>.Instance.BJAHNHPMBOO();
		JJIAEJPLDKJ = 0f;
		CFEKHIHADLJ = false;
	}

	protected override void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (CDGBDNNFGLB || !(MIAKBLINDKC != null) || !EIKLIMGAOKP || !(KENCAHHFCJN.MBFJIJAIOIO == "LookAt"))
		{
			return;
		}
		Vector3 position = KNDBJGOJMAN.transform.position;
		CMHNBBFFCJL = math.mul(MOJNGJOFPMH(DEBHKDMEPLI() * ((float)Math.PI / 180f)), CMHNBBFFCJL);
		CMHNBBFFCJL.y = 0f - CMHNBBFFCJL.y;
		bool flag = Mathf.Abs(CMHNBBFFCJL.x) > Mathf.Abs(CMHNBBFFCJL.y);
		float num = (flag ? (CMHNBBFFCJL.x * RotateSpeed) : (CMHNBBFFCJL.y * RotateSpeed));
		Vector2 vector = (flag ? HorizontalRotateAngleRange : VerticalRotateAngleRange);
		Vector3 normalized = (transform.position - position).normalized;
		Vector3 normalized2 = (new Vector3(transform.position.x, position.y, transform.position.z) - position).normalized;
		Vector3 vector2 = (flag ? MIAKBLINDKC.transform.up : Vector3.Cross(normalized2, MIAKBLINDKC.transform.up));
		float num2 = (flag ? Vector3.SignedAngle(MIAKBLINDKC.transform.forward, normalized2, vector2) : Vector3.SignedAngle(normalized2, normalized, vector2));
		num = Mathf.Clamp(num2 + num, vector.x, vector.y) - num2;
		bool flag2 = Mathf.Abs(JAFJKMHJDCG - 1f) > Mathf.Epsilon;
		Vector3 vector3 = ECFIFFLJFPI + LKLDDHPAPHA;
		if (flag2 && !flag && !BKJIIJGMHHL)
		{
			float num3 = CMHNBBFFCJL.y * globalVerticalMoveSpeed;
			float num4 = Mathf.Min(0f, num3 + globalLookAtCameraYOffset);
			if (vector3.y + num4 < minCharacterNearTargetHeight)
			{
				if (enableCharacterNearEulerXRotate)
				{
					BKJIIJGMHHL = true;
				}
				num4 = minCharacterNearTargetHeight - vector3.y;
			}
			globalLookAtCameraYOffset = num4;
		}
		bool lECJCGIPBHM = !flag2 && !flag;
		bool flag3 = enableCharacterNearEulerXRotate && BKJIIJGMHHL && !flag;
		if (flag3)
		{
			num = CMHNBBFFCJL.y * characterNearRotateSpeed;
			float num5 = MNHFGGICCCB + num;
			if (num5 > 0f)
			{
				BKJIIJGMHHL = false;
				num = 0f - MNHFGGICCCB;
			}
			else if (num5 < minCharacterNearCamEulerX)
			{
				num = minCharacterNearCamEulerX - MNHFGGICCCB;
			}
			MNHFGGICCCB += num;
		}
		GCCCKLLNOHH(vector2, num, flag, lECJCGIPBHM, flag3);
	}

	public override void LJCEGMNMCOC(Action EABBEAIOHII = null)
	{
		base.LJCEGMNMCOC(EABBEAIOHII);
		KENCAHHFCJN.EBFODONGMPD(KNDBJGOJMAN.transform);
	}

	public void KAAJONAEHLO(Action MKHDLMMIPJG)
	{
		ABGMAFOLEKP = MKHDLMMIPJG;
		JGKFCPJJMGG = true;
		StartCoroutine(ILKIPCFBKKA());
	}

	public void MLJBIGAFJPA()
	{
		StartCoroutine(GHFNLGIMPDA(1f));
	}

	public void DGCOFDNPJML(float MEEPBPJJGMN, CinemachineFramingTransposer CJEKGCIILEM = null)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = KENCAHHFCJN.NKDLELLDLGG as CinemachineVirtualCamera;
		float t = Mathf.Clamp01((MEEPBPJJGMN - NearestDistance) / (FarthestDistance - NearestDistance));
		if (CJEKGCIILEM == null)
		{
			CJEKGCIILEM = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		}
		float cameraDistance = Mathf.Lerp(NearestDistance, FarthestDistance, t);
		CJEKGCIILEM.m_CameraDistance = cameraDistance;
		cinemachineVirtualCamera.m_Lens.FieldOfView = Mathf.Lerp(NearestFOV, FarthestFOV, t);
	}

	protected override void Update()
	{
		base.Update();
		if (GAKFOCJDCIP != null)
		{
			bool flag = GAKFOCJDCIP.GetCurrentAnimatorStateInfo(0).IsName("BarrackIdle");
			if (JKBLLHNDHBM != null)
			{
				JKBLLHNDHBM.enabled = flag;
			}
			if (ICOEMLMFECF != null && ICOEMLMFECF.morphController != null)
			{
				bool flag2 = flag;
				if (BarrackHelper.JPDJAOLLJPE.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing)
				{
					flag2 = false;
				}
				ICOEMLMFECF.morphController.enabled = flag2;
			}
		}
		if (CFEKHIHADLJ)
		{
			GNIFLPOGOHM();
			if (!EBHIPOKHGBC && !NMMKPBDGKKM)
			{
				NGDKCEEFDAL();
			}
		}
	}

	public float EEEDLOICNLL()
	{
		if (JLKLCLJAJKC != null)
		{
			float y = LKLDDHPAPHA.y;
			float y2 = JLKLCLJAJKC.transform.position.y;
			float num = ECFIFFLJFPI.y + y;
			float num2 = minCharacterNearTargetHeight;
			return Mathf.Clamp01((y2 - num2) / (num - num2));
		}
		return 1f;
	}

	public IBCHPHGDMBH JFIGJPHHHIL()
	{
		IBCHPHGDMBH result = default;
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = KENCAHHFCJN.BDDFHKIHCLP("Base");
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = KENCAHHFCJN.BDDFHKIHCLP("CharacterNear");
		if (cinemachineVirtualCameraBase != null && cinemachineVirtualCameraBase2 != null)
		{
			return new IBCHPHGDMBH
			{
				NLGELOCPHJD = cinemachineVirtualCameraBase.transform.position,
				CCPHPEKCAOP = cinemachineVirtualCameraBase.transform.eulerAngles,
				OOIEJDNNFBN = cinemachineVirtualCameraBase.State.Lens.FieldOfView,
				DHPIMCBDLHM = cinemachineVirtualCameraBase2.transform.position,
				MJCMFLMCPIL = cinemachineVirtualCameraBase2.transform.eulerAngles,
				OMIAMIPOGAK = cinemachineVirtualCameraBase2.State.Lens.FieldOfView,
				DEFOAMHMDLH = JAFJKMHJDCG,
				ICLEKPNHJIH = MNLGGAFDFJD,
				JOIDIJOGHOB = KGAIEDJIIHP,
				EMEOIDHKHAC = globalLookAtCameraYOffset
			};
		}
		LoggerHelper.Error("Base camera or CharNear camera is null!");
		return result;
	}

	public float OJBBDANCIKJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public float GHAHGMNGGDH()
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.back;
		if (null != MIAKBLINDKC && null != MIAKBLINDKC.gameObject)
		{
			vector = MIAKBLINDKC.transform.position;
			vector2 = MIAKBLINDKC.transform.forward.normalized;
		}
		Vector3 normalized = (KENCAHHFCJN.BDDFHKIHCLP("Base").transform.position - vector).normalized;
		normalized.y = vector.y;
		return Vector3.SignedAngle(vector2, normalized, Vector3.up);
	}

	private void GNIFLPOGOHM()
	{
		if (EBHIPOKHGBC)
		{
			JGICENNDMIO();
		}
		else
		{
			EFEEGKAABGN = BOGKDABGELE.Default;
		}
		if (NMMKPBDGKKM)
		{
			CNIINHAPDAN();
		}
	}

	public void GJIEOKEBCDF(bool IMBDBDFDNLH)
	{
		if (ICOEMLMFECF != null)
		{
			ICOEMLMFECF.MEPKDJMPKCO = IMBDBDFDNLH;
		}
	}

	private void JGICENNDMIO()
	{
	}

	private Vector3 FKNLKGMCLHE(BOGKDABGELE PLCFFDLGPCK)
	{
		if (PLCFFDLGPCK != BOGKDABGELE.Default && PLCFFDLGPCK != BOGKDABGELE.UpsideDown)
		{
			return nearCameraOffset;
		}
		return Vector3.zero;
	}

	public void GMGEBFFOPMP()
	{
		StartCoroutine(GHFNLGIMPDA(0f));
	}

	public void GGDELMMMJLN()
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = KENCAHHFCJN.BDDFHKIHCLP("Base") as CinemachineVirtualCamera;
		CinemachineVirtualCamera obj = KENCAHHFCJN.BDDFHKIHCLP("Interact") as CinemachineVirtualCamera;
		obj.m_Lens.FieldOfView = cinemachineVirtualCamera.m_Lens.FieldOfView;
		obj.GetComponent<Camera>().fieldOfView = cinemachineVirtualCamera.m_Lens.FieldOfView;
	}

	private void GCCCKLLNOHH(Vector3 AINAKKLMPEA, float DHGMFPJDFNG, bool EBIJOMFBNKF, bool LECJCGIPBHM, bool KHLCFICIFJC)
	{
		if (EBIJOMFBNKF)
		{
			MNLGGAFDFJD += DHGMFPJDFNG;
		}
		else if (LECJCGIPBHM)
		{
			KGAIEDJIIHP += DHGMFPJDFNG;
		}
		JLKLCLJAJKC.transform.position = ECFIFFLJFPI + LKLDDHPAPHA + new Vector3(0f, globalLookAtCameraYOffset, 0f);
		if (EBIJOMFBNKF | LECJCGIPBHM)
		{
			KENCAHHFCJN.BDDFHKIHCLP("Base").transform.RotateAround(KNDBJGOJMAN.transform.position, AINAKKLMPEA, DHGMFPJDFNG);
		}
		if (EBIJOMFBNKF | KHLCFICIFJC)
		{
			KENCAHHFCJN.BDDFHKIHCLP("CharacterNear").transform.RotateAround(JLKLCLJAJKC.transform.position, AINAKKLMPEA, DHGMFPJDFNG);
		}
		FEONDOLDJHH(JAFJKMHJDCG);
	}

	[IteratorStateMachine(typeof(HJJAIPDJLHK))]
	private IEnumerator EPEEGKMIBBP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HJJAIPDJLHK(0)
		{
			_003C_003E4__this = this
		};
	}

	protected void Awake()
	{
		this.ObserveEveryValueChanged((BarrackCharacterTouchController self) => self.JAFJKMHJDCG).Subscribe((float LMOJOLOLOCJ) =>
		{
			GJMDELOBJLN?.Invoke(LMOJOLOLOCJ);
		});
		LHMHHHDINAB();
	}

	public void ENMNOLDJGGF(Action EKKHGACDHMG)
	{
		LLKHGHECKBL = EKKHGACDHMG;
	}

	private void FKCBMADAKNM()
	{
		if (!(MIAKBLINDKC != null))
		{
			return;
		}
		PAFJKMAEENJ = MIAKBLINDKC.GetComponent<LookAtIK>();
		if (KBNFHBDPGMF == null)
		{
			KBNFHBDPGMF = new GameObject("VirtualLookAtTarget");
		}
		if (PAFJKMAEENJ != null)
		{
			PAFJKMAEENJ.solver.target = KBNFHBDPGMF.transform;
			PAFJKMAEENJ.solver.IKPositionWeight = 0f;
			PAFJKMAEENJ.enabled = true;
			ICOEMLMFECF = MIAKBLINDKC.GGIKAPJFCNL<LookAtIKFixer>();
			ICOEMLMFECF.character = MIAKBLINDKC;
			ICOEMLMFECF.brainTransform = KENCAHHFCJN.brain.transform;
			ICOEMLMFECF.charNearTargetTransform = JLKLCLJAJKC.transform;
			ICOEMLMFECF.targetTransform = KBNFHBDPGMF.transform;
			ICOEMLMFECF.followDuration = LookAtFollowDuration;
			ICOEMLMFECF.transitionFadeTime = transitionFadeTime;
			JKBLLHNDHBM = MIAKBLINDKC.GetComponent<LimbIK>();
			if (KENCAHHFCJN.MBFJIJAIOIO == "Base")
			{
				GJIEOKEBCDF(IMBDBDFDNLH: false);
			}
		}
		PHIMJLHCJGA();
	}

	[IteratorStateMachine(typeof(OFDIBABBOPN))]
	private IEnumerator ILKIPCFBKKA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OFDIBABBOPN(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void FACGADFBGNK()
	{
		_ = enabled;
	}

	private float MOFDGBNPJOG(float MGBMEPEDDOB, CinemachineFramingTransposer CJEKGCIILEM = null)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = KENCAHHFCJN.NKDLELLDLGG as CinemachineVirtualCamera;
		if (CJEKGCIILEM == null)
		{
			CJEKGCIILEM = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
		}
		float cameraDistance = CJEKGCIILEM.m_CameraDistance;
		CJEKGCIILEM.m_CameraDistance = Mathf.SmoothDamp(cameraDistance, MGBMEPEDDOB, ref EPKFLBIEBGG, DampingFadeTime);
		float num = Mathf.Clamp01((CJEKGCIILEM.m_CameraDistance - NearestDistance) / (FarthestDistance - NearestDistance));
		cinemachineVirtualCamera.m_Lens.FieldOfView = Mathf.Lerp(NearestFOV, FarthestFOV, num);
		return num;
	}
}
