using System.Collections.Generic;
using CommonFrameWork;

public class OCOCKFDNDFL : DMGCIIOCOKF
{
	private JMMDAPJDKHB.JFIHFKOCMFJ.BPNALJJHPND MEBDPEGBBNL;

	public void NHEKPBLPFAF(JMMDAPJDKHB PEEGOPNOPKC)
	{
		MEBDPEGBBNL = PEEGOPNOPKC.EELEHDBEBCD;
		switch (MEBDPEGBBNL.FIJBLEAOANN)
		{
		case JMMDAPJDKHB.JFIHFKOCMFJ.KNDECHMMAJK.Move:
		case JMMDAPJDKHB.JFIHFKOCMFJ.KNDECHMMAJK.Combat:
			Singleton<EJNANJKMKOA>.Instance.GHLPFIHIDLK(MEBDPEGBBNL.MDCLOOEMMDH);
			break;
		case JMMDAPJDKHB.JFIHFKOCMFJ.KNDECHMMAJK.Spawn:
			Singleton<EJNANJKMKOA>.Instance.JGCDNIJEEOK(MEBDPEGBBNL.MDCLOOEMMDH);
			break;
		}
	}

	public NHBONKELLDN MFNGNLCPNOP(JMMDAPJDKHB PEEGOPNOPKC)
	{
		MEBDPEGBBNL = PEEGOPNOPKC.EELEHDBEBCD;
		NHBONKELLDN result = null;
		switch (MEBDPEGBBNL.FIJBLEAOANN)
		{
		case JMMDAPJDKHB.JFIHFKOCMFJ.KNDECHMMAJK.Move:
		{
			EGGDPBHKNPM eGGDPBHKNPM = MEBDPEGBBNL.MDCLOOEMMDH;
			result = new DJNLPLDFNIC
			{
				AOOILNFMBNF = eGGDPBHKNPM.BJHIGAPDGBP,
				AFJJCIPLENL = new List<uint>(MEBDPEGBBNL.FEMPIBKLDFC)
			};
			break;
		}
		case JMMDAPJDKHB.JFIHFKOCMFJ.KNDECHMMAJK.Combat:
			result = new LFLOLJNLHJP
			{
				AOOILNFMBNF = MEBDPEGBBNL.MDCLOOEMMDH.BJHIGAPDGBP
			};
			break;
		case JMMDAPJDKHB.JFIHFKOCMFJ.KNDECHMMAJK.Spawn:
			result = new DBGPPAPOINN
			{
				AOOILNFMBNF = MEBDPEGBBNL.MDCLOOEMMDH.BJHIGAPDGBP,
				AJPABMNHDIN = MEBDPEGBBNL.MDCLOOEMMDH.HADINCFPJCC
			};
			break;
		}
		return result;
	}

	public OCOCKFDNDFL()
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
