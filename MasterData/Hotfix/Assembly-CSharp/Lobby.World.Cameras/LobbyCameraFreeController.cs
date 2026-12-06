using Cinemachine;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Cameras;

public class LobbyCameraFreeController : MonoSingleton<LobbyCameraFreeController>
{
	public float distance = 3.5f;

	public float minDistance = 0.5f;

	public float maxDistance = 4.5f;

	public float pitchMin = -60f;

	public float pitchMax = 80f;

	public float rotationSpeed = 50f;

	public float smoothingSpeed = 1f;

	public float collisionBuffer = 0.01f;

	public float collisionRadius = 0.15f;

	public float distanceBuffer = 1f;

	public float ditherDistance = 0.4f;

	public LayerMask collisionMask;

	private float KEJLDFAOGLE;

	private float LKGENLHAFCK;

	private float HHHLIFNOFDA;

	private float FCLCEBOFPDN;

	private float FIHOHJHJMBC = 1f;

	private Transform GDLEOKDBOJD;

	private float LPLPIIMLCFI;

	private float IBPACDAMHPD;

	private bool GANAJJPCPII;

	private readonly float[] EMCBPCBELIF = new float[3] { 2f, 4f, 6f };

	private float JBNALGDJHDP = 0.5f;

	private const float NBCBJPDMNOH = 0.01f;

	private bool EJMCCFJCGHP;

	private const float KNOJIPHHDFO = 0.1f;

	[HideInInspector]
	public GameObject CinemachineCameraTarget;

	private Vector2 PKHCMOCDJNG;

	private float AGFOLEECGLG;

	private float LPDCKPHDMEA;

	private CinemachineVirtualCamera IJPEEJCNNAL;

	private CinemachineTransposer JMJADEICOHD;

	private CinemachineCameraOffset FEHMDCIHFEN;

	private bool FDPEADAJCAM;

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

	private const float IKBKCLJLEJM = 1f / 60f;

	private float IBIDFDAFFCL;

	private float KJFKAAGBJKB;

	public bool m_RotQATest;

	public void IMPHIKGPAIN(LobbyCameraConfig OHOBGIGFMNL)
	{
		if (!(OHOBGIGFMNL == null))
		{
			minDistance = Mathf.Max(JBNALGDJHDP, OHOBGIGFMNL.minDistance);
			maxDistance = Mathf.Max(minDistance, OHOBGIGFMNL.maxDistance);
			distance = Mathf.Clamp(OHOBGIGFMNL.distance, minDistance, maxDistance);
			pitchMin = Mathf.Clamp(OHOBGIGFMNL.pitchMin, -90f, 90f);
			pitchMax = Mathf.Clamp(OHOBGIGFMNL.pitchMax, pitchMin, 90f);
			rotationSpeed = Mathf.Max(0f, OHOBGIGFMNL.rotationSpeed);
			smoothingSpeed = Mathf.Max(0f, OHOBGIGFMNL.smoothingSpeed);
			collisionBuffer = Mathf.Max(0f, OHOBGIGFMNL.collisionBuffer);
			collisionRadius = Mathf.Max(0.01f, OHOBGIGFMNL.collisionRadius);
			collisionMask = OHOBGIGFMNL.collisionMask;
			HNODECBLPPI = Mathf.Max(0f, OHOBGIGFMNL.angularDamping);
			OIDGJLCNMON = new Vector3(0f, 0f, Mathf.Max(0f, OHOBGIGFMNL.moveDamping));
			KIEAJKMNFEK = Mathf.Max(0f, OHOBGIGFMNL.moveSensitivity);
			JPMMCLGAFAI = KIEAJKMNFEK * Mathf.Max(0f, OHOBGIGFMNL.v2hSensitivity) / 100f;
			JLHALNFPMCJ = Mathf.Clamp(OHOBGIGFMNL.zoomSensitivity, 1, EMCBPCBELIF.Length);
			ECPBLGDNBCA = Mathf.Max(0f, (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile) ? DOIAAKIFOEE.NABMPGHGJJA : DOIAAKIFOEE.IDGGLNFCIIC);
			ECPBLGDNBCA *= ((!DOIAAKIFOEE.ILNIBBMIJMB) ? 1 : (-1));
			KFEIPPGBIEB = Mathf.Max(0f, DOIAAKIFOEE.DFMCOOGKOKE);
			if (JMJADEICOHD != null)
			{
				GNJFAHLADGA();
			}
		}
	}

