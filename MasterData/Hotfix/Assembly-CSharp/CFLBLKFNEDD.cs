using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using XLua.LuaUiBind;

public abstract class CFLBLKFNEDD : HMCJFPLMNPM, FLLIIPINAPP
{
	[CompilerGenerated]
	private bool OAFGJFCIHMC__BackingField;

	[CompilerGenerated]
	private GameObject PIOBNLHKPKM__BackingField;

	[CompilerGenerated]
	private RectTransform JPNFDHOPBFD__BackingField;

	private Transform BPGHLBICNPO;

	private Transform KNAMIMPBGML;

	protected LuaBindingNew MANEBMKAMLM;

	private bool MNFAIGBOFKF;

	private bool KKDKBOMMJPF;

	private const string EKPALGJNNIE = "FadeIn";

	private const string JFDGPGHLCKL = "FadeOut";

	[CompilerGenerated]
	private PKFEHKEJACC LDJGJFCNCPH__BackingField;

	protected Animator IOLNINABNNA;

	private int ECCLELMHFLP;

	private float HEPHHMAJEIN;

	private int NPHILEFOIIO;

	private float FFMDOFGAPIL;

	private bool IMHFADHFGBJ;

	private float BBNJGKDMFNP;

	[CompilerGenerated]
	private HashSet<CIDNGOOOIHJ> GNHAFPAMNLL__BackingField;

	private HashSet<FKOILDJOEEA> PJAIKLJAABF;

	private HashSet<Action<float>> PNCLLFFCBLC;

	private HashSet<Action> LIJIAGMBMIP;

	[CompilerGenerated]
	private ODBPJMAPHKG IGFACIHNPMN__BackingField;

	[CompilerGenerated]
	private bool PNCDAJHBMMD__BackingField;

	[CompilerGenerated]
	private NPPBPMFCPCI KIPAEPFJKGI__BackingField;

	public abstract int EMJFPDEDCPB { get; }

	public abstract string AJGKFGJFPIE { get; }

	public bool FDIOCHKGNKC
	{
		[CompilerGenerated]
		get
		{
			return OAFGJFCIHMC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OAFGJFCIHMC__BackingField = value;
		}
	}

	public GameObject MFAEDABLJDB
	{
		[CompilerGenerated]
		get
		{
			return PIOBNLHKPKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIOBNLHKPKM__BackingField = value;
		}
	}

	public RectTransform KLHFEKGGHDN
	{
		[CompilerGenerated]
		get
		{
			return JPNFDHOPBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPNFDHOPBFD__BackingField = value;
		}
	}

	public PKFEHKEJACC MLOFJMFNPON
	{
		[CompilerGenerated]
		get
		{
			return LDJGJFCNCPH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LDJGJFCNCPH__BackingField = value;
		}
	}

	public HashSet<CIDNGOOOIHJ> OEJMCBJKCPO
	{
		[CompilerGenerated]
		get
		{
			return GNHAFPAMNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHAFPAMNLL__BackingField = value;
		}
	}

	public ODBPJMAPHKG MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public bool KGCFOODLHMC
	{
		[CompilerGenerated]
		get
		{
			return PNCDAJHBMMD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PNCDAJHBMMD__BackingField = value;
		}
	}

	public NPPBPMFCPCI JIAMEADLKOJ
	{
		[CompilerGenerated]
		get
		{
			return KIPAEPFJKGI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KIPAEPFJKGI__BackingField = value;
		}
	}

	protected abstract void OONPKLNIDAK();

	public void AKPGFBCHOBE(bool NGFAJNGIJAP = false)
	{
		if (IMHFADHFGBJ)
		{
			IOLNINABNNA.NPLHKJDDACM("FadeOut");
		}
		else if (NPHILEFOIIO != 0)
		{
			if (NGFAJNGIJAP)
			{
				BBNJGKDMFNP = 0f;
				IOLNINABNNA.Play(NPHILEFOIIO, -1, 1f);
				IOLNINABNNA.Update(1f);
				MLOFJMFNPON = PKFEHKEJACC.FadeOutFinish;
			}
			else
			{
				MLOFJMFNPON = PKFEHKEJACC.FadeOut;
				BBNJGKDMFNP = FFMDOFGAPIL;
				IOLNINABNNA.enabled = true;
				IOLNINABNNA.Play(NPHILEFOIIO);
			}
		}
	}

	protected virtual void FJDKBFGJDJG()
	{
	}

	protected CFLBLKFNEDD()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void HKHPGBEHBPO(int CPLGBIHCNNA)
	{
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (MFAEDABLJDB == null)
		{
			return;
		}
		foreach (Action<float> item in PNCLLFFCBLC)
		{
			item(PHLIBECGKMO);
		}
		if (!(BBNJGKDMFNP > 0f))
		{
			return;
		}
		BBNJGKDMFNP -= PHLIBECGKMO;
		if (BBNJGKDMFNP <= 0f)
		{
			switch (MLOFJMFNPON)
			{
			case PKFEHKEJACC.FadeIn:
				MLOFJMFNPON = PKFEHKEJACC.FadeInFinish;
				EHGDEJNJBGA();
				break;
			case PKFEHKEJACC.FadeOut:
				MLOFJMFNPON = PKFEHKEJACC.FadeOutFinish;
				AMCJGKHNAAD();
				break;
			}
		}
	}

