using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;

public sealed class KOOFPOAHCEA : IEKAEPOJJHO
{
	private readonly MLGCBFDMNPA PEIMNEINELE;

	private readonly NKHLABCOKNA LBELKHPAMLP;

	private readonly FOLIEOFGDCF GIMBHKHPKKH;

	private readonly List<SkillTimelineBehaviour> GHCMEBAGHNO = new List<SkillTimelineBehaviour>();

	private readonly List<OCNDOMDADKD> BNLLJPCADJF = new List<OCNDOMDADKD>();

	private bool FCMLKMKGMCG;

	private bool KDCEMJJNHMA;

	private bool AFOLELIKMCF;

	private HIPGANEOFMH FPOBBBGBDKF;

	private FOIAKABDOJG OHPBAPGJHED;

	[CompilerGenerated]
	private bool APBJHDNBENA__BackingField;

	[CompilerGenerated]
	private bool JFOHPFFGCEE__BackingField;

	[CompilerGenerated]
	private NAMLFGPIBPA HPEPGBMFLME__BackingField;

	[CompilerGenerated]
	private bool MPEANCHANNG__BackingField;

	[CompilerGenerated]
	private readonly List<int> KCHBJBCJJJI__BackingField = new List<int>();

	[CompilerGenerated]
	private bool NHMBBHIILEE__BackingField;

	[CompilerGenerated]
	private bool IEDPMAAPIOL__BackingField;

	[CompilerGenerated]
	private CJCAPLFODIM JDJLIAIGFGH__BackingField;

	[CompilerGenerated]
	private List<BodyPartAnimDirType> BNKHMBNEFJJ__BackingField;

	[CompilerGenerated]
	private readonly NKHLABCOKNA NOJICAAEOFB__BackingField;

	[CompilerGenerated]
	private bool IDEFKMEHJNF__BackingField;

	public bool CHBHOPHEGHL
	{
		[CompilerGenerated]
		get
		{
			return APBJHDNBENA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APBJHDNBENA__BackingField = value;
		}
	}

	public bool AFFJPPPMDLD
	{
		[CompilerGenerated]
		get
		{
			return JFOHPFFGCEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JFOHPFFGCEE__BackingField = value;
		}
	}

	public NAMLFGPIBPA NAMLFGPIBPA
	{
		[CompilerGenerated]
		get
		{
			return HPEPGBMFLME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HPEPGBMFLME__BackingField = value;
		}
	}

	public bool GGEJODHACKI
	{
		[CompilerGenerated]
		get
		{
			return MPEANCHANNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MPEANCHANNG__BackingField = value;
		}
	}

	public List<int> IEGDPHANAFN
	{
		[CompilerGenerated]
		get
		{
			return KCHBJBCJJJI__BackingField;
		}
	}

	public bool JDOPGAGHHKH
	{
		[CompilerGenerated]
		get
		{
			return NHMBBHIILEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHMBBHIILEE__BackingField = value;
		}
	}

	public bool AJFMCPGENHO
	{
		[CompilerGenerated]
		get
		{
			return IEDPMAAPIOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IEDPMAAPIOL__BackingField = value;
		}
	}

	public CJCAPLFODIM EIEELJCBMID
	{
		[CompilerGenerated]
		get
		{
			return JDJLIAIGFGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDJLIAIGFGH__BackingField = value;
		}
	}

	public List<BodyPartAnimDirType> MPMEOPIMBNM
	{
		[CompilerGenerated]
		get
		{
			return BNKHMBNEFJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNKHMBNEFJJ__BackingField = value;
		}
	}

	public NKHLABCOKNA LLECENAFMBE
	{
		[CompilerGenerated]
		get
		{
			return NOJICAAEOFB__BackingField;
		}
	}

	public bool CFIFHAAJNHE => FCMLKMKGMCG;

	public bool HDFLJLEBNDB
	{
		[CompilerGenerated]
		get
		{
			return IDEFKMEHJNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IDEFKMEHJNF__BackingField = value;
		}
	}

