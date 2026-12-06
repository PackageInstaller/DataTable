using Cinemachine;
using CommonFrameWork;
using UnityEngine;

namespace Lobby.World.Cameras;

public class LobbyCameraSelfieController : MonoSingleton<LobbyCameraSelfieController>
{
	public float distance = 3.5f;

	public float minDistance = 0.5f;

	public float maxDistance = 4.5f;

	public float pitchMin = -60f;

	public float pitchMax = 80f;

	public float rotationSpeed = 50f;

	public float smoothingSpeed = 1f;

	public float collisionBuffer = 0.2f;

	public float distanceBuffer = 1f;

	public float ditherDistance = 0.6f;

	public LayerMask collisionMask;

	private float KEJLDFAOGLE;

	private float LKGENLHAFCK;

	private float HHHLIFNOFDA;

	private float FCLCEBOFPDN;

	private float FIHOHJHJMBC = 1f;

	private Transform GDLEOKDBOJD;

	private float LPLPIIMLCFI;

	private float IBPACDAMHPD;

	private RaycastHit IJENDJACFMD;

	private bool GANAJJPCPII;

	private float[] EMCBPCBELIF = new float[3] { 2f, 4f, 6f };

	private float JBNALGDJHDP = 0.5f;

	private DitherSetting AEJHHAONNCO;

	private bool EJMCCFJCGHP;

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

	private float IBIDFDAFFCL;

	private float KJFKAAGBJKB;

	private BBODEAOMNAN DMINJDGGJFD;

	public float moveSpeed = 3f;

	private float OFMMEMAMPGO;

	private float EEINDCGDJGF;

	private float KCNMKIBNGJG;

	private float KLAPDONLKIL;

	private CharacterController LIDBCHCEKGA;

	private Vector2 EGLCNHBPMAK;

	private Vector2 ICHIKBAMOCH;

	private Vector3 PALNGIABCAP = Vector3.zero;

	private float CFCKCFOFMMN;

	private float MKHAKFEMIOC;

	private float MIIJMCKECBK;

	private float MBPLMAEEOGH;

	public void IFHHAKAMGGF()
	{
		OJILHCGJDIG(0f);
		CinemachineCameraTarget.transform.localEulerAngles = new Vector3(0f, -180f, 0f);
		LPDCKPHDMEA = CinemachineCameraTarget.transform.rotation.eulerAngles.x;
		AGFOLEECGLG = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
		KJFKAAGBJKB = LPDCKPHDMEA;
		IBIDFDAFFCL = AGFOLEECGLG;
		HOGDONCIEFL();
	}

