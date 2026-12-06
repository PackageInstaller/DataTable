using GF2.FixedMath;
using UnityEngine;

public class KLJJGILAHIC : BGNHLBBMIAL
{
	private uint KKCEFCMAOEJ;

	private JFMMLKABKLD JHCFGJAKCLM;

	private APIAHJFDKDN AFIOCBMLGAF;

	private AHNFHIDJHDG.FKPMILDLIIG ELKJBAKAMBH;

	protected override uint KOADEIGFGMP => KKCEFCMAOEJ;

	public uint OEGEIPJPMFH => JHCFGJAKCLM?.OEGEIPJPMFH ?? 0;

	protected internal override bool KCLLOMLOGLL
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override bool LCNBMABLKPC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void KDOAIAJNBPB(uint OHIEAEDCIGB)
	{
		(AFIOCBMLGAF as FOADDLDEPIB)?.GOEIPIKOIPH(ELKJBAKAMBH, OHIEAEDCIGB, IAFJDOGNNLM.JFDBEBMJNEE);
	}

	public KLJJGILAHIC FEFCMDCNIAL(uint MKCJOCBBDMM, uint LICLLHBLMAP, uint GLMHFKJLMDP, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, int MKCAADAFKOB = 1, APIAHJFDKDN JGGBFMLCDFH = null)
	{
		KKCEFCMAOEJ = MKCJOCBBDMM;
		AFIOCBMLGAF = JGGBFMLCDFH;
		ELKJBAKAMBH = null;
		JHCFGJAKCLM = new JFMMLKABKLD
		{
			OEGEIPJPMFH = LICLLHBLMAP,
			OMPKIALFHKL = GLMHFKJLMDP,
			EPAKOPAEEKK = OPADFCOKLIM.AEMJODJAIPA(LLKOLAIIBDB),
			LJNFKBBOJOI = MKCAADAFKOB,
			KJIAAEAEOKF = fix64.KPIDMNAKHIJ(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(LLKOLAIIBDB.eulerAngles.x), JDOHLMPODPI.HHFMPOOCNNB))
		};
		return this;
	}

	public unsafe KLJJGILAHIC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE3*/;
	}

	protected override bool FEIBPPLPJJF()
	{
		return true;
	}

	protected override void MHEEICBDOEE()
	{
		JHCFGJAKCLM = null;
		AFIOCBMLGAF = null;
		KKCEFCMAOEJ = 0u;
		ELKJBAKAMBH = null;
	}

	public override void EJKACELDLFE()
	{
		JIGGOPONGPN(new MEEAPLAMAPD
		{
			MGKGKLHBNBM = JHCFGJAKCLM
		});
	}

	public override void AIIBAAAOEDI()
	{
		if (JHCFGJAKCLM != null && JHCFGJAKCLM.LJNFKBBOJOI > 0)
		{
			if (AFIOCBMLGAF is FOADDLDEPIB fOADDLDEPIB)
			{
				fOADDLDEPIB.MDICNPOOOEN((uint)JHCFGJAKCLM.LJNFKBBOJOI, out ELKJBAKAMBH);
			}
			else
			{
				AFIOCBMLGAF?.OBOHAPIECNH((uint)JHCFGJAKCLM.LJNFKBBOJOI);
			}
		}
	}

	protected override void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
		(AFIOCBMLGAF as FOADDLDEPIB)?.LKLDDHGGCOB(ELKJBAKAMBH, IAFJDOGNNLM.CKGCAOMHEGM, IAFJDOGNNLM.JFDBEBMJNEE);
	}

	protected override void BLDAIEKGHJG()
	{
		if (ELKJBAKAMBH != null)
		{
			(AFIOCBMLGAF as FOADDLDEPIB)?.BKDDJIDBBMI(ELKJBAKAMBH);
			ELKJBAKAMBH = null;
		}
	}
}