	public void EKELMLFAEFL()
	{
		if (FCMLKMKGMCG && KDCEMJJNHMA)
		{
			KDCEMJJNHMA = false;
			if (OHPBAPGJHED == null || OHPBAPGJHED.GHHJJDGJCKD)
			{
				LCGGGBDPFIM();
			}
			FPOBBBGBDKF?.GDOPNHCGFLM();
		}
	}

	private bool KDJNDCEFLKE(HOOKCBGHHLC DMLAAAJAFLL, bool POMLKNPLLMJ, bool IGHIHMCDIFE, uint NLCJHAFHLMG)
	{
		SkillTimelineBehaviour skillTimelineBehaviour = Singleton<BPKKMBMFOFD>.Instance.LEODLCHKCAH(NLCJHAFHLMG, DMLAAAJAFLL.NDGCIJLPDHM, IGHIHMCDIFE, DMLAAAJAFLL.CGKADJFCMNF, PIPOEJLOHME: true);
		if (skillTimelineBehaviour == null)
		{
			Debug.LogError($"[VolleySkill] missing _Volley timeline: {DMLAAAJAFLL.IHCHOJFOAAJ}");
			return false;
		}
		bool flag = false;
		try
		{
			skillTimelineBehaviour.LDDIILOJEJF(new CNOPAMEFNCC(PEIMNEINELE, LLECENAFMBE, POMLKNPLLMJ, DMLAAAJAFLL.IHCHOJFOAAJ, GIMBHKHPKKH));
			skillTimelineBehaviour.IOMMLPDDAGF(new GEGAANEDIJH(PEIMNEINELE, LBELKHPAMLP));
			skillTimelineBehaviour.CKBFCBCLGHA(NILLOPJOMCI);
			skillTimelineBehaviour.FCHGPGONDMM(KGLHBNLBMMA: true);
			DNGOOEBKGBL(skillTimelineBehaviour);
			GHCMEBAGHNO.Add(skillTimelineBehaviour);
			flag = true;
			NAMLFGPIBPA = ((skillTimelineBehaviour.m_SkillName != NAMLFGPIBPA.None) ? skillTimelineBehaviour.m_SkillName : NAMLFGPIBPA);
			EIEELJCBMID = ((EIEELJCBMID == CJCAPLFODIM.None) ? skillTimelineBehaviour.AnimDirType : EIEELJCBMID);
			GGEJODHACKI |= skillTimelineBehaviour.IsIk;
			IEGDPHANAFN.Add(skillTimelineBehaviour.IkWeight);
			JDOPGAGHHKH |= skillTimelineBehaviour.IKIgnoreAnimTrigger;
			AJFMCPGENHO |= skillTimelineBehaviour.isAnimation;
			HDFLJLEBNDB |= skillTimelineBehaviour.IsIkEffectBodyPartCaster;
			if (MPMEOPIMBNM == null)
			{
				MPMEOPIMBNM = skillTimelineBehaviour.BodyPartAnimDirTypes;
			}
			return true;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			return false;
		}
		finally
		{
			if (!flag)
			{
				skillTimelineBehaviour.OHIAPNJLPOE(NILLOPJOMCI);
				skillTimelineBehaviour.GCOIBHGFMOC();
				skillTimelineBehaviour.FCHGPGONDMM(KGLHBNLBMMA: false);
				Singleton<BPKKMBMFOFD>.Instance.FPAIJIGDPAO(skillTimelineBehaviour);
			}
		}
	}

	public void ECHOHIPPLFN(HIPGANEOFMH FGNENDIPBHM)
	{
		FPOBBBGBDKF = FGNENDIPBHM;
	}

