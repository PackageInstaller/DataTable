using System;
using Cinemachine;
using CommonFrameWork;
using DarKov.UI;
using GF.DarKov;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public sealed class EKECIPKEBGA : HAJGEHLNKAL
{
	private enum HGMHFLGOKGD
	{
		None,
		FirstBlackIn,
		RevealAndPlay,
		Playing,
		FinalBlackIn,
		FinalBlackOut
	}

	private const float BOCJELACBBO = 0.5f;

	private const float PIJKEDFBNNL = 0.2f;

	private const float ABJOGHMAAGF = 0.5f;

	private const float OHEJDHBEJBL = 5f;

	private const int FDPHLCMIBOM = 1;

	private const string JJNAFGBEBLE = "Character_Unique";

	private const string BJHFGCEABKN = "PlayerOffset";

	private readonly string AJDDFDIOEFO;

	private readonly Vector3? ICMDOLFPJEH;

	private readonly Quaternion? LNILNBKEJOL;

	private HGMHFLGOKGD OJPIEHLKANI;

	private float DAJCDMAMFBD;

	private float OIMPHHBNGFN;

	private float DHEEMCLGPJA;

	private bool OOIIBMLJBNB;

	private bool KMIKIIKAFHD;

	private bool CNDKPKEENBC;

	private DHGFHPBEKHN IOHFJGLOBAF;

	private GameObject ILCEBMFJHEB;

	private PlayableDirector NADDCLNHPDK;

	private UnityEngine.Object CBOPOFLEECP;

	private CinemachineVirtualCameraBase[] FCOBPENLGKA;

	private string GHCPKPJEBFF;

	private Transform GFBOLELOAGC;

	private Transform GKEAMNNPJIE;

	private Vector3 KOOELEMKIJN;

	private Quaternion LOEMNFDDBLP;

	private bool HPCFADMABCG;

	private bool NMNMMFAFGGG;

	private bool CKFLOJFIDLP;

	private LODCustomGroup OGAKDLAMLPP;

	private int EGBEFLLLEIL;

	private bool LDNOONMPOLN;

	protected override float LMGNDLDFLLK => 1.2f + DHEEMCLGPJA + 0.5f + 0.2f + 0.5f + 5f;

	protected override void DFPGILOPPML()
	{
		PIOECGPHLFM();
	}

	private void FGPEKAPHDKN()
	{
		try
		{
			if (CKFLOJFIDLP && GFBOLELOAGC != null)
			{
				GFBOLELOAGC.SetPositionAndRotation(KOOELEMKIJN, LOEMNFDDBLP);
			}
		}
		finally
		{
			if (NMNMMFAFGGG)
			{
				GIHKAGKCKEL?.MNBPAODDDJG?.MCPDFPIEPHO(HPCFADMABCG);
			}
			CKFLOJFIDLP = false;
			NMNMMFAFGGG = false;
			GFBOLELOAGC = null;
			GKEAMNNPJIE = null;
		}
	}

	public EKECIPKEBGA(string IPHKEPIABKB, Vector3 NMKNAJPAIIM)
		: this(IPHKEPIABKB)
	{
		ICMDOLFPJEH = NMKNAJPAIIM;
	}

	private void NIHPMBFBCOH()
	{
		try
		{
			if (LDNOONMPOLN)
			{
				DJEADODEMPN(BIADIIAIDHG: false, EGBEFLLLEIL);
			}
		}
		finally
		{
			LDNOONMPOLN = false;
			OGAKDLAMLPP = null;
		}
	}

	private static void APIOOKDHJAD()
	{
		//Discarded unreachable code: IL_0033
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xC7*/;
	}

	private void AOCAEHHKPMG()
	{
		if (!CKFLOJFIDLP && !(GFBOLELOAGC == null) && !(GKEAMNNPJIE == null))
		{
			KOOELEMKIJN = GFBOLELOAGC.position;
			LOEMNFDDBLP = GFBOLELOAGC.rotation;
			HPCFADMABCG = GIHKAGKCKEL?.MNBPAODDDJG?.KPCHBPOKNFE ?? false;
			GIHKAGKCKEL?.MNBPAODDDJG?.MCPDFPIEPHO(OLNJLCGMCGL: true);
			NMNMMFAFGGG = true;
			GFBOLELOAGC.SetPositionAndRotation(GKEAMNNPJIE.position, GKEAMNNPJIE.rotation);
			CKFLOJFIDLP = true;
		}
	}

	protected override void MPGFDBCMBLJ()
	{
		ICGIBJMKKJL.JDBICMFCDPD("[TimelinePerform] Perform event timed out, forcing cleanup. path=" + AJDDFDIOEFO);
		PIOECGPHLFM();
	}

	private bool KACBAICMHFI()
	{
		if (OGAKDLAMLPP == null)
		{
			return true;
		}
		if (!LDNOONMPOLN)
		{
			if (!OGAKDLAMLPP.KDMBKIDEFDC(0))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[TimelinePerform] Player model has no LOD 0. path=" + AJDDFDIOEFO);
				OGAKDLAMLPP = null;
				return true;
			}
			EGBEFLLLEIL = OGAKDLAMLPP.FMCPIGLPNFB();
			LDNOONMPOLN = true;
			DJEADODEMPN(BIADIIAIDHG: true, 0);
			OGAKDLAMLPP.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
		}
		if (!OGAKDLAMLPP.OLGJJLAAFOE())
		{
			return false;
		}
		GIHKAGKCKEL?.NKGLAKNLJJM?.DIMLPEDMIBI?.OGAJPHOPEJG();
		return true;
	}

	private void EOBKHOPJJMN()
	{
		if (OJPIEHLKANI != HGMHFLGOKGD.FinalBlackIn && OJPIEHLKANI != HGMHFLGOKGD.FinalBlackOut)
		{
			OJPIEHLKANI = HGMHFLGOKGD.FinalBlackIn;
			DAJCDMAMFBD = 0.7f;
			FBGJNCPPHDF(0.5f);
		}
	}

	private bool LNCEMDCHACF(out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrWhiteSpace(AJDDFDIOEFO))
		{
			PGJKIKKCAPJ = "prefab path is empty";
			return false;
		}
		if (Singleton<KOOODOBOGBA>.Instance == null)
		{
			PGJKIKKCAPJ = "UISystem is unavailable";
			return false;
		}
		GameObject gameObject = ((DarKovGameRoot.Ins != null) ? DarKovGameRoot.Ins.OtherRoot : null);
		if (gameObject == null)
		{
			PGJKIKKCAPJ = "DarKov OtherRoot is unavailable";
			return false;
		}
		KLEJAKJNEKA kLEJAKJNEKA = GIHKAGKCKEL?.NKGLAKNLJJM?.DIMLPEDMIBI;
		if (kLEJAKJNEKA == null || !kLEJAKJNEKA.MPLBMOBPADA(out var BPNAMLNEDMJ) || BPNAMLNEDMJ == null)
		{
			PGJKIKKCAPJ = "Perform owner view is unavailable";
			return false;
		}
		Animator componentInChildren = BPNAMLNEDMJ.GetComponentInChildren<Animator>(includeInactive: true);
		if (componentInChildren == null)
		{
			PGJKIKKCAPJ = "Perform owner model has no Animator";
			return false;
		}
		GameObject gameObject2 = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(AJDDFDIOEFO);
		if (gameObject2 == null)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(AJDDFDIOEFO);
			PGJKIKKCAPJ = "failed to load Timeline prefab";
			return false;
		}
		GHCPKPJEBFF = AJDDFDIOEFO;
		ILCEBMFJHEB = UnityEngine.Object.Instantiate(gameObject2, gameObject.transform, worldPositionStays: false);
		if (ILCEBMFJHEB == null)
		{
			PGJKIKKCAPJ = "failed to instantiate Timeline prefab";
			return false;
		}
		GFBOLELOAGC = kLEJAKJNEKA.FMFKPIGFEJD;
		OGAKDLAMLPP = BPNAMLNEDMJ.GetComponent<LODCustomGroup>();
		GKEAMNNPJIE = ILCEBMFJHEB.transform.Find("PlayerOffset");
		if (GKEAMNNPJIE == null)
		{
			PGJKIKKCAPJ = "Timeline prefab has no child named PlayerOffset";
			return false;
		}
		if (ICMDOLFPJEH.HasValue && LNILNBKEJOL.HasValue)
		{
			ILCEBMFJHEB.transform.SetPositionAndRotation(ICMDOLFPJEH.Value, LNILNBKEJOL.Value);
		}
		else if (ICMDOLFPJEH.HasValue)
		{
			ILCEBMFJHEB.transform.position = ICMDOLFPJEH.Value;
		}
		ILCEBMFJHEB.SetActive(value: false);
		BHEMKCKDAJH();
		NADDCLNHPDK = ILCEBMFJHEB.GetComponent<PlayableDirector>();
		if (NADDCLNHPDK == null)
		{
			PGJKIKKCAPJ = "Timeline prefab root has no PlayableDirector";
			return false;
		}
		NADDCLNHPDK.Stop();
		NADDCLNHPDK.playOnAwake = false;
		NADDCLNHPDK.extrapolationMode = DirectorWrapMode.Hold;
		NADDCLNHPDK.time = 0.0;
		if (NADDCLNHPDK.playableAsset == null)
		{
			PGJKIKKCAPJ = "PlayableDirector has no playable asset";
			return false;
		}
		foreach (PlayableBinding output in NADDCLNHPDK.playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack && string.Equals(output.sourceObject.name, "Character_Unique", StringComparison.Ordinal))
			{
				CBOPOFLEECP = output.sourceObject;
				break;
			}
		}
		if (CBOPOFLEECP == null)
		{
			PGJKIKKCAPJ = "Timeline has no AnimationTrack named Character_Unique";
			return false;
		}
		NADDCLNHPDK.SetGenericBinding(CBOPOFLEECP, componentInChildren);
		NADDCLNHPDK.RebuildGraph();
		double duration = NADDCLNHPDK.duration;
		if (double.IsNaN(duration) || double.IsInfinity(duration) || duration < 0.0 || duration > 3.4028234663852886E+38)
		{
			PGJKIKKCAPJ = $"Timeline duration is invalid: {duration}";
			return false;
		}
		DHEEMCLGPJA = (float)duration;
		NADDCLNHPDK.stopped += NILLOPJOMCI;
		return true;
	}

	private bool APGLEIEJDFA()
	{
		if (!OOIIBMLJBNB)
		{
			if (NADDCLNHPDK != null)
			{
				return NADDCLNHPDK.time >= (double)(DHEEMCLGPJA - 0.5f - 0.2f);
			}
			return false;
		}
		return true;
	}

	public EKECIPKEBGA(string IPHKEPIABKB, Vector3 NMKNAJPAIIM, Quaternion PCBCGFPMMGI)
		: this(IPHKEPIABKB)
	{
		ICMDOLFPJEH = NMKNAJPAIIM;
		LNILNBKEJOL = PCBCGFPMMGI;
	}

	private void IFINGIONKBO(string MOCNOCHBIGD)
	{
		ICGIBJMKKJL.HCACLDKOOCC("[TimelinePerform] " + MOCNOCHBIGD + ". path=" + AJDDFDIOEFO);
		PIOECGPHLFM();
		HJHNNCMCBGH();
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		switch (OJPIEHLKANI)
		{
		case HGMHFLGOKGD.FirstBlackIn:
			DAJCDMAMFBD -= PHLIBECGKMO;
			if (DAJCDMAMFBD <= 0f)
			{
				if (KACBAICMHFI())
				{
					DCAENCMCPAE();
				}
				else if (DAJCDMAMFBD <= -5f)
				{
					IFINGIONKBO("timed out loading player LOD 0 mesh");
				}
			}
			break;
		case HGMHFLGOKGD.RevealAndPlay:
			DAJCDMAMFBD -= PHLIBECGKMO;
			PJNPPLDAJHH(PHLIBECGKMO);
			if (DAJCDMAMFBD <= 0f)
			{
				if (APGLEIEJDFA())
				{
					EOBKHOPJJMN();
				}
				else
				{
					OJPIEHLKANI = HGMHFLGOKGD.Playing;
				}
			}
			break;
		case HGMHFLGOKGD.Playing:
			PJNPPLDAJHH(PHLIBECGKMO);
			if (APGLEIEJDFA() || OIMPHHBNGFN >= DHEEMCLGPJA + 5f)
			{
				if (!APGLEIEJDFA())
				{
					ICGIBJMKKJL.JDBICMFCDPD("[TimelinePerform] Timeline exceeded its duration without stopping, forcing cleanup. path=" + AJDDFDIOEFO);
				}
				EOBKHOPJJMN();
			}
			break;
		case HGMHFLGOKGD.FinalBlackIn:
			DAJCDMAMFBD -= PHLIBECGKMO;
			if (DAJCDMAMFBD <= 0f)
			{
				OALBMINFJFJ();
			}
			break;
		case HGMHFLGOKGD.FinalBlackOut:
			DAJCDMAMFBD -= PHLIBECGKMO;
			if (DAJCDMAMFBD <= 0f)
			{
				HJHNNCMCBGH();
			}
			break;
		}
	}

	protected override void ODEJAAHFHKE()
	{
		try
		{
			if (!LNCEMDCHACF(out var PGJKIKKCAPJ))
			{
				IFINGIONKBO(PGJKIKKCAPJ);
				return;
			}
		}
		catch (Exception arg)
		{
			IFINGIONKBO($"initialization threw an exception: {arg}");
			return;
		}
		IOHFJGLOBAF = DMAIBPDOCDD.FGBACJJCFIB;
		IOHFJGLOBAF?.COIPBFIJLHF(this);
		DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.Cinematic);
		OJPIEHLKANI = HGMHFLGOKGD.FirstBlackIn;
		DAJCDMAMFBD = 0.7f;
		FBGJNCPPHDF(0.5f);
	}

	private void DCAENCMCPAE()
	{
		try
		{
			OJPIEHLKANI = HGMHFLGOKGD.RevealAndPlay;
			DAJCDMAMFBD = 0.5f;
			OIMPHHBNGFN = 0f;
			OOIIBMLJBNB = false;
			ILCEBMFJHEB.SetActive(value: true);
			AOCAEHHKPMG();
			NADDCLNHPDK.time = 0.0;
			NADDCLNHPDK.Evaluate();
			NADDCLNHPDK.Play();
			APIOOKDHJAD();
			if (DHEEMCLGPJA <= 1.2f)
			{
				OJPIEHLKANI = HGMHFLGOKGD.FinalBlackIn;
				DAJCDMAMFBD = DHEEMCLGPJA + 0.2f;
			}
			else
			{
				HPKDOJHDLHP(0.5f);
			}
		}
		catch (Exception arg)
		{
			IFINGIONKBO($"failed to start Timeline: {arg}");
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
			DarKovCursor.DPFEIGDGFFM(this);
		}
		else
		{
			DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.Cinematic);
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
			if (!OOIIBMLJBNB)
			{
				NADDCLNHPDK.Resume();
			}
		}
	}

	private void PIOECGPHLFM()
	{
		if (CNDKPKEENBC)
		{
			return;
		}
		CNDKPKEENBC = true;
		try
		{
			PlayableDirector nADDCLNHPDK = NADDCLNHPDK;
			NADDCLNHPDK = null;
			if (!(nADDCLNHPDK != null))
			{
				return;
			}
			nADDCLNHPDK.stopped -= NILLOPJOMCI;
			try
			{
				if (CBOPOFLEECP != null)
				{
					nADDCLNHPDK.ClearGenericBinding(CBOPOFLEECP);
				}
			}
			finally
			{
				nADDCLNHPDK.Stop();
			}
		}
		finally
		{
			try
			{
				IOHFJGLOBAF?.EHALHBPKGIN(this);
			}
			finally
			{
				DarKovCursor.DPFEIGDGFFM(this);
			}
			IOHFJGLOBAF = null;
			CBOPOFLEECP = null;
			try
			{
				try
				{
					NIHPMBFBCOH();
				}
				finally
				{
					FGPEKAPHDKN();
				}
			}
			finally
			{
				try
				{
					GameObject iLCEBMFJHEB = ILCEBMFJHEB;
					ILCEBMFJHEB = null;
					if (iLCEBMFJHEB != null)
					{
						try
						{
							bool activeInHierarchy = iLCEBMFJHEB.activeInHierarchy;
							iLCEBMFJHEB.SetActive(value: false);
							if (activeInHierarchy)
							{
								APIOOKDHJAD();
							}
						}
						finally
						{
							UnityEngine.Object.Destroy(iLCEBMFJHEB);
						}
					}
				}
				finally
				{
					FCOBPENLGKA = null;
					string gHCPKPJEBFF = GHCPKPJEBFF;
					GHCPKPJEBFF = string.Empty;
					if (!string.IsNullOrEmpty(gHCPKPJEBFF))
					{
						PBBDCHLHEGL.DEAGFOOGAHP(gHCPKPJEBFF);
					}
				}
			}
		}
	}

	private void BHEMKCKDAJH()
	{
		FCOBPENLGKA = ILCEBMFJHEB.GetComponentsInChildren<CinemachineVirtualCameraBase>(includeInactive: true);
		if (FCOBPENLGKA.Length == 0)
		{
			return;
		}
		int num = 0;
		CinemachineCore instance = CinemachineCore.Instance;
		int virtualCameraCount = instance.VirtualCameraCount;
		for (int i = 0; i < virtualCameraCount; i++)
		{
			CinemachineVirtualCameraBase virtualCamera = instance.GetVirtualCamera(i);
			if (virtualCamera != null && virtualCamera.Priority > num)
			{
				num = virtualCamera.Priority;
			}
		}
		int num2 = int.MaxValue;
		for (int j = 0; j < FCOBPENLGKA.Length; j++)
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase = FCOBPENLGKA[j];
			if (cinemachineVirtualCameraBase != null && cinemachineVirtualCameraBase.Priority < num2)
			{
				num2 = cinemachineVirtualCameraBase.Priority;
			}
		}
		int num3 = num + 1 - num2;
		if (num3 <= 0)
		{
			return;
		}
		for (int k = 0; k < FCOBPENLGKA.Length; k++)
		{
			CinemachineVirtualCameraBase cinemachineVirtualCameraBase2 = FCOBPENLGKA[k];
			if (cinemachineVirtualCameraBase2 != null)
			{
				cinemachineVirtualCameraBase2.Priority += num3;
			}
		}
	}

	private void NILLOPJOMCI(PlayableDirector DGHDEHALJAN)
	{
		if (DGHDEHALJAN == NADDCLNHPDK)
		{
			OOIIBMLJBNB = true;
		}
	}

	private void PJNPPLDAJHH(float PHLIBECGKMO)
	{
		OIMPHHBNGFN += PHLIBECGKMO;
	}

	private void DJEADODEMPN(bool BIADIIAIDHG, int CLNHKOKMOEG = -1)
	{
		if (!(OGAKDLAMLPP == null))
		{
			OGAKDLAMLPP.GGGBADMCHAC(BIADIIAIDHG);
			if (CLNHKOKMOEG >= 0)
			{
				OGAKDLAMLPP.FCPBGGKCBJF(CLNHKOKMOEG, EEHMCOEDBDI: false, COCPLDFPOOD: true);
			}
		}
	}

	private void OALBMINFJFJ()
	{
		PIOECGPHLFM();
		OJPIEHLKANI = HGMHFLGOKGD.FinalBlackOut;
		DAJCDMAMFBD = 0.5f;
		HPKDOJHDLHP(0.5f);
	}

	public EKECIPKEBGA(string IPHKEPIABKB)
	{
		AJDDFDIOEFO = IPHKEPIABKB;
	}
}
