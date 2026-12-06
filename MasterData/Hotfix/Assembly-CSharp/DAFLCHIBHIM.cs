using GF.DarKov;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.Playables;

public class DAFLCHIBHIM : HAJGEHLNKAL
{
	private enum KDFLHHPDNDH
	{
		None,
		BlackIn,
		BlackKeep,
		PlayTimeline,
		BlackInAgain,
		BlackKeepAgain,
		BlackOut
	}

	private const float BOCJELACBBO = 0.5f;

	private const float ABJOGHMAAGF = 0.5f;

	private const float PIJKEDFBNNL = 2f;

	private const float FJMEBCJEHGB = 5f;

	private const float AINCBEMDCOC = 3f;

	private const float PDKMCEEOBNB = 5f;

	private const string PFAJOFHNCAM = "Assets/ConfigPrefab/DarKov/InteractObject/ES_elevator_02/ES_elevator_camera_TL.prefab";

	private readonly CPBDOLJNLND LOCOPFKAMLB;

	private GameObject NNFPONAMNMK;

	private PlayableDirector NADDCLNHPDK;

	private float DHGIMPJKPFH = 3f;

	private bool NJILGGCGBOP;

	private bool KMIKIIKAFHD;

	private float OIMPHHBNGFN;

	private KDFLHHPDNDH OJPIEHLKANI;

	private float DAJCDMAMFBD;

	private Vector3 MNMONHALFDI;

	private Vector3 OPLDGHJFHJA;

	private bool COEDPEKFOEE;

	private bool NAJCLBKABOE;

	private DHGFHPBEKHN IOHFJGLOBAF;

	private readonly GHIJMPGMFLP NLDBJBHGBKC = new GHIJMPGMFLP();

	protected override float LMGNDLDFLLK => 7.5f + DHGIMPJKPFH + 0.5f + 2f + 5f + 0.5f + 5f;

	private void EEAEAAOAHBA()
	{
		OJPIEHLKANI = KDFLHHPDNDH.BlackKeep;
		DAJCDMAMFBD = 2f;
		COEDPEKFOEE = true;
		GIHKAGKCKEL.COAJIAIFHLN.EDIEEOPCNLN(LOCOPFKAMLB.LPNFECJHPAN, IDPCGPNFNAE.Client);
		Vector3 vector = Quaternion.Euler(LOCOPFKAMLB.DPGGJNAAJJO) * Vector3.forward;
		GIHKAGKCKEL.OONPPDDLLNL?.LAJJFAHLDBI(vector, BEDJEKGHIAN.MoveHeading);
		GIHKAGKCKEL.OONPPDDLLNL?.DFLKFLJECPK(vector);
		GIHKAGKCKEL.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
		NNFPONAMNMK = DMAIBPDOCDD.JPOHKHIBACO.HNGMIPAOACC("Assets/ConfigPrefab/DarKov/InteractObject/ES_elevator_02/ES_elevator_camera_TL.prefab", DarKovGameRoot.Ins.OtherRoot.transform);
		if (NNFPONAMNMK == null)
		{
			return;
		}
		NNFPONAMNMK.SetActive(value: false);
		NNFPONAMNMK.transform.position = LOCOPFKAMLB.PFNMMNOCEDL;
		NNFPONAMNMK.transform.rotation = Quaternion.Euler(LOCOPFKAMLB.NMPNMHNLPGE);
		NADDCLNHPDK = NNFPONAMNMK.GetComponent<PlayableDirector>();
		if (!(NADDCLNHPDK == null))
		{
			NADDCLNHPDK.Stop();
			NADDCLNHPDK.playOnAwake = false;
			NADDCLNHPDK.extrapolationMode = DirectorWrapMode.None;
			NADDCLNHPDK.time = 0.0;
			double duration = NADDCLNHPDK.duration;
			if (!double.IsNaN(duration) && !double.IsInfinity(duration) && duration > 0.0 && duration < 3.4028234663852886E+38)
			{
				DHGIMPJKPFH = (float)duration + 5f;
			}
			NADDCLNHPDK.stopped += NILLOPJOMCI;
		}
	}