	private bool FPAAHECNLCI()
	{
		long bJHIGAPDGBP = LBELKHPAMLP.OLGAMPAGFCE;
		uint nLCJHAFHLMG = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP)?.FHLLOFEAJDN ?? 0;
		bool flag = LLECENAFMBE.JNIJENPAJPO != 0;
		if (!flag && !KDJNDCEFLKE(LLECENAFMBE.HNOBDDMAMNP, POMLKNPLLMJ: true, LLECENAFMBE.GADMABPMALH.KAGALAAMAIN(), nLCJHAFHLMG))
		{
			return false;
		}
		foreach (JAJPAGIEILM item in LLECENAFMBE.ALBEAGNEHHG)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item.FDGBMNHFJAL);
			if (dataById != null && !dataById.NCJLPKGJHED && !KDJNDCEFLKE(dataById, POMLKNPLLMJ: false, item.KAGALAAMAIN(), nLCJHAFHLMG))
			{
				return false;
			}
		}
		if (flag && !LLECENAFMBE.DEHEMBJBCBF(LLECENAFMBE.JNIJENPAJPO, out var _))
		{
			HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(LLECENAFMBE.JNIJENPAJPO);
			if (dataById2 != null && !KDJNDCEFLKE(dataById2, POMLKNPLLMJ: false, IGHIHMCDIFE: false, nLCJHAFHLMG))
			{
				return false;
			}
		}
		return true;
	}

	private void JJMHDCLKMHM()
	{
		foreach (SkillTimelineBehaviour item in GHCMEBAGHNO)
		{
			item.EPMGGJIIBHF.Pause();
		}
	}

	private void DNGOOEBKGBL(SkillTimelineBehaviour PKLGAOKENDO)
	{
		GEDOJPFMCMG gEDOJPFMCMG = GIMBHKHPKKH as GEDOJPFMCMG;
		if (gEDOJPFMCMG?.AEMIODFJKKJ != null && !(gEDOJPFMCMG.AEMIODFJKKJ.JLJJLHALGAD == null))
		{
			PKLGAOKENDO.transform.SetParent(gEDOJPFMCMG.AEMIODFJKKJ.IJEFOGPHPEI);
			PKLGAOKENDO.transform.localPosition = Vector3.zero;
			PKLGAOKENDO.transform.localEulerAngles = Vector3.zero;
			Animator animator = gEDOJPFMCMG.AEMIODFJKKJ.EDKDAPFBELC<Animator>();
			if (animator != null)
			{
				FEBFGMODJPK.MBGPIAIBCJA(PKLGAOKENDO.EPMGGJIIBHF, animator, "Character_Unique");
			}
		}
	}

	public void Update(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}

	public KOOFPOAHCEA(MLGCBFDMNPA LBAGFFMFJLC, NKHLABCOKNA NHOBOHLOPOH, NKHLABCOKNA ONJBHKJMGDE, FOLIEOFGDCF EBKKKBACFOI)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		LBELKHPAMLP = NHOBOHLOPOH;
		NOJICAAEOFB__BackingField = ONJBHKJMGDE;
		NAMLFGPIBPA = NAMLFGPIBPA.None;
		GIMBHKHPKKH = EBKKKBACFOI;
		try
		{
			AFFJPPPMDLD = FPAAHECNLCI();
			if (AFFJPPPMDLD)
			{
				CHBCNDNNLOL();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			AFFJPPPMDLD = false;
		}
		if (!AFFJPPPMDLD)
		{
			GCOIBHGFMOC();
		}
	}

	private void DFDKLIOCJEC()
	{
		foreach (OCNDOMDADKD item in BNLLJPCADJF)
		{
			Singleton<BJLMJHMMGLF>.Instance.NALMLFBHNBK(item);
		}
		BNLLJPCADJF.Clear();
		Singleton<BJLMJHMMGLF>.Instance.PMBJCLINELE();
	}

	private void IGCMBMIDOMH()
	{
		if (!KDCEMJJNHMA)
		{
			LCGGGBDPFIM();
		}
	}

	private void LCGGGBDPFIM()
	{
		foreach (SkillTimelineBehaviour item in GHCMEBAGHNO)
		{
			item.EPMGGJIIBHF.Resume();
		}
	}

	public void PADJHECFOCO(DMPJIOODMKO DMIDFGHKLDL)
	{
		if (FCMLKMKGMCG || AFOLELIKMCF)
		{
			return;
		}
		FCMLKMKGMCG = true;
		FPOBBBGBDKF?.GNMPKLNOHBP();
		foreach (SkillTimelineBehaviour item in GHCMEBAGHNO)
		{
			item.ABEJGPBLGOF?.EEGOKGIGJPJ(DMIDFGHKLDL);
			item.PADJHECFOCO();
		}
		if (OHPBAPGJHED != null)
		{
			JJMHDCLKMHM();
			OHPBAPGJHED.DGFCIHCNDKP();
		}
		HNLPMAOOEDK();
	}

	public void FANBMNGPLKC()
	{
		if (FCMLKMKGMCG && !KDCEMJJNHMA)
		{
			KDCEMJJNHMA = true;
			JJMHDCLKMHM();
			FPOBBBGBDKF?.IILIHPPMOBM();
		}
	}

	private void CHBCNDNNLOL()
	{
		if (!LBELKHPAMLP.HNOBDDMAMNP.MIGCFPLDOCP)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(LBELKHPAMLP.OLGAMPAGFCE);
		if (hCMEGELGGDA != null && JJIHCAPFEHO.BKEPKKNAGPO(hCMEGELGGDA.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, (uint)hCMEGELGGDA.MCGAGLHLLPG))
		{
			FOIAKABDOJG fOIAKABDOJG = new FOIAKABDOJG(hCMEGELGGDA, GIMBHKHPKKH, IGCMBMIDOMH, HNLPMAOOEDK);
			if (fOIAKABDOJG.LBHBODIGEAD)
			{
				OHPBAPGJHED = fOIAKABDOJG;
			}
			else
			{
				fOIAKABDOJG.GCOIBHGFMOC();
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		if (AFOLELIKMCF)
		{
			return;
		}
		AFOLELIKMCF = true;
		FPOBBBGBDKF = null;
		foreach (SkillTimelineBehaviour item in GHCMEBAGHNO)
		{
			item.OHIAPNJLPOE(NILLOPJOMCI);
			item.GCOIBHGFMOC();
			Singleton<BPKKMBMFOFD>.Instance.FPAIJIGDPAO(item);
		}
		GHCMEBAGHNO.Clear();
		DFDKLIOCJEC();
		OHPBAPGJHED?.GCOIBHGFMOC();
		OHPBAPGJHED = null;
		CHBHOPHEGHL = true;
	}

	private void NILLOPJOMCI(PlayableDirector DGHDEHALJAN)
	{
		for (int num = GHCMEBAGHNO.Count - 1; num >= 0; num--)
		{
			SkillTimelineBehaviour skillTimelineBehaviour = GHCMEBAGHNO.get_Item(num);
			if (!(skillTimelineBehaviour.EPMGGJIIBHF != DGHDEHALJAN))
			{
				skillTimelineBehaviour.OHIAPNJLPOE(NILLOPJOMCI);
				skillTimelineBehaviour.GCOIBHGFMOC();
				GHCMEBAGHNO.RemoveAt(num);
				Singleton<BPKKMBMFOFD>.Instance.FPAIJIGDPAO(skillTimelineBehaviour);
				break;
			}
		}
		HNLPMAOOEDK();
	}

	private void HNLPMAOOEDK()
	{
		if (!CHBHOPHEGHL && !AFOLELIKMCF && FCMLKMKGMCG && GHCMEBAGHNO.Count == 0 && (OHPBAPGJHED == null || OHPBAPGJHED.MMHJIANMDNN))
		{
			CHBHOPHEGHL = true;
			FPOBBBGBDKF?.KAPKCHJHFKP();
		}
	}
}
