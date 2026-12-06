using System;
using System.Runtime.CompilerServices;
using System.Text;
using GF.DarKov.AVG;
using UnityEngine;

internal sealed class NACICFNIJMH
{
	[CompilerGenerated]
	private sealed class BDLEBCJPGFI
	{
		public NACICFNIJMH _003C_003E4__this;

		public int seq;

		public BDLEBCJPGFI()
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

		internal void FEHKHEHEMHH(DarKovAVGFinishResult result)
		{
			_003C_003E4__this.AOKDNMLKPMI(seq, result);
		}
	}

	private const string KCIPLGHGJHL = "[Cutscene]";

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(128);

	private readonly string OODNOOEJCHG;

	private FPMDKMGFNJP HGLJGDEFODG;

	private Action<DarKovAVGFinishResult> FJCBEEGPAHB;

	private int BHLDFIGIMBM;

	private uint NGBEEPBMILL;

	private float FBKKALNAKOK;

	private float JFFBMCNFACI;

	private float EOBHHDNGACL;

	private bool CIAKIKCNICB;

	private bool BOBCHEBHEJK;

	private bool ILKBJOILFNA;

	private bool EKFLPIDKOEB;

	private bool ONDPLCENLEJ;

	private IHNJFIOKOIH BADEFDBIIJB = IHNJFIOKOIH.Aborted;

	private string KGKMPPENDHP = string.Empty;

	public bool PKDGPAJBEAC => CIAKIKCNICB;

	public bool LFCDCINBILJ => EKFLPIDKOEB;

	public IHNJFIOKOIH KMJFHKHIHJC => BADEFDBIIJB;

	public string JELGLMDOMKP => KGKMPPENDHP;

	public void OOAKAOGIKNM()
	{
		if (CIAKIKCNICB)
		{
			CAHHMBCIIKH(IHNJFIOKOIH.Skipped, string.Empty);
		}
	}

	private bool KOGKAMJCNKM()
	{
		if (HGLJGDEFODG != null)
		{
			return HGLJGDEFODG.JENDKHIKJIM(NGBEEPBMILL, CCKAKICGKCH.Nested);
		}
		return false;
	}