	private void GLMNKMCJEJK(bool JLDANEKNAAH)
	{
		MFAEDABLJDB.SetActive(JLDANEKNAAH);
	}

	protected virtual void FAGHHFMMNLH()
	{
	}

	protected virtual void KHKKOIACPJF(ODBPJMAPHKG DMLAAAJAFLL)
	{
		foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
		{
			item.MPCNKJNKGOL(MDOEPDEILIN);
		}
	}

	public void IFEOEGOLKAI()
	{
		if (MFAEDABLJDB == null)
		{
			return;
		}
		foreach (Action item in LIJIAGMBMIP)
		{
			item();
		}
	}

	public void CCCEDIBMMAM(bool NGFAJNGIJAP = false)
	{
		if (IMHFADHFGBJ)
		{
			IOLNINABNNA.NPLHKJDDACM("FadeIn");
		}
		else if (ECCLELMHFLP != 0)
		{
			if (NGFAJNGIJAP)
			{
				BBNJGKDMFNP = 0f;
				IOLNINABNNA.Play(ECCLELMHFLP, -1, 1f);
				IOLNINABNNA.Update(1f);
				MLOFJMFNPON = PKFEHKEJACC.FadeInFinish;
			}
			else
			{
				MLOFJMFNPON = PKFEHKEJACC.FadeIn;
				BBNJGKDMFNP = HEPHHMAJEIN;
				IOLNINABNNA.enabled = true;
				IOLNINABNNA.Play(ECCLELMHFLP);
			}
		}
	}

	protected virtual void HNPFKHLMMMD(ODBPJMAPHKG DMLAAAJAFLL)
	{
	}

