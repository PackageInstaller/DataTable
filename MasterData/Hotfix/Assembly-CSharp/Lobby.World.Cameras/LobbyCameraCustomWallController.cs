using System;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Cameras;

public sealed class LobbyCameraCustomWallController : CinemachineExtension
{
	public const float ZoomSpeedMultiplier = 1f;

	public const float ZoomMaxScale = 7f;

	[Min(0.01f)]
	public float collisionRadius = 0.08f;

	[Min(0f)]
	public float collisionBuffer = 0.005f;

	private readonly RaycastHit[] JJLDKGIPGDF = new RaycastHit[32];

	private readonly Collider[] HCLHEOHEFKN = new Collider[32];

	private CinemachineVirtualCamera OKFPOCEIBBH;

	private Camera OPHACOJLFIN;

	private SphereCollider LGFPNJIMPDB;

	private FOEFIBOMCCE EEHMKANBDDE;

	private Plane OLFNJEGJHMI;

	private Vector2 EPALLHNPMPK;

	private CinemachineTransposer FLFBDCNHHCD;

	private Transform NCMPNEHCMBF;

	private Vector2 EKMMLHBBPCB;

	private Vector2 HLHOEDACLJC;

	private Vector3 GFAFPALEIOM;

	private Vector3 AEIAIHHEPJL;

	private float LKMJECCHPGJ;

	private float PKMAHDPEIIL;

	private int ALKGLJLDHIC;

	private bool KOKEKJAEJKP;

	public FOEFIBOMCCE OOHBLBIMLHK => EEHMKANBDDE;

	public bool FBLDPGKFLKJ => KOKEKJAEJKP;

	public float KFIOAMLOCID
	{
		get
		{
			if (EEHMKANBDDE == null)
			{
				return 1f;
			}
			return 1f + Mathf.InverseLerp(EEHMKANBDDE.HPDFBFCABEP, EEHMKANBDDE.HDIDMJEGDBL, OKFPOCEIBBH.m_Lens.FieldOfView) * 6f;
		}
	}

	public event Action<float> KDOALKIJCAA;

	public override void PrePipelineMutateCameraStateCallback(CinemachineVirtualCameraBase ADKKEJKGCMJ, ref CameraState DCNCKLOKFJM, float PHLIBECGKMO)
	{
		if (!(ADKKEJKGCMJ != OKFPOCEIBBH) && EEHMKANBDDE != null && KOKEKJAEJKP && !(PHLIBECGKMO < 0f))
		{
			INLNOKLKKLJ inputMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr;
			if (!inputMgr.AJENBIECKOB())
			{
				LPENANFBGAC();
			}
			Vector2 nFCIMHDBFEC = inputMgr.GGKJCMKFKHD();
			if (EKHJMNKOHBJ(nFCIMHDBFEC, out var CJEJGALPPKL))
			{
				EKMMLHBBPCB = EEHMKANBDDE.HKKDDLFKKFP(EKMMLHBBPCB + CJEJGALPPKL);
				KHCBHNEKPFB();
			}
			bool flag = inputMgr.ELKFIDNACMK(out var NLEPJEHDPIN);
			if (flag)
			{
				NFOIIMBNDPP(Mathf.Lerp(EEHMKANBDDE.HPDFBFCABEP, EEHMKANBDDE.HDIDMJEGDBL, Mathf.InverseLerp(1f, 7f, NLEPJEHDPIN)));
			}
			float num = inputMgr.NKAPAOGACHC();
			if (!flag && !inputMgr.IAAIFELDLCM && num != 0f)
			{
				NFOIIMBNDPP(OKFPOCEIBBH.m_Lens.FieldOfView - num * 20f);
			}
			DCNCKLOKFJM.Lens = OKFPOCEIBBH.m_Lens;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.ONIPBNJBMNA(OKFPOCEIBBH.m_Lens.FieldOfView);
		}
	}

