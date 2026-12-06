using System;
using System.Collections.Generic;
using System.Text;

public static class PCLKIPPKHDH
{
	private struct IKLBHEBKPIK
	{
		public bool FEPJMDABIAJ;

		public uint BJHIGAPDGBP;

		public string ODABMLGKIBL;
	}

	public static bool JEKKLONAJKK;

	public static bool LNMFCNBBOBK = false;

	public static bool IAICJIJCONL = true;

	public static bool LJPNCIELAMM;

	public static bool PJDDHAFCOJG;

	public static int OIONPMGFGGK = 300;

	public static Action<string> IPGCBPDBGPE;

	public static uint DDDCGBPHHKN;

	private static readonly List<IKLBHEBKPIK> NFLNAENJKDC = new List<IKLBHEBKPIK>(384);

	private static readonly HashSet<uint> IENJCIFEPAB = new HashSet<uint>();

	private static readonly HashSet<uint> LKHINAHMCAK = new HashSet<uint>();

	private static long NJGHKFICDFN;

	public static int PLOJGEPEHHL => NFLNAENJKDC.Count;

	public static void NIJCKENBIHJ()
	{
		NFLNAENJKDC.Clear();
	}

	internal static void CMHFCBLMKEL(CEJFFOIOEOF JIFPFDFIPMD, string LCOENBNFJBE, string FGJJLGHOHLK, string DKMPBDOFJNA)
	{
		CMHFCBLMKEL(JIFPFDFIPMD, JLFPDEGDKBI.NodeResult, LCOENBNFJBE, FGJJLGHOHLK, DKMPBDOFJNA);
	}

	public static List<uint> MNENNEHEGAA()
	{
		List<uint> list = new List<uint>(IENJCIFEPAB);
		list.Sort();
		return list;
	}

	internal static void CMHFCBLMKEL(CEJFFOIOEOF JIFPFDFIPMD, JLFPDEGDKBI KCFKFHHDBCD, string LCOENBNFJBE, string FGJJLGHOHLK, string DKMPBDOFJNA)
	{
		if (BMHOJFOBCCH(KCFKFHHDBCD))
		{
			string text = (string.IsNullOrEmpty(FGJJLGHOHLK) ? "unknown" : FGJJLGHOHLK);
			string text2 = (string.IsNullOrEmpty(LCOENBNFJBE) ? text : LCOENBNFJBE);
			uint dDDCGBPHHKN = DDDCGBPHHKN;
			bool flag = dDDCGBPHHKN != 0;
			string text3;
			if (flag)
			{
				string[] array = new string[13]
				{
					DateTime.Now.ToString("HH:mm:ss.fff"),
					" #",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				long num = ++NJGHKFICDFN;
				array[2] = num.ToString();
				array[3] = " id=";
				array[4] = dDDCGBPHHKN.ToString();
				array[5] = " [Core/";
				array[6] = KCFKFHHDBCD.ToString();
				array[7] = "] node='";
				array[8] = text2;
				array[9] = "' type='";
				array[10] = text;
				array[11] = "' ";
				array[12] = DKMPBDOFJNA;
				text3 = string.Concat(array);
				IENJCIFEPAB.Add(dDDCGBPHHKN);
			}
			else
			{
				string[] array2 = new string[11]
				{
					DateTime.Now.ToString("HH:mm:ss.fff"),
					" #",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				long num = ++NJGHKFICDFN;
				array2[2] = num.ToString();
				array2[3] = " [Core/";
				array2[4] = KCFKFHHDBCD.ToString();
				array2[5] = "] node='";
				array2[6] = text2;
				array2[7] = "' type='";
				array2[8] = text;
				array2[9] = "' ";
				array2[10] = DKMPBDOFJNA;
				text3 = string.Concat(array2);
			}
			NFLNAENJKDC.Add(new IKLBHEBKPIK
			{
				FEPJMDABIAJ = flag,
				BJHIGAPDGBP = dDDCGBPHHKN,
				ODABMLGKIBL = text3
			});
			int num2 = ((OIONPMGFGGK < 16) ? 16 : OIONPMGFGGK);
			if (NFLNAENJKDC.Count > num2)
			{
				NFLNAENJKDC.RemoveRange(0, NFLNAENJKDC.Count - num2);
			}
			IPGCBPDBGPE?.Invoke(text3);
			(JIFPFDFIPMD?.NEFHLLBFFFJ ?? FKDKHAPECOI.IMEHFOJFKKB).CMHFCBLMKEL(AAILEJPJKEC.Debug, text3);
		}
	}

	public static void KDEHLENJADL(IEnumerable<uint> CJNGNFKPNBF)
	{
		LKHINAHMCAK.Clear();
		if (CJNGNFKPNBF == null)
		{
			return;
		}
		foreach (uint item in CJNGNFKPNBF)
		{
			if (item != 0)
			{
				LKHINAHMCAK.Add(item);
			}
		}
	}

	private static bool CPKDLIAHMMK(bool BOJIDDLBECD, uint IHCHOJFOAAJ)
	{
		if (BOJIDDLBECD && LKHINAHMCAK.Count != 0)
		{
			return LKHINAHMCAK.Contains(IHCHOJFOAAJ);
		}
		return true;
	}

	public static bool BMHOJFOBCCH(JLFPDEGDKBI KCFKFHHDBCD)
	{
		if (!JEKKLONAJKK)
		{
			return false;
		}
		return KCFKFHHDBCD switch
		{
			JLFPDEGDKBI.Switch => LNMFCNBBOBK, 
			JLFPDEGDKBI.UtilityScore => IAICJIJCONL, 
			JLFPDEGDKBI.Tick => PJDDHAFCOJG, 
			_ => LJPNCIELAMM, 
		};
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
			IKLBHEBKPIK iKLBHEBKPIK = NFLNAENJKDC.get_Item(num2);
			if (CPKDLIAHMMK(iKLBHEBKPIK.FEPJMDABIAJ, iKLBHEBKPIK.BJHIGAPDGBP))
			{
				stringBuilder.AppendLine(iKLBHEBKPIK.ODABMLGKIBL);
				num++;
			}
			num2--;
		}
		return stringBuilder.ToString();
	}
}
