using System.Runtime.CompilerServices;
using Cinemachine;
using InputSystem;
using UnityEngine;

public class DuckJoySick : JoystickBase, PKEKNABJENM
{
	private const float DJKPIMJKDOG = 0.2f;

	public float moveFastSpeed = 4f;

	public float moveSlowSpeed = 6f;

	private float AKCLENMNPLF = 4f;

	[CompilerGenerated]
	private bool OFMCGKJLHJF__BackingField = true;

	private OHIMIDAKCFI[] OFFIIEPHGHO;

	private float PNPOPJCBODK = Mathf.Sqrt(2f);

	private int FBOBEOBBBLN;

	private int BMDHHNGPNDG;

	private int EHAKAFDEDJD;

	private int IJHJCMHDGBE;

	private Vector2 BLJCPPEAHFH;

	private Vector2 AIIFGHIGFBB;

	private bool GGPCNLGBNII;

	private PEBFFCKKHDF EADMCMDHCOH;

	private CharacterController GNMGPDNMHGN;

	private Animator JODIKCJCEIP;

	private const int EKODAPAPFFI = 45;

	public bool JEKKLONAJKK
	{
		[CompilerGenerated]
		get
		{
			return OFMCGKJLHJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OFMCGKJLHJF__BackingField = value;
		}
	}

	public Vector2 NLNIOFKGBOH
	{
		get
		{
			if (!JEKKLONAJKK)
			{
				return Vector2.zero;
			}
			return AIIFGHIGFBB;
		}
	}

	public void JHPBPHNNDNB(bool NMBFAHLNFFF)
	{
		JEKKLONAJKK = NMBFAHLNFFF;
		OHIMIDAKCFI[] oFFIIEPHGHO = OFFIIEPHGHO;
		for (int i = 0; i < oFFIIEPHGHO.Length; i++)
		{
			oFFIIEPHGHO[i].JEKKLONAJKK = NMBFAHLNFFF;
		}
	}

	private void OONGFIAAHGK(Vector2 NECKPKCEBJM)
	{
		Vector3 vector = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
		float y = (Vector3.SignedAngle(Vector3.forward, Quaternion.Euler(0f, 45f, 0f) * vector, Vector3.up) + 360f) % 360f;
		_ = Quaternion.Euler(0f, y, 0f) * Vector3.forward;
		JODIKCJCEIP.SetBool("DzRunSwitch", value: false);
	}

	private void PJAGEKMKLFI()
	{
		if (IJHJCMHDGBE == 1)
		{
			IJHJCMHDGBE = 0;
		}
	}

	public void BGEOHDGJPOC()
	{
		OHIMIDAKCFI[] oFFIIEPHGHO = OFFIIEPHGHO;
		foreach (OHIMIDAKCFI mGECHKNIMJO in oFFIIEPHGHO)
		{
			EADMCMDHCOH.HEEJBBBGNNC(mGECHKNIMJO);
		}
	}

