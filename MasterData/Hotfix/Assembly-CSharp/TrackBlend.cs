using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;

public class TrackBlend : MonoBehaviour
{
	private class EEALJPNBDBK : ICinemachineCamera
	{
		private class DDIELIFHIGH
		{
			private List<Vector3> DGBLDAMMCIM = new List<Vector3>(64);

			private static Vector3[] LBDEDNAMPAI = new Vector3[3];

			public Vector3 NNANHFAGKBI(float GIANBBJADPH)
			{
				if (DGBLDAMMCIM.Count == 2)
				{
					return Vector3.Lerp(DGBLDAMMCIM.get_Item(0), DGBLDAMMCIM.get_Item(1), GIANBBJADPH);
				}
				if (DGBLDAMMCIM.Count > 2)
				{
					return AJOOKCLJMAP.KMLONBGPDCJ(DGBLDAMMCIM, GIANBBJADPH);
				}
				throw new NotSupportedException("曲线数据异常！！");
			}

			private float CJBCPPDPOKN(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
			{
				float num = ACCGGGPIHAM.x - FMDHHEJLPML.x;
				float num2 = ACCGGGPIHAM.z - FMDHHEJLPML.z;
				return Mathf.Sqrt(num * num + num2 * num2);
			}

			public DDIELIFHIGH(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC, Vector3 AFEANGCIHIP, float OCMFHINGHHO, float JGANIDJPKMJ, float KHMKBCGHPMD = 1f, float HPKMHDOILBI = 2f)
			{
				MAOANMNHDFN(IELCECJECBE, LLMIPOFIFOC, AFEANGCIHIP, OCMFHINGHHO, JGANIDJPKMJ, KHMKBCGHPMD, HPKMHDOILBI);
			}

			public void MAOANMNHDFN(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC, Vector3 AFEANGCIHIP, float OCMFHINGHHO, float JGANIDJPKMJ, float KHMKBCGHPMD = 1f, float HPKMHDOILBI = 2f)
			{
				if ((IELCECJECBE - LLMIPOFIFOC).sqrMagnitude < OCMFHINGHHO)
				{
					DGBLDAMMCIM.Clear();
					DGBLDAMMCIM.Add(IELCECJECBE);
					DGBLDAMMCIM.Add(LLMIPOFIFOC);
					return;
				}
				Vector3 vector = AFEANGCIHIP - LLMIPOFIFOC;
				vector.y = 0f;
				Vector3 vector2 = AFEANGCIHIP - IELCECJECBE;
				vector2.y = 0f;
				float num = Mathf.Min(vector2.sqrMagnitude, vector.sqrMagnitude);
				float num2 = Mathf.Sqrt(num);
				float num3 = AFEANGCIHIP.x - IELCECJECBE.x;
				float num4 = AFEANGCIHIP.z - IELCECJECBE.z;
				float num5 = LLMIPOFIFOC.x - IELCECJECBE.x;
				float num6 = LLMIPOFIFOC.z - IELCECJECBE.z;
				float num7 = (num3 * num5 + num4 * num6) / (num5 * num5 + num6 * num6);
				if (num7 <= 0f || num7 >= 1f)
				{
					DGBLDAMMCIM.Clear();
					DGBLDAMMCIM.Add(IELCECJECBE);
					DGBLDAMMCIM.Add(LLMIPOFIFOC);
					return;
				}
				float x = IELCECJECBE.x + num7 * num5;
				float y = IELCECJECBE.z + num7 * num6;
				Vector2 vector3 = new Vector2(x, y);
				if ((vector3.x - AFEANGCIHIP.x) * (vector3.x - AFEANGCIHIP.x) + (vector3.y - AFEANGCIHIP.z) * (vector3.y - AFEANGCIHIP.z) > num)
				{
					DGBLDAMMCIM.Clear();
					DGBLDAMMCIM.Add(IELCECJECBE);
					DGBLDAMMCIM.Add(LLMIPOFIFOC);
					return;
				}
				Vector3 vector4 = new Vector3(vector3.x, AFEANGCIHIP.y, vector3.y);
				Vector3 normalized = (vector4 - AFEANGCIHIP).normalized;
				float magnitude = (vector4 - AFEANGCIHIP).magnitude;
				float num8 = 2f * num7 - 1f;
				float num9 = Mathf.Max(1f, JGANIDJPKMJ);
				float num10 = num8 * num8 * (num9 - 1f) + 1f;
				float t = num7 * 0.5f + 0.25f;
				float num11 = Mathf.Min(1f, JGANIDJPKMJ);
				Vector3 vector5 = Vector3.Lerp(IELCECJECBE, LLMIPOFIFOC, t) - normalized * ((magnitude - num2) * num10 * num11);
				float num12 = CJBCPPDPOKN(LLMIPOFIFOC, vector5);
				float num13 = CJBCPPDPOKN(IELCECJECBE, vector5);
				vector5.y = KJDPDIOFBJC(IELCECJECBE.y, LLMIPOFIFOC.y, num13 / (num13 + num12));
				LBDEDNAMPAI[0] = IELCECJECBE;
				LBDEDNAMPAI[1] = vector5;
				LBDEDNAMPAI[2] = LLMIPOFIFOC;
				AJOOKCLJMAP.MCODJNCJIOM(LBDEDNAMPAI, 0.1f, KHMKBCGHPMD, HPKMHDOILBI, DGBLDAMMCIM);
			}
		}