	public void PADJHECFOCO(uint KANBFHACCCK, string HIJCLIPIHLO)
	{
		BDLEBCJPGFI CS_0024_003C_003E8__locals4 = new BDLEBCJPGFI();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (CIAKIKCNICB)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg play re-entered avg={NGBEEPBMILL} -> force settle previous");
			OOAKAOGIKNM();
		}
		NGBEEPBMILL = KANBFHACCCK;
		FBKKALNAKOK = Time.realtimeSinceStartup;
		JFFBMCNFACI = 0f;
		EOBHHDNGACL = 0f;
		BOBCHEBHEJK = false;
		ILKBJOILFNA = false;
		EKFLPIDKOEB = false;
		BADEFDBIIJB = IHNJFIOKOIH.Aborted;
		KGKMPPENDHP = string.Empty;
		if (KANBFHACCCK == 0)
		{
			GHBMOGLGNPK(IHNJFIOKOIH.Error, "avg id is 0");
			return;
		}
		HGLJGDEFODG = PMOPOAMOAHO.KKEFBKJAOGA<FPMDKMGFNJP>();
		if (HGLJGDEFODG == null)
		{
			GHBMOGLGNPK(IHNJFIOKOIH.Error, "avg system unavailable");
			return;
		}
		CIAKIKCNICB = true;
		HGLJGDEFODG.HFHGEMIDCCP(EADIPOMDBDN: false, LMMPDBDGJBO: false);
		ONDPLCENLEJ = true;
		BHLDFIGIMBM++;
		CS_0024_003C_003E8__locals4.seq = BHLDFIGIMBM;
		FJCBEEGPAHB = (DarKovAVGFinishResult result) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.AOKDNMLKPMI(CS_0024_003C_003E8__locals4.seq, result);
		};
		HGLJGDEFODG.HGOLLIJAOMA += FJCBEEGPAHB;
		try
		{
			HGLJGDEFODG.NFKAKDEFIBM(KANBFHACCCK, CCKAKICGKCH.Nested, HIJCLIPIHLO);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg play threw avg={KANBFHACCCK}: {ex.Message}");
			CAHHMBCIIKH(IHNJFIOKOIH.Error, "avg play threw");
		}
	}

	private bool GHLDEFIBBCH()
	{
		if (HGLJGDEFODG != null)
		{
			return HGLJGDEFODG.NLPJNGKDIGH(NGBEEPBMILL, CCKAKICGKCH.Nested);
		}
		return false;
	}

	private int JKIBHKHFDJL()
	{
		if (HGLJGDEFODG == null)
		{
			return 0;
		}
		return HGLJGDEFODG.JKIBHKHFDJL(CCKAKICGKCH.Nested);
	}

	private void AOKDNMLKPMI(int ECBCNGFNLMP, DarKovAVGFinishResult PLDNADKNAIA)
	{
		if (ECBCNGFNLMP == BHLDFIGIMBM && CIAKIKCNICB && PLDNADKNAIA != null && (ILKBJOILFNA || BOBCHEBHEJK || !GHLDEFIBBCH()))
		{
			GHBMOGLGNPK(FJMLDLMKDJI(PLDNADKNAIA.Reason), PLDNADKNAIA.Error);
		}
	}

	private void CAHHMBCIIKH(IHNJFIOKOIH MOCNOCHBIGD, string PGJKIKKCAPJ)
	{
		FPMDKMGFNJP hGLJGDEFODG = HGLJGDEFODG;
		MHMNHHGDGPL();
		if (hGLJGDEFODG != null)
		{
			try
			{
				if (!hGLJGDEFODG.FFAOINALCFK(NGBEEPBMILL, CCKAKICGKCH.Nested))
				{
					hGLJGDEFODG.JNOLAMLOMEC(NGBEEPBMILL, CCKAKICGKCH.Nested);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg force settle failed avg={NGBEEPBMILL}: {ex.Message}");
			}
		}
		GHBMOGLGNPK(MOCNOCHBIGD, PGJKIKKCAPJ);
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (!CIAKIKCNICB)
		{
			return;
		}
		float num = Time.realtimeSinceStartup - FBKKALNAKOK;
		if (!ILKBJOILFNA)
		{
			EOBHHDNGACL -= MDIJHOFAPFM;
			if (EOBHHDNGACL <= 0f)
			{
				EOBHHDNGACL = 0.25f;
				if (!BOBCHEBHEJK && !GHLDEFIBBCH())
				{
					BOBCHEBHEJK = true;
					JFFBMCNFACI = Time.realtimeSinceStartup;
				}
				ILKBJOILFNA = BOBCHEBHEJK && KOGKAMJCNKM();
			}
			if (!ILKBJOILFNA && !BOBCHEBHEJK && num > 10f)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg start timeout avg={NGBEEPBMILL} wait={num:F1}s");
				CAHHMBCIIKH(IHNJFIOKOIH.Timeout, "avg start timeout");
				return;
			}
			if (!ILKBJOILFNA && BOBCHEBHEJK)
			{
				float num2 = Time.realtimeSinceStartup - JFFBMCNFACI;
				if (num2 > 30f)
				{
					ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg view prepare timeout avg={NGBEEPBMILL} wait={num2:F1}s");
					CAHHMBCIIKH(IHNJFIOKOIH.Timeout, "avg view prepare timeout");
					return;
				}
			}
		}
		if (num > 600f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg play timeout avg={NGBEEPBMILL} wait={num:F1}s");
			CAHHMBCIIKH(IHNJFIOKOIH.Timeout, "avg play timeout");
		}
	}

	private void GHBMOGLGNPK(IHNJFIOKOIH MOCNOCHBIGD, string PGJKIKKCAPJ)
	{
		if (ONDPLCENLEJ && HGLJGDEFODG != null)
		{
			HGLJGDEFODG.HFHGEMIDCCP(EADIPOMDBDN: false, LMMPDBDGJBO: false);
		}
		ONDPLCENLEJ = false;
		MHMNHHGDGPL();
		BHLDFIGIMBM++;
		CIAKIKCNICB = false;
		ILKBJOILFNA = false;
		EKFLPIDKOEB = true;
		BADEFDBIIJB = MOCNOCHBIGD;
		KGKMPPENDHP = PGJKIKKCAPJ ?? string.Empty;
		HGLJGDEFODG = null;
		if (MOCNOCHBIGD == IHNJFIOKOIH.Error)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"{OODNOOEJCHG} avg segment error avg={NGBEEPBMILL} err={KGKMPPENDHP}");
		}
	}

	public NACICFNIJMH()
		: this("[Cutscene]")
	{
	}

	private static IHNJFIOKOIH FJMLDLMKDJI(JOLFJKEJHFD MOCNOCHBIGD)
	{
		return MOCNOCHBIGD switch
		{
			JOLFJKEJHFD.Completed => IHNJFIOKOIH.Completed, 
			JOLFJKEJHFD.Skipped => IHNJFIOKOIH.Skipped, 
			JOLFJKEJHFD.Error => IHNJFIOKOIH.Error, 
			_ => IHNJFIOKOIH.Aborted, 
		};
	}

	public string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		FIMGJFKPPOO.Append("avg=").Append(NGBEEPBMILL);
		FIMGJFKPPOO.Append(" seq=").Append(BHLDFIGIMBM);
		FIMGJFKPPOO.Append(" running=").Append(CIAKIKCNICB);
		FIMGJFKPPOO.Append(" consumed=").Append(BOBCHEBHEJK);
		FIMGJFKPPOO.Append(" started=").Append(ILKBJOILFNA);
		FIMGJFKPPOO.Append(" done=").Append(EKFLPIDKOEB);
		FIMGJFKPPOO.Append(" result=").Append(BADEFDBIIJB.ToString());
		float num = (CIAKIKCNICB ? (Time.realtimeSinceStartup - FBKKALNAKOK) : 0f);
		FIMGJFKPPOO.Append(" elapsed=").Append(num.ToString("F1"));
		FIMGJFKPPOO.Append(" queued=").Append(JKIBHKHFDJL());
		if (!string.IsNullOrEmpty(KGKMPPENDHP))
		{
			FIMGJFKPPOO.Append(" err=").Append(KGKMPPENDHP);
		}
		return FIMGJFKPPOO.ToString();
	}

	public void GCOIBHGFMOC()
	{
		if (CIAKIKCNICB)
		{
			CAHHMBCIIKH(IHNJFIOKOIH.Aborted, string.Empty);
			return;
		}
		MHMNHHGDGPL();
		HGLJGDEFODG = null;
	}

	public NACICFNIJMH(string LDDGKDEBKFM)
	{
		OODNOOEJCHG = (string.IsNullOrEmpty(LDDGKDEBKFM) ? "[Cutscene]" : LDDGKDEBKFM);
	}

	private void MHMNHHGDGPL()
	{
		if (HGLJGDEFODG != null && FJCBEEGPAHB != null)
		{
			HGLJGDEFODG.HGOLLIJAOMA -= FJCBEEGPAHB;
		}
		FJCBEEGPAHB = null;
	}

	public void PADJHECFOCO(uint KANBFHACCCK)
	{
		PADJHECFOCO(KANBFHACCCK, null);
	}

	public bool PMEANKAEGJI(uint KANBFHACCCK, out string PGJKIKKCAPJ)
	{
		FPMDKMGFNJP fPMDKMGFNJP = PMOPOAMOAHO.KKEFBKJAOGA<FPMDKMGFNJP>();
		if (fPMDKMGFNJP == null)
		{
			PGJKIKKCAPJ = "avg system unavailable";
			return false;
		}
		return fPMDKMGFNJP.LALACNIHING(KANBFHACCCK, out PGJKIKKCAPJ);
	}
}
