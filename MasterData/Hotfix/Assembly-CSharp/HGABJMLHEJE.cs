using System.Runtime.CompilerServices;
using GF2.Battle.Mono;
using LogEngine;
using SkillTimeline;
using UnityEngine;

public class HGABJMLHEJE
{
	[CompilerGenerated]
	private CJNHBNIKHAO GOLEKCFNNHM__BackingField;

	[CompilerGenerated]
	private EffectComponent PFKEEJFHMKH__BackingField;

	private AFLIOCOOMLP JEHGEFIEFOJ;

	private bool ANMPMCKLBKF;

	private bool BGCPIBCJAOO;

	private float CIGKMOLNOGN;

	private LighteningCtrl FFDBEKFDJOI;

	private EffectAnimatorCtrl OHNDANMEHBF;

	private Vector3? IBEDECHOJIM;

	[CompilerGenerated]
	private Vector3 EKEELAFAIHB__BackingField;

	private CJNHBNIKHAO EIKFAHHPIKN
	{
		[CompilerGenerated]
		get
		{
			return GOLEKCFNNHM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GOLEKCFNNHM__BackingField = value;
		}
	}

	private EffectComponent JLCHHBEFFJA
	{
		[CompilerGenerated]
		get
		{
			return PFKEEJFHMKH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PFKEEJFHMKH__BackingField = value;
		}
	}

	public bool GHBBPPICJHA => BGCPIBCJAOO;

	public Vector3 BMPKMJAHGJB
	{
		[CompilerGenerated]
		get
		{
			return EKEELAFAIHB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKEELAFAIHB__BackingField = value;
		}
	}

	public Quaternion MBBACMGANGM => EIKFAHHPIKN?.AJDEBIJLBLE() ?? Quaternion.identity;