		private CinemachineVirtualCamera FAPJECHFMNB;

		private CinemachineVirtualCamera DBHAHMODJLO;

		private CinemachineVirtualCamera KOBDJNAPBKO;

		private CinemachineBrain JKBPMNEDOHJ;

		private bool CDICFGFPMNE;

		private float FKMKLINIJPD;

		private float NGICJILIONC;

		private float CNGMIHEDNDB;

		private AnimationCurve IPJJFIHODLM;

		private AnimationCurve AFILKKAPOAP;

		private Vector3 OLBMMGPOOHA;

		private float AJANKPKHBFM;

		private const float NHCLPKDBPBK = 0.05f;

		private const float AEDBBCMEJNO = 1f;

		private DDIELIFHIGH PPEMPKCPICO;

		private float EMIDGHOGMPO;

		[CompilerGenerated]
		private string OOKBHNHKFFN__BackingField;

		[CompilerGenerated]
		private int DACFNNJGBMJ__BackingField;

		[CompilerGenerated]
		private Transform DFNGNDNFDNP__BackingField;

		[CompilerGenerated]
		private Transform CPLAIFCMEEH__BackingField;

		private CameraState AMDENPJBNDF;

		public CinemachineVirtualCamera KMHKPGDFGIO => KOBDJNAPBKO;

		public CinemachineVirtualCamera ILFANBEONFE => DBHAHMODJLO;

		public float MKLGCENPBKL => FKMKLINIJPD;

		public bool HBMFEODNGGJ => CDICFGFPMNE;

		public bool CHBHOPHEGHL => NGICJILIONC >= FKMKLINIJPD;

		public string MOLMKCBPIAH
		{
			[CompilerGenerated]
			get
			{
				return OOKBHNHKFFN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OOKBHNHKFFN__BackingField = value;
			}
		}

		public string CBKAMNBKFLA => "";

		public int GMMDDKGEFAI
		{
			[CompilerGenerated]
			get
			{
				return DACFNNJGBMJ__BackingField;
			}
			[CompilerGenerated]
			set
			{
				DACFNNJGBMJ__BackingField = value;
			}
		}

		public Transform FPEKHBFGMLL
		{
			[CompilerGenerated]
			get
			{
				return DFNGNDNFDNP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				DFNGNDNFDNP__BackingField = value;
			}
		}