	protected override void LAOGMPLPLEC(bool LFPOKKAEMHH)
	{
		if (NADDCLNHPDK == null)
		{
			return;
		}
		if (LFPOKKAEMHH)
		{
			KMIKIIKAFHD = NADDCLNHPDK.state == PlayState.Playing;
			if (KMIKIIKAFHD)
			{
				NADDCLNHPDK.Pause();
			}
		}
		else if (KMIKIIKAFHD)
		{
			KMIKIIKAFHD = false;
			if (!NJILGGCGBOP)
			{
				NADDCLNHPDK.Resume();
			}
		}
	}

	private void PLADAGGHCJH()
	{
		if (!NAJCLBKABOE && GIHKAGKCKEL != null)
		{
			Vector3 hIBJHKBGELE = LOCOPFKAMLB.GPHDCFACILF;
			if (EMKDCEAOPID.FMGGODHBDBA(hIBJHKBGELE, out var DPPELIBFEDH))
			{
				hIBJHKBGELE = DPPELIBFEDH;
			}
			GIHKAGKCKEL.COAJIAIFHLN.EDIEEOPCNLN(hIBJHKBGELE, IDPCGPNFNAE.Client);
			NAJCLBKABOE = true;
			Vector3 vector = Quaternion.Euler(LOCOPFKAMLB.OGAKLFKBAFA) * Vector3.forward;
			GIHKAGKCKEL.OONPPDDLLNL?.LAJJFAHLDBI(vector, BEDJEKGHIAN.MoveHeading);
			GIHKAGKCKEL.OONPPDDLLNL?.DFLKFLJECPK(vector);
			GIHKAGKCKEL.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
			DMAIBPDOCDD.GOCAFCKIFMO?.EGLEBKIEJDO();
		}
	}

	private static void APIOOKDHJAD()
	{
		//Discarded unreachable code: IL_0033
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xC7*/;
	}

	public DAFLCHIBHIM(CPBDOLJNLND BLBAOLKJKLI)
	{
		LOCOPFKAMLB = BLBAOLKJKLI;
	}

