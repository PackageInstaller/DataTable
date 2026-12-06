using System;
using System.Collections.Generic;
using System.Text;
using LogEngine;

public static class OPGEMJGJBOP
{
	public static bool JEKKLONAJKK;

	public static bool FKJALPEMAHL = true;

	public static bool IBJCBIIMOOI;

	public static int OIONPMGFGGK = 200;

	private static readonly List<string> NFLNAENJKDC = new List<string>(256);

	private static long NJGHKFICDFN;

	public static int PLOJGEPEHHL => NFLNAENJKDC.Count;

	public static void NIJCKENBIHJ()
	{
		NFLNAENJKDC.Clear();
	}

	public static void MKDOAJAIFLE(long OOAENABFEOF, long GHGJPMOFGHM)
	{
		if (JEKKLONAJKK)
		{
			KIPLBJAPPDH("SEQCLAMP target=" + OOAENABFEOF + " reported=" + GHGJPMOFGHM + " back=" + (GHGJPMOFGHM - OOAENABFEOF));
		}
	}

	public static void MJIBDFACMOB(long FFPFENOIJCO, long MKEMAJFGGCH, int MELIKDJGGAL)
	{
		if (JEKKLONAJKK)
		{
			KIPLBJAPPDH("REJECT rtt=" + FFPFENOIJCO + " offset=" + MKEMAJFGGCH + " max=" + MELIKDJGGAL);
		}
	}

	public static void GMNLNKKLJIA(long FFPFENOIJCO, int GCPLHFECJOI, int DDNKILICPNC, long FAONJDCJNGO, long GJBIFOELMHA, long BMFEBICEKDB, int KIGCHBFFFPJ, long HFMBJJFPGFD)
	{
		if (JEKKLONAJKK)
		{
			KIPLBJAPPDH("EMA rtt=" + FFPFENOIJCO + " samples=" + GCPLHFECJOI + "/take=" + DDNKILICPNC + " measured=" + FAONJDCJNGO + " eff=" + GJBIFOELMHA + "->" + BMFEBICEKDB + " dEff=" + (BMFEBICEKDB - GJBIFOELMHA) + " alpha=" + KIGCHBFFFPJ + "/1000" + " applied=" + HFMBJJFPGFD + " err=" + (BMFEBICEKDB - HFMBJJFPGFD));
		}
	}

	private static void KIPLBJAPPDH(string NNMMEPDOHAB)
	{
		string[] array = new string[5]
		{
			DateTime.Now.ToString("HH:mm:ss.fff"),
			" #",
			null,
			null,
			null
		};
		long num = ++NJGHKFICDFN;
		array[2] = num.ToString();
		array[3] = " ";
		array[4] = NNMMEPDOHAB;
		string text = string.Concat(array);
		NFLNAENJKDC.Add(text);
		int num2 = ((OIONPMGFGGK < 16) ? 16 : OIONPMGFGGK);
		if (NFLNAENJKDC.Count > num2)
		{
			NFLNAENJKDC.RemoveRange(0, NFLNAENJKDC.Count - num2);
		}
		if (FKJALPEMAHL)
		{
			LoggerHelper.Info("[DarKovTimeSync] " + text);
		}
	}

	public static void JLDEADOIBLM(long KFEHHOBEFCD, long NHEGDIIJCCL, int PEBLDHEGMCB, long MILGPABFDAP, long DIIACNDBBAD, long JNHENNBEPJA, bool NAFKNJLCOMN)
	{
		if (JEKKLONAJKK && IBJCBIIMOOI)
		{
			KIPLBJAPPDH("ADV dt=" + KFEHHOBEFCD + " err=" + NHEGDIIJCCL + " rate=" + PEBLDHEGMCB + "/1000" + " adjust=" + MILGPABFDAP + " applied=" + DIIACNDBBAD + "->" + JNHENNBEPJA + (NAFKNJLCOMN ? " clamped" : string.Empty));
		}
	}

	public static void GGMBBFPLMHH(long FFPFENOIJCO, long MKEMAJFGGCH)
	{
		if (JEKKLONAJKK)
		{
			KIPLBJAPPDH("RESET rtt=" + FFPFENOIJCO + " offset=" + MKEMAJFGGCH + " (applied 直接置位, 无平滑)");
		}
	}

	public static void BPGPOJBAKOJ(long PKNKLGOHBAK, long OAOGNLALFOE, long LDKEBFLMFBD, int CLAJAFLEIKJ, long AHOPDOPMFGD, long BFHGANIBJJJ, long NHMEMBNNECF, long AHKKPINPPFB)
	{
		if (JEKKLONAJKK)
		{
			KIPLBJAPPDH("NEED raw=" + PKNKLGOHBAK + " need=" + OAOGNLALFOE + " offBefore=" + LDKEBFLMFBD + " n=" + CLAJAFLEIKJ + " bud=" + AHOPDOPMFGD + "->" + BFHGANIBJJJ + " lead=" + NHMEMBNNECF + "->" + AHKKPINPPFB + ((AHKKPINPPFB >= NHMEMBNNECF) ? " (up:instant)" : " (down:smooth)"));
		}
	}

	public static string ENBHNMMMHKA(int CHFMIEDODMG)
	{
		if (CHFMIEDODMG < 1)
		{
			CHFMIEDODMG = 1;
		}
		StringBuilder stringBuilder = new StringBuilder(512);
		int num = 0;
		int num2 = NFLNAENJKDC.Count - 1;
		while (num2 >= 0 && num < CHFMIEDODMG)
		{
			stringBuilder.AppendLine(NFLNAENJKDC.get_Item(num2));
			num++;
			num2--;
		}
		return stringBuilder.ToString();
	}
}