	public void KIEMJALFEBJ(Transform IEELGIJIDAL)
	{
		GDLEOKDBOJD = IEELGIJIDAL;
		CinemachineCameraTarget = ((IEELGIJIDAL != null) ? IEELGIJIDAL.gameObject : null);
		if (!(GDLEOKDBOJD == null))
		{
			KEJLDFAOGLE = GDLEOKDBOJD.localPosition.y;
			LKGENLHAFCK = KEJLDFAOGLE;
			HHHLIFNOFDA = KEJLDFAOGLE;
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PPGEMFFIDEL("lgp_Head");
			float num = 0.2f;
			if (transform != null)
			{
				num = Mathf.Abs(transform.localPosition.y - KEJLDFAOGLE) * 0.7f;
			}
			FCLCEBOFPDN = KEJLDFAOGLE + num;
			if (FEHMDCIHFEN != null)
			{
				Vector3 offset = FEHMDCIHFEN.m_Offset;
				offset.y = 0f;
				FEHMDCIHFEN.m_Offset = offset;
			}
		}
	}

	private void POMIODJHOHJ(bool NMBFAHLNFFF)
	{
		LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
		if (!(lobbyHelper == null) && lobbyHelper.ModelMgr != null)
		{
			lobbyHelper.ModelMgr.FCHGPGONDMM(!NMBFAHLNFFF, NKHALCDMPBM: true);
			EJMCCFJCGHP = NMBFAHLNFFF;
		}
	}

	public void HOGDONCIEFL()
	{
		IBPACDAMHPD = distance;
		LPLPIIMLCFI = Mathf.Clamp(distance - distanceBuffer, JBNALGDJHDP, maxDistance);
		if (NJIPAALCLFB())
		{
			JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
		}
	}

	private void CDCNPIOELFE()
	{
		Transform fJLLOAMPHBK = CinemachineCameraTarget.transform;
		Vector3 offset = FEHMDCIHFEN.m_Offset;
		offset.y = CMMCKHEGKMI(IBPACDAMHPD) - KEJLDFAOGLE;
		GANAJJPCPII = IBMJBCGFOAG.PFNMOJILJGK(GDLEOKDBOJD.position, fJLLOAMPHBK, offset, ref IBPACDAMHPD, minDistance, maxDistance, collisionRadius, collisionBuffer, collisionMask, 0.01f, out var MEEPBPJJGMN);
		PDLCMOGHIHM = (GANAJJPCPII ? JBNALGDJHDP : minDistance);
		LPLPIIMLCFI = IBMJBCGFOAG.FHKKIMJMMHI(LPLPIIMLCFI, MEEPBPJJGMN, GANAJJPCPII, smoothingSpeed);
		float b = CMMCKHEGKMI(LPLPIIMLCFI);
		LKGENLHAFCK = Mathf.Lerp(LKGENLHAFCK, b, Time.deltaTime * rotationSpeed);
		Vector3 offset2 = FEHMDCIHFEN.m_Offset;
		offset2.y = LKGENLHAFCK - KEJLDFAOGLE;
		FEHMDCIHFEN.m_Offset = offset2;
		JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
		if (LPLPIIMLCFI < ditherDistance && !EJMCCFJCGHP)
		{
			POMIODJHOHJ(NMBFAHLNFFF: true);
		}
		else if (LPLPIIMLCFI >= ditherDistance + 0.1f && EJMCCFJCGHP)
		{
			POMIODJHOHJ(NMBFAHLNFFF: false);
		}
	}

	public void MHBINBAAJID(bool KPGAKHIKMJC)
	{
		enabled = KPGAKHIKMJC && NJIPAALCLFB();
	}

	private void Start()
	{
		LPLPIIMLCFI = distance;
		IBPACDAMHPD = distance;
		PDLCMOGHIHM = minDistance;
		if (!NJIPAALCLFB())
		{
			enabled = false;
			return;
		}
		GNJFAHLADGA();
		if (CinemachineCameraTarget != null)
		{
			LPDCKPHDMEA = CinemachineCameraTarget.transform.rotation.eulerAngles.x;
			AGFOLEECGLG = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
		}
		HOGDONCIEFL();
	}

	private void OnDisable()
	{
		IBIDFDAFFCL = AGFOLEECGLG;
		KJFKAAGBJKB = LPDCKPHDMEA;
		NPAJODHFEIP();
	}

	public void OJILHCGJDIG(float MKBOEKHCAHF)
	{
		if (NJIPAALCLFB())
		{
			JMJADEICOHD.m_AngularDamping = MKBOEKHCAHF;
			JMJADEICOHD.m_XDamping = MKBOEKHCAHF;
			JMJADEICOHD.m_YDamping = MKBOEKHCAHF;
			JMJADEICOHD.m_ZDamping = MKBOEKHCAHF;
		}
	}

