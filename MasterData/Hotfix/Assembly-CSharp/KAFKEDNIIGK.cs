using System;
using UnityEngine;

internal struct KAFKEDNIIGK
{
	public int FGCMPAFPBJP;

	public int KLCPEBDGJAM;

	public double AONBOMAEOHM;

	public double GBOCHNIMIFF;

	public double BIOCKGJNEOP;

	public bool LFLOHMENOJN;

	public static bool HLCMLHODOEA(MPLNILCIGMA JJHIEGJDPCP, int PCLNDLHAMKN, OKINAGCOKEO PJAICFJAHNK, int OLPFNENJJLB, bool LFLOHMENOJN, float FPOAABPGKHJ, int MGBMMFPNKKA, out KAFKEDNIIGK AFCNNBHAJKO)
	{
		AFCNNBHAJKO = default;
		AFCNNBHAJKO.LFLOHMENOJN = LFLOHMENOJN;
		AFCNNBHAJKO.BIOCKGJNEOP = (LFLOHMENOJN ? ((double)FPOAABPGKHJ) : ((double)PJAICFJAHNK.GNPBLFGJKDM / (double)OLPFNENJJLB));
		if (double.IsNaN(AFCNNBHAJKO.BIOCKGJNEOP) || double.IsInfinity(AFCNNBHAJKO.BIOCKGJNEOP) || AFCNNBHAJKO.BIOCKGJNEOP <= 0.0)
		{
			return false;
		}
		if (!LFLOHMENOJN)
		{
			AFCNNBHAJKO.FGCMPAFPBJP = (AFCNNBHAJKO.KLCPEBDGJAM = (PCLNDLHAMKN + 2) * OLPFNENJJLB);
			AFCNNBHAJKO.AONBOMAEOHM = ((double)JJHIEGJDPCP.MDLJCPCEJCM * (double)PCLNDLHAMKN - 1.5) * (double)PJAICFJAHNK.GNPBLFGJKDM;
			AFCNNBHAJKO.GBOCHNIMIFF = ((double)JJHIEGJDPCP.JNMGEKPDOCF * (double)PCLNDLHAMKN - 1.5) * (double)PJAICFJAHNK.GNPBLFGJKDM;
			return true;
		}
		double num = Math.Floor(((double)JJHIEGJDPCP.MDLJCPCEJCM * (double)PCLNDLHAMKN - 0.5) * (double)PJAICFJAHNK.GNPBLFGJKDM / AFCNNBHAJKO.BIOCKGJNEOP) - 1.0;
		double num2 = Math.Floor(((double)JJHIEGJDPCP.JNMGEKPDOCF * (double)PCLNDLHAMKN - 0.5) * (double)PJAICFJAHNK.GNPBLFGJKDM / AFCNNBHAJKO.BIOCKGJNEOP) - 1.0;
		double num3 = Math.Ceiling(((double)JJHIEGJDPCP.MDLJCPCEJCM * (double)PCLNDLHAMKN + (double)PCLNDLHAMKN - 0.5) * (double)PJAICFJAHNK.GNPBLFGJKDM / AFCNNBHAJKO.BIOCKGJNEOP) + 1.0;
		double num4 = Math.Ceiling(((double)JJHIEGJDPCP.JNMGEKPDOCF * (double)PCLNDLHAMKN + (double)PCLNDLHAMKN - 0.5) * (double)PJAICFJAHNK.GNPBLFGJKDM / AFCNNBHAJKO.BIOCKGJNEOP) + 1.0;
		double num5 = num3 - num;
		double num6 = num4 - num2;
		if (double.IsNaN(num5) || double.IsNaN(num6) || Math.Abs(num) > 2147483647.0 || Math.Abs(num2) > 2147483647.0 || Math.Abs(num3) > 2147483647.0 || Math.Abs(num4) > 2147483647.0 || num5 < 2.0 || num6 < 2.0 || num5 > (double)MGBMMFPNKKA || num6 > (double)MGBMMFPNKKA)
		{
			return false;
		}
		AFCNNBHAJKO.FGCMPAFPBJP = (int)num5;
		AFCNNBHAJKO.KLCPEBDGJAM = (int)num6;
		AFCNNBHAJKO.AONBOMAEOHM = num * AFCNNBHAJKO.BIOCKGJNEOP;
		AFCNNBHAJKO.GBOCHNIMIFF = num2 * AFCNNBHAJKO.BIOCKGJNEOP;
		return true;
	}

