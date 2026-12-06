using System.Runtime.CompilerServices;
using UnityEngine;

public class GNDONMEJGAK : FINLDMHGPLB
{
	private IKDBLFHJGFF FMHPDAGHICM;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool JCECOLIPJCB;

	public IKDBLFHJGFF JJPDIFGCGDP => FMHPDAGHICM;

	[CompilerGenerated]
	private void BKIPOLHLCDC(bool DMABCFMOFHP, Vector3 HIBJHKBGELE, Vector3 KJHBGFCCFCE)
	{
		JCECOLIPJCB = true;
	}

	private static uint CNFENOOFPOH()
	{
		return 90031u;
	}

	public void HEIOIBOCHLK(IKDBLFHJGFF FMHPDAGHICM)
	{
		if (!FMHPDAGHICM.MAOHHLJACDI.NFPCBJLKFBL)
		{
			JCECOLIPJCB = true;
			return;
		}
		JCECOLIPJCB = false;
		this.FMHPDAGHICM = FMHPDAGHICM;
		HBEDBKCMDME jHANAKEJDOP = HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.Death, "DzDie");
		BDMBBEEBBJP bDMBBEEBBJP = FMHPDAGHICM.MAOHHLJACDI;
		if (bDMBBEEBBJP.KFBECIBMOEF.LBLJLJPFHBO is IGPKMIFFAOA iGPKMIFFAOA)
		{
			iGPKMIFFAOA.BFJDOMEGHFN();
			iGPKMIFFAOA.DBGKHNGINKA(new NOMJMHHEKPD(bDMBBEEBBJP.KFBECIBMOEF, jHANAKEJDOP, (bool DMABCFMOFHP, Vector3 HIBJHKBGELE, Vector3 KJHBGFCCFCE) =>
			{
				JCECOLIPJCB = true;
			}));
		}
	}

	public void INABELFAFKF()
	{
		FMHPDAGHICM?.FPNPPHIPMGF(HAMJCPFIONN: false);
		FMHPDAGHICM = null;
		JCECOLIPJCB = false;
	}

	public GNDONMEJGAK()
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

	public bool KNPLAOBJHMM()
	{
		return JCECOLIPJCB;
	}

	public void CMDIPCEEPHO()
	{
		FMHPDAGHICM = null;
		JCECOLIPJCB = false;
	}
}