		public Transform BIJDNGKHKAP
		{
			[CompilerGenerated]
			get
			{
				return CPLAIFCMEEH__BackingField;
			}
			[CompilerGenerated]
			set
			{
				CPLAIFCMEEH__BackingField = value;
			}
		}

		public CameraState BFNMHCFDELN => AMDENPJBNDF;

		public GameObject CPMAOBFCIGK
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public bool AFFJPPPMDLD => true;

		public ICinemachineCamera HMLFDNLFBGO
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		private static float KJDPDIOFBJC(float ACCGGGPIHAM, float FMDHHEJLPML, float GIANBBJADPH)
		{
			return ACCGGGPIHAM + (FMDHHEJLPML - ACCGGGPIHAM) * GIANBBJADPH;
		}

		public void InternalUpdateCameraState(Vector3 GKFOIKHKMIC, float PHLIBECGKMO)
		{
		}

		public void OnTargetObjectWarped(Transform IEELGIJIDAL, Vector3 EOMMOGCGOFF)
		{
		}

		public void Update(float PHLIBECGKMO)
		{
			NGICJILIONC += PHLIBECGKMO;
			(CDICFGFPMNE ? FAPJECHFMNB : DBHAHMODJLO).UpdateCameraState(JKBPMNEDOHJ.DefaultWorldUp, Time.deltaTime);
			if (CHBHOPHEGHL)
			{
				Vector3 finalPosition = AMDENPJBNDF.FinalPosition;
				AMDENPJBNDF = CameraState.Lerp(FAPJECHFMNB.State, DBHAHMODJLO.State, (!CDICFGFPMNE) ? 1 : 0);
				Debug.DrawLine(finalPosition, AMDENPJBNDF.FinalPosition, DebugCenter.JNAOEIEMMII(Time.frameCount), 10f);
				return;
			}
			Vector3 finalPosition2 = AMDENPJBNDF.FinalPosition;
			Vector3 vector = (CDICFGFPMNE ? FAPJECHFMNB.State.FinalPosition : DBHAHMODJLO.State.FinalPosition);
			Vector3 position = DBHAHMODJLO.LookAt.position;
			if (PPEMPKCPICO == null || Vector3.SqrMagnitude(vector - OLBMMGPOOHA) > 0.05f || Vector3.SqrMagnitude(vector - finalPosition2) < 1f)
			{
				OLBMMGPOOHA = vector;
				float aJANKPKHBFM = IPJJFIHODLM.Evaluate(CNGMIHEDNDB / FKMKLINIJPD);
				AJANKPKHBFM = aJANKPKHBFM;
				if (PPEMPKCPICO == null)
				{
					PPEMPKCPICO = new DDIELIFHIGH(finalPosition2, OLBMMGPOOHA, position, 1f, EMIDGHOGMPO);
				}
				else
				{
					PPEMPKCPICO.MAOANMNHDFN(finalPosition2, OLBMMGPOOHA, position, 1f, EMIDGHOGMPO);
				}
			}
			float gIANBBJADPH = (IPJJFIHODLM.Evaluate(NGICJILIONC / FKMKLINIJPD) - AJANKPKHBFM) / (1f - AJANKPKHBFM);
			Vector3 vector2 = PPEMPKCPICO.NNANHFAGKBI(gIANBBJADPH);
			KOBDJNAPBKO.transform.position = vector2;
			FOIPPLILKKL();
			KOBDJNAPBKO.UpdateCameraState(JKBPMNEDOHJ.DefaultWorldUp, Time.deltaTime);
			float time = Mathf.Clamp01(NGICJILIONC / FKMKLINIJPD);
			float t = AFILKKAPOAP.Evaluate(time);
			if (CDICFGFPMNE)
			{
				AMDENPJBNDF = CameraState.Lerp(KOBDJNAPBKO.State, FAPJECHFMNB.State, t);
			}
			else
			{
				AMDENPJBNDF = CameraState.Lerp(AMDENPJBNDF, KOBDJNAPBKO.State, t);
			}
			AMDENPJBNDF.RawPosition = vector2;
			AMDENPJBNDF.PositionCorrection = Vector3.zero;
			Debug.DrawLine(finalPosition2, vector2, DebugCenter.JNAOEIEMMII(Time.frameCount), 10f);
			CNGMIHEDNDB = Mathf.Min(NGICJILIONC, FKMKLINIJPD);
		}

