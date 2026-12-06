using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommonFrameWork;

public static class FDOLLMJIFDA
{
	public const string CLEPCENDDDA = "darkov#";

	private const char OLDLBGGOILB = '@';

	private static readonly string[] HPNCHIMCDEJ = new string[0];

	private static readonly List<HFHOINHBGLN> PHOCHDLBJLI = new List<HFHOINHBGLN>();

	private static readonly ReadOnlyCollection<HFHOINHBGLN> EHHMOGKFDIN = new ReadOnlyCollection<HFHOINHBGLN>(PHOCHDLBJLI);

	private static readonly Dictionary<string, HFHOINHBGLN> KLGGKBJPDAP = new Dictionary<string, HFHOINHBGLN>(StringComparer.OrdinalIgnoreCase);

	private static bool CPCOFGKEFGA;

	public static IReadOnlyList<HFHOINHBGLN> FDGPIHIEPKD
	{
		get
		{
			MNGLFLPGINJ();
			return EHHMOGKFDIN;
		}
	}

	public static bool JOPPJJBJILA(string AJMIBANPAAJ)
	{
		if (!string.IsNullOrEmpty(AJMIBANPAAJ))
		{
			return AJMIBANPAAJ.StartsWith("darkov#", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool FOAONKGEGFK(string AJMIBANPAAJ, out string LOFOELMBDBM, out string[] FJOHFBDLKDH)
	{
		LOFOELMBDBM = string.Empty;
		FJOHFBDLKDH = HPNCHIMCDEJ;
		if (!JOPPJJBJILA(AJMIBANPAAJ))
		{
			return false;
		}
		string text = AJMIBANPAAJ.Substring("darkov#".Length);
		int num = text.IndexOf('@');
		if (num < 0)
		{
			LOFOELMBDBM = text.Trim();
			return LOFOELMBDBM.Length > 0;
		}
		LOFOELMBDBM = text.Substring(0, num).Trim();
		if (LOFOELMBDBM.Length == 0)
		{
			return false;
		}
		FJOHFBDLKDH = text.Substring(num + 1).Split('@');
		return true;
	}

	private static void MNGLFLPGINJ()
	{
		if (!CPCOFGKEFGA)
		{
			CPCOFGKEFGA = true;
			ONDIIPLGMFL.CCMIHKDCKPG();
		}
	}

	private static bool DLHLIOEFJCJ(string LOFOELMBDBM, string JNMIMAJEFFK, LPLCOHPLEKD BKAAJALFCPE)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM) || BKAAJALFCPE == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] register client command failed: empty name or null handler");
			return false;
		}
		if (LOFOELMBDBM.IndexOf('@') >= 0 || LOFOELMBDBM.IndexOf('#') >= 0 || LOFOELMBDBM != LOFOELMBDBM.Trim())
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] invalid client command name=" + LOFOELMBDBM + ", '@' '#' and surrounding spaces are not allowed");
			return false;
		}
		if (!string.IsNullOrEmpty(JNMIMAJEFFK) && !JOPPJJBJILA(JNMIMAJEFFK))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] instruction template must start with darkov#, name=" + LOFOELMBDBM + " template=" + JNMIMAJEFFK);
			return false;
		}
		if (KLGGKBJPDAP.ContainsKey(LOFOELMBDBM))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGm] duplicated client command name=" + LOFOELMBDBM + ", register ignored");
			return false;
		}
		return true;
	}

	public static bool IBFNLPOKECA(string AJMIBANPAAJ, out string DKMPBDOFJNA)
	{
		MNGLFLPGINJ();
		if (!FOAONKGEGFK(AJMIBANPAAJ, out var LOFOELMBDBM, out var FJOHFBDLKDH))
		{
			DKMPBDOFJNA = "客户端GM命令格式错误，正确格式：darkov#指令名[@参数1[@参数2...]]";
			return false;
		}
		if (!KLGGKBJPDAP.TryGetValue(LOFOELMBDBM, out var value))
		{
			DKMPBDOFJNA = "未知的客户端GM命令：" + LOFOELMBDBM;
			return false;
		}
		if (!KFFAJIGDDGP(value.BBIBCNNCPOL, out DKMPBDOFJNA))
		{
			return false;
		}
		return value.NBIIGLDBKCP(FJOHFBDLKDH, out DKMPBDOFJNA);
	}

	public static void HBADCEFODGB(string LOFOELMBDBM, string CDDHFHBBCMD, Func<string> GOOKDJLKNHD, string JNMIMAJEFFK, AOECBEJPEBJ GPFGOBALKKM, bool GAAHINBNDNK, LPLCOHPLEKD BKAAJALFCPE)
	{
		if (DLHLIOEFJCJ(LOFOELMBDBM, JNMIMAJEFFK, BKAAJALFCPE))
		{
			HFHOINHBGLN hFHOINHBGLN = new HFHOINHBGLN(LOFOELMBDBM, CDDHFHBBCMD, GOOKDJLKNHD, string.IsNullOrEmpty(JNMIMAJEFFK) ? ("darkov#" + LOFOELMBDBM) : JNMIMAJEFFK, GPFGOBALKKM, GAAHINBNDNK, BKAAJALFCPE);
			KLGGKBJPDAP.Add(LOFOELMBDBM, hFHOINHBGLN);
			if (GAAHINBNDNK)
			{
				PHOCHDLBJLI.Add(hFHOINHBGLN);
			}
		}
	}

	private static bool KFFAJIGDDGP(AOECBEJPEBJ GPFGOBALKKM, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = null;
		if (GPFGOBALKKM == AOECBEJPEBJ.Anywhere)
		{
			return true;
		}
		bool flag = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC;
		if (GPFGOBALKKM == AOECBEJPEBJ.InRound && !flag)
		{
			DKMPBDOFJNA = "该指令只能在新暗区局内执行";
			return false;
		}
		if ((GPFGOBALKKM == AOECBEJPEBJ.OutOfRound) & flag)
		{
			DKMPBDOFJNA = "该指令只能回大厅后执行";
			return false;
		}
		return true;
	}
}
