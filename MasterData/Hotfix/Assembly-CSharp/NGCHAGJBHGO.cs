using System;
using System.Runtime.CompilerServices;
using LitJson;

public class NGCHAGJBHGO : DDPOKCJKIIF
{
	public sealed class APLBHGLHDDN
	{
		[CompilerGenerated]
		private string OMGKMLPPLGL__BackingField = string.Empty;

		public string EOKMEBKMKNC
		{
			[CompilerGenerated]
			get
			{
				return OMGKMLPPLGL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				OMGKMLPPLGL__BackingField = value;
			}
		}
	}

	public static readonly string FGKBDPGEDFA = "expression";

	public MLDEKKGCFHG CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(HPAFDLBKJEA, EANBKMBGOBJ, out var LLMJBLCIHEN) != 0)
		{
			return null;
		}
		return LLMJBLCIHEN;
	}

	public static int CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ, out HGDIJFEMECL LLMJBLCIHEN)
	{
		LLMJBLCIHEN = null;
		PHKIDNIIPKM eGGMLHAMKEM = (HPAFDLBKJEA.GetService(typeof(PHKIDNIIPKM)) as PHKIDNIIPKM) ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (!(HPAFDLBKJEA.GetService(typeof(FHMLOLGIBEK)) is FHMLOLGIBEK aPLIDBADNJG))
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, -12, null, "ExpressionResolver service not found");
		}
		if (!(HPAFDLBKJEA.GetService(typeof(DOLLHDOAGFN)) is DOLLHDOAGFN dOLLHDOAGFN))
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, -13, null, "IExprRuntimeObjectProvider service not found");
		}
		APLBHGLHDDN aPLBHGLHDDN = LNOMHKBHGLK(EANBKMBGOBJ);
		if (string.IsNullOrWhiteSpace(aPLBHGLHDDN.EOKMEBKMKNC))
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, -11, aPLBHGLHDDN.EOKMEBKMKNC, "params.expression is empty");
		}
		int num = AMEKGOKDMFO.KIEJAKPPPOK(aPLBHGLHDDN.EOKMEBKMKNC, aPLIDBADNJG, out var BKLOHHFDLFL, out var PGJKIKKCAPJ);
		if (num != 0 || BKLOHHFDLFL == null)
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, (num == 0) ? (-3) : num, aPLBHGLHDDN.EOKMEBKMKNC, PGJKIKKCAPJ);
		}
		object bPNAMLNEDMJ = dOLLHDOAGFN.FMADHOMLJFA();
		LLMJBLCIHEN = new HGDIJFEMECL(BKLOHHFDLFL, bPNAMLNEDMJ, eGGMLHAMKEM);
		return 0;
	}

	private static int DKDEBPFDBPC(PHKIDNIIPKM EGGMLHAMKEM, int ICFBCMFHCMB, string ECIOFFPAHHJ, string GLGNFCLLIKL)
	{
		EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[Expr] compile failed. site=utility_scorer, expr='{ECIOFFPAHHJ}', rc={ICFBCMFHCMB}({BELEAJNGHMK.LOBBEKICANH(ICFBCMFHCMB)}), detail={GLGNFCLLIKL}");
		return ICFBCMFHCMB;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.ODMBGDJNCFO(FGKBDPGEDFA, new NGCHAGJBHGO()) ?? (-1);
	}

	private static APLBHGLHDDN LNOMHKBHGLK(JsonData GLMFLEDLPEK)
	{
		APLBHGLHDDN aPLBHGLHDDN = new APLBHGLHDDN();
		if (GLMFLEDLPEK == null)
		{
			return aPLBHGLHDDN;
		}
		if (GLMFLEDLPEK.Keys.Contains("expression"))
		{
			aPLBHGLHDDN.EOKMEBKMKNC = GLMFLEDLPEK.get_Item("expression")?.ToString() ?? string.Empty;
		}
		return aPLBHGLHDDN;
	}

	public NGCHAGJBHGO()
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