		public bool IsLiveChild(ICinemachineCamera ADKKEJKGCMJ, bool MJMGFJGDHIJ = false)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		public void OnTransitionFromCamera(ICinemachineCamera LDJNFBFOPEI, Vector3 GKFOIKHKMIC, float PHLIBECGKMO)
		{
		}

		public EEALJPNBDBK(CinemachineBrain KPOAKJLILBO, AnimationCurve CIJDIPGHIHO, AnimationCurve NHBKHGBCJJN, CinemachineVirtualCamera HKHIEKEGCKP, CinemachineVirtualCamera CJKILEPODJP, CinemachineVirtualCamera CMLJNJNLOPN, float MKLGCENPBKL, float JGANIDJPKMJ, bool PBLOBLCNMEI)
		{
			JKBPMNEDOHJ = KPOAKJLILBO;
			CDICFGFPMNE = PBLOBLCNMEI;
			FAPJECHFMNB = HKHIEKEGCKP;
			DBHAHMODJLO = CJKILEPODJP;
			KOBDJNAPBKO = CMLJNJNLOPN;
			IPJJFIHODLM = CIJDIPGHIHO;
			AFILKKAPOAP = NHBKHGBCJJN;
			EMIDGHOGMPO = JGANIDJPKMJ;
			FKMKLINIJPD = MKLGCENPBKL;
			NGICJILIONC = 0f;
			CNGMIHEDNDB = 0f;
			AMDENPJBNDF = CameraState.Lerp(HKHIEKEGCKP.State, CJKILEPODJP.State, PBLOBLCNMEI ? 1 : 0);
			MOLMKCBPIAH = "BlendCamera";
			OLBMMGPOOHA = DBHAHMODJLO.State.FinalPosition;
		}

		public void UpdateCameraState(Vector3 GKFOIKHKMIC, float PHLIBECGKMO)
		{
		}

		private void FOIPPLILKKL()
		{
			CinemachineComponentBase cinemachineComponent = DBHAHMODJLO.GetCinemachineComponent(CinemachineCore.Stage.Aim);
			if (cinemachineComponent is CinemachineGroupComposer iMJEPJKHLDA)
			{
				CinemachineGroupComposer iEELGIJIDAL = KOBDJNAPBKO.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachineGroupComposer;
				ENKAABHIHPI(iMJEPJKHLDA, iEELGIJIDAL);
			}
			if (cinemachineComponent is CinemachineComposer iMJEPJKHLDA2)
			{
				CinemachineComposer iEELGIJIDAL2 = KOBDJNAPBKO.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachineComposer;
				EBAAOOENEAJ(iMJEPJKHLDA2, iEELGIJIDAL2);
			}
			KOBDJNAPBKO.m_Lens = DBHAHMODJLO.m_Lens;
		}
	}

	public float duration = 1f;

	public float inverseDuration = 1f;

	[Min(0f)]
	public float twistScale = 8f;

	[Min(0f)]
	public float inverseTwistScale = 1f;

	public AnimationCurve positionCurve;

	public AnimationCurve rotationCurve;

	public AnimationCurve inversePositionCurve;

	public AnimationCurve inverseRotationCurve;

	[SerializeField]
	private CinemachineVirtualCamera m_ComposerCamera;

	[SerializeField]
	private CinemachineVirtualCamera m_GroupComposerCamera;

	private CinemachineBrain JKBPMNEDOHJ;

	private int FPNMDECFPEM = -1;

	private EEALJPNBDBK DDHCBNADFEN;

	private float GGAMLPMLEKH;

	private float MJGHEAGFBOK;

	private float EIAHAJGOEBP;