	protected virtual void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		AKPGFBCHOBE(KOIOGLNOFPH);
	}

	public void GDCNKNLNPAN(GameObject FAICMKACIFL)
	{
		MFAEDABLJDB = FAICMKACIFL;
		IOLNINABNNA = MFAEDABLJDB.transform.GetChild(0).GetComponent<Animator>();
		if (IOLNINABNNA != null)
		{
			for (int i = 0; i < IOLNINABNNA.layerCount; i++)
			{
				AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(i);
				if (currentAnimatorStateInfo.IsTag("FadeIn") || currentAnimatorStateInfo.IsName("FadeIn"))
				{
					ECCLELMHFLP = currentAnimatorStateInfo.shortNameHash;
					HEPHHMAJEIN = currentAnimatorStateInfo.length;
				}
				if (currentAnimatorStateInfo.IsTag("FadeOut") || currentAnimatorStateInfo.IsName("FadeOut"))
				{
					NPHILEFOIIO = currentAnimatorStateInfo.shortNameHash;
					FFMDOFGAPIL = currentAnimatorStateInfo.length;
				}
			}
			if (ECCLELMHFLP == 0 || NPHILEFOIIO == 0)
			{
				IMHFADHFGBJ = true;
			}
		}
		if (MFAEDABLJDB.transform.childCount > 1)
		{
			BPGHLBICNPO = MFAEDABLJDB.transform.GetChild(1);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("View.transform.child can not get _windowRoot");
		}
		if (MFAEDABLJDB.transform.childCount > 2)
		{
			KNAMIMPBGML = MFAEDABLJDB.transform.GetChild(2);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("View.transform.child can not get _popupRoot");
		}
		KLHFEKGGHDN = MFAEDABLJDB.GetComponent<RectTransform>();
		LuaBindingNew component = MFAEDABLJDB.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			MANEBMKAMLM = component;
			BNFHAFJAGEO(MANEBMKAMLM);
			foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
			{
				item.GDCNKNLNPAN(MANEBMKAMLM);
			}
		}
		GLMNKMCJEJK(MNFAIGBOFKF);
		FDIOCHKGNKC = true;
		FJDKBFGJDJG();
		if (MDOEPDEILIN != null)
		{
			MPCNKJNKGOL(MDOEPDEILIN);
		}
		if (!MNFAIGBOFKF || !KKDKBOMMJPF)
		{
			return;
		}
		KKDKBOMMJPF = false;
		OHFINPJHGHO(LAPECPONGPF: true);
		foreach (CIDNGOOOIHJ item2 in OEJMCBJKCPO)
		{
			item2.OHFINPJHGHO(LAPECPONGPF: true);
		}
	}

	protected virtual void AMCJGKHNAAD()
	{
	}

	protected virtual void IMMBAAMFMKB()
	{
	}

	public void BNMIMODLHDJ()
	{
		MNFAIGBOFKF = false;
		if (!FDIOCHKGNKC)
		{
			return;
		}
		foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
		{
			item.CBNHIAGIGNK();
		}
		CBNHIAGIGNK();
	}

	protected virtual void OHFINPJHGHO(bool LAPECPONGPF)
	{
		if (!LAPECPONGPF)
		{
			CCCEDIBMMAM();
		}
	}

	public virtual void EFCHGDCELCG(List<int> JPFCMHEDDEJ, bool ADEACCHKJMC)
	{
	}

	public virtual void ONOINKGCHKO()
	{
	}

	protected virtual void CBNHIAGIGNK()
	{
	}

	protected virtual void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
	}

	public void KOEBHNEGABE()
	{
		IMMBAAMFMKB();
		if (FDIOCHKGNKC)
		{
			GLMNKMCJEJK(JLDANEKNAAH: true);
		}
		foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
		{
			item.IMMBAAMFMKB();
		}
	}

	public virtual void PHBGBJHIOGH(int CPLGBIHCNNA, AKPOCAGEFHI CHLOOJCBMLD)
	{
	}

	public void BGEOHDGJPOC()
	{
		foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
		{
			item.OONPKLNIDAK();
		}
		OONPKLNIDAK();
	}

	protected T KDKIIMDDIBM<T>(T EIKBPCDDPBM) where T : CIDNGOOOIHJ
	{
		EIKBPCDDPBM.KEPGFKPHOJO(this);
		OEJMCBJKCPO.Add(EIKBPCDDPBM);
		if (EIKBPCDDPBM is FKOILDJOEEA item)
		{
			PJAIKLJAABF.Add(item);
		}
		if (EIKBPCDDPBM is HMCJFPLMNPM hMCJFPLMNPM)
		{
			PNCLLFFCBLC.Add(hMCJFPLMNPM.LKOLLIOIEBI);
		}
		if (EIKBPCDDPBM is FLLIIPINAPP fLLIIPINAPP)
		{
			LIJIAGMBMIP.Add(fLLIIPINAPP.IFEOEGOLKAI);
		}
		return EIKBPCDDPBM;
	}

	public void ENGADFKMDHK(bool KOIOGLNOFPH = false)
	{
		foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
		{
			item.FALCDMCOLAO(KOIOGLNOFPH);
		}
		FALCDMCOLAO(KOIOGLNOFPH);
	}

	public void FJCKNDEFDKB(bool LAPECPONGPF)
	{
		MNFAIGBOFKF = true;
		if (FDIOCHKGNKC)
		{
			GLMNKMCJEJK(JLDANEKNAAH: true);
			OHFINPJHGHO(LAPECPONGPF);
			{
				foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
				{
					item.OHFINPJHGHO(LAPECPONGPF);
				}
				return;
			}
		}
		KKDKBOMMJPF = true;
	}

	public void LPGHBBNLIFA()
	{
		OEJMCBJKCPO = new HashSet<CIDNGOOOIHJ>();
		PNCLLFFCBLC = new HashSet<Action<float>>();
		LIJIAGMBMIP = new HashSet<Action>();
		PJAIKLJAABF = new HashSet<FKOILDJOEEA>();
		JIAMEADLKOJ = KDKIIMDDIBM(new NPPBPMFCPCI());
		FAGHHFMMNLH();
	}

	public void NBEFGIJIHBB(int EBIKBKEKOHI, AKPOCAGEFHI CHLOOJCBMLD = null)
	{
		foreach (FKOILDJOEEA item in PJAIKLJAABF)
		{
			item.GADGPIKLDGC(EBIKBKEKOHI, CHLOOJCBMLD);
		}
	}

	public void HPJINMPKBEM(bool NMBFAHLNFFF)
	{
		KGCFOODLHMC = NMBFAHLNFFF;
		JIAMEADLKOJ.JHPBPHNNDNB(NMBFAHLNFFF);
	}

	protected virtual void EHGDEJNJBGA()
	{
	}

	public void MPCNKJNKGOL(ODBPJMAPHKG DMLAAAJAFLL)
	{
		MDOEPDEILIN = DMLAAAJAFLL;
		if (FDIOCHKGNKC)
		{
			KHKKOIACPJF(DMLAAAJAFLL);
		}
	}

	public virtual void KMNADPMNPJA(int PAPJDGEPNMB, JGPBBPNAOMA FCMKJABEDAA)
	{
	}

	public void CNOJEBGJKCK(ODBPJMAPHKG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.EMJFPDEDCPB != EMJFPDEDCPB)
		{
			return;
		}
		MDOEPDEILIN = DMLAAAJAFLL;
		HNPFKHLMMMD(DMLAAAJAFLL);
		foreach (CIDNGOOOIHJ item in OEJMCBJKCPO)
		{
			item.CNOJEBGJKCK(MDOEPDEILIN);
		}
	}
}