	public void NPDMGKJOMDO(FOEFIBOMCCE JLGHAFBMMJN, Camera PIDKCNDGKEF)
	{
		OKFPOCEIBBH = GetComponent<CinemachineVirtualCamera>();
		FLFBDCNHHCD = OKFPOCEIBBH.GetCinemachineComponent<CinemachineTransposer>();
		if (FLFBDCNHHCD == null)
		{
			throw new ArgumentException("Custom wall camera requires a Transposer Body.");
		}
		OPHACOJLFIN = PIDKCNDGKEF;
		EEHMKANBDDE = JLGHAFBMMJN;
		OLFNJEGJHMI = new Plane(JLGHAFBMMJN.ICLJLLHGNND.MultiplyVector(Vector3.forward).normalized, JLGHAFBMMJN.ICLJLLHGNND.MultiplyPoint3x4(Vector3.zero));
		transform.SetPositionAndRotation(JLGHAFBMMJN.BMPKMJAHGJB, JLGHAFBMMJN.MBBACMGANGM);
		if (!EHDNBOBOHGE(Vector2.zero, out var PLBJLNMMDCI))
		{
			throw new ArgumentException("Custom wall camera must face the editing plane.");
		}
		EPALLHNPMPK = JLGHAFBMMJN.HKKDDLFKKFP(PLBJLNMMDCI);
		transform.position += JLGHAFBMMJN.ICLJLLHGNND.MultiplyVector(EPALLHNPMPK - PLBJLNMMDCI);
		HLHOEDACLJC = EPALLHNPMPK;
		GFAFPALEIOM = transform.position;
		EKMMLHBBPCB = EPALLHNPMPK;
		if (NCMPNEHCMBF == null)
		{
			NCMPNEHCMBF = new GameObject("CustomWallPanTarget").transform;
			NCMPNEHCMBF.SetParent(transform.parent, worldPositionStays: false);
		}
		NCMPNEHCMBF.SetPositionAndRotation(transform.position, JLGHAFBMMJN.MBBACMGANGM);
		OKFPOCEIBBH.Follow = NCMPNEHCMBF;
		OKFPOCEIBBH.PreviousStateIsValid = false;
		float nearClipPlane = OKFPOCEIBBH.m_Lens.NearClipPlane;
		AEIAIHHEPJL = JLGHAFBMMJN.MBBACMGANGM * Vector3.forward * nearClipPlane;
		float num = Mathf.Tan(JLGHAFBMMJN.HPDFBFCABEP * ((float)Math.PI / 180f) * 0.5f);
		LKMJECCHPGJ = Mathf.Max(Mathf.Max(0.01f, collisionRadius), nearClipPlane * num * Mathf.Sqrt(1f + PIDKCNDGKEF.aspect * PIDKCNDGKEF.aspect));
		PKMAHDPEIIL = Mathf.Max(0f, collisionBuffer);
		ALKGLJLDHIC = -5 & ~LayerMask.GetMask("UI", "Camera");
		if (LGFPNJIMPDB == null)
		{
			LGFPNJIMPDB = gameObject.AddComponent<SphereCollider>();
			LGFPNJIMPDB.isTrigger = true;
			LGFPNJIMPDB.enabled = false;
		}
		LGFPNJIMPDB.radius = LKMJECCHPGJ;
		KOKEKJAEJKP = true;
		LPENANFBGAC();
		OKFPOCEIBBH.m_Lens.FieldOfView = JLGHAFBMMJN.CKIFCCNBANF;
		NFOIIMBNDPP(JLGHAFBMMJN.CKIFCCNBANF);
	}

	private void NFOIIMBNDPP(float LNCKHOIOCCK)
	{
		LPENANFBGAC();
		LNCKHOIOCCK = Mathf.Clamp(LNCKHOIOCCK, EEHMKANBDDE.HDIDMJEGDBL, EEHMKANBDDE.HPDFBFCABEP);
		if (!Mathf.Approximately(LNCKHOIOCCK, OKFPOCEIBBH.m_Lens.FieldOfView))
		{
			OKFPOCEIBBH.m_Lens.FieldOfView = LNCKHOIOCCK;
			KDOALKIJCAA?.Invoke(LNCKHOIOCCK);
		}
	}

