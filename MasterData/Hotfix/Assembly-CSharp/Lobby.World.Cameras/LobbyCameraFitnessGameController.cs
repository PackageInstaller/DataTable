using Cinemachine;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Cameras;

public class LobbyCameraFitnessGameController : MonoSingleton<LobbyCameraFitnessGameController>
{
	public float distance = 4f;

	public float minDistance = 0.5f;

	public float maxDistance = 4.5f;

	public float pitchMin = -60f;

	public float pitchMax = 60f;

	public float rotationSpeed = 50f;

	public float smoothingSpeed = 1f;

	public float collisionBuffer = 0.2f;

	public float collisionRadius = 0.15f;

	public float distanceBuffer = 1f;

	public float ditherDistance = 0.6f;

	public LayerMask collisionMask;

	private Transform GDLEOKDBOJD;

	private float LPLPIIMLCFI;

	private float IBPACDAMHPD;

	private bool GANAJJPCPII;

	private float[] EMCBPCBELIF = new float[3] { 2f, 4f, 6f };

	private float JBNALGDJHDP = 0.5f;

	private const float NBCBJPDMNOH = 0.01f;

	[HideInInspector]
	public GameObject CinemachineCameraTarget;

	private Vector2 PKHCMOCDJNG;

	private float AGFOLEECGLG;

	private float LPDCKPHDMEA;

	private CinemachineVirtualCamera IJPEEJCNNAL;

	private CinemachineTransposer JMJADEICOHD;

	private CinemachineCameraOffset FEHMDCIHFEN;

	private bool PAHNGDKEJEP;

	private float PDLCMOGHIHM;

	private const float GCFGPMJBFAP = 0.01f;

	private float HNODECBLPPI;

	private Vector3 OIDGJLCNMON;

	private float KIEAJKMNFEK = 1f;

	private float JPMMCLGAFAI = 1f;

	private int JLHALNFPMCJ = 2;

	private float ECPBLGDNBCA = 1f;

	private float KFEIPPGBIEB = 1f;

	private float KKFHAMMEGIJ;

	private float OKCOOJHPEHG;

	private float IBIDFDAFFCL;

	private float KJFKAAGBJKB;

	private bool CFMEPBKNLHI;

	private float ILJABHJAHHC = 3.5f;

	private float JIFPPBFEMIF = 1f;

	private AnimationCurve CENHEAFLDPP;

	private float KGLNLMICEMJ;

	private float GBEAJCIOEJA;

	public void ENNADGHDHHP(float FCNLDJEBCNO, float BODCCGKIPEF)
	{
		KKFHAMMEGIJ = FCNLDJEBCNO;
		OKCOOJHPEHG = BODCCGKIPEF;
		KAIGKLBFGFE();
	}

	private void LateUpdate()
	{
		if (!(GDLEOKDBOJD == null))
		{
			if (CFMEPBKNLHI)
			{
				GBEAJCIOEJA += Time.deltaTime;
				IBPACDAMHPD -= CENHEAFLDPP.Evaluate(GBEAJCIOEJA) * JIFPPBFEMIF * 0.01f;
				IBPACDAMHPD = Mathf.Clamp(IBPACDAMHPD, ILJABHJAHHC, maxDistance);
			}
			else
			{
				GBEAJCIOEJA = 0f;
				JCPCINOICBD();
				HDODHEOBPPH();
			}
			CDCNPIOELFE();
		}
	}

	public void KAIGKLBFGFE()
	{
		LPDCKPHDMEA = OKCOOJHPEHG;
		AGFOLEECGLG = KKFHAMMEGIJ;
		HOGDONCIEFL();
	}

	public void IMPHIKGPAIN(LobbyCameraConfig OHOBGIGFMNL, float FCNLDJEBCNO, float BODCCGKIPEF, float HEDHMPEBDDO)
	{
		if (!(OHOBGIGFMNL == null))
		{
			distance = HEDHMPEBDDO;
			maxDistance = HEDHMPEBDDO;
			ILJABHJAHHC = OHOBGIGFMNL.gymGame_middleDistance;
			pitchMin = OHOBGIGFMNL.gymGame_pitchMin;
			pitchMax = OHOBGIGFMNL.gymGame_pitchMax;
			rotationSpeed = OHOBGIGFMNL.gymGame_rotationSpeed;
			JIFPPBFEMIF = OHOBGIGFMNL.gymGame_moveSpeed;
			CENHEAFLDPP = OHOBGIGFMNL.gymGame_moveSpeedCurve;
			KGLNLMICEMJ = OHOBGIGFMNL.gymGame_yAxisOffset;
			KKFHAMMEGIJ = FCNLDJEBCNO;
			OKCOOJHPEHG = BODCCGKIPEF;
			AGFOLEECGLG = KKFHAMMEGIJ;
			LPDCKPHDMEA = OKCOOJHPEHG;
			IBIDFDAFFCL = KKFHAMMEGIJ;
			KJFKAAGBJKB = OKCOOJHPEHG;
			minDistance = OHOBGIGFMNL.minDistance;
			smoothingSpeed = OHOBGIGFMNL.smoothingSpeed;
			collisionBuffer = OHOBGIGFMNL.collisionBuffer;
			collisionRadius = Mathf.Max(0.01f, OHOBGIGFMNL.collisionRadius);
			collisionMask = OHOBGIGFMNL.collisionMask;
			HNODECBLPPI = OHOBGIGFMNL.angularDamping;
			OIDGJLCNMON = new Vector3(0f, 0f, OHOBGIGFMNL.moveDamping);
			KIEAJKMNFEK = OHOBGIGFMNL.moveSensitivity;
			JPMMCLGAFAI = KIEAJKMNFEK * OHOBGIGFMNL.v2hSensitivity / 100f;
			JLHALNFPMCJ = OHOBGIGFMNL.zoomSensitivity;
			ECPBLGDNBCA = ((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile) ? DOIAAKIFOEE.NABMPGHGJJA : DOIAAKIFOEE.IDGGLNFCIIC);
			ECPBLGDNBCA *= ((!DOIAAKIFOEE.ILNIBBMIJMB) ? 1 : (-1));
			KFEIPPGBIEB = DOIAAKIFOEE.DFMCOOGKOKE;
		}
	}

