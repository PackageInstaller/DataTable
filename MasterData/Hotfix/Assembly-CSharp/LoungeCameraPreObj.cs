using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;

public class LoungeCameraPreObj : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GFIGFJENMNK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoungeCameraPreObj _003C_003E4__this;

		public Vector3 startRot;

		public Vector3 startPos;

		public float startFov;

		private float _003Ctimer_003E5__2;

		private LoungeCameraObj _003CcameraObj_003E5__3;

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
		public GFIGFJENMNK(int _003C_003E1__state)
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
			LoungeCameraPreObj loungeCameraPreObj = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				loungeCameraPreObj.LDGGINKLBMN = true;
				_003Ctimer_003E5__2 = 0f;
				_003CcameraObj_003E5__3 = LoungeHelper.OKCIGDAPKMO.CameraObj;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctimer_003E5__2 <= 1f)
			{
				_003Ctimer_003E5__2 += Time.deltaTime / loungeCameraPreObj.LookAtToBaseTransitionTime;
				loungeCameraPreObj.transform.rotation = Quaternion.Lerp(loungeCameraPreObj.transform.rotation, Quaternion.Euler(startRot), _003Ctimer_003E5__2);
				loungeCameraPreObj.transform.position = Vector3.Lerp(loungeCameraPreObj.transform.position, startPos, _003Ctimer_003E5__2);
				_003CcameraObj_003E5__3.KAEPGHGJLCG();
				_003CcameraObj_003E5__3.Camera.fieldOfView = Mathf.Lerp(_003CcameraObj_003E5__3.Camera.fieldOfView, startFov, _003Ctimer_003E5__2);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			loungeCameraPreObj.LDGGINKLBMN = false;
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

	[SerializeField]
	private Transform moveLimitPoint1;

	[SerializeField]
	private Transform moveLimitPoint2;

	public LoungeCameraFocusObj CameraFocusObj;

	private bool CMHGAEMBJAK = true;

	public bool InvertX;

	public bool InvertY;

	public Vector2 RotateSpeedLimit = new Vector2(-10f, 10f);

	private AGDCGIMANAJ EBMIPFGHIHD;

	private float PLNBBDBPFCI;

	private CharacterController LIDBCHCEKGA;

	public float Distance = 0.3f;

	public Vector3 StartPos = new Vector3(0.54f, 1.305f, 1.014f);

	public Vector3 StartRot = new Vector3(0f, 189f, 0f);

	public float LookAtToBaseTransitionTime = 0.5f;

	public float StartFOV = 60f;

	public float MinFOV = 10f;

	public float MaxFOV = 60f;

	public Vector3 startLightRotatation = new Vector3(0f, 0f, 0f);

	public float startLightIntensity = 1f;

	public Color startLightColor = new Color(1f, 1f, 1f, 1f);

	public Vector3 skinLightRotatation = new Vector3(0f, 0f, 0f);

	public float skinLightIntensity = 1f;

	public Color skinLightColor = new Color(1f, 1f, 1f, 1f);

	public Vector3 LookAtPosA = new Vector3(1.097f, 1.23f, -1.285f);

	public Vector3 LookAtPosB = new Vector3(1.284f, 1.28f, -1.237f);

	public Vector3 LookAtPosC = new Vector3(1.435f, 1.368f, -1.275f);

	public Vector3 LookAtPosD = new Vector3(1.458f, 1.35f, -1.283f);

	public Vector3 LookAtRotA = new Vector3(8.54f, 260.563f, 0f);

	public Vector3 LookAtRotB = new Vector3(7.68f, 261.367f, 0f);

	public Vector3 LookAtRotC = new Vector3(8.547f, 264.083f, 0f);

	public Vector3 LookAtRotD = new Vector3(7.069f, 264.083f, 0f);

	public float BaseToLookAtTransitionTime = 0.5f;

	public float LookFOV = 60f;

	private bool LDGGINKLBMN;

	public Vector3 targetVelocity = Vector3.zero;

	public bool isMoveOnFloor;

	private Quaternion LBEKHBOJDMD;

	private float CGIGMFJNJJB = 100f;

	public float RotationSmoothTime = 0.2f;

	private float GBKNHMKLLJO = 100f;

	public float FovSmoothTime = 0.3f;

	public float FovZoomSpeed = 0.8f;

	public float FovZoomSpeedParam = 720f;

	private Vector3 NGBIIFNDKKB = Vector3.zero;

	private Vector3 GHCDEKHEEJF = Vector3.zero;

	private float GIOMLKHPLLN = -1f;

	public static int eNowDirection;

	public static Vector2 nowMoveInputDir = Vector2.zero;

	public static Vector2 nowRotateInputDir = Vector2.zero;

	public static int nowFovInputFlag = 0;

	public static bool isUIClick = false;

	private Vector3 HKOGPHDABAA;

	private LoungeFreeCameraControllerNew OKCIGDAPKMO
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xF5*/;
		}
	}

	public AGDCGIMANAJ NBJECADAJDJ => EBMIPFGHIHD;

	public float EAEOCKOMKAO
	{
		get
		{
			return PLNBBDBPFCI;
		}
		set
		{
			string value2 = value.ToString("f3");
			PLNBBDBPFCI = Convert.ToSingle(value2);
		}
	}

	public void BJAFLOLABHJ()
	{
		if (transform.localEulerAngles.z != 0f)
		{
			float x = transform.localEulerAngles.x;
			float y = transform.localEulerAngles.y;
			transform.localEulerAngles = new Vector3(x, y, 0f);
		}
	}

	private void EPEEGKMIBBP()
	{
		if (!(OKCIGDAPKMO.CameraPreObj == null))
		{
			if (NGBIIFNDKKB != Vector3.zero)
			{
				transform.position = NGBIIFNDKKB;
				OKCIGDAPKMO.CameraObj.TargetPos = NGBIIFNDKKB;
			}
			else
			{
				transform.position = StartPos;
			}
			if (GHCDEKHEEJF != Vector3.zero)
			{
				transform.rotation = Quaternion.Euler(GHCDEKHEEJF);
			}
			else
			{
				transform.rotation = Quaternion.Euler(StartRot);
			}
			OKCIGDAPKMO.CameraObj.KAEPGHGJLCG();
			HHKBBHBAINO((GIOMLKHPLLN > 0f) ? GIOMLKHPLLN : StartFOV);
			LoungeHelper.OKCIGDAPKMO.KNBGMMPIOMB();
			Singleton<IMKEPHDNLPG>.Instance.FMHDOJFONOB(startLightRotatation, startLightIntensity, startLightColor);
		}
	}

	public void MEGLDFOPAHE()
	{
		targetVelocity = Vector3.zero;
	}

	private float PCFKBPBFPBO()
	{
		return EBMIPFGHIHD.PCFKBPBFPBO();
	}

	public float KNMFKLCENMA()
	{
		return StartFOV;
	}

	public void HDOJAHIEOAE(Vector3 HIBJHKBGELE, Vector3 IEJOGHOKIIB)
	{
		if (Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC() && Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH() && !Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH)
		{
			Vector3 vector = Singleton<CBKFICBBIIB>.Instance.CJHIEPLPCKA();
			Quaternion quaternion2 = Singleton<CBKFICBBIIB>.Instance.DHPLJFJDGKG();
			if (!transform.position.Equals(vector))
			{
				transform.position = vector;
				OKCIGDAPKMO.CameraObj.TargetPos = vector;
			}
			if (!transform.rotation.Equals(quaternion2))
			{
				transform.rotation = quaternion2;
			}
			FHDLOCDIAHD();
			OKCIGDAPKMO.CameraObj.KAEPGHGJLCG();
			float num = Singleton<CBKFICBBIIB>.Instance.FONNCDPDEJF();
			if (num > 0f)
			{
				HHKBBHBAINO(num);
			}
			return;
		}
		Vector3 vector2 = Singleton<CBKFICBBIIB>.Instance.PKHILNMLPNI();
		if (!vector2.Equals(Vector3.zero) && !transform.position.Equals(vector2))
		{
			transform.position = vector2;
			OKCIGDAPKMO.CameraObj.TargetPos = vector2;
		}
		else if (!transform.position.Equals(HIBJHKBGELE))
		{
			NGBIIFNDKKB = HIBJHKBGELE;
			transform.position = HIBJHKBGELE;
			OKCIGDAPKMO.CameraObj.TargetPos = HIBJHKBGELE;
		}
		Quaternion quaternion3 = Singleton<CBKFICBBIIB>.Instance.EMKHPPKPLCF();
		if (!quaternion3.Equals(quaternion.identity) && !transform.rotation.Equals(quaternion3))
		{
			transform.rotation = quaternion3;
		}
		else if (!transform.rotation.Equals(Quaternion.Euler(IEJOGHOKIIB)))
		{
			GHCDEKHEEJF = IEJOGHOKIIB;
			transform.rotation = Quaternion.Euler(IEJOGHOKIIB);
		}
		FHDLOCDIAHD();
		OKCIGDAPKMO.CameraObj.KAEPGHGJLCG();
		HHKBBHBAINO((GIOMLKHPLLN > 0f) ? GIOMLKHPLLN : StartFOV);
	}

	public void BEOBMAFHMNH()
	{
		EPEEGKMIBBP();
	}

	private float LNDGENLOFGA()
	{
		return EBMIPFGHIHD.LNDGENLOFGA();
	}

	public void HCIOCHAFILJ()
	{
		if (LDGGINKLBMN || Singleton<CBKFICBBIIB>.Instance.MNNMOAFBDGA())
		{
			return;
		}
		LoungeCameraPreObj cameraPreObj = OKCIGDAPKMO.CameraPreObj;
		if (!(cameraPreObj.transform == null))
		{
			if (NGBIIFNDKKB != Vector3.zero)
			{
				cameraPreObj.transform.position = NGBIIFNDKKB;
				NGBIIFNDKKB = Vector3.zero;
			}
			if (GHCDEKHEEJF != Vector3.zero)
			{
				cameraPreObj.transform.rotation = Quaternion.Euler(GHCDEKHEEJF);
				GHCDEKHEEJF = Vector3.zero;
			}
			OKCIGDAPKMO.CameraObj.KAEPGHGJLCG();
			if (GIOMLKHPLLN > 0f)
			{
				HHKBBHBAINO(GIOMLKHPLLN);
				GIOMLKHPLLN = -1f;
			}
		}
	}

	private float NHLNGMGFOIO(float CBJPCGKCBEG)
	{
		if (CBJPCGKCBEG > 180f)
		{
			CBJPCGKCBEG -= 360f;
		}
		CBJPCGKCBEG = Mathf.Clamp(CBJPCGKCBEG, -85f, 85f);
		return CBJPCGKCBEG;
	}

	public void PEFPIKNIMCM()
	{
	}

	private float BCAJPIGNLPL()
	{
		return EBMIPFGHIHD.BCAJPIGNLPL();
	}

	public void KNBGMMPIOMB()
	{
		if (!LDGGINKLBMN)
		{
			if (NGBIIFNDKKB != Vector3.zero || GHCDEKHEEJF != Vector3.zero || GIOMLKHPLLN > 0f)
			{
				StartCoroutine(IDLOMFMOMBD(NGBIIFNDKKB, GHCDEKHEEJF, (GIOMLKHPLLN > 0f) ? GIOMLKHPLLN : StartFOV));
			}
			else
			{
				StartCoroutine(IDLOMFMOMBD(StartPos, StartRot, StartFOV));
			}
		}
	}

	private float FIMILJAFEAB()
	{
		return EBMIPFGHIHD.FIMILJAFEAB();
	}

	public void PDLJLNELPNK()
	{
		LoungeHelper.OKCIGDAPKMO.KNBGMMPIOMB();
		Singleton<IMKEPHDNLPG>.Instance.FMHDOJFONOB(startLightRotatation, startLightIntensity, startLightColor);
	}

	public void GGMNBFIBBAL()
	{
		Vector3 vector = Singleton<CBKFICBBIIB>.Instance.PKHILNMLPNI();
		if (vector != Vector3.zero)
		{
			transform.position = vector;
		}
		else
		{
			transform.position = StartPos;
		}
		Quaternion quaternion2 = Singleton<CBKFICBBIIB>.Instance.EMKHPPKPLCF();
		if (quaternion2 != quaternion.identity)
		{
			transform.rotation = quaternion2;
		}
		else
		{
			transform.rotation = Quaternion.Euler(StartRot);
		}
		FHDLOCDIAHD();
		OKCIGDAPKMO.CameraObj.KAEPGHGJLCG();
		HHKBBHBAINO((GIOMLKHPLLN > 0f) ? GIOMLKHPLLN : StartFOV);
	}

	public static bool OJECCFFNNOD(NLNIOFKGBOH ACCPPFCJFKG)
	{
		if (ACCPPFCJFKG == NLNIOFKGBOH.None)
		{
			return eNowDirection == 0;
		}
		if (((uint)eNowDirection & (uint)ACCPPFCJFKG) != 0)
		{
			return true;
		}
		return false;
	}

	public void FHDLOCDIAHD()
	{
		LBEKHBOJDMD = transform.rotation;
	}

	private void CKGHJBLMLHJ()
	{
		uint num = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		LKPKEOCIFAI.DBHBPOIKAPB.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.DBHBPOIKAPB.Count; i++)
		{
			CLHFHGJABNF cLHFHGJABNF = LKPKEOCIFAI.DBHBPOIKAPB[i];
			if (num == cLHFHGJABNF.NMELFILMEOH[0])
			{
				if (cLHFHGJABNF.JMEMMDFNENH == 1)
				{
					transform.position = LookAtPosA;
					transform.rotation = Quaternion.Euler(LookAtRotA);
				}
				else if (cLHFHGJABNF.JMEMMDFNENH == 2)
				{
					transform.position = LookAtPosB;
					transform.rotation = Quaternion.Euler(LookAtRotB);
				}
				else if (cLHFHGJABNF.JMEMMDFNENH == 3)
				{
					transform.position = LookAtPosC;
					transform.rotation = Quaternion.Euler(LookAtRotC);
				}
				else
				{
					transform.position = LookAtPosD;
					transform.rotation = Quaternion.Euler(LookAtRotD);
				}
				OKCIGDAPKMO.CameraObj.KAEPGHGJLCG();
				break;
			}
		}
		LoungeHelper.OKCIGDAPKMO.KNBGMMPIOMB();
		HHKBBHBAINO(LookFOV);
		Singleton<IMKEPHDNLPG>.Instance.FMHDOJFONOB(skinLightRotatation, skinLightIntensity, skinLightColor);
	}

	public void NCEPMMPDLDM()
	{
		LIDBCHCEKGA.Move(targetVelocity * Time.fixedDeltaTime);
	}

	private bool LEDFAOOEAID(Vector3 EOOIMHFFODO)
	{
		Vector3 vector = EOOIMHFFODO;
		Vector3 vector2 = Vector3.Min(moveLimitPoint1.position, moveLimitPoint2.position);
		Vector3 vector3 = Vector3.Max(moveLimitPoint1.position, moveLimitPoint2.position);
		if (vector.x >= vector2.x && vector.x <= vector3.x && vector.y >= vector2.y && vector.y <= vector3.y && vector.z >= vector2.z)
		{
			return vector.z <= vector3.z;
		}
		return false;
	}

	private float MINCLJCLIPH()
	{
		return EBMIPFGHIHD.MINCLJCLIPH();
	}

	public void CGODAIIELLK()
	{
		float deltaTime = Time.deltaTime;
		float num = MCIBAOCDKBO() * (float)(InvertX ? 1 : (-1));
		float num2 = PNODFDIBHNO() * (float)(InvertY ? 1 : (-1));
		bool flag = CJDLIGAOIIF(num);
		bool flag2 = CJDLIGAOIIF(num2);
		if (flag | flag2)
		{
			Vector3 eulerAngles = LBEKHBOJDMD.eulerAngles;
			LBEKHBOJDMD = Quaternion.Euler(NHLNGMGFOIO(eulerAngles.x + num2), eulerAngles.y + num, 0f);
			CGIGMFJNJJB = 0f;
		}
		transform.rotation = Quaternion.Slerp(transform.rotation, LBEKHBOJDMD, Time.deltaTime * 10f);
		float num3 = PCFKBPBFPBO();
		float num4 = MINCLJCLIPH();
		float num5 = 0f;
		num5 += FIMILJAFEAB();
		num5 += LNDGENLOFGA();
		float num6 = 0f;
		num6 += GBFGMIBDJAF();
		num6 += BCAJPIGNLPL();
		Vector3 normalized;
		if (isMoveOnFloor)
		{
			float num7 = ((num5 != 0f) ? num5 : num4);
			Quaternion quaternion2 = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
			normalized = (quaternion2 * Vector3.forward * num6 + quaternion2 * Vector3.right * num7 + quaternion2 * Vector3.up * num3).normalized;
		}
		else
		{
			float num8 = ((num5 != 0f) ? num5 : num4);
			Quaternion rotation = transform.rotation;
			normalized = (rotation * Vector3.forward * num6 + rotation * Vector3.right * num8 + rotation * Vector3.up * num3).normalized;
		}
		bool flag3 = normalized.sqrMagnitude > 0.01f;
		bool flag4 = false;
		if (flag3 && !flag4)
		{
			targetVelocity = normalized * OKCIGDAPKMO.OPPPPAMPPKM();
		}
		else
		{
			targetVelocity = Vector3.zero;
		}
		if (EBMIPFGHIHD.NEPIHLOOLLE())
		{
			GBKNHMKLLJO = 0f;
		}
		if (FovSmoothTime <= 0f)
		{
			LoungeHelper.OKCIGDAPKMO.CameraObj.CHACGDCMCMP(Mathf.Lerp(MinFOV, MaxFOV, EBMIPFGHIHD.LBEOFIJIMBJ()));
		}
		else if (GBKNHMKLLJO < FovSmoothTime)
		{
			GBKNHMKLLJO += deltaTime;
			float fieldOfView = OKCIGDAPKMO.CameraObj.Camera.fieldOfView;
			float b = Mathf.Lerp(MinFOV, MaxFOV, EBMIPFGHIHD.LBEOFIJIMBJ());
			LoungeHelper.OKCIGDAPKMO.CameraObj.CHACGDCMCMP(Mathf.Lerp(fieldOfView, b, GBKNHMKLLJO / FovSmoothTime));
		}
		else
		{
			EBMIPFGHIHD.OBLPDHOENEK(Mathf.Clamp((OKCIGDAPKMO.CameraObj.Camera.fieldOfView - MinFOV) / (MaxFOV - MinFOV), 0f, 1f));
		}
	}

	public void CGCJAJOBDBP()
	{
		CKGHJBLMLHJ();
	}

	private float MCIBAOCDKBO()
	{
		float num = EBMIPFGHIHD.MCIBAOCDKBO();
		if (num > RotateSpeedLimit.y)
		{
			num = RotateSpeedLimit.y;
		}
		else if (num < RotateSpeedLimit.x)
		{
			num = RotateSpeedLimit.x;
		}
		return num;
	}

	public bool AFDEHIEKJPA()
	{
		int layerMask = 1 << KBEBLHEANKM.EPIMNDFOBJG;
		return Physics.OverlapSphere(transform.position, EAEOCKOMKAO - 0.0001f, layerMask).Length != 0;
	}

	public void HHKBBHBAINO(float CLLIMDAOBJG)
	{
		if (LoungeHelper.OKCIGDAPKMO.CameraObj != null)
		{
			LoungeHelper.OKCIGDAPKMO.CameraObj.CHACGDCMCMP(CLLIMDAOBJG);
		}
		EBMIPFGHIHD.OBLPDHOENEK(Mathf.Clamp((CLLIMDAOBJG - MinFOV) / (MaxFOV - MinFOV), 0f, 1f));
	}

	private bool CJDLIGAOIIF(float IMBDBDFDNLH)
	{
		return LoungeFreeCameraControllerNew.CJDLIGAOIIF(IMBDBDFDNLH);
	}

	[IteratorStateMachine(typeof(GFIGFJENMNK))]
	private IEnumerator IDLOMFMOMBD(Vector3 IELCECJECBE, Vector3 CEIOKMEKNEK, float FPAFGICFOKK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GFIGFJENMNK(0)
		{
			_003C_003E4__this = this,
			startPos = IELCECJECBE,
			startRot = CEIOKMEKNEK,
			startFov = FPAFGICFOKK
		};
	}

	private float GBFGMIBDJAF()
	{
		return EBMIPFGHIHD.GBFGMIBDJAF();
	}

	public void OJOONBNCJHO()
	{
	}

	private float PNODFDIBHNO()
	{
		float num = EBMIPFGHIHD.PNODFDIBHNO();
		if (num > RotateSpeedLimit.y)
		{
			num = RotateSpeedLimit.y;
		}
		else if (num < RotateSpeedLimit.x)
		{
			num = RotateSpeedLimit.x;
		}
		return num;
	}

	private void Awake()
	{
		LIDBCHCEKGA = gameObject.GetComponent<CharacterController>();
		gameObject.layer = KBEBLHEANKM.JMFLNCCFENO;
		EAEOCKOMKAO = LIDBCHCEKGA.radius;
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			EBMIPFGHIHD = new COJIJGBACPM();
		}
		else
		{
			EBMIPFGHIHD = new HOEMKDCBOOI();
		}
		if (MinFOV > MaxFOV)
		{
			float minFOV = MinFOV;
			MinFOV = MaxFOV;
			MaxFOV = minFOV;
		}
		float value = (StartFOV - MinFOV) / (StartFOV - MaxFOV);
		value = Mathf.Clamp(value, 0f, 1f);
		EBMIPFGHIHD.OBLPDHOENEK(value);
		FHDLOCDIAHD();
	}
}