	private bool MKOKCBKKDLJ(Collider KILFPECINGN, Vector3 OPADFCOKLIM, out float KABDNJFGKME)
	{
		Vector3 direction;
		return Physics.ComputePenetration(LGFPNJIMPDB, OPADFCOKLIM, Quaternion.identity, KILFPECINGN, KILFPECINGN.transform.position, KILFPECINGN.transform.rotation, out direction, out KABDNJFGKME);
	}

	public void OJGONOHKPHM(float NLEPJEHDPIN)
	{
		if (KOKEKJAEJKP && EEHMKANBDDE != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IGCOHBGMPGB(NLEPJEHDPIN);
		}
	}

	private bool EHDNBOBOHGE(Vector2 NFCIMHDBFEC, out Vector2 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = default;
		if (OPHACOJLFIN == null || OPHACOJLFIN.pixelHeight <= 0)
		{
			return false;
		}
		float num = Mathf.Tan(OKFPOCEIBBH.m_Lens.FieldOfView * ((float)Math.PI / 180f) * 0.5f);
		Vector3 direction = new Vector3(NFCIMHDBFEC.x * 2f / (float)OPHACOJLFIN.pixelHeight * num, NFCIMHDBFEC.y * 2f / (float)OPHACOJLFIN.pixelHeight * num, 1f);
		Ray ray = new Ray(transform.position, transform.TransformDirection(direction));
		if (!OLFNJEGJHMI.Raycast(ray, out var enter) || enter <= 0f)
		{
			return false;
		}
		PLBJLNMMDCI = EEHMKANBDDE.LNHLJICFCFI.MultiplyPoint3x4(ray.GetPoint(enter));
		return true;
	}

	private float MBLNMMGDJNG(Vector3 OPADFCOKLIM, Vector3 CJEJGALPPKL)
	{
		if (CJEJGALPPKL.sqrMagnitude <= Mathf.Epsilon)
		{
			return 1f;
		}
		LGFPNJIMPDB.enabled = true;
		try
		{
			return IOEJKLLIBLN(OPADFCOKLIM + AEIAIHHEPJL, CJEJGALPPKL);
		}
		finally
		{
			LGFPNJIMPDB.enabled = false;
		}
	}

	private bool FAFGMIPPJLA(Collider KILFPECINGN)
	{
		if (KILFPECINGN == null || KILFPECINGN.transform.IsChildOf(base.transform))
		{
			return true;
		}
		Transform[] gLBBIANBAJM = EEHMKANBDDE.GLBBIANBAJM;
		if (gLBBIANBAJM == null)
		{
			return false;
		}
		Transform[] array = gLBBIANBAJM;
		foreach (Transform transform in array)
		{
			if (transform != null && KILFPECINGN.transform.IsChildOf(transform))
			{
				return true;
			}
		}
		return false;
	}

	private Vector2 BOKDLLDKGEP(Vector2 OEKBDIEELED)
	{
		Vector2 vector = EEHMKANBDDE.HKKDDLFKKFP(OEKBDIEELED);
		Vector2 vector2 = vector - EPALLHNPMPK;
		Vector3 position = transform.position;
		Vector3 vector3 = EEHMKANBDDE.ICLJLLHGNND.MultiplyVector(new Vector3(vector2.x, 0f, 0f));
		float num = MBLNMMGDJNG(position, vector3);
		position += vector3 * num;
		Vector3 vector4 = EEHMKANBDDE.ICLJLLHGNND.MultiplyVector(new Vector3(0f, vector2.y, 0f));
		float num2 = MBLNMMGDJNG(position, vector4);
		position += vector4 * num2;
		transform.position = position;
		EPALLHNPMPK += new Vector2(vector2.x * num, vector2.y * num2);
		return new Vector2((vector.x != OEKBDIEELED.x || num < 1f) ? 1 : 0, (vector.y != OEKBDIEELED.y || num2 < 1f) ? 1 : 0);
	}

	public float MMKHDCDGAFJ()
	{
		if (EEHMKANBDDE == null)
		{
			return 1f;
		}
		return Mathf.Tan(EEHMKANBDDE.CKIFCCNBANF * ((float)Math.PI / 180f) * 0.5f) / Mathf.Tan(OKFPOCEIBBH.m_Lens.FieldOfView * ((float)Math.PI / 180f) * 0.5f);
	}