	private void PKBCNJCPIEM()
	{
		EGLCNHBPMAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		OFMMEMAMPGO += EGLCNHBPMAK.x;
		EEINDCGDJGF -= EGLCNHBPMAK.y;
		float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
		float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(x, y, 0f), Time.deltaTime * 10f);
		KCNMKIBNGJG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IMACDNEBFIL();
		IJPEEJCNNAL.m_Lens.FieldOfView = KCNMKIBNGJG;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.ONIPBNJBMNA(KCNMKIBNGJG);
	}

	public void KLOLBGJLOEF()
	{
		OFMMEMAMPGO = 0f;
		EEINDCGDJGF = 0f;
		MKHAKFEMIOC = MBPLMAEEOGH;
		CFCKCFOFMMN = MIIJMCKECBK;
		float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
		float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
		transform.rotation = Quaternion.Euler(x, y, 0f);
		LIDBCHCEKGA.Move(Vector3.one * 0.001f);
	}

	private void Start()
	{
		LPLPIIMLCFI = distance;
		IBPACDAMHPD = distance;
		PDLCMOGHIHM = minDistance;
		IJPEEJCNNAL = transform.GetComponent<CinemachineVirtualCamera>();
		JMJADEICOHD = IJPEEJCNNAL.GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineTransposer;
		FEHMDCIHFEN = IJPEEJCNNAL.GetComponent<CinemachineCameraOffset>();
		JMJADEICOHD.m_AngularDamping = HNODECBLPPI;
		JMJADEICOHD.m_ZDamping = OIDGJLCNMON.z;
		LIDBCHCEKGA = transform.GetComponent<CharacterController>();
		if (CinemachineCameraTarget != null)
		{
			LPDCKPHDMEA = CinemachineCameraTarget.transform.rotation.eulerAngles.x;
			AGFOLEECGLG = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
		}
		HOGDONCIEFL();
	}

	public void PMCPLKKFLPK()
	{
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform;
		CFCKCFOFMMN = transform.localEulerAngles.x;
		if (CFCKCFOFMMN > 90f)
		{
			CFCKCFOFMMN -= 360f;
		}
		else if (CFCKCFOFMMN < -90f)
		{
			CFCKCFOFMMN += 360f;
		}
		MKHAKFEMIOC = transform.localEulerAngles.y;
		base.transform.localEulerAngles = transform.localEulerAngles;
		base.transform.position = transform.position;
		OFMMEMAMPGO = 0f;
		EEINDCGDJGF = 0f;
		if (FEHMDCIHFEN != null)
		{
			FEHMDCIHFEN.m_Offset = Vector3.zero;
		}
		if (LIDBCHCEKGA != null)
		{
			LIDBCHCEKGA.Move(Vector3.one * 0.001f);
		}
	}

	public void KGIIANHENKM(BBODEAOMNAN EKEJDHNFFOO)
	{
		DMINJDGGJFD = EKEJDHNFFOO;
		if (EKEJDHNFFOO != BBODEAOMNAN.Selfie && IJPEEJCNNAL != null)
		{
			IJPEEJCNNAL.Follow = null;
			IJPEEJCNNAL.LookAt = null;
		}
	}

	private void OnEnable()
	{
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE.transform;
		MIIJMCKECBK = transform.localEulerAngles.x;
		if (MIIJMCKECBK > 90f)
		{
			MIIJMCKECBK -= 360f;
		}
		else if (MIIJMCKECBK < -90f)
		{
			MIIJMCKECBK += 360f;
		}
		MBPLMAEEOGH = transform.localEulerAngles.y;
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

	public void IMPHIKGPAIN(LobbyCameraConfig OHOBGIGFMNL)
	{
		if (!(OHOBGIGFMNL == null))
		{
			distance = OHOBGIGFMNL.distance;
			minDistance = OHOBGIGFMNL.minDistance;
			maxDistance = OHOBGIGFMNL.maxDistance;
			pitchMin = OHOBGIGFMNL.pitchMin;
			pitchMax = OHOBGIGFMNL.pitchMax;
			rotationSpeed = OHOBGIGFMNL.rotationSpeed;
			smoothingSpeed = OHOBGIGFMNL.smoothingSpeed;
			collisionBuffer = OHOBGIGFMNL.collisionBuffer;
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

	private void JCPCINOICBD()
	{
		PKHCMOCDJNG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		KLAPDONLKIL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.ACECHEODHCJ();
		if (PKHCMOCDJNG != Vector2.zero || KLAPDONLKIL > 0f)
		{
			GNJFAHLADGA();
		}
		IBPACDAMHPD -= KLAPDONLKIL * 0.01f * EMCBPCBELIF[JLHALNFPMCJ - 1] * KFEIPPGBIEB;
		IBPACDAMHPD = Mathf.Clamp(IBPACDAMHPD, PDLCMOGHIHM, maxDistance);
		KCNMKIBNGJG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IMACDNEBFIL();
		IJPEEJCNNAL.m_Lens.FieldOfView = KCNMKIBNGJG;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.ONIPBNJBMNA(KCNMKIBNGJG);
	}

	private void CDCNPIOELFE()
	{
		Vector3 end = GDLEOKDBOJD.position - CinemachineCameraTarget.transform.forward * IBPACDAMHPD;
		float num = IBPACDAMHPD;
		GANAJJPCPII = false;
		if (Physics.Linecast(GDLEOKDBOJD.position, end, out IJENDJACFMD, collisionMask))
		{
			Debug.DrawLine(GDLEOKDBOJD.position, end, Color.red);
			num = Vector3.Distance(GDLEOKDBOJD.position, IJENDJACFMD.point) - collisionBuffer;
			num = Mathf.Clamp(num, PDLCMOGHIHM, maxDistance);
			GANAJJPCPII = true;
		}
		PDLCMOGHIHM = (GANAJJPCPII ? JBNALGDJHDP : minDistance);
		if (LPLPIIMLCFI > num && GANAJJPCPII)
		{
			LPLPIIMLCFI = num;
		}
		else
		{
			LPLPIIMLCFI = Mathf.Lerp(LPLPIIMLCFI, num, Time.deltaTime * smoothingSpeed);
		}
		float value = HHHLIFNOFDA;
		if (LPLPIIMLCFI < JBNALGDJHDP + FIHOHJHJMBC)
		{
			value = FCLCEBOFPDN - (FCLCEBOFPDN - HHHLIFNOFDA) * (LPLPIIMLCFI - JBNALGDJHDP) / FIHOHJHJMBC;
		}
		LKGENLHAFCK = Mathf.Lerp(LKGENLHAFCK, Mathf.Clamp(value, HHHLIFNOFDA, FCLCEBOFPDN), Time.deltaTime * rotationSpeed);
		if (JMJADEICOHD != null)
		{
			FEHMDCIHFEN.m_Offset = new Vector3(0f, LKGENLHAFCK - KEJLDFAOGLE, 0f);
			JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
		}
		if (LPLPIIMLCFI < ditherDistance && !EJMCCFJCGHP)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false, NKHALCDMPBM: true);
			EJMCCFJCGHP = true;
		}
		else if (LPLPIIMLCFI >= ditherDistance && EJMCCFJCGHP)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true, NKHALCDMPBM: true);
			EJMCCFJCGHP = false;
		}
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

	private void CJABMDFAPKK()
	{
		EGLCNHBPMAK = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.MFKOFCNDPLL();
		int num = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.ACECHEODHCJ();
		KCNMKIBNGJG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.IMACDNEBFIL();
		OFMMEMAMPGO += EGLCNHBPMAK.x;
		EEINDCGDJGF -= EGLCNHBPMAK.y;
		float y = GBAEPEIHKLE(MKHAKFEMIOC + OFMMEMAMPGO, float.MinValue, float.MaxValue);
		float x = GBAEPEIHKLE(CFCKCFOFMMN + EEINDCGDJGF, -90f, 90f);
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(x, y, 0f), Time.deltaTime * 10f);
		IJPEEJCNNAL.m_Lens.FieldOfView = KCNMKIBNGJG;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.ONIPBNJBMNA(KCNMKIBNGJG);
		Vector2 b = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.BIPBCMLLBHP();
		ICHIKBAMOCH = Vector2.Lerp(ICHIKBAMOCH, b, Time.deltaTime * 10f);
		KLAPDONLKIL = Mathf.Lerp(KLAPDONLKIL, num, Time.deltaTime * 10f);
		PALNGIABCAP = transform.right * ICHIKBAMOCH.x + transform.forward * ICHIKBAMOCH.y;
		if (LIDBCHCEKGA != null)
		{
			LIDBCHCEKGA.Move(PALNGIABCAP * moveSpeed * Time.deltaTime + Vector3.up * KLAPDONLKIL * moveSpeed * Time.deltaTime);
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

	public void KIEMJALFEBJ(Transform IEELGIJIDAL)
	{
		GDLEOKDBOJD = IEELGIJIDAL;
		CinemachineCameraTarget = IEELGIJIDAL.gameObject;
		IJPEEJCNNAL.Follow = IEELGIJIDAL;
		IJPEEJCNNAL.LookAt = IEELGIJIDAL;
		KEJLDFAOGLE = GDLEOKDBOJD.localPosition.y;
		HHHLIFNOFDA = KEJLDFAOGLE;
		FCLCEBOFPDN = KEJLDFAOGLE + 0.3f;
	}

	public void OJILHCGJDIG(float MKBOEKHCAHF)
	{
		JMJADEICOHD.m_AngularDamping = MKBOEKHCAHF;
		JMJADEICOHD.m_XDamping = MKBOEKHCAHF;
		JMJADEICOHD.m_YDamping = MKBOEKHCAHF;
		JMJADEICOHD.m_ZDamping = MKBOEKHCAHF;
	}

	public void HOGDONCIEFL()
	{
		IBPACDAMHPD = distance;
		LPLPIIMLCFI = distance - distanceBuffer;
		JMJADEICOHD.m_FollowOffset.z = -1f * LPLPIIMLCFI;
	}

	public void GNJFAHLADGA()
	{
		JMJADEICOHD.m_AngularDamping = HNODECBLPPI;
		JMJADEICOHD.m_XDamping = OIDGJLCNMON.x;
		JMJADEICOHD.m_YDamping = OIDGJLCNMON.y;
		JMJADEICOHD.m_ZDamping = OIDGJLCNMON.z;
	}

	private void LateUpdate()
	{
		switch (DMINJDGGJFD)
		{
		case BBODEAOMNAN.Camera:
			CJABMDFAPKK();
			break;
		case BBODEAOMNAN.Commander:
			PKBCNJCPIEM();
			break;
		case BBODEAOMNAN.Selfie:
			JCPCINOICBD();
			HDODHEOBPPH();
			CDCNPIOELFE();
			break;
		}
	}

	private void OnDisable()
	{
		IBIDFDAFFCL = AGFOLEECGLG;
		KJFKAAGBJKB = LPDCKPHDMEA;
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
}