	private void NPAJODHFEIP()
	{
		if (EJMCCFJCGHP)
		{
			POMIODJHOHJ(NMBFAHLNFFF: false);
			EJMCCFJCGHP = false;
		}
	}

	private void HDODHEOBPPH()
	{
		if (PKHCMOCDJNG.sqrMagnitude >= 0.01f && !PAHNGDKEJEP)
		{
			AGFOLEECGLG += PKHCMOCDJNG.x * rotationSpeed * KIEAJKMNFEK * ECPBLGDNBCA * (1f / 60f);
			LPDCKPHDMEA -= PKHCMOCDJNG.y * rotationSpeed * JPMMCLGAFAI * ECPBLGDNBCA * (1f / 60f);
		}
		LPDCKPHDMEA = GBAEPEIHKLE(LPDCKPHDMEA, pitchMin, pitchMax);
		AGFOLEECGLG = GBAEPEIHKLE(AGFOLEECGLG, float.MinValue, float.MaxValue);
		CinemachineCameraTarget.transform.rotation = Quaternion.Euler(LPDCKPHDMEA, AGFOLEECGLG, 0f);
	}

	private float CMMCKHEGKMI(float MEEPBPJJGMN)
	{
		float value = HHHLIFNOFDA;
		if (MEEPBPJJGMN < JBNALGDJHDP + FIHOHJHJMBC)
		{
			value = FCLCEBOFPDN - (FCLCEBOFPDN - HHHLIFNOFDA) * (MEEPBPJJGMN - JBNALGDJHDP) / FIHOHJHJMBC;
		}
		return Mathf.Clamp(value, HHHLIFNOFDA, FCLCEBOFPDN);
	}

	public void IFHHAKAMGGF()
	{
		OJILHCGJDIG(0f);
		if (CinemachineCameraTarget != null)
		{
			CinemachineCameraTarget.transform.localEulerAngles = Vector3.zero;
			LPDCKPHDMEA = CinemachineCameraTarget.transform.rotation.eulerAngles.x;
			AGFOLEECGLG = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
		}
		KJFKAAGBJKB = LPDCKPHDMEA;
		IBIDFDAFFCL = AGFOLEECGLG;
		HOGDONCIEFL();
	}

	private bool NJIPAALCLFB()
	{
		if (IJPEEJCNNAL == null)
		{
			IJPEEJCNNAL = GetComponent<CinemachineVirtualCamera>();
		}
		if (IJPEEJCNNAL != null && JMJADEICOHD == null)
		{
			JMJADEICOHD = IJPEEJCNNAL.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineTransposer;
		}
		if (FEHMDCIHFEN == null)
		{
			FEHMDCIHFEN = GetComponent<CinemachineCameraOffset>();
		}
		if (IJPEEJCNNAL != null && JMJADEICOHD != null && FEHMDCIHFEN != null)
		{
			FDPEADAJCAM = false;
			return true;
		}
		if (!FDPEADAJCAM)
		{
			Debug.LogError("[LobbyCameraFreeController] Missing CinemachineVirtualCamera, CinemachineTransposer or CinemachineCameraOffset on " + name + ".", this);
			FDPEADAJCAM = true;
		}
		return false;
	}

	private void JCPCINOICBD()
	{
		PKHCMOCDJNG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		float num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.DJHIBAJHJDH();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.JFLMJAMGJEO())
		{
			num = 0f;
		}
		if (PKHCMOCDJNG != Vector2.zero || Mathf.Abs(num) > Mathf.Epsilon)
		{
			GNJFAHLADGA();
		}
		IBPACDAMHPD -= num * EMCBPCBELIF[JLHALNFPMCJ - 1] * KFEIPPGBIEB;
		IBPACDAMHPD = Mathf.Clamp(IBPACDAMHPD, PDLCMOGHIHM, maxDistance);
	}

	private void LateUpdate()
	{
		if (GDLEOKDBOJD == null || CinemachineCameraTarget == null)
		{
			NPAJODHFEIP();
			return;
		}
		if (!NJIPAALCLFB())
		{
			enabled = false;
			return;
		}
		JCPCINOICBD();
		HDODHEOBPPH();
		CDCNPIOELFE();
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

	public void GNJFAHLADGA()
	{
		if (NJIPAALCLFB())
		{
			JMJADEICOHD.m_AngularDamping = HNODECBLPPI;
			JMJADEICOHD.m_XDamping = OIDGJLCNMON.x;
			JMJADEICOHD.m_YDamping = OIDGJLCNMON.y;
			JMJADEICOHD.m_ZDamping = OIDGJLCNMON.z;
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
		}
	}
}