	public Vector4 KKFOBHAFBCN(KAFKEDNIIGK IMJEPJKHLDA)
	{
		return new Vector4((float)((double)IMJEPJKHLDA.FGCMPAFPBJP * IMJEPJKHLDA.BIOCKGJNEOP / ((double)FGCMPAFPBJP * BIOCKGJNEOP)), (float)((double)IMJEPJKHLDA.KLCPEBDGJAM * IMJEPJKHLDA.BIOCKGJNEOP / ((double)KLCPEBDGJAM * BIOCKGJNEOP)), (float)((IMJEPJKHLDA.AONBOMAEOHM - AONBOMAEOHM) / ((double)FGCMPAFPBJP * BIOCKGJNEOP)), (float)((IMJEPJKHLDA.GBOCHNIMIFF - GBOCHNIMIFF) / ((double)KLCPEBDGJAM * BIOCKGJNEOP)));
	}

	public Vector2 NGBLNLGPNLH(MPLNILCIGMA JJHIEGJDPCP, Vector2Int CKEMGEALLMA, float KFGMKBJHBGB, float NECKPKCEBJM, int PCLNDLHAMKN, float GNPBLFGJKDM)
	{
		if (!LFLOHMENOJN)
		{
			return HDMKNBDJLEA.NGBLNLGPNLH(CKEMGEALLMA, KFGMKBJHBGB, NECKPKCEBJM, PCLNDLHAMKN);
		}
		double num = ((double)JJHIEGJDPCP.MDLJCPCEJCM * (double)PCLNDLHAMKN + (double)CKEMGEALLMA.x - 0.5 + (double)KFGMKBJHBGB) * (double)GNPBLFGJKDM;
		return new Vector2(y: (float)((((double)JJHIEGJDPCP.JNMGEKPDOCF * (double)PCLNDLHAMKN + (double)CKEMGEALLMA.y - 0.5 + (double)NECKPKCEBJM) * (double)GNPBLFGJKDM - GBOCHNIMIFF) / ((double)KLCPEBDGJAM * BIOCKGJNEOP)), x: (float)((num - AONBOMAEOHM) / ((double)FGCMPAFPBJP * BIOCKGJNEOP)));
	}

	public static bool BBMGICGIPOI(double AONBOMAEOHM, double GBOCHNIMIFF, double IPECNGCHNGO, double KNANNLAAHBJ, float GNPBLFGJKDM, int OLPFNENJJLB, bool LFLOHMENOJN, float FPOAABPGKHJ, int MGBMMFPNKKA, out KAFKEDNIIGK AFCNNBHAJKO)
	{
		AFCNNBHAJKO = default;
		double num = (LFLOHMENOJN ? ((double)FPOAABPGKHJ) : ((double)GNPBLFGJKDM / (double)OLPFNENJJLB));
		double num2 = (LFLOHMENOJN ? 0.0 : (-1.5 * (double)GNPBLFGJKDM));
		if (double.IsNaN(num) || double.IsInfinity(num) || num <= 0.0)
		{
			return false;
		}
		double num3 = Math.Floor((AONBOMAEOHM - num2) / num) - 1.0;
		double num4 = Math.Floor((GBOCHNIMIFF - num2) / num) - 1.0;
		double num5 = Math.Ceiling((IPECNGCHNGO - num2) / num) + 1.0;
		double num6 = Math.Ceiling((KNANNLAAHBJ - num2) / num) + 1.0;
		double num7 = num5 - num3;
		double num8 = num6 - num4;
		if (double.IsNaN(num7) || double.IsNaN(num8) || Math.Abs(num3) > 2147483647.0 || Math.Abs(num4) > 2147483647.0 || Math.Abs(num5) > 2147483647.0 || Math.Abs(num6) > 2147483647.0 || num7 < 2.0 || num8 < 2.0 || num7 > (double)MGBMMFPNKKA || num8 > (double)MGBMMFPNKKA)
		{
			return false;
		}
		AFCNNBHAJKO.FGCMPAFPBJP = (int)num7;
		AFCNNBHAJKO.KLCPEBDGJAM = (int)num8;
		AFCNNBHAJKO.AONBOMAEOHM = num2 + num3 * num;
		AFCNNBHAJKO.GBOCHNIMIFF = num2 + num4 * num;
		AFCNNBHAJKO.BIOCKGJNEOP = num;
		AFCNNBHAJKO.LFLOHMENOJN = LFLOHMENOJN;
		return true;
	}
}
