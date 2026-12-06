using System;
using System.Runtime.CompilerServices;
using LitJson;

public class CAKPOMOKMLD : CBMJPGFPLMM
{
	public sealed class GCJDKOCDNKN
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

	private static GCJDKOCDNKN LNOMHKBHGLK(JsonData GLMFLEDLPEK)
	{
		GCJDKOCDNKN gCJDKOCDNKN = new GCJDKOCDNKN();
		if (GLMFLEDLPEK == null)
		{
			return gCJDKOCDNKN;
		}
		if (GLMFLEDLPEK.Keys.Contains("expression"))
		{
			gCJDKOCDNKN.EOKMEBKMKNC = GLMFLEDLPEK.get_Item("expression")?.ToString() ?? string.Empty;
		}
		return gCJDKOCDNKN;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.IIHDKEOFGGI(FGKBDPGEDFA, new CAKPOMOKMLD()) ?? (-1);
	}

	private static int DKDEBPFDBPC(PHKIDNIIPKM EGGMLHAMKEM, int ICFBCMFHCMB, string ECIOFFPAHHJ, string GLGNFCLLIKL)
	{
		EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[Expr] compile failed. site=condition, expr='{ECIOFFPAHHJ}', rc={ICFBCMFHCMB}({BELEAJNGHMK.LOBBEKICANH(ICFBCMFHCMB)}), detail={GLGNFCLLIKL}");
		return ICFBCMFHCMB;
	}

	public static int CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ, out DAKAJGCCAJL FJPEDDJOIPP)
	{
		FJPEDDJOIPP = null;
		PHKIDNIIPKM eGGMLHAMKEM = (HPAFDLBKJEA.GetService(typeof(PHKIDNIIPKM)) as PHKIDNIIPKM) ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (!(HPAFDLBKJEA.GetService(typeof(FHMLOLGIBEK)) is FHMLOLGIBEK aPLIDBADNJG))
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, -12, null, "ExpressionResolver service not found");
		}
		if (!(HPAFDLBKJEA.GetService(typeof(DOLLHDOAGFN)) is DOLLHDOAGFN dOLLHDOAGFN))
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, -13, null, "IExprRuntimeObjectProvider service not found");
		}
		GCJDKOCDNKN gCJDKOCDNKN = LNOMHKBHGLK(EANBKMBGOBJ);
		if (string.IsNullOrWhiteSpace(gCJDKOCDNKN.EOKMEBKMKNC))
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, -11, gCJDKOCDNKN.EOKMEBKMKNC, "params.expression is empty");
		}
		int num = AMEKGOKDMFO.KIEJAKPPPOK(gCJDKOCDNKN.EOKMEBKMKNC, aPLIDBADNJG, out var BKLOHHFDLFL, out var PGJKIKKCAPJ);
		if (num != 0 || BKLOHHFDLFL == null)
		{
			return DKDEBPFDBPC(eGGMLHAMKEM, (num == 0) ? (-3) : num, gCJDKOCDNKN.EOKMEBKMKNC, PGJKIKKCAPJ);
		}
		object bPNAMLNEDMJ = dOLLHDOAGFN.FMADHOMLJFA();
		FJPEDDJOIPP = new DAKAJGCCAJL(BKLOHHFDLFL, bPNAMLNEDMJ, eGGMLHAMKEM);
		return 0;
	}

	public CAKPOMOKMLD()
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

	public BPIGECPAGPF CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(HPAFDLBKJEA, EANBKMBGOBJ, out var FJPEDDJOIPP) != 0)
		{
			return null;
		}
		return FJPEDDJOIPP;
	}
}
