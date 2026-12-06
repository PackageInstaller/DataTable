using LogEngine;
using UnityEngine;

public class LJGJMOIJNAI : BGNHLBBMIAL
{
	private uint KKCEFCMAOEJ;

	private GIMAAMJCJAN KFMKGGBNAFL;

	private KKNLEHECDDI OCPFDHMPKOJ;

	private uint ACKJBMFBEEG;

	private string OCBGBMHHFBI;

	protected override uint KOADEIGFGMP => KKCEFCMAOEJ;

	public override bool LCNBMABLKPC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void OIOLHCBPMND(JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC BJKGGEDKHJI)
	{
		OCPFDHMPKOJ?.MNHHGIJABFP(ACKJBMFBEEG);
	}

	public override void KDOAIAJNBPB(uint OHIEAEDCIGB)
	{
		if (OCBGBMHHFBI != null && KFMKGGBNAFL?.GAFOABADINF != null)
		{
			BNDOBNBJFBP bNDOBNBJFBP = KFMKGGBNAFL.GAFOABADINF;
			Vector3 vector = new Vector3((float)bNDOBNBJFBP.IKJFNPEOLAC / 100f, (float)bNDOBNBJFBP.GDHJNDIODKJ / 100f, (float)bNDOBNBJFBP.EBPAPNPPMIB / 100f);
			string text = "none";
			if (IFDFPIGHBAG.DGCEFLMMBHK(KKCEFCMAOEJ, out var OPADFCOKLIM))
			{
				text = $"{OPADFCOKLIM} dist={Vector3.Distance(vector, OPADFCOKLIM):F2}";
			}
			LoggerHelper.Info($"[SkillPosProbe] cast seq={OHIEAEDCIGB} idx={IAFJDOGNNLM.JFDBEBMJNEE} skill={KFMKGGBNAFL.BOEJKPDMCBH} elem={KKCEFCMAOEJ} source_pos={vector} lastSentMove={text} {OCBGBMHHFBI}");
		}
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
	}

	public LJGJMOIJNAI DIHELCKGLOJ(string LJGELPJMBIE)
	{
		OCBGBMHHFBI = LJGELPJMBIE;
		return this;
	}

	protected override void MHEEICBDOEE()
	{
		OCBGBMHHFBI = null;
		KFMKGGBNAFL = null;
		KKCEFCMAOEJ = 0u;
		OCPFDHMPKOJ?.FNEJCNMKLII(ACKJBMFBEEG);
		OCPFDHMPKOJ = null;
		ACKJBMFBEEG = 0u;
	}

	internal LJGJMOIJNAI JBLPBJHFJMP(KKNLEHECDDI CPKFOMPAIPO, uint EAIDALAKIFB)
	{
		OCPFDHMPKOJ = CPKFOMPAIPO;
		ACKJBMFBEEG = EAIDALAKIFB;
		return this;
	}

	public LJGJMOIJNAI FEFCMDCNIAL(uint MKCJOCBBDMM, uint CMIJCFHPPEM, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		KKCEFCMAOEJ = MKCJOCBBDMM;
		KFMKGGBNAFL = new GIMAAMJCJAN
		{
			BOEJKPDMCBH = CMIJCFHPPEM,
			GAFOABADINF = OPADFCOKLIM.AEMJODJAIPA(LLKOLAIIBDB)
		};
		return this;
	}

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	public override void AIIBAAAOEDI()
	{
	}

	public unsafe LJGJMOIJNAI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE3*/;
	}

	protected override void BLDAIEKGHJG()
	{
	}

	public override void EJKACELDLFE()
	{
		JIGGOPONGPN(new MEEAPLAMAPD
		{
			AMOOGBFOCCJ = KFMKGGBNAFL
		});
	}
}
