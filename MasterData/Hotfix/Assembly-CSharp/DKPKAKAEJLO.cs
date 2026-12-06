using System;
using CommonFrameWork;
using UnityEngine;

public class DKPKAKAEJLO
{
	private static DKPKAKAEJLO MNAFOKJNFCH;

	private uint MFLLCONECFJ;

	private float NOMEJBEHJOH;

	private long IHLOPPOEADJ;

	public EHIMLDNAFOP MEEKOBKILDL;

	private bool PMOPGHPFLHB;

	private int CDGHJCCJAAA;

	private bool HCIBDFNJHMB;

	private readonly EHIMLDNAFOP CLPJEJKKMGK = new EHIMLDNAFOP();

	private DateTime CBNLMLKCEDM = new DateTime(1970, 1, 1);

	private float PHFKJNPCCLM;

	private static readonly long LDGHMGAECGL = 1609430400L;

	public int KJKLDBJBDJP => CDGHJCCJAAA;

	public EHIMLDNAFOP NCLNHAFKGOG
	{
		get
		{
			LDKNOKJMBIE(CLPJEJKKMGK, HEOMKHKAJHD());
			return CLPJEJKKMGK;
		}
	}

	public static DKPKAKAEJLO IMEHFOJFKKB
	{
		get
		{
			if (MNAFOKJNFCH == null)
			{
				MNAFOKJNFCH = new DKPKAKAEJLO();
			}
			return MNAFOKJNFCH;
		}
	}

	public static TimeSpan HDDDCOHHJDK(uint LHGLPOPJFJC)
	{
		return new TimeSpan(0, 0, (int)LHGLPOPJFJC);
	}

	public int IMPDMOFAAAH(long KKIMKIMIPKB, long HBIJAHDDPII, int GFMNFNPOFOH)
	{
		if (KKIMKIMIPKB == HBIJAHDDPII)
		{
			return 0;
		}
		if (KKIMKIMIPKB > HBIJAHDDPII)
		{
			return -BOCAGANMBAI(HBIJAHDDPII, KKIMKIMIPKB, GFMNFNPOFOH);
		}
		DateTime dateTime = ODOGCFLNIEM(KKIMKIMIPKB);
		DateTime dateTime2 = ODOGCFLNIEM(HBIJAHDDPII);
		int num = dateTime2.DayOfYear;
		int i = dateTime.Year;
		for (int year = dateTime2.Year; i < year; i++)
		{
			num += new DateTime(i, 12, 31).DayOfYear;
		}
		int num2 = num - dateTime.DayOfYear;
		if (GFMNFNPOFOH > 0)
		{
			if (dateTime.Hour < GFMNFNPOFOH)
			{
				if (dateTime2.Hour >= GFMNFNPOFOH)
				{
					num2++;
				}
			}
			else if (dateTime2.Hour < GFMNFNPOFOH)
			{
				num2--;
			}
		}
		return num2;
	}

	public static DateTime ODOGCFLNIEM(long ONMNBCGFDLA)
	{
		_ = DateTime.MinValue;
		return IMEHFOJFKKB.EOGHMCKBMEI().AddSeconds(ONMNBCGFDLA);
	}

	[Obsolete("获取的时间并未更新，获取当前时间改用GetTimestamp")]
	public long LAGJFHEFPIF()
	{
		return JAKJGKJJDMC(MEEKOBKILDL);
	}

	public DateTime EOGHMCKBMEI()
	{
		DateTime time = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		TimeSpan baseUtcOffset = TimeZoneInfo.Local.BaseUtcOffset;
		if (HCIBDFNJHMB)
		{
			time = time.AddHours(CDGHJCCJAAA - baseUtcOffset.Hours).AddMinutes(-baseUtcOffset.Minutes);
		}
		return CBNLMLKCEDM = TimeZone.CurrentTimeZone.ToLocalTime(time);
	}

	private DKPKAKAEJLO()
	{
		MEEKOBKILDL = JAEBPAJGDBJ();
		CBNLMLKCEDM = EOGHMCKBMEI();
	}

