using System.Collections.Generic;

public class JIJEECBALLF : FMABEJIKOKB, IAOOPEPOJDO
{
	private List<BDMBBEEBBJP> BNCPNBFJPAG;

	public override void Destroy()
	{
		if (BNCPNBFJPAG == null)
		{
			return;
		}
		for (int num = BNCPNBFJPAG.Count - 1; num >= 0; num--)
		{
			BDMBBEEBBJP bDMBBEEBBJP = BNCPNBFJPAG.get_Item(num);
			if (!DMAIBPDOCDD.FCFADJCFOJB.CHMKFCJJFKB(bDMBBEEBBJP))
			{
				DMAIBPDOCDD.LJDOEGJAKGD.MBKMLPEAIHL(bDMBBEEBBJP);
			}
			else
			{
				bDMBBEEBBJP.FPNPPHIPMGF(ICKNDEEKFDO.Destroy);
			}
			BNCPNBFJPAG.RemoveAt(num);
		}
	}

	public override void Init()
	{
	}

	public JIJEECBALLF(BDMBBEEBBJP AGFOOEIJDHF)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
	}

	public void BBFDDONONDH(bool KOIOGLNOFPH = false)
	{
		if ((BNCPNBFJPAG == null || KOIOGLNOFPH) && GIHKAGKCKEL.EECLMFDFDOC != null)
		{
			BNCPNBFJPAG = EEBCFOMKKJE.HJPHCPDCBMN(GIHKAGKCKEL.EECLMFDFDOC.ILMDPHKJLCP.FMJNPOFJCNJ);
		}
	}
}