	public void HKCPCFBBNMB(bool PBGNLEHEPMN)
	{
		CFMEPBKNLHI = PBGNLEHEPMN;
		if (!CFMEPBKNLHI)
		{
			IBPACDAMHPD = distance;
		}
	}

	private void HDODHEOBPPH()
	{
		if (PKHCMOCDJNG.sqrMagnitude >= 0.01f && !PAHNGDKEJEP)
		{
			AGFOLEECGLG += PKHCMOCDJNG.x * rotationSpeed * KIEAJKMNFEK * ECPBLGDNBCA * Time.deltaTime;
			LPDCKPHDMEA -= PKHCMOCDJNG.y * rotationSpeed * JPMMCLGAFAI * ECPBLGDNBCA * Time.deltaTime;
		}
		LPDCKPHDMEA = GBAEPEIHKLE(LPDCKPHDMEA, pitchMin, pitchMax);
		AGFOLEECGLG = GBAEPEIHKLE(AGFOLEECGLG, float.MinValue, float.MaxValue);
		CinemachineCameraTarget.transform.rotation = Quaternion.Euler(LPDCKPHDMEA, AGFOLEECGLG, 0f);
	}

	public void MHBINBAAJID(bool KPGAKHIKMJC)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != -56)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnDisable()
	{
		IBIDFDAFFCL = KKFHAMMEGIJ;
		KJFKAAGBJKB = OKCOOJHPEHG;
	}

	private void Start()
	{
		LPLPIIMLCFI = distance;
		IBPACDAMHPD = distance;
		PDLCMOGHIHM = minDistance;
		IJPEEJCNNAL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.fitnessGameCam;
		JMJADEICOHD = IJPEEJCNNAL.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineTransposer;
		FEHMDCIHFEN = IJPEEJCNNAL.GetComponent<CinemachineCameraOffset>();
		JMJADEICOHD.m_AngularDamping = HNODECBLPPI;
		JMJADEICOHD.m_ZDamping = OIDGJLCNMON.z;
		KAIGKLBFGFE();
	}

	public void HOGDONCIEFL()
	{
		CFMEPBKNLHI = false;
		IBPACDAMHPD = distance;
		LPLPIIMLCFI = distance - distanceBuffer;
		if (JMJADEICOHD != null)
		{
			JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
		}
	}

	public void KIEMJALFEBJ(Transform IEELGIJIDAL)
	{
		GDLEOKDBOJD = IEELGIJIDAL;
		CinemachineCameraTarget = IEELGIJIDAL.gameObject;
	}

	private static float GBAEPEIHKLE(float CJDNMLAPIEA, float EOKNKDBBDNG, float GLJJAEEDIEG)
	{
		if (CJDNMLAPIEA < -360f)
		{
			CJDNMLAPIEA += 360f;
		}
		if (CJDNMLAPIEA > 360f)
		{
			CJDNMLAPIEA -= 360f;
		}
		return Mathf.Clamp(CJDNMLAPIEA, EOKNKDBBDNG, GLJJAEEDIEG);
	}

	private void CDCNPIOELFE()
	{
		GANAJJPCPII = IBMJBCGFOAG.PFNMOJILJGK(GDLEOKDBOJD.position, CinemachineCameraTarget.transform, new Vector3(0f, KGLNLMICEMJ, 0f), ref IBPACDAMHPD, minDistance, maxDistance, collisionRadius, collisionBuffer, collisionMask, 0.01f, out var MEEPBPJJGMN);
		PDLCMOGHIHM = (GANAJJPCPII ? JBNALGDJHDP : minDistance);
		LPLPIIMLCFI = IBMJBCGFOAG.FHKKIMJMMHI(LPLPIIMLCFI, MEEPBPJJGMN, GANAJJPCPII, JIFPPBFEMIF);
		if (JMJADEICOHD != null)
		{
			FEHMDCIHFEN.m_Offset = new Vector3(0f, KGLNLMICEMJ, 0f);
			JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
		}
	}

	private void OnEnable()
	{
		if (!(CinemachineCameraTarget == null))
		{
			LPDCKPHDMEA = KJFKAAGBJKB;
			AGFOLEECGLG = IBIDFDAFFCL;
			if (LPDCKPHDMEA > 90f)
			{
				LPDCKPHDMEA -= 360f;
			}
			else if (LPDCKPHDMEA < -90f)
			{
				LPDCKPHDMEA += 360f;
			}
			HOGDONCIEFL();
		}
	}

	public void PGDHALEAALD()
	{
		IBPACDAMHPD = minDistance;
		LPLPIIMLCFI = minDistance;
		if (JMJADEICOHD != null)
		{
			JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
		}
		GDLEOKDBOJD.transform.localEulerAngles = Vector3.zero;
		LPDCKPHDMEA = OKCOOJHPEHG;
		AGFOLEECGLG = KKFHAMMEGIJ;
	}

	private void JCPCINOICBD()
	{
		PKHCMOCDJNG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		float num = 0f;
		IBPACDAMHPD -= num * EMCBPCBELIF[JLHALNFPMCJ - 1] * KFEIPPGBIEB;
		IBPACDAMHPD = Mathf.Clamp(IBPACDAMHPD, PDLCMOGHIHM, maxDistance);
	}
}
