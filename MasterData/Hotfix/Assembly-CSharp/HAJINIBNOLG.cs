using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HAJINIBNOLG
{
	private PDBEEJFABON LIBJHDKCLGM;

	public PLAHKNKKOLD IGBDEHGIBJE;

	public GBFLNFOBJED MGAHONGEDDF;

	public JPKBLHJDOAI BLHKFOPIGOA;

	public JPKBLHJDOAI MMDBAKJCKLJ;

	public int OGDJMLEPNMA;

	public bool MGEGOFEHKFH;

	public bool POFBLAEFCND;

	public bool DHHGHKBONAK;

	public bool APLJBEBEKEL;

	public long HLANHNLGGHI;

	public uint BJHIGAPDGBP
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.IHCHOJFOAAJ;
			}
			return 0u;
		}
	}

	public ulong NCJEBBJBGDG
	{
		get
		{
			if (IGBDEHGIBJE != null)
			{
				return IGBDEHGIBJE.NCJEBBJBGDG;
			}
			if (MGAHONGEDDF != null)
			{
				return MGAHONGEDDF.OAMJEAIBFKL.NCJEBBJBGDG;
			}
			return 0uL;
		}
	}

	public uint HPBMEAHPKOB
	{
		get
		{
			if (MGAHONGEDDF != null)
			{
				return MGAHONGEDDF.HCJPPENCLFB;
			}
			return 0u;
		}
	}

	public JPKBLHJDOAI LOFOELMBDBM
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.LOFOELMBDBM;
			}
			return BLHKFOPIGOA;
		}
		set
		{
			BLHKFOPIGOA = value;
		}
	}

	public JPKBLHJDOAI JNKJGPLPKNN
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.BFMLOLHOLPC;
			}
			return MMDBAKJCKLJ;
		}
		set
		{
			MMDBAKJCKLJ = value;
		}
	}

	public GFBBFMPFIAP PAPJDGEPNMB
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.PAPJDGEPNMB;
			}
			return GFBBFMPFIAP.None;
		}
	}

	public JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP NKBCJCNDMPF
	{
		get
		{
			JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP result = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassDailyTimeLimit;
			switch (PAPJDGEPNMB)
			{
			case GFBBFMPFIAP.None:
				HNPDKPBBNJF.JDBICMFCDPD("bp类型为空");
				break;
			case GFBBFMPFIAP.TaskDaily:
				result = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassDailyTimeLimit;
				break;
			case GFBBFMPFIAP.TaskWeekly:
				result = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassWeeklyTimeLimit;
				break;
			case GFBBFMPFIAP.TaskCooperation:
				result = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassShare;
				break;
			case GFBBFMPFIAP.TaskSeason:
				result = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassSeasonTimeLimit;
				break;
			}
			return result;
		}
	}

	public uint JFGFCAEPGNK
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.HBKAGACFDJP;
			}
			return 0u;
		}
	}

	public MapField<uint, uint> NLDIEBOKMDP
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.EMPMEEGDDMO;
			}
			return null;
		}
	}

	public uint NNKOAHKALBK
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.GFLKNMHEKGO;
			}
			return 0u;
		}
	}

	public uint MANAOIMKCFA
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.NMHMODCDEBD;
			}
			return 0u;
		}
	}

	public string HDJGHIGNODI
	{
		get
		{
			if (!OINPOFPCMGN)
			{
				return LIBJHDKCLGM.HDJGHIGNODI;
			}
			return "";
		}
	}

	public BJADCFOKLJF FEMNJNOHKOC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool PNPKGJGDIMB => Singleton<OPGCIHCJCFK>.Instance.ILHHHFJDEOA(this);

	public bool CEBFNMDHFAA => Singleton<OPGCIHCJCFK>.Instance.LGFOFLHBBGN(this);

	public bool MOLNONHGCHJ => PAPJDGEPNMB == GFBBFMPFIAP.TaskNew;

	public bool AJOAACDBOFH => PAPJDGEPNMB == GFBBFMPFIAP.TaskCooperation;

	public bool OFCIEKAHIAA => PAPJDGEPNMB == GFBBFMPFIAP.TaskWeekly;

	public bool LCBKLHMIHLP => IGBDEHGIBJE != null;

	public bool EPOFLGPKPBM => MGAHONGEDDF != null;

	public bool OINPOFPCMGN => LIBJHDKCLGM == null;

	public string BPFGNGLHPHH()
	{
		return Mathf.FloorToInt(DIKLJMOJEML() * 100f) + "%";
	}

	public float DIKLJMOJEML()
	{
		if (!OINPOFPCMGN)
		{
			return Mathf.Min(OIKKCBJGPPP() / (float)JFGFCAEPGNK, 1f);
		}
		return 0f;
	}

	public HAJINIBNOLG(PDBEEJFABON DMLAAAJAFLL, int OGDJMLEPNMA)
	{
		LIBJHDKCLGM = DMLAAAJAFLL;
		this.OGDJMLEPNMA = OGDJMLEPNMA;
	}

	public string GFMLNLHILGP()
	{
		return $"{OIKKCBJGPPP()}/{JFGFCAEPGNK}";
	}

	public float OIKKCBJGPPP()
	{
		JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP eCDGNHPHMDP = NKBCJCNDMPF;
		uint hDBFGMFFHOE = BJHIGAPDGBP;
		if (EPOFLGPKPBM)
		{
			eCDGNHPHMDP = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept;
			hDBFGMFFHOE = MGAHONGEDDF.HCJPPENCLFB;
		}
		if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(eCDGNHPHMDP, hDBFGMFFHOE))
		{
			return JFGFCAEPGNK;
		}
		return Singleton<OPGCIHCJCFK>.Instance.MFFAEPKEHON(eCDGNHPHMDP, hDBFGMFFHOE);
	}

	public int JJJALFFELEN()
	{
		if (EPOFLGPKPBM)
		{
			if (PNPKGJGDIMB)
			{
				if (CEBFNMDHFAA)
				{
					return 3;
				}
				return 0;
			}
			return 1;
		}
		if (LCBKLHMIHLP)
		{
			if (IGBDEHGIBJE.BFNMHCFDELN == 1)
			{
				return 0;
			}
			if (IGBDEHGIBJE.BFNMHCFDELN == 0)
			{
				return 1;
			}
			if (IGBDEHGIBJE.BFNMHCFDELN == 2)
			{
				return 3;
			}
		}
		if (PNPKGJGDIMB)
		{
			if (CEBFNMDHFAA)
			{
				return 3;
			}
			if (MGEGOFEHKFH || POFBLAEFCND)
			{
				return 2;
			}
			if (AJOAACDBOFH)
			{
				return 1;
			}
			return 0;
		}
		if (MGEGOFEHKFH || POFBLAEFCND)
		{
			return 2;
		}
		return 1;
	}

	public string MIEBFNKDPDE(Text EFAOABPGIJN = null)
	{
		if (!OINPOFPCMGN)
		{
			uint num = (uint)OIKKCBJGPPP();
			if (num > JFGFCAEPGNK)
			{
				num = JFGFCAEPGNK;
			}
			_ = JFGFCAEPGNK;
			string text = MHCKECCEIAH.PMCCOBJEEKE(num);
			string text2 = MHCKECCEIAH.PMCCOBJEEKE(JFGFCAEPGNK);
			string text3 = text + "/" + text2;
			if (EFAOABPGIJN != null)
			{
				EFAOABPGIJN.text = text3;
				if (CPCHHGOFGPK.KMEIPDMMCHG(EFAOABPGIJN) > 1)
				{
					text3 = text + "\n/" + text2;
				}
			}
			return text3;
		}
		return "0";
	}
}