	public static string BMHJMDOABDC(uint LHGLPOPJFJC)
	{
		if (LHGLPOPJFJC < 0)
		{
			LHGLPOPJFJC = 0u;
		}
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		int num = timeSpan.Hours;
		if (timeSpan.Days > 0)
		{
			num += timeSpan.Days * 24;
		}
		return $"{num:D2}" + " : " + $"{timeSpan.Minutes:D2}" + " : " + $"{timeSpan.Seconds:D2}";
	}

	public static string HKILLNDBBMP(int LHGLPOPJFJC)
	{
		if (LHGLPOPJFJC < 0)
		{
			LHGLPOPJFJC = 0;
		}
		int num = LHGLPOPJFJC / 60;
		int num2 = LHGLPOPJFJC % 60;
		return $"{num:D2}" + ":" + $"{num2:D2}";
	}

	public static long JLIPJPDOAKB(long IIBCKMFOGGA, uint PJJEHDNEEJM, uint CHELPAKEKJD, uint AHODKMPDNEP)
	{
		DateTime dateTime = ODOGCFLNIEM(IIBCKMFOGGA);
		uint num = PBFIAFMBCOE((uint)dateTime.Year, (uint)dateTime.Month, (uint)dateTime.Day);
		num = ((num == 0) ? 7u : num);
		int num2 = (int)(PJJEHDNEEJM - num);
		if (num2 == 0)
		{
			if (dateTime.Hour > CHELPAKEKJD)
			{
				num2 += 7;
			}
			else if (dateTime.Hour == CHELPAKEKJD && dateTime.Minute >= AHODKMPDNEP)
			{
				num2 += 7;
			}
		}
		else
		{
			num2 = ((num2 < 0) ? (num2 + 7) : num2);
		}
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)CHELPAKEKJD, (int)AHODKMPDNEP, 0).AddDays(num2);
		DateTime dateTime3 = IMEHFOJFKKB.EOGHMCKBMEI();
		return (long)(dateTime2 - dateTime3).TotalSeconds;
	}

	public void Update()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			PHFKJNPCCLM += Time.unscaledDeltaTime;
		}
	}

	public long PHEBKNPCJGH()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ - 5 < -2129185995)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Stack underflow*/;
		_ = 1.557209E-31f;
		/*Error near IL_0013: Invalid branch target*/;
	}

	public uint HEOMKHKAJHD()
	{
		return (uint)(int)IHLOPPOEADJ + (uint)PHFKJNPCCLM;
	}

	public static string JKANBNOHAHP(uint LHGLPOPJFJC)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		string text = "";
		if (timeSpan.Days >= 1)
		{
			return $"{timeSpan.Days:D2}{HOMJKCMHFCE.OEFJKLGKDEC(53)}{timeSpan.Hours:D2}{HOMJKCMHFCE.OEFJKLGKDEC(52)}";
		}
		if (timeSpan.Hours >= 1)
		{
			return $"{timeSpan.Hours:D2}{HOMJKCMHFCE.OEFJKLGKDEC(52)}{timeSpan.Minutes:D2}{HOMJKCMHFCE.OEFJKLGKDEC(51)}";
		}
		return $"{timeSpan.Minutes:D2}{HOMJKCMHFCE.OEFJKLGKDEC(51)}";
	}

	public static int MLNLODFCDBG(long ONMNBCGFDLA, int GFMNFNPOFOH, int KAGBFILOGGH, int IKBMEKKEADE)
	{
		ONMNBCGFDLA = NHEJINFICBJ(ONMNBCGFDLA, GFMNFNPOFOH, KAGBFILOGGH);
		DateTime dateTime = IMEHFOJFKKB.EOGHMCKBMEI();
		DateTime dateTime2 = dateTime.AddSeconds(ONMNBCGFDLA);
		int num = IKBMEKKEADE - dateTime2.Day;
		dateTime2 = dateTime2.AddDays(num);
		if (num <= 0)
		{
			dateTime2 = dateTime2.AddMonths(1);
		}
		return (int)((dateTime2.Ticks - dateTime.Ticks) / 10000000);
	}

	public EHIMLDNAFOP CJPPAGLPALD()
	{
		return MEEKOBKILDL;
	}

	public long JAKJGKJJDMC(EHIMLDNAFOP LMPKNNDBFFF)
	{
		return new DateTime((int)LMPKNNDBFFF.KOEPFFMKOGI, (int)LMPKNNDBFFF.DIABDOHFGNK, (int)LMPKNNDBFFF.HKGOGPJKHJK, (int)LMPKNNDBFFF.IFOHLEPBJHI, (int)LMPKNNDBFFF.LANEEMMFOCD, (int)LMPKNNDBFFF.JLOBEIGHBJN).Ticks;
	}

	public bool MEODGJKHBEL()
	{
		return PMOPGHPFLHB;
	}

	public void EFMIHFBCBBP()
	{
		PMOPGHPFLHB = false;
	}

	public static long MCCCOHMANDK(long IHCHOJFOAAJ)
	{
		return (IHCHOJFOAAJ >> 20) + LDGHMGAECGL;
	}

	public long CEEJPGMHBGK()
	{
		TimeSpan timeSpan = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
		try
		{
			return Convert.ToInt64(timeSpan.TotalMilliseconds);
		}
		catch (Exception)
		{
			return 0L;
		}
	}

	public void KHEFPAGGCGD()
	{
		MFLLCONECFJ = GDEIICKFPBH();
	}

	public void ACDHLDEMFBD(int OCGBOOLDMDE, bool GFNGDEOOJEI)
	{
		CDGHJCCJAAA = OCGBOOLDMDE;
		HCIBDFNJHMB = GFNGDEOOJEI;
	}

	public static DateTime EEOAMDDGONL(uint ONMNBCGFDLA)
	{
		_ = DateTime.MinValue;
		return IMEHFOJFKKB.EOGHMCKBMEI().AddSeconds(ONMNBCGFDLA);
	}

	public double OBLKNHEBDJC(uint EKCNEEEADNC, uint AHJGAFOLMPA, uint NPFIMMGKEMM, uint CHELPAKEKJD = 0u, uint AHODKMPDNEP = 0u, uint GNBNPIEHJCC = 0u)
	{
		return (new DateTime((int)EKCNEEEADNC, (int)AHJGAFOLMPA, (int)NPFIMMGKEMM, (int)CHELPAKEKJD, (int)AHODKMPDNEP, (int)GNBNPIEHJCC) - CBNLMLKCEDM).TotalSeconds;
	}

	public static uint GDEIICKFPBH()
	{
		return (uint)(Time.time * 1000f);
	}

	public static string OHECHFHEPEB(uint LHGLPOPJFJC)
	{
		if (LHGLPOPJFJC < 0)
		{
			LHGLPOPJFJC = 0u;
		}
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		int num = timeSpan.Hours;
		if (timeSpan.Days > 0)
		{
			num += timeSpan.Days * 24;
		}
		return $"{num:D2}" + ":" + $"{timeSpan.Minutes:D2}" + ":" + $"{timeSpan.Seconds:D2}";
	}

	public string[] EOMDNLPNILN()
	{
		DateTime now = DateTime.Now;
		string[] array = new string[2];
		int num = (int)(((now.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : now.DayOfWeek) - 1);
		int num2 = (int)(((now.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : now.DayOfWeek) - 7);
		string text = now.AddDays(-7 - num).ToString("yyyy.MM.dd");
		string text2 = now.AddDays(-7 - num2).ToString("yyyy.MM.dd");
		array[0] = text;
		array[1] = text2;
		return array;
	}

	public static string JEMMALGLOMD(uint LHGLPOPJFJC)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		return $"{timeSpan.Hours:D2} : {timeSpan.Minutes:D2} : {timeSpan.Seconds:D2}";
	}

	public static int NHEJINFICBJ(long ONMNBCGFDLA, int GFMNFNPOFOH, int KAGBFILOGGH)
	{
		DateTime dateTime = IMEHFOJFKKB.EOGHMCKBMEI();
		DateTime dateTime2 = dateTime.AddSeconds(ONMNBCGFDLA);
		int num = GFMNFNPOFOH - dateTime2.Hour;
		int num2 = KAGBFILOGGH - dateTime2.Minute;
		num2 += num * 60;
		if (num2 > 0)
		{
			num2 -= 1440;
		}
		dateTime2 = dateTime2.AddMinutes(num2);
		return (int)((dateTime2.AddSeconds(-dateTime2.Second).Ticks - dateTime.Ticks) / 10000000);
	}

	public int BOCAGANMBAI(long AAGEBJJPIGC, long HBIJAHDDPII, int GFMNFNPOFOH)
	{
		if (AAGEBJJPIGC == HBIJAHDDPII || AAGEBJJPIGC > HBIJAHDDPII)
		{
			return 0;
		}
		int num = 0;
		DateTime dateTime = ODOGCFLNIEM(AAGEBJJPIGC);
		if (dateTime.Hour < GFMNFNPOFOH)
		{
			num++;
		}
		dateTime = dateTime.AddHours(-dateTime.Hour).AddMinutes(-dateTime.Minute).AddSeconds(-dateTime.Second)
			.AddMilliseconds(-dateTime.Millisecond);
		DateTime dateTime2 = ODOGCFLNIEM(HBIJAHDDPII);
		num += dateTime2.Subtract(dateTime).Days;
		if (dateTime2.Hour < GFMNFNPOFOH)
		{
			num--;
		}
		return num;
	}

	private EHIMLDNAFOP JAEBPAJGDBJ()
	{
		return new EHIMLDNAFOP
		{
			IFOHLEPBJHI = (uint)(UnityEngine.Random.Range(0, 24) % 24),
			HKGOGPJKHJK = (uint)(UnityEngine.Random.Range(0, 30) % 30),
			KOEPFFMKOGI = (uint)(UnityEngine.Random.Range(0, 2005) % 2005),
			DIABDOHFGNK = (uint)(UnityEngine.Random.Range(0, 12) % 12)
		};
	}

	public long JAKJGKJJDMC(uint EKCNEEEADNC, uint AHJGAFOLMPA, uint NPFIMMGKEMM, uint CHELPAKEKJD = 0u, uint AHODKMPDNEP = 0u, uint GNBNPIEHJCC = 0u)
	{
		return new DateTime((int)EKCNEEEADNC, (int)AHJGAFOLMPA, (int)NPFIMMGKEMM, (int)CHELPAKEKJD, (int)AHODKMPDNEP, (int)GNBNPIEHJCC).Ticks;
	}

	public static string KNPBLKMMNMJ(uint LHGLPOPJFJC)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		string text = "";
		if (timeSpan.Days >= 1)
		{
			return $"{timeSpan.Days}{HOMJKCMHFCE.OEFJKLGKDEC(53)}";
		}
		if (timeSpan.Hours >= 1)
		{
			return $"{timeSpan.Hours}{HOMJKCMHFCE.OEFJKLGKDEC(52)}";
		}
		if (timeSpan.Minutes >= 1)
		{
			return $"{timeSpan.Minutes}{HOMJKCMHFCE.OEFJKLGKDEC(51)}";
		}
		return $"{timeSpan.Seconds}{HOMJKCMHFCE.OEFJKLGKDEC(50)}";
	}

	private void LLONGCLCOAM(HJEKGHKIFMM IHIJNGMLPPK)
	{
		IHLOPPOEADJ = IHIJNGMLPPK.PMBNHFBBLDJ;
		PHFKJNPCCLM = 0f;
		PMOPGHPFLHB = true;
	}

	public void LNKGGAMBIDN()
	{
		ulong kOBFELPLNJB = HEOMKHKAJHD();
		LDKNOKJMBIE(MEEKOBKILDL, kOBFELPLNJB);
		if (GDEIICKFPBH() - MFLLCONECFJ >= 15000)
		{
			KHEFPAGGCGD();
		}
	}

	public static int OPEFBNNOOIO(long ONMNBCGFDLA, int GFMNFNPOFOH, int KAGBFILOGGH, DayOfWeek CBKFJLAEPIA)
	{
		ONMNBCGFDLA = NHEJINFICBJ(ONMNBCGFDLA, GFMNFNPOFOH, KAGBFILOGGH);
		DateTime dateTime = IMEHFOJFKKB.EOGHMCKBMEI();
		DateTime dateTime2 = dateTime.AddSeconds(ONMNBCGFDLA);
		int num = CBKFJLAEPIA - dateTime2.DayOfWeek;
		if (num <= 0)
		{
			num += 7;
		}
		return (int)((dateTime2.AddDays(num).Ticks - dateTime.Ticks) / 10000000);
	}

	public static uint PBFIAFMBCOE(uint PPBINDNODOL, uint NJPDCFAOKJM, uint JELMIOJPDEF)
	{
		if (PPBINDNODOL == 0 || NJPDCFAOKJM == 0 || JELMIOJPDEF == 0)
		{
			return 1u;
		}
		return (uint)new DateTime((int)PPBINDNODOL, (int)NJPDCFAOKJM, (int)JELMIOJPDEF).DayOfWeek;
	}

	public static string NCHMALLAEPE(uint LHGLPOPJFJC)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		return $"{timeSpan.Days:D2}{HOMJKCMHFCE.OEFJKLGKDEC(53)}{timeSpan.Hours:D2}{HOMJKCMHFCE.OEFJKLGKDEC(52)}{timeSpan.Minutes:D2}{HOMJKCMHFCE.OEFJKLGKDEC(51)}{timeSpan.Seconds:D2}{HOMJKCMHFCE.OEFJKLGKDEC(50)}";
	}

	public long EKHBMNKLJKM()
	{
		return IHLOPPOEADJ;
	}

	public static int EIJPPNMLCKK(int ONMNBCGFDLA, int GFMNFNPOFOH, int KAGBFILOGGH)
	{
		DateTime dateTime = IMEHFOJFKKB.EOGHMCKBMEI();
		DateTime dateTime2 = dateTime.AddSeconds(ONMNBCGFDLA);
		int num = GFMNFNPOFOH - dateTime2.Hour;
		int num2 = KAGBFILOGGH - dateTime2.Minute;
		num2 += num * 60;
		if (num2 <= 0)
		{
			num2 += 1440;
		}
		dateTime2 = dateTime2.AddMinutes(num2);
		return (int)((dateTime2.AddSeconds(-dateTime2.Second).Ticks - dateTime.Ticks) / 10000000);
	}

	public static string FGFEBGGJAKA(uint LHGLPOPJFJC)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)LHGLPOPJFJC);
		string text = "";
		if (timeSpan.Days >= 1)
		{
			return $"{timeSpan.Days:D2}{HOMJKCMHFCE.OEFJKLGKDEC(53)}{timeSpan.Hours:D2}{HOMJKCMHFCE.OEFJKLGKDEC(52)}";
		}
		if (timeSpan.Hours >= 1)
		{
			return $"{timeSpan.Hours:D2}{HOMJKCMHFCE.OEFJKLGKDEC(52)}{timeSpan.Minutes:D2}{HOMJKCMHFCE.OEFJKLGKDEC(51)}";
		}
		return $"{timeSpan.Minutes:D2}{HOMJKCMHFCE.OEFJKLGKDEC(51)}{timeSpan.Seconds:D2}{HOMJKCMHFCE.OEFJKLGKDEC(50)}";
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJEKGHKIFMM>(AFKDMDMGOAJ.MsgScSync, LLONGCLCOAM);
	}

	public void LDKNOKJMBIE(EHIMLDNAFOP NJODLAIPAAI, ulong KOBFELPLNJB)
	{
		DateTime dateTime = CBNLMLKCEDM.AddSeconds(KOBFELPLNJB);
		NJODLAIPAAI.IFOHLEPBJHI = (uint)dateTime.Hour;
		NJODLAIPAAI.HKGOGPJKHJK = (uint)dateTime.Day;
		NJODLAIPAAI.LANEEMMFOCD = (uint)dateTime.Minute;
		NJODLAIPAAI.DIABDOHFGNK = (uint)dateTime.Month;
		NJODLAIPAAI.JLOBEIGHBJN = (uint)dateTime.Second;
		NJODLAIPAAI.KOEPFFMKOGI = (uint)dateTime.Year;
	}
}