	public HGABJMLHEJE(CJNHBNIKHAO OEHBJHOIKDN, bool NFDEHDMKFDG, AFLIOCOOMLP CBJNHMPKKCN, float BKAHDCCPEHL)
	{
		JEHGEFIEFOJ = CBJNHMPKKCN;
		ANMPMCKLBKF = NFDEHDMKFDG;
		EIKFAHHPIKN = OEHBJHOIKDN;
		CIGKMOLNOGN = BKAHDCCPEHL;
		BGCPIBCJAOO = false;
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.ABDJHMBFMBN(NMBFAHLNFFF: false);
			JLCHHBEFFJA = EIKFAHHPIKN.HFDJAMHIMAA<EffectComponent>();
			FFDBEKFDJOI = EIKFAHHPIKN.HFDJAMHIMAA<LighteningCtrl>();
			OHNDANMEHBF = EIKFAHHPIKN.HFDJAMHIMAA<EffectAnimatorCtrl>();
		}
	}

	public void MOKEKEBPOEL()
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.MOKEKEBPOEL();
		}
	}

	public int EOMBJFJLOBE()
	{
		if (EIKFAHHPIKN != null)
		{
			return EIKFAHHPIKN.GGHOFCNFEGL();
		}
		return 0;
	}

	public void GCOIBHGFMOC()
	{
		if (EIKFAHHPIKN != null)
		{
			if (!ANMPMCKLBKF)
			{
				EIKFAHHPIKN.ICNEAHCIBDP();
			}
			EIKFAHHPIKN.ABDJHMBFMBN(NMBFAHLNFFF: false);
		}
	}

	public void NMJBENFMHEF(Vector3 NLEPJEHDPIN)
	{
		if (EIKFAHHPIKN != null)
		{
			DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
			if (IBEDECHOJIM.HasValue)
			{
				NLEPJEHDPIN.Scale(IBEDECHOJIM.Value);
			}
			EIKFAHHPIKN.JHBDBMCLKCK(NLEPJEHDPIN);
		}
	}

	private void BNMIMODLHDJ()
	{
		if (EIKFAHHPIKN == null)
		{
			return;
		}
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
		if (!ANMPMCKLBKF && JLCHHBEFFJA != null)
		{
			JLCHHBEFFJA.FCHGPGONDMM(NMBFAHLNFFF: false, () =>
			{
				EIKFAHHPIKN?.ICNEAHCIBDP();
			});
		}
		else
		{
			if (!ANMPMCKLBKF)
			{
				EIKFAHHPIKN.ICNEAHCIBDP();
			}
			EIKFAHHPIKN.ABDJHMBFMBN(NMBFAHLNFFF: false);
		}
		EIKFAHHPIKN.PGIBABAKFNJ();
	}

	public void LGFBGACNNHG(Vector3 LLMIPOFIFOC)
	{
		if (EIKFAHHPIKN != null && !ANMPMCKLBKF)
		{
			EIKFAHHPIKN.JGHHIKAGEDC = LLMIPOFIFOC;
			EIKFAHHPIKN.LGFBGACNNHG();
		}
	}

	public void BGFLKKEHIHC()
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.BGFLKKEHIHC();
		}
	}

	public void CDGBJPIFIIN(Transform PPJGFEAOAKE)
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.FENHMIJEFPN(PPJGFEAOAKE);
			EIKFAHHPIKN.NDFOKGJNPAC(Vector3.zero);
			EIKFAHHPIKN.JHBDBMCLKCK(Vector3.one);
		}
	}

	public void KCCECNFJBOP(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		if (FFDBEKFDJOI != null)
		{
			FFDBEKFDJOI.KCCECNFJBOP(CONEILLICCH, JCECOLIPJCB);
		}
		else
		{
			LoggerHelper.Error("找不到lighteing组件");
		}
	}

	private void FJCKNDEFDKB()
	{
		if (EIKFAHHPIKN == null)
		{
			return;
		}
		DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
		if (!ANMPMCKLBKF && JLCHHBEFFJA != null)
		{
			JLCHHBEFFJA.FCHGPGONDMM(NMBFAHLNFFF: true);
		}
		else
		{
			EIKFAHHPIKN.ABDJHMBFMBN(NMBFAHLNFFF: true);
			if (OHNDANMEHBF != null)
			{
				OHNDANMEHBF.COOOPGPBEHD();
			}
		}
		EIKFAHHPIKN.LNMMLILOIBA();
	}

	public void NDFOKGJNPAC(Vector3 HIBJHKBGELE)
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.NDFOKGJNPAC(HIBJHKBGELE);
		}
	}

	public void JOOJEJCNKBF()
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.PHJDPDEMCAM();
		}
	}

	public void ANNJHCCHOKF(Vector3 JENANLPECJH)
	{
		IBEDECHOJIM = JENANLPECJH;
		if (EIKFAHHPIKN != null)
		{
			DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
			EIKFAHHPIKN.JHBDBMCLKCK(IBEDECHOJIM.Value);
		}
	}

	[CompilerGenerated]
	private void NJFBFPKNKHB()
	{
		EIKFAHHPIKN?.ICNEAHCIBDP();
	}

	public void CGFGMJIGHDK()
	{
		if (EIKFAHHPIKN != null && !ANMPMCKLBKF)
		{
			EIKFAHHPIKN.CGFGMJIGHDK();
		}
	}

	public void LDDAGPILMGO(Quaternion LLKOLAIIBDB)
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.LDDAGPILMGO(LLKOLAIIBDB);
		}
	}

	public void MNKKAMHLJLF()
	{
		if (EIKFAHHPIKN != null)
		{
			EIKFAHHPIKN.LNMMLILOIBA(DBAFOIJIEJH: false);
		}
	}

	public void IKFEKJOELCN(Vector3 HIBJHKBGELE)
	{
		if (EIKFAHHPIKN != null)
		{
			DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.EnableSkillTimelineLog);
			EIKFAHHPIKN.IKFEKJOELCN(HIBJHKBGELE);
		}
		BMPKMJAHGJB = HIBJHKBGELE;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (EIKFAHHPIKN != null && BGCPIBCJAOO != KGLHBNLBMMA)
		{
			BGCPIBCJAOO = KGLHBNLBMMA;
			if (KGLHBNLBMMA)
			{
				FJCKNDEFDKB();
			}
			else
			{
				BNMIMODLHDJ();
			}
		}
	}
}