	private bool EKHJMNKOHBJ(Vector2 NFCIMHDBFEC, out Vector2 CJEJGALPPKL)
	{
		CJEJGALPPKL = default;
		if (NFCIMHDBFEC == Vector2.zero || OPHACOJLFIN == null || OPHACOJLFIN.pixelHeight <= 0)
		{
			return false;
		}
		float num = Mathf.Tan(OKFPOCEIBBH.m_Lens.FieldOfView * ((float)Math.PI / 180f) * 0.5f);
		Vector3 forward = transform.forward;
		Vector3 vector = transform.TransformDirection(new Vector3(NFCIMHDBFEC.x * 2f / (float)OPHACOJLFIN.pixelHeight * num, NFCIMHDBFEC.y * 2f / (float)OPHACOJLFIN.pixelHeight * num, 1f));
		float num2 = 0f - OLFNJEGJHMI.GetDistanceToPoint(transform.position);
		float num3 = Vector3.Dot(OLFNJEGJHMI.normal, forward);
		float num4 = Vector3.Dot(OLFNJEGJHMI.normal, vector);
		if (Mathf.Abs(num3) < 0.0001f || Mathf.Abs(num4) < 0.0001f || num2 / num3 <= 0f || num2 / num4 <= 0f)
		{
			return false;
		}
		CJEJGALPPKL = EEHMKANBDDE.LNHLJICFCFI.MultiplyVector(forward * (num2 / num3) - vector * (num2 / num4));
		return true;
	}

	public void GCOIBHGFMOC()
	{
		MHBINBAAJID(NMBFAHLNFFF: false);
		KDOALKIJCAA = null;
		if (OKFPOCEIBBH != null)
		{
			OKFPOCEIBBH.Follow = null;
			OKFPOCEIBBH.PreviousStateIsValid = false;
		}
		EEHMKANBDDE = null;
		Array.Clear(JJLDKGIPGDF, 0, JJLDKGIPGDF.Length);
		Array.Clear(HCLHEOHEFKN, 0, HCLHEOHEFKN.Length);
	}

	protected override void OnDestroy()
	{
		if (NCMPNEHCMBF != null)
		{
			UnityEngine.Object.Destroy(NCMPNEHCMBF.gameObject);
		}
		base.OnDestroy();
	}

	private float IOEJKLLIBLN(Vector3 OPADFCOKLIM, Vector3 CJEJGALPPKL)
	{
		float magnitude = CJEJGALPPKL.magnitude;
		int num = Physics.OverlapSphereNonAlloc(OPADFCOKLIM, LKMJECCHPGJ, HCLHEOHEFKN, ALKGLJLDHIC, QueryTriggerInteraction.Ignore);
		if (num == HCLHEOHEFKN.Length)
		{
			return 0f;
		}
		float distance;
		for (int i = 0; i < num; i++)
		{
			Collider collider = HCLHEOHEFKN[i];
			if (!FAFGMIPPJLA(collider) && Physics.ComputePenetration(LGFPNJIMPDB, OPADFCOKLIM, Quaternion.identity, collider, collider.transform.position, collider.transform.rotation, out var direction, out distance) && Vector3.Dot(CJEJGALPPKL, direction) < -1E-05f)
			{
				return 0f;
			}
		}
		num = Physics.SphereCastNonAlloc(OPADFCOKLIM, LKMJECCHPGJ, CJEJGALPPKL / magnitude, JJLDKGIPGDF, magnitude + PKMAHDPEIIL, ALKGLJLDHIC, QueryTriggerInteraction.Ignore);
		if (num == JJLDKGIPGDF.Length)
		{
			return 0f;
		}
		float num2 = magnitude;
		for (int j = 0; j < num; j++)
		{
			Collider collider2 = JJLDKGIPGDF[j].collider;
			if (!FAFGMIPPJLA(collider2) && !MKOKCBKKDLJ(collider2, OPADFCOKLIM, out distance))
			{
				num2 = Mathf.Min(num2, Mathf.Max(0f, JJLDKGIPGDF[j].distance - PKMAHDPEIIL));
			}
		}
		Vector3 vector = OPADFCOKLIM + CJEJGALPPKL / magnitude * num2;
		num = Physics.OverlapSphereNonAlloc(vector, LKMJECCHPGJ, HCLHEOHEFKN, ALKGLJLDHIC, QueryTriggerInteraction.Ignore);
		if (num == HCLHEOHEFKN.Length)
		{
			return 0f;
		}
		for (int k = 0; k < num; k++)
		{
			Collider kILFPECINGN = HCLHEOHEFKN[k];
			if (!FAFGMIPPJLA(kILFPECINGN) && MKOKCBKKDLJ(kILFPECINGN, vector, out var KABDNJFGKME))
			{
				MKOKCBKKDLJ(kILFPECINGN, OPADFCOKLIM, out var KABDNJFGKME2);
				if (KABDNJFGKME > KABDNJFGKME2 + 1E-05f)
				{
					return 0f;
				}
			}
		}
		return num2 / magnitude;
	}