	private float BALOGAFFFNB;

	private float BFHHIDFMGDE;

	private float NCIHJHCDFNM;

	private void OnDisable()
	{
		if (JKBPMNEDOHJ != null && FPNMDECFPEM >= 0)
		{
			JKBPMNEDOHJ.ReleaseCameraOverride(FPNMDECFPEM);
		}
	}

	private void FLHCFCEJIBN(CinemachineComposer IMJEPJKHLDA)
	{
		IMJEPJKHLDA.m_HorizontalDamping = GGAMLPMLEKH;
		IMJEPJKHLDA.m_VerticalDamping = MJGHEAGFBOK;
		IMJEPJKHLDA.m_DeadZoneWidth = EIAHAJGOEBP;
		IMJEPJKHLDA.m_DeadZoneHeight = BALOGAFFFNB;
		IMJEPJKHLDA.m_SoftZoneHeight = BFHHIDFMGDE;
		IMJEPJKHLDA.m_SoftZoneWidth = NCIHJHCDFNM;
	}

	public void GNCKOBHHAAF(CinemachineVirtualCamera JPDDBAMIMMD, CinemachineVirtualCamera BAHGHPODEMI, bool PBLOBLCNMEI)
	{
		GNCKOBHHAAF(JPDDBAMIMMD, BAHGHPODEMI, PBLOBLCNMEI ? inverseDuration : duration, PBLOBLCNMEI);
	}

	private CinemachineVirtualCamera MCGKACJAEJP(CinemachineVirtualCamera BAHGHPODEMI)
	{
		CinemachineComponentBase cinemachineComponent = BAHGHPODEMI.GetCinemachineComponent(CinemachineCore.Stage.Aim);
		if (cinemachineComponent is CinemachineGroupComposer iMJEPJKHLDA)
		{
			CinemachineGroupComposer iEELGIJIDAL = m_GroupComposerCamera.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachineGroupComposer;
			ENKAABHIHPI(iMJEPJKHLDA, iEELGIJIDAL);
			m_GroupComposerCamera.LookAt = BAHGHPODEMI.LookAt;
			m_GroupComposerCamera.m_Lens = BAHGHPODEMI.m_Lens;
			return m_GroupComposerCamera;
		}
		if (cinemachineComponent is CinemachineComposer iMJEPJKHLDA2)
		{
			CinemachineComposer iEELGIJIDAL2 = m_ComposerCamera.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachineComposer;
			EBAAOOENEAJ(iMJEPJKHLDA2, iEELGIJIDAL2);
			m_ComposerCamera.LookAt = BAHGHPODEMI.LookAt;
			m_ComposerCamera.m_Lens = BAHGHPODEMI.m_Lens;
			return m_ComposerCamera;
		}
		Debug.LogError($"暂时不支持此类型的相机{BAHGHPODEMI} {cinemachineComponent.GetType()}");
		return null;
	}

	private static void EBAAOOENEAJ(CinemachineComposer IMJEPJKHLDA, CinemachineComposer IEELGIJIDAL)
	{
		IEELGIJIDAL.m_TrackedObjectOffset = IMJEPJKHLDA.m_TrackedObjectOffset;
		IEELGIJIDAL.m_LookaheadTime = IMJEPJKHLDA.m_LookaheadTime;
		IEELGIJIDAL.m_LookaheadSmoothing = IMJEPJKHLDA.m_LookaheadSmoothing;
		IEELGIJIDAL.m_LookaheadIgnoreY = IMJEPJKHLDA.m_LookaheadIgnoreY;
		IEELGIJIDAL.m_ScreenX = IMJEPJKHLDA.m_ScreenX;
		IEELGIJIDAL.m_ScreenY = IMJEPJKHLDA.m_ScreenY;
		IEELGIJIDAL.m_BiasX = IMJEPJKHLDA.m_BiasX;
		IEELGIJIDAL.m_BiasY = IMJEPJKHLDA.m_BiasY;
		IEELGIJIDAL.m_CenterOnActivate = IMJEPJKHLDA.m_CenterOnActivate;
		IEELGIJIDAL.m_HorizontalDamping = 0f;
		IEELGIJIDAL.m_VerticalDamping = 0f;
		IEELGIJIDAL.m_DeadZoneWidth = 0f;
		IEELGIJIDAL.m_DeadZoneHeight = 0f;
		IEELGIJIDAL.m_SoftZoneHeight = 0f;
		IEELGIJIDAL.m_SoftZoneWidth = 0f;
	}

