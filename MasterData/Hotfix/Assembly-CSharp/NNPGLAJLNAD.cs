using System;
using System.Runtime.CompilerServices;
using Animancer;
using UnityEngine;

public abstract class NNPGLAJLNAD : MJNNODCHNOO
{
	[CompilerGenerated]
	private sealed class NLCDDOJKIAM
	{
		public NNPGLAJLNAD _003C_003E4__this;

		public Action onEnd;

		internal void FEHKHEHEMHH()
		{
			if (_003C_003E4__this.DEKFDKHELHK)
			{
				onEnd();
			}
		}

		public NLCDDOJKIAM()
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
	}

	public static Action<NOIBENINIII, string, string, int> NBFAOJMMLIO;

	public static Action<NOIBENINIII, string, bool> BANDJKMBLEH;

	[CompilerGenerated]
	private bool CIEMKFHDEAO__BackingField;

	protected NOIBENINIII JKNJPNHNFMA;

	private Action<NNPGLAJLNAD> AMHPDHGLKIM;

	private Action<NNPGLAJLNAD> INCAHKHHBOG;

	public bool DEKFDKHELHK
	{
		[CompilerGenerated]
		get
		{
			return CIEMKFHDEAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CIEMKFHDEAO__BackingField = value;
		}
	}

	protected IKGIAKKDHIC JMPFMEIHELG => JKNJPNHNFMA.HPMHAMDGPII.JMPFMEIHELG;

	public abstract CGNOBJICPKD OHECJJNOFJH { get; }

	public virtual OHMBIBHOBLB OGLOHJOHBKH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual AKBPLIGLCEA EEMMADAENDL
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected void CJINIBIHACP(float EHEKDAOOAGP, int DBCJOJGIAGB = 0)
	{
		CJINIBIHACP(EHEKDAOOAGP, 0f, DBCJOJGIAGB);
	}

	public void BGEOHDGJPOC()
	{
		if (DEKFDKHELHK)
		{
			OFCHJEBIIKP();
		}
		OONPKLNIDAK();
		JKNJPNHNFMA = null;
	}

	public void NPDMGKJOMDO(NOIBENINIII JKNJPNHNFMA, Action<NNPGLAJLNAD> AMHPDHGLKIM, Action<NNPGLAJLNAD> INCAHKHHBOG)
	{
		this.JKNJPNHNFMA = JKNJPNHNFMA;
		this.AMHPDHGLKIM = AMHPDHGLKIM;
		this.INCAHKHHBOG = INCAHKHHBOG;
		DOOCCEOCFCO();
	}

	protected void EIDJDAGCEFJ(GNAMGJEJLCM LIGNEHLDCCF, GEGICPNHHCL JBNDOIKCMOO)
	{
		JKNJPNHNFMA.MNBPAODDDJG.GNNGNFPEMPB.HHMAJHLPDKB(LIGNEHLDCCF, JBNDOIKCMOO);
	}

