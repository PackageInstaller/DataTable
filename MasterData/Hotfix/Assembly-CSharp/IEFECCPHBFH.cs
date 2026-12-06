using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;

public class IEFECCPHBFH : LFLLPMBIKGI
{
	private MLGCBFDMNPA PEIMNEINELE;

	private NKHLABCOKNA MODDFOIKNPA;

	private List<SkillTimelineBehaviour> HBEEBIFCPDG;

	private SkillTimelineBehaviour GLPMIIAEAJH;

	private GEDOJPFMCMG EHEOJHJICKM;

	[CompilerGenerated]
	private readonly NAMLFGPIBPA HPEPGBMFLME__BackingField;

	[CompilerGenerated]
	private readonly bool MPEANCHANNG__BackingField;

	[CompilerGenerated]
	private readonly List<int> KCHBJBCJJJI__BackingField;

	[CompilerGenerated]
	private readonly bool NHMBBHIILEE__BackingField;

	[CompilerGenerated]
	private readonly bool IEDPMAAPIOL__BackingField;

	[CompilerGenerated]
	private readonly CJCAPLFODIM JDJLIAIGFGH__BackingField;

	[CompilerGenerated]
	private readonly List<BodyPartAnimDirType> BNKHMBNEFJJ__BackingField;

	[CompilerGenerated]
	private bool IMMAGOJNINJ__BackingField;

	[CompilerGenerated]
	private readonly bool IDEFKMEHJNF__BackingField;

	private Dictionary<string, string> IGCBJFIGEDI;

	private List<OCNDOMDADKD> KHIJPMANKKD;

	private List<ImpulseSource> AMOPPKNHFGM;

	private bool ONFLJMPPHAA;

	private HIPGANEOFMH FPOBBBGBDKF;

	private List<GEGAANEDIJH> IEOEOBCDILD;

	public NAMLFGPIBPA NAMLFGPIBPA
	{
		[CompilerGenerated]
		get
		{
			return HPEPGBMFLME__BackingField;
		}
	}

	public bool GGEJODHACKI
	{
		[CompilerGenerated]
		get
		{
			return MPEANCHANNG__BackingField;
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
	}

	public bool AJFMCPGENHO
	{
		[CompilerGenerated]
		get
		{
			return IEDPMAAPIOL__BackingField;
		}
	}

	public CJCAPLFODIM EIEELJCBMID
	{
		[CompilerGenerated]
		get
		{
			return JDJLIAIGFGH__BackingField;
		}
	}

	public List<BodyPartAnimDirType> MPMEOPIMBNM
	{
		[CompilerGenerated]
		get
		{
			return BNKHMBNEFJJ__BackingField;
		}
	}

	public bool CFIFHAAJNHE
	{
		[CompilerGenerated]
		get
		{
			return IMMAGOJNINJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMMAGOJNINJ__BackingField = value;
		}
	}

	public bool HDFLJLEBNDB
	{
		[CompilerGenerated]
		get
		{
			return IDEFKMEHJNF__BackingField;
		}
	}

	internal bool LIPCEIMLGIE
	{
		get
		{
			if (CFIFHAAJNHE && IEOEOBCDILD != null)
			{
				return IEOEOBCDILD.TrueForAll((GEGAANEDIJH adapter) => adapter.LIPCEIMLGIE);
			}
			return false;
		}
	}

	public void JMNPPJAJEHI()
	{
		if (GLPMIIAEAJH != null)
		{
			GLPMIIAEAJH.NADFENEGALA();
		}
		foreach (SkillTimelineBehaviour item in HBEEBIFCPDG)
		{
			if (MODDFOIKNPA.HNOBDDMAMNP.MIGCFPLDOCP && item.HMCIPCHCCCH is CNOPAMEFNCC { CLGDNFFAPHB: not false })
			{
				item.NADFENEGALA();
			}
			item.EPMGGJIIBHF.Pause();
		}
		FPOBBBGBDKF?.IILIHPPMOBM();
		KEKKLMOLACK();
	}

	public void EEGOKGIGJPJ(DMPJIOODMKO DMIDFGHKLDL)
	{
		IAMCKJPAHLL(DMIDFGHKLDL);
		foreach (SkillTimelineBehaviour item in HBEEBIFCPDG)
		{
			item.ABEJGPBLGOF.EEGOKGIGJPJ(DMIDFGHKLDL);
		}
	}

	internal void DFHPGKCDFMP()
	{
		IEOEOBCDILD = new List<GEGAANEDIJH>(HBEEBIFCPDG.Count);
		foreach (SkillTimelineBehaviour item in HBEEBIFCPDG)
		{
			GEGAANEDIJH gEGAANEDIJH = (GEGAANEDIJH)item.ABEJGPBLGOF;
			gEGAANEDIJH.DFHPGKCDFMP();
			IEOEOBCDILD.Add(gEGAANEDIJH);
		}
	}

	private void EDJHGJFMMHP()
	{
		if (KHIJPMANKKD == null)
		{
			return;
		}
		foreach (OCNDOMDADKD item in KHIJPMANKKD)
		{
			item.NALMLFBHNBK();
		}
		global::CBJBMMNFNCJ<List<OCNDOMDADKD>>.ReleaseGlobal(KHIJPMANKKD);
		Singleton<BJLMJHMMGLF>.Instance.PMBJCLINELE();
	}

	public void EKELMLFAEFL()
	{
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MODDFOIKNPA.OLGAMPAGFCE).JEMOHMDKCNI.PPLFOJFOEFD.JEKKLONAJKK = true;
		foreach (SkillTimelineBehaviour item in HBEEBIFCPDG)
		{
			item.EPMGGJIIBHF.Resume();
		}
		ONFLJMPPHAA = false;
		FPOBBBGBDKF?.GDOPNHCGFLM();
		if (AMOPPKNHFGM == null)
		{
			return;
		}
		foreach (ImpulseSource item2 in AMOPPKNHFGM)
		{
			if (item2 != null && item2.gameObject != null && item2.gameObject.activeInHierarchy)
			{
				item2.FPPMBFIHCFF();
			}
		}
		AMOPPKNHFGM.Clear();
	}