	private void Reset()
	{
		rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 0.1f, 1f);
		positionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 0.1f, 1f);
		inversePositionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		inverseRotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
	}

	private void OnEnable()
	{
		FPNMDECFPEM = -1;
		if (JKBPMNEDOHJ == null)
		{
			JKBPMNEDOHJ = Camera.main.GetComponent<CinemachineBrain>();
			if (JKBPMNEDOHJ == null)
			{
				enabled = false;
			}
		}
	}

	public static TrackBlend CPHAJOBJLKL(Transform NMMILDIJDLE = null)
	{
		GameObject gameObject = new GameObject("TrackBlend", typeof(TrackBlend));
		gameObject.SetActive(value: false);
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
		}
		TrackBlend component = gameObject.GetComponent<TrackBlend>();
		component.positionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		component.rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 0.1f, 1f);
		component.rotationCurve.AddKey(1f, 1f);
		component.inversePositionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		component.inverseRotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		GameObject gameObject2 = new GameObject("ComposerCamera", typeof(CinemachineVirtualCamera));
		gameObject2.SetActive(value: false);
		gameObject2.transform.SetParent(gameObject.transform);
		CinemachineVirtualCamera component2 = gameObject2.GetComponent<CinemachineVirtualCamera>();
		component2.AddCinemachineComponent<CinemachineComposer>();
		component.m_ComposerCamera = component2;
		GameObject gameObject3 = new GameObject("GroupComposerCamera", typeof(CinemachineVirtualCamera));
		gameObject3.SetActive(value: false);
		gameObject3.transform.SetParent(gameObject.transform);
		CinemachineVirtualCamera component3 = gameObject3.GetComponent<CinemachineVirtualCamera>();
		component3.AddCinemachineComponent<CinemachineGroupComposer>();
		component.m_GroupComposerCamera = component3;
		return component;
	}

	private void Update()
	{
		if (DDHCBNADFEN != null)
		{
			if (!DDHCBNADFEN.CHBHOPHEGHL)
			{
				DDHCBNADFEN.Update(Time.deltaTime);
				FPNMDECFPEM = JKBPMNEDOHJ.SetCameraOverride(FPNMDECFPEM, DDHCBNADFEN.KMHKPGDFGIO, DDHCBNADFEN, 1f, Time.deltaTime);
				return;
			}
			CinemachineComposer iMJEPJKHLDA = DDHCBNADFEN.ILFANBEONFE.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachineComposer;
			FLHCFCEJIBN(iMJEPJKHLDA);
			DDHCBNADFEN = null;
			gameObject.SetActive(value: false);
		}
	}

	private void KLNDOBOALIP(CinemachineComposer IMJEPJKHLDA)
	{
		GGAMLPMLEKH = IMJEPJKHLDA.m_HorizontalDamping;
		MJGHEAGFBOK = IMJEPJKHLDA.m_VerticalDamping;
		EIAHAJGOEBP = IMJEPJKHLDA.m_DeadZoneWidth;
		BALOGAFFFNB = IMJEPJKHLDA.m_DeadZoneHeight;
		BFHHIDFMGDE = IMJEPJKHLDA.m_SoftZoneHeight;
		NCIHJHCDFNM = IMJEPJKHLDA.m_SoftZoneWidth;
		IMJEPJKHLDA.m_HorizontalDamping = 0f;
		IMJEPJKHLDA.m_VerticalDamping = 0f;
		IMJEPJKHLDA.m_DeadZoneWidth = 0f;
		IMJEPJKHLDA.m_DeadZoneHeight = 0f;
		IMJEPJKHLDA.m_SoftZoneHeight = 0f;
		IMJEPJKHLDA.m_SoftZoneWidth = 0f;
	}

	public void GNCKOBHHAAF(CinemachineVirtualCamera JPDDBAMIMMD, CinemachineVirtualCamera BAHGHPODEMI, float MKLGCENPBKL, bool PBLOBLCNMEI)
	{
		gameObject.SetActive(value: true);
		CinemachineComposer iMJEPJKHLDA = BAHGHPODEMI.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachineComposer;
		KLNDOBOALIP(iMJEPJKHLDA);
		if (PBLOBLCNMEI)
		{
			DDHCBNADFEN = new EEALJPNBDBK(JKBPMNEDOHJ, inversePositionCurve, inverseRotationCurve, JPDDBAMIMMD, BAHGHPODEMI, MCGKACJAEJP(BAHGHPODEMI), MKLGCENPBKL, inverseTwistScale, PBLOBLCNMEI: true);
		}
		else
		{
			DDHCBNADFEN = new EEALJPNBDBK(JKBPMNEDOHJ, positionCurve, rotationCurve, JPDDBAMIMMD, BAHGHPODEMI, MCGKACJAEJP(BAHGHPODEMI), MKLGCENPBKL, twistScale, PBLOBLCNMEI: false);
		}
		Update();
	}

	private static void ENKAABHIHPI(CinemachineGroupComposer IMJEPJKHLDA, CinemachineGroupComposer IEELGIJIDAL)
	{
		EBAAOOENEAJ(IMJEPJKHLDA, IEELGIJIDAL);
		IEELGIJIDAL.m_GroupFramingSize = IMJEPJKHLDA.m_GroupFramingSize;
		IEELGIJIDAL.m_FramingMode = IMJEPJKHLDA.m_FramingMode;
		IEELGIJIDAL.m_FrameDamping = IMJEPJKHLDA.m_FrameDamping;
		IEELGIJIDAL.m_AdjustmentMode = IMJEPJKHLDA.m_AdjustmentMode;
		switch (IMJEPJKHLDA.m_AdjustmentMode)
		{
		case CinemachineGroupComposer.AdjustmentMode.ZoomOnly:
			IEELGIJIDAL.m_MinimumFOV = IMJEPJKHLDA.m_MinimumFOV;
			IEELGIJIDAL.m_MaximumFOV = IMJEPJKHLDA.m_MaximumFOV;
			break;
		case CinemachineGroupComposer.AdjustmentMode.DollyOnly:
			IEELGIJIDAL.m_MaxDollyIn = IMJEPJKHLDA.m_MaxDollyIn;
			IEELGIJIDAL.m_MaxDollyOut = IMJEPJKHLDA.m_MaxDollyOut;
			IEELGIJIDAL.m_MinimumDistance = IMJEPJKHLDA.m_MinimumDistance;
			IEELGIJIDAL.m_MaximumDistance = IMJEPJKHLDA.m_MaximumDistance;
			break;
		case CinemachineGroupComposer.AdjustmentMode.DollyThenZoom:
			IEELGIJIDAL.m_MinimumFOV = IMJEPJKHLDA.m_MinimumFOV;
			IEELGIJIDAL.m_MaximumFOV = IMJEPJKHLDA.m_MaximumFOV;
			IEELGIJIDAL.m_MaxDollyIn = IMJEPJKHLDA.m_MaxDollyIn;
			IEELGIJIDAL.m_MaxDollyOut = IMJEPJKHLDA.m_MaxDollyOut;
			IEELGIJIDAL.m_MinimumDistance = IMJEPJKHLDA.m_MinimumDistance;
			IEELGIJIDAL.m_MaximumDistance = IMJEPJKHLDA.m_MaximumDistance;
			break;
		}
	}
}
