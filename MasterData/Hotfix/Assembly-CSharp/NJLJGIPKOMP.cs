using System;
using System.Collections.Generic;
using System.Globalization;

public class NJLJGIPKOMP
{
	public enum NBDMHFCMLKM
	{
		NotStart,
		Running,
		Finished
	}

	public static uint EOLEFNJOFFN = 86400u;

	public static DateTime PACNCHCJCGJ(int HGFEJCKIHAH, int CMFFKJKDGIN, int LLGJDPHPFBC)
	{
		DateTime result = new DateTime(HGFEJCKIHAH, CMFFKJKDGIN, LLGJDPHPFBC);
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(1L, ignoreEmpty: true);
		if (dataById == null)
		{
			return result;
		}
		string[] array = dataById.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		return new DateTime(result.Year, result.Month, result.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
	}

	public static NBDMHFCMLKM DALPAHCDJEK(uint OAENJCJJELG)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.PJGLDKEOBNI)
		{
			return NBDMHFCMLKM.NotStart;
		}
		if (num > dataById.DPNEGCDHJHI)
		{
			return NBDMHFCMLKM.Finished;
		}
		return NBDMHFCMLKM.Running;
	}

	public static DateTime ALAPCLCLFIP()
	{
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return dateTime.Subtract(dateTime.TimeOfDay);
	}

	public static string GIEOIOIEIFO(float BNAJLNADEPE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(BNAJLNADEPE);
		if (timeSpan.Days > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260033), timeSpan.Days);
		}
		if (timeSpan.Hours > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(113046), timeSpan.Hours);
		}
		if (timeSpan.Minutes >= 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903135), timeSpan.Minutes);
		}
		return string.Empty;
	}

	public static string GALPPFGJDPA(long MGDKBABICII)
	{
		string result = string.Empty;
		TimeSpan timeSpan = TimeSpan.FromSeconds(MGDKBABICII);
		if (timeSpan.Days > 0)
		{
			result = ((timeSpan.Hours <= 0) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260033), timeSpan.Days) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106041), timeSpan.Days, timeSpan.Hours));
		}
		else if (timeSpan.Hours > 0)
		{
			result = ((timeSpan.Minutes <= 0) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(113046), timeSpan.Hours) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190002), timeSpan.Hours, timeSpan.Minutes));
		}
		else if (timeSpan.Minutes > 0)
		{
			result = ((timeSpan.Seconds <= 0) ? string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903135), timeSpan.Minutes) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190001), timeSpan.Minutes, timeSpan.Seconds));
		}
		else if (timeSpan.Seconds > 0)
		{
			return string.Format(timeSpan.Seconds + HOMJKCMHFCE.OEFJKLGKDEC(50));
		}
		return result;
	}

	public static string JAKLBPAFILO(long MGDKBABICII)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(MGDKBABICII);
		if (timeSpan.Minutes > 0)
		{
			return $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (timeSpan.Seconds > 0)
		{
			return $"00:{timeSpan.Seconds:D2}";
		}
		return "00:00";
	}

	public unsafe static string IECJJAFFFJM(long BNAJLNADEPE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			*(IntPtr*)(nint)/*Error near IL_0004: Stack underflow*/ = (IntPtr)(int)checked((uint)/*Error near IL_0003: Stack underflow*/);
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}
		/*Error near IL_0020: Unknown opcode: 0xEC*/;
	}

	public static string KLJOEDEEEBH(long BNAJLNADEPE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(BNAJLNADEPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (timeSpan.Days > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106041), timeSpan.Days, timeSpan.Hours);
		}
		if (timeSpan.Hours > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240218), timeSpan.Hours, timeSpan.Minutes);
		}
		if (timeSpan.Minutes > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(20001) + HOMJKCMHFCE.OEFJKLGKDEC(260026), timeSpan.Minutes);
		}
		return string.Empty;
	}

	public static void DGCBFFDIDHM(uint OAENJCJJELG, out long FEAGEMNHLIM, out long KEBMMDLKJJG)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		FEAGEMNHLIM = dataById.PJGLDKEOBNI;
		KEBMMDLKJJG = dataById.DPNEGCDHJHI;
	}

	public static int OCPPPGGPNMG()
	{
		int num = 5;
		if (DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).Hour >= num)
		{
			return (int)MLKPLLMDONJ() + num * 3600;
		}
		return (int)CMICHFAEINJ() + num * 3600;
	}

	public static string HPGLFOCLBGB(uint ONMNBCGFDLA)
	{
		return DKPKAKAEJLO.EEOAMDDGONL(ONMNBCGFDLA).ToString("yyyy.MM.dd");
	}

	public static bool CONKJCPPMHM(uint OAENJCJJELG)
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= dataById.PJGLDKEOBNI)
		{
			return num <= dataById.DPNEGCDHJHI;
		}
		return false;
	}

	public static long NJJIFNGAFFN(string LIGNGBHGLHA, string BBKGLKJHKAJ = "yyyyMMdd|HH|mm|ss")
	{
		if (DateTime.TryParseExact(LIGNGBHGLHA, BBKGLKJHKAJ, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			result = DateTime.SpecifyKind(result, DateTimeKind.Unspecified);
			return new DateTimeOffset(result, TimeSpan.FromHours(DKPKAKAEJLO.IMEHFOJFKKB.KJKLDBJBDJP)).ToUnixTimeSeconds();
		}
		return 0L;
	}

	public static bool OIKOJFEEEOM(string JJHIEGJDPCP)
	{
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		DateTime dateTime2 = ((dateTime.Hour < 5) ? dateTime.Date.AddDays(-1.0) : dateTime.Date);
		string text = PGCDLFJOLEL.IEHPKLPNECJ(JJHIEGJDPCP, "");
		string text2 = dateTime2.ToString("yyyy-MM-dd");
		return text != text2;
	}

	public static string BKEDMONPHHN()
	{
		return DKPKAKAEJLO.IMEHFOJFKKB.EOGHMCKBMEI().AddSeconds(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("HH:mm:ss");
	}

	public static string BOHEOKDPIOB(long BNAJLNADEPE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(BNAJLNADEPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (timeSpan.Days >= 1)
		{
			return timeSpan.Days.ToString();
		}
		return "<1";
	}

	public static int AOJHFCJEALG()
	{
		return DKPKAKAEJLO.IMEHFOJFKKB.KJKLDBJBDJP;
	}

	public static void LAMLNPJIAJF(string JJHIEGJDPCP)
	{
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		PGCDLFJOLEL.IAJOODHADFC(JJHIEGJDPCP, ((dateTime.Hour < 5) ? dateTime.Date.AddDays(-1.0) : dateTime.Date).ToString("yyyy-MM-dd"));
	}

	public static long PHBHBGLDNPB(COLCDHCDNKK ILENJFDBFIF)
	{
		string[] array = ILENJFDBFIF.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int num = int.Parse(ILENJFDBFIF.MIPEEHACPHH);
		int num2 = 0;
		int dayOfWeek = (int)dateTime.DayOfWeek;
		if (dayOfWeek > num)
		{
			num2 = 7 - dayOfWeek + num;
		}
		else
		{
			num2 = ((dayOfWeek < num) ? (num - dayOfWeek) : ((dateTime.Hour >= int.Parse(array[0]) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute >= int.Parse(array[1])) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute != int.Parse(array[1]) || dateTime.Second >= 0)) ? 7 : 0));
		}
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0).AddDays(num2);
		return (long)(dateTime2 - dateTime).TotalSeconds + DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
	}

	public static string POMNGDNBGBD()
	{
		return DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("yyyy-MM-dd");
	}

	public static string KCDFELMIFOO(long MGDKBABICII)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(MGDKBABICII);
		if (timeSpan.Hours > 0 || timeSpan.Days > 0)
		{
			return $"{timeSpan.Hours + timeSpan.Days * 24:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (timeSpan.Minutes > 0)
		{
			return $"00:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (timeSpan.Seconds > 0)
		{
			return $"00:00:{timeSpan.Seconds:D2}";
		}
		return "00:00:00";
	}

	public static string APGLGPIHFEF(float HDONKAAPFGN)
	{
		int num = CGEMHMDNGBH.CHFJFDPPDAG(HDONKAAPFGN / 60f);
		int num2 = CGEMHMDNGBH.CHFJFDPPDAG(HDONKAAPFGN % 60f);
		return $"{num:D2}:{num2:D2}";
	}

	public static KeyValuePair<string, string> CGMGBGMOCDA(long OCFEEOEPOME, long HAKHMKADMOO)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(OCFEEOEPOME);
		DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(HAKHMKADMOO);
		if (dateTime.Year != dateTime2.Year)
		{
			string key = HOMJKCMHFCE.OEFJKLGKDEC(270000, dateTime.Year.ToString("00"), dateTime.Month.ToString("00"), dateTime.Day.ToString("00"), dateTime.Hour.ToString("00"), dateTime.Minute.ToString("00"));
			string value = HOMJKCMHFCE.OEFJKLGKDEC(270000, dateTime2.Year.ToString("00"), dateTime2.Month.ToString("00"), dateTime2.Day.ToString("00"), dateTime2.Hour.ToString("00"), dateTime2.Minute.ToString("00"));
			return new KeyValuePair<string, string>(key, value);
		}
		string key2 = HOMJKCMHFCE.OEFJKLGKDEC(270344, dateTime.Month.ToString("00"), dateTime.Day.ToString("00"), dateTime.Hour.ToString("00"), dateTime.Minute.ToString("00"));
		string value2 = HOMJKCMHFCE.OEFJKLGKDEC(270344, dateTime2.Month.ToString("00"), dateTime2.Day.ToString("00"), dateTime2.Hour.ToString("00"), dateTime2.Minute.ToString("00"));
		return new KeyValuePair<string, string>(key2, value2);
	}

	public static DayOfWeek EFLDOLLGCDG()
	{
		uint num = 5u;
		return DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - num * 3600).DayOfWeek;
	}

	public static string DPNHHMCGAOC(long BNAJLNADEPE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(BNAJLNADEPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (timeSpan.Days > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106041), timeSpan.Days, timeSpan.Hours);
		}
		if (timeSpan.Hours > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190002), timeSpan.Hours, timeSpan.Minutes);
		}
		if (timeSpan.Minutes > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(190001), timeSpan.Minutes, timeSpan.Seconds);
		}
		if (timeSpan.Seconds > 0)
		{
			return string.Format(timeSpan.Seconds + HOMJKCMHFCE.OEFJKLGKDEC(50));
		}
		return string.Empty;
	}

	public static string HOFFFBMMPNI(int NPFIMMGKEMM)
	{
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		DateTime dateTime3;
		if (dateTime < IAOPCICCPMD())
		{
			DateTime dateTime2 = dateTime.AddDays(NPFIMMGKEMM - 1);
			dateTime3 = PACNCHCJCGJ(dateTime2.Year, dateTime2.Month, dateTime2.Day);
		}
		else
		{
			DateTime dateTime4 = dateTime.AddDays(NPFIMMGKEMM);
			dateTime3 = PACNCHCJCGJ(dateTime4.Year, dateTime4.Month, dateTime4.Day);
		}
		TimeSpan timeSpan = dateTime3.Subtract(dateTime);
		if (timeSpan.Days > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260033), timeSpan.Days);
		}
		if (timeSpan.Hours >= 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260034), timeSpan.Hours);
		}
		return string.Empty;
	}

	private static DateTime IAOPCICCPMD()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return PACNCHCJCGJ(dateTime.Year, dateTime.Month, dateTime.Day);
	}

	public static string JAHIEIOIAOO(long BNAJLNADEPE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(BNAJLNADEPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (timeSpan.Hours > 0)
		{
			return $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (timeSpan.Minutes > 0)
		{
			return $"00:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		if (timeSpan.Seconds > 0)
		{
			return $"00:00:{timeSpan.Seconds:D2}";
		}
		return "00:00:00";
	}

	public static uint MLKPLLMDONJ()
	{
		DateTime dateTime = ALAPCLCLFIP().AddDays(1.0);
		DateTime dateTime2 = DKPKAKAEJLO.EEOAMDDGONL(0u);
		return (uint)(dateTime - dateTime2).TotalSeconds;
	}

	public static string BDEPALOFJJM(long BNAJLNADEPE)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(BNAJLNADEPE);
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(100037), dateTime.Month, dateTime.Day);
	}

	public static uint CMICHFAEINJ()
	{
		DateTime dateTime = ALAPCLCLFIP();
		DateTime dateTime2 = DKPKAKAEJLO.EEOAMDDGONL(0u);
		return (uint)(dateTime - dateTime2).TotalSeconds;
	}

	public static int NKENDDOBFLL(long MGDKBABICII)
	{
		return TimeSpan.FromSeconds(MGDKBABICII).Days;
	}

	public static DateTime KDGGPODEPNI(uint DJBGJECPPLA)
	{
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DJBGJECPPLA);
		return dateTime.Subtract(dateTime.TimeOfDay);
	}

	public NJLJGIPKOMP()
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

	public static string LGCOGIPKKAF(COLCDHCDNKK ILENJFDBFIF)
	{
		long bNAJLNADEPE = PHBHBGLDNPB(ILENJFDBFIF);
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192054), DPNHHMCGAOC(bNAJLNADEPE));
	}

	public static string KMIDFMCNGOP(long MGDKBABICII)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(MGDKBABICII);
		if (timeSpan.Hours > 0 || timeSpan.Days > 0)
		{
			return $"{timeSpan.Hours + timeSpan.Days * 24:D2}:{timeSpan.Minutes:D2}";
		}
		if (timeSpan.Minutes > 0)
		{
			return $"00:{timeSpan.Minutes:D2}";
		}
		return "00:00";
	}

	public static string OMJAEGCHDKI(long BNAJLNADEPE)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(BNAJLNADEPE - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		if (timeSpan.Days > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260033), timeSpan.Days);
		}
		if (timeSpan.Hours > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106042), timeSpan.Hours);
		}
		if (timeSpan.Minutes > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903135), timeSpan.Minutes);
		}
		if (timeSpan.Seconds > 0)
		{
			return string.Format(timeSpan.Seconds + HOMJKCMHFCE.OEFJKLGKDEC(50));
		}
		return string.Empty;
	}
}
