using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class PLFFLBMABNE
{
	public static bool EMDOPJFCKIN()
	{
		if (!IGEOKNILOCF() || !CPFDFBDLDFF())
		{
			return false;
		}
		return DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>()?.MAEHBIDPLCO() ?? false;
	}

	public static List<(string, bool)> LEALLLBDBLN()
	{
		List<(string, bool)> list = new List<(string, bool)>();
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		if (eJJKNHGDALD != null)
		{
			foreach (GFIFOILKABH item in eJJKNHGDALD.GPODPILMPAC)
			{
				APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(item.BJJDGJBHGNC);
				list.Add((dataById.LPGGDAGEACI.EFBNCCHMFCE, item.CHBHOPHEGHL));
			}
		}
		return list;
	}

	public PLFFLBMABNE()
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

	public static long NCNMHDPCGLD()
	{
		KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP eNPGNJGALOD = KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Easy;
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		if (eJJKNHGDALD != null)
		{
			eNPGNJGALOD = eJJKNHGDALD.MMDABBJGEAC;
		}
		return ODCOIAKIDED.OHLMGCHHGKF(4, (int)eNPGNJGALOD);
	}

	public static Sprite NLPAFCDEBII()
	{
		return NJMIDEOHLHO() switch
		{
			KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Easy => APCFNMEIDEM.DJPIJMGCPPB("Quest/Img_QuestDailyActions_Darkzone1"), 
			KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Normal => APCFNMEIDEM.DJPIJMGCPPB("Quest/Img_QuestDailyActions_Darkzone2"), 
			KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP.Hard => APCFNMEIDEM.DJPIJMGCPPB("Quest/Img_QuestDailyActions_Darkzone3"), 
			_ => null, 
		};
	}

	public static Sprite IOIIPOPEGGB()
	{
		return APCFNMEIDEM.DJPIJMGCPPB(LKPKEOCIFAI.FNDKCHDODEH.IAJALOBCDHF);
	}

	public static Dictionary<uint, (uint, uint)> NFNJLFLPMKK()
	{
		Dictionary<uint, (uint, uint)> dictionary = new Dictionary<uint, (uint, uint)>();
		EJJKNHGDALD eJJKNHGDALD = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		if (eJJKNHGDALD == null)
		{
			return dictionary;
		}
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)NJMIDEOHLHO());
		Dictionary<uint, uint> dictionary2 = new Dictionary<uint, uint>();
		Dictionary<uint, uint> dictionary3 = new Dictionary<uint, uint>();
		if (dataById != null)
		{
			foreach (DDCBKGMAOOF item in LKPKEOCIFAI.CNDIEKNBDJA.GetList())
			{
				if (dataById.CMKKMLNGLIA.Contains(item.KJAMBGNNONE))
				{
					if (!dictionary3.ContainsKey(item.FLJJLKNIEMC))
					{
						dictionary3.Add(item.FLJJLKNIEMC, 0u);
					}
					dictionary3.get_Item(item.FLJJLKNIEMC) += item.BNILCAFJPPH;
				}
				if (eJJKNHGDALD.GCJPJIEABIH.ContainsKey(item.IHCHOJFOAAJ))
				{
					if (!dictionary2.ContainsKey(item.FLJJLKNIEMC))
					{
						dictionary2.Add(item.FLJJLKNIEMC, 0u);
					}
					if (dataById.CMKKMLNGLIA.Contains(item.KJAMBGNNONE))
					{
						dictionary2.get_Item(item.FLJJLKNIEMC) += (uint)eJJKNHGDALD.GCJPJIEABIH.get_Item(item.IHCHOJFOAAJ);
					}
				}
			}
		}
		foreach (uint key in dictionary3.Keys)
		{
			uint value = 0u;
			dictionary2.TryGetValue(key, out value);
			dictionary.Add(key, (value, dictionary3.get_Item(key)));
		}
		return dictionary;
	}

	public static bool IGEOKNILOCF()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Darkzone6);
	}

	public static bool HIIEBPJCGFN()
	{
		if (!EMDOPJFCKIN())
		{
			return PNOCAGFGFKB.KLAHHOIDCMC();
		}
		return true;
	}

	public static string LJMPIMCJLJO()
	{
		IHPHEHGDGIB dataById = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)NJMIDEOHLHO());
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.MOLMKCBPIAH.EFBNCCHMFCE;
	}

	public static bool CPFDFBDLDFF()
	{
		if (IGEOKNILOCF())
		{
			return DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>() != null;
		}
		return false;
	}

	public static long IIJCIMDACOC()
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(10L);
		string[] array = dataById.JAEAJPOPOIN.Split(':');
		uint cHELPAKEKJD = uint.Parse(array[0]);
		uint aHODKMPDNEP = uint.Parse(array[1]);
		uint pJJEHDNEEJM = uint.Parse(dataById.MIPEEHACPHH);
		return DKPKAKAEJLO.JLIPJPDOAKB(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), pJJEHDNEEJM, cHELPAKEKJD, aHODKMPDNEP);
	}

	public static (uint, uint) ELOINOJCFKK()
	{
		Dictionary<uint, (uint, uint)> dictionary = NFNJLFLPMKK();
		uint num = 0u;
		uint num2 = 0u;
		foreach (var value in dictionary.Values)
		{
			num += value.Item1;
			num2 += value.Item2;
		}
		return (num, num2);
	}

	private static KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP NJMIDEOHLHO()
	{
		List<IHPHEHGDGIB> list = LKPKEOCIFAI.NOMDPEKBLPH.GetList();
		uint result = 0u;
		uint level = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		foreach (IHPHEHGDGIB item in list)
		{
			if (item.DHACAOLMDJO <= level)
			{
				result = item.BJHIGAPDGBP;
				continue;
			}
			break;
		}
		return (KKJJEMLFHDJ.FKEIIOAGIOB.GOBLANCAJHP)result;
	}
}
