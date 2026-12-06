using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class PNOCAGFGFKB
{
	private const string MLDKFNGBCBP = "{0}DzNewCycleRecord";

	public static bool JGAKJGGFCBN()
	{
		if (!GLINGIBLADB())
		{
			return false;
		}
		string key = $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}DzNewCycleRecord";
		if (PlayerPrefs.HasKey(key))
		{
			int num = PlayerPrefs.GetInt(key);
			if (EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG == num)
			{
				return false;
			}
		}
		return true;
	}

	public static bool BHJMNHPMLHE(bool MNOMJJDIJKA = false)
	{
		if (!GLINGIBLADB())
		{
			if (MNOMJJDIJKA)
			{
				LoggerHelper.Info("[种族塔]功能未开启");
			}
			return false;
		}
		if (!HLDLKPANENH())
		{
			if (MNOMJJDIJKA)
			{
				LoggerHelper.Info("[种族塔]功能未解锁");
			}
			return false;
		}
		if (!ENNNDELGEJD())
		{
			if (MNOMJJDIJKA)
			{
				LoggerHelper.Info("[种族塔]功能未开放");
			}
			return false;
		}
		return true;
	}

	public static bool ENNNDELGEJD()
	{
		if (EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG == 0)
		{
			return false;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG);
		if (dataById == null)
		{
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById.PJGLDKEOBNI || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > dataById.DPNEGCDHJHI)
		{
			return false;
		}
		return true;
	}

	public static uint HGPPGHKJCJC(NDEFOAFPFPE PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			NDEFOAFPFPE.Egg => 4u, 
			NDEFOAFPFPE.Gold => 3u, 
			NDEFOAFPFPE.Purple => 2u, 
			_ => 1u, 
		};
	}

	public static bool GLINGIBLADB()
	{
		return LKPKEOCIFAI.NDIFJAMGAPA.GetDataById(100052L).PGGIPMNNIKI == 1;
	}

	public static bool PLFFGBENOPN()
	{
		foreach (MLHMJKAIMIH item in LKPKEOCIFAI.GKAMLPIDIHB.GetList())
		{
			bool flag = true;
			foreach (uint item2 in item.CGBHNCDFFND)
			{
				if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item2, MDNIILLFDAD: false, 0L) == 0)
				{
					flag = false;
					break;
				}
			}
			if (flag && !EDHAMJHELMD.IMEHFOJFKKB.LBKHCNFCODG.Contains(item.IHCHOJFOAAJ))
			{
				return true;
			}
		}
		return false;
	}

	public static NDEFOAFPFPE HIFFMKNCNPH(uint PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			4u => NDEFOAFPFPE.Egg, 
			3u => NDEFOAFPFPE.Gold, 
			2u => NDEFOAFPFPE.Purple, 
			_ => NDEFOAFPFPE.Blue, 
		};
	}

	public static long DKNOJKBIKOB()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAC*/;
	}

	public PNOCAGFGFKB()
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

	public static bool KACFJACJEFK()
	{
		if (EDHAMJHELMD.IMEHFOJFKKB.PDEKOPLHGAO())
		{
			return EDHAMJHELMD.IMEHFOJFKKB.PLJAKHHNJGO.get_Item(NDEFOAFPFPE.Egg).KIHBECLLEMO() != 100;
		}
		return false;
	}

	public static bool FHBMIDFGNJK()
	{
		bool result = false;
		if (EDHAMJHELMD.IMEHFOJFKKB.EDCBMGDOMME == null)
		{
			return result;
		}
		uint num = EDHAMJHELMD.IMEHFOJFKKB.EDCBMGDOMME.GMBGEJMOFAI;
		foreach (JAILAIGBMAJ item in EDHAMJHELMD.IMEHFOJFKKB.BGDLBAIONEN)
		{
			if (item.KCIPJFKDOHH == num && item.EPGCFMFACNF <= EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE && !EDHAMJHELMD.IMEHFOJFKKB.AFNMNLPOIOI.Contains(item.IHCHOJFOAAJ))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static void JOLCBNMMKGC()
	{
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}DzNewCycleRecord", (int)EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG);
	}

	public static bool KLAHHOIDCMC()
	{
		if (!HLDLKPANENH() || !GLINGIBLADB())
		{
			return false;
		}
		if (EDHAMJHELMD.IMEHFOJFKKB.PFINJNBFBFG == 0)
		{
			return false;
		}
		if (!FHBMIDFGNJK() && !KACFJACJEFK() && !JGAKJGGFCBN())
		{
			return PLFFGBENOPN();
		}
		return true;
	}

	public static bool HLDLKPANENH()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Darkzone11);
	}
}