	public void CLLKJOLDFEE(string JJHIEGJDPCP, float MKLGCENPBKL = 0f)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA?.CLLKJOLDFEE(JJHIEGJDPCP, MKLGCENPBKL);
	}

	protected bool GPKMLHBDAGH(string LOFOELMBDBM, float MCHCBNJDIDL = 0.05f, float LECKKOBJBPK = 0.1f, Action AAFICHJBFAP = null)
	{
		return NBAAPJNMLMN(LOFOELMBDBM, MCHCBNJDIDL, LECKKOBJBPK, AAFICHJBFAP);
	}

	protected virtual void DOOCCEOCFCO()
	{
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	protected bool NBAAPJNMLMN(string LOFOELMBDBM, float MCHCBNJDIDL = 0.05f, float LECKKOBJBPK = 0.1f, Action AAFICHJBFAP = null)
	{
		KOGLJBPFAHL kOGLJBPFAHL = JKNJPNHNFMA?.DIMLPEDMIBI?.NNGDJJABHDA;
		if (kOGLJBPFAHL == null)
		{
			return false;
		}
		int arg = kOGLJBPFAHL.JAGPOLBBEMD();
		NBFAOJMMLIO?.Invoke(JKNJPNHNFMA, GetType().Name, LOFOELMBDBM, arg);
		return kOGLJBPFAHL.NBAAPJNMLMN(LOFOELMBDBM, MCHCBNJDIDL, LECKKOBJBPK, AAFICHJBFAP, this);
	}

	protected AnimancerState PADJHECFOCO(string LOFOELMBDBM, int DBCJOJGIAGB = 0, float IKALFBEIPAJ = 0f, Action AAFICHJBFAP = null, float GMLNMKJCLGK = 1f, bool LNHDGAIDPAK = false)
	{
		NLCDDOJKIAM CS_0024_003C_003E8__locals5 = new NLCDDOJKIAM();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onEnd = AAFICHJBFAP;
		NBFAOJMMLIO?.Invoke(JKNJPNHNFMA, GetType().Name, LOFOELMBDBM, DBCJOJGIAGB);
		if (CS_0024_003C_003E8__locals5.onEnd != null)
		{
			return JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.PADJHECFOCO(LOFOELMBDBM, DBCJOJGIAGB, IKALFBEIPAJ, () =>
			{
				if (CS_0024_003C_003E8__locals5._003C_003E4__this.DEKFDKHELHK)
				{
					CS_0024_003C_003E8__locals5.onEnd();
				}
			}, this, GMLNMKJCLGK, LNHDGAIDPAK);
		}
		return JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.PADJHECFOCO(LOFOELMBDBM, DBCJOJGIAGB, IKALFBEIPAJ, null, this, GMLNMKJCLGK, LNHDGAIDPAK);
	}

	public void KBIEPEIGKDF()
	{
		if (DEKFDKHELHK)
		{
			IFEOEGOLKAI();
		}
	}

	public bool OFCHJEBIIKP(bool FNMMBOGECDA = false)
	{
		if (!DEKFDKHELHK)
		{
			return false;
		}
		JMPFMEIHELG.HOFNHGOGACB(GetType().FullName, IMBDBDFDNLH: false);
		DEKFDKHELHK = false;
		BANDJKMBLEH?.Invoke(JKNJPNHNFMA, GetType().Name, arg3: false);
		AKACFDCEELM(FNMMBOGECDA);
		GIFNAAKGOMJ();
		INCAHKHHBOG?.Invoke(this);
		return true;
	}

	protected bool BOHOADEPMIH(out Vector3 AFEANGCIHIP)
	{
		return JKNJPNHNFMA.OONPPDDLLNL.NNEBJEGKDMB(out AFEANGCIHIP);
	}

	protected void BOCLKFPEKMF(float GMLNMKJCLGK, int DBCJOJGIAGB = 0)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.BOCLKFPEKMF(GMLNMKJCLGK, DBCJOJGIAGB);
	}

	public void DGDOKEJAEMN(GOEDKIPMIBO.DDCHOMBJIIG BLBAOLKJKLI, Transform IEELGIJIDAL)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA?.DGDOKEJAEMN(BLBAOLKJKLI.OMLJOLDNBOE, IEELGIJIDAL, BLBAOLKJKLI.OIHOGHDOJED, BLBAOLKJKLI.EMHPJFNGBHG, BLBAOLKJKLI.GMMDDKGEFAI);
	}

	protected void BBEJMPOANJA(Vector3 IEELGIJIDAL, bool IEKENHGJGHD = true)
	{
		JKNJPNHNFMA.OONPPDDLLNL.LAKCLDIAECK(IEELGIJIDAL, IEKENHGJGHD);
	}

	protected void BOCLKFPEKMF(AnimancerState DCNCKLOKFJM, float GMLNMKJCLGK)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.BOCLKFPEKMF(DCNCKLOKFJM, GMLNMKJCLGK);
	}

	protected void CJINIBIHACP(float EHEKDAOOAGP, float HGMIDAMLHCH, int DBCJOJGIAGB = 0)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CJINIBIHACP(EHEKDAOOAGP, HGMIDAMLHCH, DBCJOJGIAGB);
	}

	public void KPKLKLDIGGE(GNAMGJEJLCM LIGNEHLDCCF)
	{
		JKNJPNHNFMA.MNBPAODDDJG.GNNGNFPEMPB.DDFFPKBKAHM(LIGNEHLDCCF);
	}

	protected float AMBHEKNMBLJ(string LOFOELMBDBM)
	{
		return JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.AMBHEKNMBLJ(LOFOELMBDBM);
	}

	protected virtual void OONPKLNIDAK()
	{
	}

	public virtual void KGMMCOPECNL()
	{
	}

	protected void NMEMPNFCFNJ(Vector3 IEELGIJIDAL, bool IEKENHGJGHD = true)
	{
		JKNJPNHNFMA.OONPPDDLLNL.DFLKFLJECPK(IEELGIJIDAL, IEKENHGJGHD);
	}

	protected virtual void IFEOEGOLKAI()
	{
	}

	protected virtual void AKACFDCEELM(bool FNMMBOGECDA)
	{
	}

	protected void EEDHLDFBAIG()
	{
		JKNJPNHNFMA?.HPMHAMDGPII?.FLFNHADCIIH?.EEDHLDFBAIG(this);
	}

	public void CLLKJOLDFEE(GOEDKIPMIBO.DDCHOMBJIIG BLBAOLKJKLI)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA?.CLLKJOLDFEE(BLBAOLKJKLI.OMLJOLDNBOE, BLBAOLKJKLI.AKOFMEJLGKC);
	}

	protected void LJPPPOFCJDB(float DCNALOKMJLP)
	{
		KKPKJJNFMPP(MACLGJIKEJE() + DCNALOKMJLP);
	}

	protected float MACLGJIKEJE()
	{
		return JKNJPNHNFMA.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).DHGMFPJDFNG;
	}

	protected virtual void HEDCNIKFCDC()
	{
	}

	public AnimancerState EFLNMFNCJEM(string LOFOELMBDBM, int DBCJOJGIAGB = 0)
	{
		return JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.EFLNMFNCJEM(LOFOELMBDBM, DBCJOJGIAGB);
	}

	protected void KKPKJJNFMPP(float CLEGNJECGHG)
	{
		CLEGNJECGHG = (CLEGNJECGHG % 360f + 360f) % 360f;
		JKNJPNHNFMA.COAJIAIFHLN.JANPNHLNOEB(CLEGNJECGHG, IDPCGPNFNAE.Client);
		JKNJPNHNFMA.DIMLPEDMIBI.BCHDIMOFAML.ILHFDCPMKIG(KAKLNCGPPBE: true);
	}

	protected void CJINIBIHACP(AnimancerState DCNCKLOKFJM, float EHEKDAOOAGP, float HGMIDAMLHCH = 0f)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CJINIBIHACP(DCNCKLOKFJM, EHEKDAOOAGP, HGMIDAMLHCH);
	}

	protected NNPGLAJLNAD()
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

	public bool Start()
	{
		if (DEKFDKHELHK)
		{
			return false;
		}
		DEKFDKHELHK = true;
		JMPFMEIHELG.HOFNHGOGACB(GetType().FullName, IMBDBDFDNLH: true);
		BANDJKMBLEH?.Invoke(JKNJPNHNFMA, GetType().Name, arg3: true);
		AMHPDHGLKIM?.Invoke(this);
		APFIIMBHKCJ();
		HEDCNIKFCDC();
		return true;
	}

	private void GIFNAAKGOMJ()
	{
		switch (EEMMADAENDL)
		{
		case AKBPLIGLCEA.DeathPresent:
			JKNJPNHNFMA.LGEIODCKPEC.OBEBPHAEFGE();
			break;
		case AKBPLIGLCEA.RejectDeath:
			JKNJPNHNFMA.HPMHAMDGPII.IBEGOJDGLPL();
			break;
		}
	}

	protected void FLMPPNAKELO(Vector3 CLACHLCJJDJ, IDPCGPNFNAE MOOIAKONNFG = IDPCGPNFNAE.Client)
	{
		JKNJPNHNFMA.OONPPDDLLNL.JDDOMBCOEFB(CLACHLCJJDJ, MOOIAKONNFG);
	}

	public bool CIFAKKBINOA()
	{
		OBPJFJLJIJN oBPJFJLJIJN = GKHOAKDBCCJ.EODEHALMFEC(GetType());
		AIIIDGEAPCF aIIIDGEAPCF = JKNJPNHNFMA?.HPMHAMDGPII?.EKECCBHMBDD;
		if (aIIIDGEAPCF != null && aIIIDGEAPCF.LEGGPMNJFIM(oBPJFJLJIJN?.HPJHGCMDJAB ?? MLOPDAPGEGH.None))
		{
			return true;
		}
		if (JMPFMEIHELG.HMJGALHBBFB<FECIPAKKBGM>() | JMPFMEIHELG.HMJGALHBBFB("IsHalfSkill"))
		{
			if (JKNJPNHNFMA?.GPOLBJDHLIF != null)
			{
				return JKNJPNHNFMA.GPOLBJDHLIF.DFCIHFCALGI;
			}
			return true;
		}
		return false;
	}

	protected float HGPHIFFCKEE()
	{
		try
		{
			return JKNJPNHNFMA?.DIMLPEDMIBI?.NNGDJJABHDA?.BGEGKEHMHHO() ?? 90f;
		}
		catch
		{
			return 90f;
		}
	}

	protected float ELCFKKJDDJN(Vector3 AFEANGCIHIP)
	{
		GEGBEOJGOOD gEGBEOJGOOD = JKNJPNHNFMA.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		return LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, AFEANGCIHIP);
	}

	private void APFIIMBHKCJ()
	{
		switch (EEMMADAENDL)
		{
		case AKBPLIGLCEA.DeathPresent:
			JKNJPNHNFMA.LGEIODCKPEC.GLKMHAJNPFO();
			break;
		case AKBPLIGLCEA.RejectDeath:
			JKNJPNHNFMA.HPMHAMDGPII.EMGKNLANJDH();
			break;
		}
	}

	public void Update(float PHLIBECGKMO)
	{
		if (DEKFDKHELHK)
		{
			LKOLLIOIEBI(PHLIBECGKMO);
		}
	}

	public void DGDOKEJAEMN(string JJHIEGJDPCP, Transform IEELGIJIDAL, float HKBKMKOIBMD, float MKLGCENPBKL = 0f, int OFEAMDIDEMG = 0)
	{
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA?.DGDOKEJAEMN(JJHIEGJDPCP, IEELGIJIDAL, HKBKMKOIBMD, MKLGCENPBKL, OFEAMDIDEMG);
	}
}