	private void IAMCKJPAHLL(DMPJIOODMKO DMIDFGHKLDL)
	{
		KHIJPMANKKD = global::CBJBMMNFNCJ<List<OCNDOMDADKD>>.BPNNBLKPKGL();
		foreach (KeyValuePair<string, string> item in IGCBJFIGEDI)
		{
			string key = item.Key;
			string value = item.Value;
			OCNDOMDADKD oCNDOMDADKD = Singleton<BJLMJHMMGLF>.Instance.KIOMHMGBHLJ(value);
			DMIDFGHKLDL.ADGGOOHBDAP(key, oCNDOMDADKD.HINODIFINBO);
			KHIJPMANKKD.Add(oCNDOMDADKD);
		}
	}

	public void ECHOHIPPLFN(HIPGANEOFMH FGNENDIPBHM)
	{
		FPOBBBGBDKF = FGNENDIPBHM;
	}

	private void KEKKLMOLACK()
	{
		ONFLJMPPHAA = true;
	}

	public IEFECCPHBFH(MLGCBFDMNPA LBAGFFMFJLC, NKHLABCOKNA DOHNFJGIJDP)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		MODDFOIKNPA = DOHNFJGIJDP;
		HBEEBIFCPDG = global::CBJBMMNFNCJ<List<SkillTimelineBehaviour>>.BPNNBLKPKGL();
		GLPMIIAEAJH = null;
		EHEOJHJICKM = PEIMNEINELE.NKGFNBPBCGI<JPIBEPHOMCD>().FCEHIPINJJN(DOHNFJGIJDP.OLGAMPAGFCE);
		CFIFHAAJNHE = false;
		KCHBJBCJJJI__BackingField = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		IGCBJFIGEDI = global::CBJBMMNFNCJ<Dictionary<string, string>>.BPNNBLKPKGL();
		Singleton<MessageSystemEx>.Instance.AddListener(221054u, BEIMIJMKCAN);
		try
		{
			uint nLCJHAFHLMG = EHEOJHJICKM.FHLLOFEAJDN;
			if (FKMFKJHEBJL.LAMGAPAFOLM(DOHNFJGIJDP.FOJAPDMNOAP) && EHEOJHJICKM is FEAOJHGABFL oLIOHPIGCIM)
			{
				uint num = FKMFKJHEBJL.LDODJGAAAHN(PEIMNEINELE.NKGFNBPBCGI<JPIBEPHOMCD>(), oLIOHPIGCIM, DOHNFJGIJDP.FOJAPDMNOAP);
				if (num != 0)
				{
					nLCJHAFHLMG = num;
				}
			}
			SkillTimelineBehaviour skillTimelineBehaviour = null;
			if (MODDFOIKNPA.JNIJENPAJPO == 0)
			{
				skillTimelineBehaviour = Singleton<BPKKMBMFOFD>.Instance.LEODLCHKCAH(nLCJHAFHLMG, MODDFOIKNPA.HNOBDDMAMNP.NDGCIJLPDHM, MODDFOIKNPA.GADMABPMALH.KAGALAAMAIN(), MODDFOIKNPA.HNOBDDMAMNP.CGKADJFCMNF);
				CNOPAMEFNCC oODGHJHLMFL = new CNOPAMEFNCC(PEIMNEINELE, MODDFOIKNPA, POMLKNPLLMJ: true, MODDFOIKNPA.HNOBDDMAMNP.BJHIGAPDGBP);
				skillTimelineBehaviour.LDDIILOJEJF(oODGHJHLMFL);
				JDJLIAIGFGH__BackingField = skillTimelineBehaviour.AnimDirType;
				IEDPMAAPIOL__BackingField = skillTimelineBehaviour.isAnimation;
				BNKHMBNEFJJ__BackingField = skillTimelineBehaviour.BodyPartAnimDirTypes;
				IDEFKMEHJNF__BackingField = skillTimelineBehaviour.IsIkEffectBodyPartCaster;
				skillTimelineBehaviour.CKBFCBCLGHA(NILLOPJOMCI);
				HBEEBIFCPDG.Add(skillTimelineBehaviour);
				skillTimelineBehaviour.FCHGPGONDMM(KGLHBNLBMMA: true);
			}
			bool flag = false;
			foreach (JAJPAGIEILM item in MODDFOIKNPA.ALBEAGNEHHG)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item.FDGBMNHFJAL);
				if (!dataById.NCJLPKGJHED)
				{
					SkillTimelineBehaviour skillTimelineBehaviour2 = Singleton<BPKKMBMFOFD>.Instance.LEODLCHKCAH(nLCJHAFHLMG, dataById.NDGCIJLPDHM, item.KAGALAAMAIN(), dataById.CGKADJFCMNF);
					MPEANCHANNG__BackingField = GGEJODHACKI || skillTimelineBehaviour2.IsIk;
					if (EIEELJCBMID == CJCAPLFODIM.None)
					{
						JDJLIAIGFGH__BackingField = skillTimelineBehaviour2.AnimDirType;
					}
					CNOPAMEFNCC oODGHJHLMFL2 = new CNOPAMEFNCC(PEIMNEINELE, MODDFOIKNPA, POMLKNPLLMJ: false, dataById.IHCHOJFOAAJ);
					skillTimelineBehaviour2.LDDIILOJEJF(oODGHJHLMFL2);
					skillTimelineBehaviour2.CKBFCBCLGHA(NILLOPJOMCI);
					HBEEBIFCPDG.Add(skillTimelineBehaviour2);
					skillTimelineBehaviour2.FCHGPGONDMM(KGLHBNLBMMA: true);
				}
				if (item.FDGBMNHFJAL == MODDFOIKNPA.JNIJENPAJPO)
				{
					flag = true;
				}
			}
			if (MODDFOIKNPA.JNIJENPAJPO != 0 && !flag)
			{
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(MODDFOIKNPA.JNIJENPAJPO);
				bool iGHIHMCDIFE = MODDFOIKNPA.HNOBDDMAMNP.IJIKJPIEEGG == BNHJPKNHGOC.Roll && MODDFOIKNPA.GADMABPMALH.CPKAEMIMMKK.Count == 0;
				SkillTimelineBehaviour skillTimelineBehaviour3 = Singleton<BPKKMBMFOFD>.Instance.LEODLCHKCAH(nLCJHAFHLMG, dataById2.NDGCIJLPDHM, iGHIHMCDIFE, dataById2.CGKADJFCMNF);
				JDJLIAIGFGH__BackingField = skillTimelineBehaviour3.AnimDirType;
				CNOPAMEFNCC oODGHJHLMFL3 = new CNOPAMEFNCC(PEIMNEINELE, MODDFOIKNPA, POMLKNPLLMJ: false, dataById2.IHCHOJFOAAJ);
				skillTimelineBehaviour3.LDDIILOJEJF(oODGHJHLMFL3);
				skillTimelineBehaviour3.CKBFCBCLGHA(NILLOPJOMCI);
				HBEEBIFCPDG.Add(skillTimelineBehaviour3);
				skillTimelineBehaviour3.FCHGPGONDMM(KGLHBNLBMMA: true);
			}
			foreach (SkillTimelineBehaviour item2 in HBEEBIFCPDG)
			{
				if (item2.KPOLCAJCBNO == null)
				{
					Debug.LogError($"技能{MODDFOIKNPA.HNOBDDMAMNP.BJHIGAPDGBP}的TimelineBehaviour{item2.gameObject}没有配置TimelineAsset");
				}
				GEGAANEDIJH hLMFEMPKOEP = new GEGAANEDIJH(PEIMNEINELE, MODDFOIKNPA);
				item2.IOMMLPDDAGF(hLMFEMPKOEP);
				DLBEBJENLFC(item2, EHEOJHJICKM);
				if (item2.isAnimation && item2.m_SkillName != NAMLFGPIBPA.None && NAMLFGPIBPA != item2.m_SkillName)
				{
					HPEPGBMFLME__BackingField = item2.m_SkillName;
				}
				MPEANCHANNG__BackingField = GGEJODHACKI || item2.IsIk;
				IEGDPHANAFN.Add(item2.IkWeight);
				NHMBBHIILEE__BackingField = JDOPGAGHHKH || item2.IKIgnoreAnimTrigger;
				IEDPMAAPIOL__BackingField = AJFMCPGENHO || item2.isAnimation;
			}
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
		}
	}

	public override void DGFCIHCNDKP()
	{
		foreach (SkillTimelineBehaviour item in HBEEBIFCPDG)
		{
			item.PADJHECFOCO();
		}
		CFIFHAAJNHE = true;
		FPOBBBGBDKF?.GNMPKLNOHBP();
		if (HBEEBIFCPDG.Count == 0)
		{
			FPOBBBGBDKF?.KAPKCHJHFKP();
		}
	}

	private void NILLOPJOMCI(PlayableDirector DGHDEHALJAN)
	{
		for (int i = 0; i < HBEEBIFCPDG.Count; i++)
		{
			SkillTimelineBehaviour skillTimelineBehaviour = HBEEBIFCPDG.get_Item(i);
			if (DGHDEHALJAN.Equals(skillTimelineBehaviour.EPMGGJIIBHF))
			{
				skillTimelineBehaviour.OHIAPNJLPOE(NILLOPJOMCI);
				skillTimelineBehaviour.GCOIBHGFMOC();
				Singleton<BPKKMBMFOFD>.Instance.FPAIJIGDPAO(skillTimelineBehaviour);
				HBEEBIFCPDG.RemoveAt(i);
				break;
			}
		}
		if (HBEEBIFCPDG.Count == 0)
		{
			FPOBBBGBDKF?.KAPKCHJHFKP();
			MCHDLFOLIFB();
		}
	}

	private void BEIMIJMKCAN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!ONFLJMPPHAA)
		{
			return;
		}
		ImpulseSource impulseSource = DKMPBDOFJNA.PGLIFEADPLM as ImpulseSource;
		if (impulseSource != null)
		{
			if (AMOPPKNHFGM == null)
			{
				AMOPPKNHFGM = global::CBJBMMNFNCJ<List<ImpulseSource>>.BPNNBLKPKGL();
			}
			AMOPPKNHFGM.Add(impulseSource);
		}
	}

	public void NBOCLNKGBHK(bool KCILNKKMMAA = true)
	{
		if (GLPMIIAEAJH != null)
		{
			GLPMIIAEAJH.MGKPHJIIBLO();
		}
		foreach (SkillTimelineBehaviour item in HBEEBIFCPDG)
		{
			if (MODDFOIKNPA.HNOBDDMAMNP.MIGCFPLDOCP && item.HMCIPCHCCCH is CNOPAMEFNCC { CLGDNFFAPHB: not false })
			{
				item.MGKPHJIIBLO();
			}
			if (KCILNKKMMAA)
			{
				item.EPMGGJIIBHF.Pause();
			}
		}
		if (KCILNKKMMAA)
		{
			FPOBBBGBDKF?.IILIHPPMOBM();
		}
		if (KCILNKKMMAA)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MODDFOIKNPA.OLGAMPAGFCE).JEMOHMDKCNI.PPLFOJFOEFD.JEKKLONAJKK = false;
			KEKKLMOLACK();
		}
	}

	private void DLBEBJENLFC(SkillTimelineBehaviour PKLGAOKENDO, GEDOJPFMCMG APDJAAOAMEA)
	{
		if (PKLGAOKENDO == null || APDJAAOAMEA == null)
		{
			return;
		}
		Transform transform = PKLGAOKENDO.transform;
		if (APDJAAOAMEA.AEMIODFJKKJ != null && APDJAAOAMEA.AEMIODFJKKJ.JLJJLHALGAD != null)
		{
			transform.SetParent(APDJAAOAMEA.AEMIODFJKKJ.IJEFOGPHPEI);
			transform.localPosition = Vector3.zero;
			transform.localEulerAngles = Vector3.zero;
			Animator animator = APDJAAOAMEA.AEMIODFJKKJ.EDKDAPFBELC<Animator>();
			if (animator != null)
			{
				bool flag = MODDFOIKNPA.HNOBDDMAMNP.MIGCFPLDOCP;
				if ((FEBFGMODJPK.MBGPIAIBCJA(PKLGAOKENDO.EPMGGJIIBHF, animator, "Character_Unique") & flag) && APDJAAOAMEA == EHEOJHJICKM && PKLGAOKENDO.HMCIPCHCCCH is CNOPAMEFNCC { CLGDNFFAPHB: false })
				{
					GLPMIIAEAJH = PKLGAOKENDO;
				}
			}
		}
		else
		{
			Debug.LogError($"技能演出者{APDJAAOAMEA.GPNEDNDNELJ}的模型为空");
			transform.position = APDJAAOAMEA.AMPNKEIAONA;
		}
	}

	protected override void LKOLLIOIEBI(float PBJNMIALFIJ, float BBJGKMCLDNF)
	{
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		for (int i = 0; i < HBEEBIFCPDG.Count; i++)
		{
			SkillTimelineBehaviour skillTimelineBehaviour = HBEEBIFCPDG.get_Item(i);
			skillTimelineBehaviour.OHIAPNJLPOE(NILLOPJOMCI);
			skillTimelineBehaviour.GCOIBHGFMOC();
			Singleton<BPKKMBMFOFD>.Instance.FPAIJIGDPAO(skillTimelineBehaviour);
		}
		HBEEBIFCPDG.Clear();
		global::CBJBMMNFNCJ<List<SkillTimelineBehaviour>>.ReleaseGlobal(HBEEBIFCPDG);
		IEGDPHANAFN.Clear();
		global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(IEGDPHANAFN);
		GLPMIIAEAJH = null;
		EDJHGJFMMHP();
		global::CBJBMMNFNCJ<Dictionary<string, string>>.ReleaseGlobal(IGCBJFIGEDI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221054u, BEIMIJMKCAN);
		if (AMOPPKNHFGM != null)
		{
			global::CBJBMMNFNCJ<List<ImpulseSource>>.ReleaseGlobal(AMOPPKNHFGM);
			AMOPPKNHFGM = null;
		}
	}
}