	private void PELEPGBEDFJ()
	{
		OJPIEHLKANI = KDFLHHPDNDH.PlayTimeline;
		OIMPHHBNGFN = 0f;
		NJILGGCGBOP = false;
		if (NNFPONAMNMK != null)
		{
			NNFPONAMNMK.SetActive(value: true);
		}
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.time = 0.0;
			NADDCLNHPDK.Evaluate();
			NADDCLNHPDK.Play();
			APIOOKDHJAD();
		}
		NLDBJBHGBKC.DKFGGMGIDHM(LOCOPFKAMLB.GPHDCFACILF);
		HPKDOJHDLHP(0.5f);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		DAJCDMAMFBD -= PHLIBECGKMO;
		switch (OJPIEHLKANI)
		{
		case KDFLHHPDNDH.BlackIn:
			if (DAJCDMAMFBD <= 0f)
			{
				EEAEAAOAHBA();
			}
			break;
		case KDFLHHPDNDH.BlackKeep:
			if (DAJCDMAMFBD <= 0f && IIBGKJICOFJ(LOCOPFKAMLB.LPNFECJHPAN))
			{
				PELEPGBEDFJ();
			}
			break;
		case KDFLHHPDNDH.PlayTimeline:
			OIMPHHBNGFN += PHLIBECGKMO;
			if (NJILGGCGBOP || OIMPHHBNGFN >= DHGIMPJKPFH)
			{
				OJPIEHLKANI = KDFLHHPDNDH.BlackInAgain;
				DAJCDMAMFBD = 0.5f;
				FBGJNCPPHDF(0.5f);
			}
			break;
		case KDFLHHPDNDH.BlackInAgain:
			if (DAJCDMAMFBD <= 0f)
			{
				OJPIEHLKANI = KDFLHHPDNDH.BlackKeepAgain;
				DAJCDMAMFBD = 2f;
				EHALHBPKGIN();
				MAKBLIBPAKJ();
				PLADAGGHCJH();
			}
			break;
		case KDFLHHPDNDH.BlackKeepAgain:
			if (DAJCDMAMFBD <= 0f && IIBGKJICOFJ(LOCOPFKAMLB.GPHDCFACILF))
			{
				OJPIEHLKANI = KDFLHHPDNDH.BlackOut;
				DAJCDMAMFBD = 0.5f;
				NLDBJBHGBKC.OEAKDHDOBMI();
				HPKDOJHDLHP(0.5f);
			}
			break;
		case KDFLHHPDNDH.BlackOut:
			if (DAJCDMAMFBD <= 0f)
			{
				HJHNNCMCBGH();
			}
			break;
		}
	}

	private void NILLOPJOMCI(PlayableDirector DGHDEHALJAN)
	{
		if (DGHDEHALJAN == NADDCLNHPDK)
		{
			NJILGGCGBOP = true;
		}
	}

	protected override void ODEJAAHFHKE()
	{
		MNMONHALFDI = GIHKAGKCKEL.FGFGFDDKLPC;
		OPLDGHJFHJA = GIHKAGKCKEL.KEDKDBNFCJF;
		IOHFJGLOBAF = DMAIBPDOCDD.FGBACJJCFIB;
		IOHFJGLOBAF?.COIPBFIJLHF(this);
		OJPIEHLKANI = KDFLHHPDNDH.BlackIn;
		DAJCDMAMFBD = 0.5f;
		NLDBJBHGBKC.DKFGGMGIDHM(LOCOPFKAMLB.LPNFECJHPAN);
		FBGJNCPPHDF(0.5f);
	}

	private void MAKBLIBPAKJ()
	{
		try
		{
			PlayableDirector nADDCLNHPDK = NADDCLNHPDK;
			NADDCLNHPDK = null;
			if (nADDCLNHPDK != null)
			{
				nADDCLNHPDK.stopped -= NILLOPJOMCI;
				nADDCLNHPDK.Stop();
			}
		}
		finally
		{
			GameObject nNFPONAMNMK = NNFPONAMNMK;
			NNFPONAMNMK = null;
			if (nNFPONAMNMK != null)
			{
				nNFPONAMNMK.SetActive(value: false);
				DMAIBPDOCDD.JPOHKHIBACO.HDELDOOIKHG(nNFPONAMNMK, "Assets/ConfigPrefab/DarKov/InteractObject/ES_elevator_02/ES_elevator_camera_TL.prefab");
			}
		}
	}

	protected override void DFPGILOPPML()
	{
		EHALHBPKGIN();
		NLDBJBHGBKC.OEAKDHDOBMI();
		try
		{
			MAKBLIBPAKJ();
		}
		finally
		{
			if (COEDPEKFOEE && GIHKAGKCKEL != null)
			{
				GIHKAGKCKEL.COAJIAIFHLN.EDIEEOPCNLN(fixV3.EPKDOJLJKKD(MNMONHALFDI.NMDAOPHMADH(), IPDOOONLBFL.HHFMPOOCNNB), IDPCGPNFNAE.Client);
				GIHKAGKCKEL.OONPPDDLLNL?.LAJJFAHLDBI(OPLDGHJFHJA, BEDJEKGHIAN.MoveHeading);
				GIHKAGKCKEL.OONPPDDLLNL?.DFLKFLJECPK(OPLDGHJFHJA);
				GIHKAGKCKEL.DIMLPEDMIBI?.BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
				DMAIBPDOCDD.GOCAFCKIFMO?.EGLEBKIEJDO();
			}
		}
	}

	private bool IIBGKJICOFJ(Vector3 PLBJLNMMDCI)
	{
		BCJCHKGBMGH bCJCHKGBMGH = DMAIBPDOCDD.AHNKOAKJDGL?.CCGGEBOOMEB;
		if (bCJCHKGBMGH == null || bCJCHKGBMGH.MEOBLCMHHAA(PLBJLNMMDCI))
		{
			return true;
		}
		if (DAJCDMAMFBD > -5f)
		{
			return false;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming);
		return true;
	}

	private void EHALHBPKGIN()
	{
		DHGFHPBEKHN iOHFJGLOBAF = IOHFJGLOBAF;
		IOHFJGLOBAF = null;
		iOHFJGLOBAF?.EHALHBPKGIN(this);
	}

	protected override void MPGFDBCMBLJ()
	{
		EHALHBPKGIN();
		NLDBJBHGBKC.OEAKDHDOBMI();
		try
		{
			MAKBLIBPAKJ();
		}
		finally
		{
			PLADAGGHCJH();
		}
	}
}
