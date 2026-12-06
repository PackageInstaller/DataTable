using System;
using System.Runtime.CompilerServices;

public class GDLIBMKHKOO : EEMLEKMCKEM
{
	private const string BBKOLKAHCBB = "Assets/_UI/UIRes/Atlas/ES/Inter/";

	private string GJPCNLBBHHM;

	private string KMBLCGHCCPD;

	private string DNNLDCAECKN;

	private bool FOFAMBPCJJO;

	private bool JILLKCEDHOB;

	[CompilerGenerated]
	private readonly GDAAKJNLGEB IICMKGFFPDK__BackingField;

	[CompilerGenerated]
	private readonly int KLLJOIFOLFF__BackingField;

	public GDAAKJNLGEB BIJBHFFLLCI
	{
		[CompilerGenerated]
		get
		{
			return IICMKGFFPDK__BackingField;
		}
	}

	public uint FCILFNOMKLC => BIJBHFFLLCI?.FCILFNOMKLC ?? 0;

	public int OCMHMBMOHJI
	{
		[CompilerGenerated]
		get
		{
			return KLLJOIFOLFF__BackingField;
		}
	}

	public unsafe override void ABBBNCGFAON(NOIBENINIII BMFFCINIJCG, EEMLEKMCKEM JKJCIBCJEDH)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/* unchecked((long)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		*(_003F*)(nint)/*Error near IL_0009: Stack underflow*/ = /*Error near IL_0009: Stack underflow*/;
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe override int HAAMHFDLLGF()
	{
		//IL_0004: Expected I, but got F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(IntPtr*)(nint)/*Error near IL_0004: Stack underflow*/ = (IntPtr)(float)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override bool DDJOICBAOMO(NOIBENINIII OLIOHPIGCIM)
	{
		return true;
	}

	internal bool OLHBFFOLOIM(GDLIBMKHKOO FAGMGGJEEDO)
	{
		if (BIJBHFFLLCI == FAGMGGJEEDO.BIJBHFFLLCI && OCMHMBMOHJI == FAGMGGJEEDO.OCMHMBMOHJI && GJPCNLBBHHM == FAGMGGJEEDO.GJPCNLBBHHM && KMBLCGHCCPD == FAGMGGJEEDO.KMBLCGHCCPD && DNNLDCAECKN == FAGMGGJEEDO.DNNLDCAECKN && FOFAMBPCJJO == FAGMGGJEEDO.FOFAMBPCJJO)
		{
			return JILLKCEDHOB == FAGMGGJEEDO.JILLKCEDHOB;
		}
		return false;
	}

	public override bool FOALNJPDLOJ(out string PNGCMDKCJHK)
	{
		PNGCMDKCJHK = ((BIJBHFFLLCI == null || BIJBHFFLLCI.KAGLPGPKCOF == 0) ? null : LKPKEOCIFAI.JONDELDPKFK?.GetDataById(BIJBHFFLLCI.KAGLPGPKCOF))?.GPCAEFFCAME ?? string.Empty;
		if (string.IsNullOrEmpty(PNGCMDKCJHK))
		{
			return false;
		}
		PNGCMDKCJHK = PNGCMDKCJHK.Replace('\\', '/');
		if (!PNGCMDKCJHK.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
		{
			PNGCMDKCJHK = "Assets/_UI/UIRes/Atlas/ES/Inter/" + PNGCMDKCJHK;
		}
		if (!PNGCMDKCJHK.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
		{
			PNGCMDKCJHK += ".png";
		}
		return true;
	}

	public override string AKGAKMDGDOC()
	{
		if (!string.IsNullOrEmpty(BIJBHFFLLCI?.DHIGMFKMCOD?.EFBNCCHMFCE))
		{
			return BIJBHFFLLCI.DHIGMFKMCOD.EFBNCCHMFCE;
		}
		if (FCILFNOMKLC == 0)
		{
			return string.Empty;
		}
		return $"Dialog {FCILFNOMKLC}";
	}

	public override int OIHOGHDOJED()
	{
		return OCMHMBMOHJI;
	}

	public override bool IJPDPFMMIHM(out uint JIIPEPEMJPO)
	{
		JIIPEPEMJPO = BIJBHFFLLCI?.BJJDGJBHGNC ?? 0;
		return JIIPEPEMJPO != 0;
	}

	public override bool EKCAGFBKGCJ(NOIBENINIII BMFFCINIJCG)
	{
		if (BIJBHFFLLCI == null || FCILFNOMKLC == 0)
		{
			return false;
		}
		PANLIJLPDPN pANLIJLPDPN = JCFBEKBMEJI.KPCHLEACNCP;
		if (BIJBHFFLLCI.GADIGGGKFGK != 1 && pANLIJLPDPN != null && pANLIJLPDPN.PNFHMBMMCCI(FCILFNOMKLC))
		{
			return false;
		}
		return LAGNECEFGEM.EKCAGFBKGCJ(BMFFCINIJCG);
	}

	public GDLIBMKHKOO(HPFLMPOKJEN GBNBIBBFHED, GDAAKJNLGEB PNPEFKDPOMP, int AKHBNIAPDDF)
		: base(GBNBIBBFHED)
	{
		IICMKGFFPDK__BackingField = PNPEFKDPOMP;
		KLLJOIFOLFF__BackingField = AKHBNIAPDDF;
		NNEDFELJKLC = 0;
		EMFODEOIFCL();
	}

	private void EMFODEOIFCL()
	{
		string gJPCNLBBHHM = AKGAKMDGDOC();
		FOALNJPDLOJ(out var PNGCMDKCJHK);
		string dNNLDCAECKN = string.Empty;
		bool flag = false;
		bool jILLKCEDHOB = false;
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (IJPDPFMMIHM(out var JIIPEPEMJPO) && lKPOBDHKNKA != null && lKPOBDHKNKA.KMPCABJPFMF(JIIPEPEMJPO, out var NLNIODAMACF) && NLNIODAMACF != null)
		{
			flag = NLNIODAMACF.BFNMHCFDELN == PABGMDOBDPM.CanFinish || NLNIODAMACF.BFNMHCFDELN == PABGMDOBDPM.Finished;
			if (!flag)
			{
				MILELMBOCLO mILELMBOCLO = lKPOBDHKNKA.HGDPGLJBLDN();
				jILLKCEDHOB = mILELMBOCLO.AFFJPPPMDLD && mILELMBOCLO.DBOHNGAAECE == JIIPEPEMJPO;
				if (OOJNGADBFIK.DDKIEOPNEJF(NLNIODAMACF, out var ONKHCFCMHDE))
				{
					dNNLDCAECKN = ONKHCFCMHDE.GKDIGOENCBN;
				}
			}
		}
		GJPCNLBBHHM = gJPCNLBBHHM;
		KMBLCGHCCPD = PNGCMDKCJHK;
		DNNLDCAECKN = dNNLDCAECKN;
		FOFAMBPCJJO = flag;
		JILLKCEDHOB = jILLKCEDHOB;
	}
}