	private void Start()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
		OnValueChanged.AddListener(NCPKOFJLNGH);
		OnPointerUp.AddListener(OONGFIAAHGK);
		OnPointerDown.AddListener(NCPKOFJLNGH);
	}

	private void CJLGLGKCICJ()
	{
		Vector2 vector = BLJCPPEAHFH - AIIFGHIGFBB;
		if (vector.sqrMagnitude < 1E-06f)
		{
			AIIFGHIGFBB = BLJCPPEAHFH;
			return;
		}
		vector.x = Mathf.Clamp(vector.x, -0.2f, 0.2f);
		vector.y = Mathf.Clamp(vector.y, -0.2f, 0.2f);
		AIIFGHIGFBB += vector;
	}

	private void IDLMGMIAKJP()
	{
		if (EHAKAFDEDJD == 0)
		{
			EHAKAFDEDJD = -1;
		}
	}

	private void DOOABEABNIE()
	{
		if (EHAKAFDEDJD == 0)
		{
			EHAKAFDEDJD = 1;
		}
	}

	private void CPNGHMDJHKJ()
	{
		if (EHAKAFDEDJD == -1)
		{
			EHAKAFDEDJD = 0;
		}
	}

	private void KEDKDBNFCJF()
	{
		if (IJHJCMHDGBE == 0)
		{
			IJHJCMHDGBE = 1;
		}
	}

	private void DNHLMFOACCO()
	{
		if (IJHJCMHDGBE == -1)
		{
			IJHJCMHDGBE = 0;
		}
	}

	private void OnApplicationFocus(bool BKMCNEJCHLL)
	{
		if (!BKMCNEJCHLL)
		{
			FBOBEOBBBLN = 0;
			BMDHHNGPNDG = 0;
			EHAKAFDEDJD = 0;
			IJHJCMHDGBE = 0;
			BLJCPPEAHFH = Vector2.zero;
			AIIFGHIGFBB = Vector2.zero;
		}
	}

	private void NCPKOFJLNGH(Vector2 NECKPKCEBJM)
	{
		Vector3 vector = new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.y);
		float y = (Vector3.SignedAngle(Vector3.forward, Quaternion.Euler(0f, 45f, 0f) * vector, Vector3.up) + 360f) % 360f;
		Vector3 forward = Quaternion.Euler(0f, y, 0f) * Vector3.forward;
		transform.forward = forward;
		JODIKCJCEIP.SetBool("DzRunSwitch", value: true);
		JODIKCJCEIP.SetFloat("MoveSpeed", AKCLENMNPLF);
	}

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.LeftControl))
		{
			AKCLENMNPLF = (Mathf.Approximately(AKCLENMNPLF, moveFastSpeed) ? moveSlowSpeed : moveFastSpeed);
		}
		EADMCMDHCOH.GHPCAEGMIMN();
		EADMCMDHCOH.IFEOEGOLKAI(Time.deltaTime);
		if (FBOBEOBBBLN != EHAKAFDEDJD || BMDHHNGPNDG != IJHJCMHDGBE)
		{
			FBOBEOBBBLN = EHAKAFDEDJD;
			BMDHHNGPNDG = IJHJCMHDGBE;
			if (EHAKAFDEDJD != 0 && IJHJCMHDGBE != 0)
			{
				BLJCPPEAHFH.x = (float)EHAKAFDEDJD * PNPOPJCBODK;
				BLJCPPEAHFH.y = (float)IJHJCMHDGBE * PNPOPJCBODK;
			}
			else
			{
				BLJCPPEAHFH.x = EHAKAFDEDJD;
				BLJCPPEAHFH.y = IJHJCMHDGBE;
			}
			if (BLJCPPEAHFH == Vector2.zero)
			{
				AIIFGHIGFBB = BLJCPPEAHFH;
				OnPointerUp.Invoke(Vector2.zero);
			}
		}
		if (AIIFGHIGFBB != BLJCPPEAHFH)
		{
			CJLGLGKCICJ();
			OnValueChanged.Invoke(NLNIOFKGBOH);
		}
	}

	private void KOEODCJFJFN()
	{
		if (IJHJCMHDGBE == 0)
		{
			IJHJCMHDGBE = -1;
		}
	}

	public void LPGHBBNLIFA()
	{
		GNMGPDNMHGN = GetComponent<CharacterController>();
		if (Camera.main != null)
		{
			Camera.main.transform.PLEEIGGKEIJ<CinemachineBrain>();
		}
		JODIKCJCEIP = GetComponentInChildren<Animator>();
		JODIKCJCEIP.ApplyBuiltinRootMotion();
		JODIKCJCEIP.SetBool("DzRunSwitch", value: false);
		GGPCNLGBNII = true;
		OFFIIEPHGHO = new OHIMIDAKCFI[8];
		OFFIIEPHGHO[0] = new EFADKMHCNLN(MHFMELJNKHH.MoveForward, HCBCJBILGHI.Hold, KEDKDBNFCJF);
		OFFIIEPHGHO[1] = new EFADKMHCNLN(MHFMELJNKHH.MoveForward, HCBCJBILGHI.Up, PJAGEKMKLFI);
		OFFIIEPHGHO[2] = new EFADKMHCNLN(MHFMELJNKHH.MoveBack, HCBCJBILGHI.Hold, KOEODCJFJFN);
		OFFIIEPHGHO[3] = new EFADKMHCNLN(MHFMELJNKHH.MoveBack, HCBCJBILGHI.Up, DNHLMFOACCO);
		OFFIIEPHGHO[4] = new EFADKMHCNLN(MHFMELJNKHH.MoveLeft, HCBCJBILGHI.Hold, IDLMGMIAKJP);
		OFFIIEPHGHO[5] = new EFADKMHCNLN(MHFMELJNKHH.MoveLeft, HCBCJBILGHI.Up, CPNGHMDJHKJ);
		OFFIIEPHGHO[6] = new EFADKMHCNLN(MHFMELJNKHH.MoveRight, HCBCJBILGHI.Hold, DOOABEABNIE);
		OFFIIEPHGHO[7] = new EFADKMHCNLN(MHFMELJNKHH.MoveRight, HCBCJBILGHI.Up, ANFIODAKOIF);
		EADMCMDHCOH = new PEBFFCKKHDF();
		string lOFOELMBDBM = LODNKCGLIPG.MHFBCLFGHEA();
		EADMCMDHCOH.FILELEMODPE<KeyConverter_PC>(lOFOELMBDBM);
		OHIMIDAKCFI[] oFFIIEPHGHO = OFFIIEPHGHO;
		foreach (OHIMIDAKCFI mGECHKNIMJO in oFFIIEPHGHO)
		{
			EADMCMDHCOH.LFNNAENJADC(mGECHKNIMJO);
		}
	}

	private void ANFIODAKOIF()
	{
		if (EHAKAFDEDJD == 1)
		{
			EHAKAFDEDJD = 0;
		}
	}
}