	private void KHCBHNEKPFB()
	{
		NCMPNEHCMBF.position = GFAFPALEIOM + EEHMKANBDDE.ICLJLLHGNND.MultiplyVector(EKMMLHBBPCB - HLHOEDACLJC);
	}

	public void LPENANFBGAC()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.AIBFHBDGLHM();
		if (EEHMKANBDDE != null && !(FLFBDCNHHCD == null))
		{
			EKMMLHBBPCB = EPALLHNPMPK;
			NCMPNEHCMBF.position = transform.position;
			FLFBDCNHHCD.ForceCameraPosition(transform.position, EEHMKANBDDE.MBBACMGANGM);
		}
	}

	public void MHBINBAAJID(bool NMBFAHLNFFF)
	{
		KOKEKJAEJKP = NMBFAHLNFFF;
		LPENANFBGAC();
	}

	public void CEDGMMGKKFF(Transform IEELGIJIDAL)
	{
		if (KOKEKJAEJKP && !(IEELGIJIDAL == null))
		{
			LPENANFBGAC();
			EKMMLHBBPCB = EEHMKANBDDE.HKKDDLFKKFP(EEHMKANBDDE.LNHLJICFCFI.MultiplyPoint3x4(IEELGIJIDAL.position));
			KHCBHNEKPFB();
		}
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase ADKKEJKGCMJ, CinemachineCore.Stage FGFDEEDIBAO, ref CameraState DCNCKLOKFJM, float PHLIBECGKMO)
	{
		if (ADKKEJKGCMJ != OKFPOCEIBBH || EEHMKANBDDE == null || FGFDEEDIBAO != CinemachineCore.Stage.Body)
		{
			return;
		}
		Vector2 vector = EEHMKANBDDE.LNHLJICFCFI.MultiplyVector(DCNCKLOKFJM.RawPosition - transform.position);
		Vector2 vector2 = BOKDLLDKGEP(EPALLHNPMPK + vector);
		DCNCKLOKFJM.RawPosition = transform.position;
		DCNCKLOKFJM.RawOrientation = EEHMKANBDDE.MBBACMGANGM;
		if (vector2.sqrMagnitude > 0f)
		{
			if (vector2.x > 0f)
			{
				EKMMLHBBPCB.x = EPALLHNPMPK.x;
			}
			if (vector2.y > 0f)
			{
				EKMMLHBBPCB.y = EPALLHNPMPK.y;
			}
			KHCBHNEKPFB();
		}
		float num = Mathf.Max(0.0001f, transform.position.magnitude * 2.4E-07f);
		if (!MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IAAIFELDLCM && (NCMPNEHCMBF.position - transform.position).sqrMagnitude <= num * num)
		{
			EKMMLHBBPCB = EPALLHNPMPK;
			NCMPNEHCMBF.position = transform.position;
		}
		FLFBDCNHHCD.ForceCameraPosition(DCNCKLOKFJM.RawPosition, DCNCKLOKFJM.RawOrientation);
	}
}
