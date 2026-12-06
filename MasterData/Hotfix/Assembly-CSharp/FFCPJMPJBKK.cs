using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class FFCPJMPJBKK : Singleton<FFCPJMPJBKK>
{
	public int LGJHIEOCKKN;

	public uint LALHFCNFCFF;

	public bool OEGDHJOCMHP;

	public bool BKCMCFANCAP;

	public bool NGODLCEKMJJ;

	public bool NONBLANBIFK;

	public bool BJKMLMMBDCM;

	private List<OMPPPPLGCLH> AMHLDHDOOGH;

	public List<JCBPGPOKLOP> EBHFAEMGONH = new List<JCBPGPOKLOP>();

	private const string BBEMPAJMNBB = "ESMainPanelNewRedDot";

	public bool ENKLPCMNOBP
	{
		get
		{
			return NGODLCEKMJJ;
		}
		set
		{
			NGODLCEKMJJ = value;
		}
	}

	public bool DAINLKPBGIF
	{
		get
		{
			return NONBLANBIFK;
		}
		set
		{
			NONBLANBIFK = value;
		}
	}

	public bool DCDNJLKAIBC
	{
		get
		{
			return BJKMLMMBDCM;
		}
		set
		{
			if (!PKOCEHJPOGO())
			{
				BJKMLMMBDCM = false;
			}
			else
			{
				BJKMLMMBDCM = value;
			}
		}
	}

	public List<JCBPGPOKLOP> LCIKMOLNKLE => EBHFAEMGONH;

	public static bool AFAJDBHNIDM()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(60000u);
	}

	public bool JECFLECOJLD()
	{
		return !PGCDLFJOLEL.HMJGALHBBFB("ESMainPanelNewRedDotnewTechnology");
	}

	public bool PKOCEHJPOGO()
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.FBKNIIGDICB;
		if (num != 0)
		{
			return Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(num);
		}
		return true;
	}

	public void FPKMFAAEKIN()
	{
		PGCDLFJOLEL.HOFNHGOGACB("ESMainPanelNewRedDotnewRepository", true);
	}

	public bool KHPPHFCMCGB()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.OOMGDALMDOJ())
		{
			return !PGCDLFJOLEL.HMJGALHBBFB("ESMainPanelNewRedDotnewTechnologyStore");
		}
		return false;
	}

	public bool HFFLHPHAOEF()
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.KDOELMBKJIM != 0 && Singleton<MHJIIPMGNOD>.Instance.LNHKANLMMFL();
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.CommonBattlepass) & flag)
		{
			return !PGCDLFJOLEL.HMJGALHBBFB("ESMainPanelNewRedDotnewBp");
		}
		return false;
	}

	public bool FCEEIPLLIOB()
	{
		if (Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD())
		{
			return !PGCDLFJOLEL.HMJGALHBBFB("ESMainPanelNewRedDotnewTechnologyRepair");
		}
		return false;
	}

	private int ELGJMDGHNJB(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		if (mHJIIPMGNOD?.MJBCLIGOCKL != null)
		{
			foreach (KeyValuePair<uint, GDHAKPPDOJN> item in mHJIIPMGNOD.MJBCLIGOCKL)
			{
				uint key = item.Key;
				if (key != 0 && (MHJIIPMGNOD.EHKDFGMHFMF(key) || MHJIIPMGNOD.LKJEFAANEIB(key)))
				{
					num++;
				}
			}
		}
		if (MHJIIPMGNOD.LOLOGPEIPDN())
		{
			num++;
		}
		return num;
	}

	public void IHFBPHJOBPO()
	{
		PGCDLFJOLEL.HOFNHGOGACB("ESMainPanelNewRedDotnewShpoStore", true);
	}

	public void AEFFMGLDKKJ()
	{
		PGCDLFJOLEL.HOFNHGOGACB("ESMainPanelNewRedDotnewTechnologyStore", true);
	}

	public bool GCOEDPEBBEI()
	{
		return !PGCDLFJOLEL.HMJGALHBBFB("ESMainPanelNewRedDotnewRepository");
	}

	public void HIEEPMPIBJD()
	{
		AMHLDHDOOGH = null;
		EBHFAEMGONH.Clear();
		LGJHIEOCKKN = 0;
		LALHFCNFCFF = 0u;
		OEGDHJOCMHP = false;
		ENKLPCMNOBP = false;
		DAINLKPBGIF = false;
		BKCMCFANCAP = false;
		BJKMLMMBDCM = false;
	}

	public bool LCAPOJKKDMC()
	{
		int num = -1;
		for (LinkedListNode<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> linkedListNode = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).FAOKMNEEOFH.NBHMNMMBONM().Last; linkedListNode != null; linkedListNode = linkedListNode.Previous)
		{
			if (linkedListNode.Value.LLODOHKONNJ.NHKPCEKHMKG == 41171 && num > -1)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(num);
				return true;
			}
			num = linkedListNode.Value.LLODOHKONNJ.NHKPCEKHMKG;
		}
		return false;
	}

	public void HDIJBLOHGME()
	{
		PGCDLFJOLEL.HOFNHGOGACB("ESMainPanelNewRedDotnewTechnologyRepair", true);
	}

	public bool PKKEGJHJBEP()
	{
		return !PGCDLFJOLEL.HMJGALHBBFB("ESMainPanelNewRedDotnewShpoStore");
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Level", KPADAMKMJCE);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("ESMainPanelRedRoot/ESMainPanel_Formation", ELGJMDGHNJB);
		LGJHIEOCKKN = 0;
		LALHFCNFCFF = 0u;
		OEGDHJOCMHP = false;
		ENKLPCMNOBP = false;
		DAINLKPBGIF = false;
		BKCMCFANCAP = false;
		BJKMLMMBDCM = false;
	}

	public void DAJPGIENCHA()
	{
		PGCDLFJOLEL.HOFNHGOGACB("ESMainPanelNewRedDotnewTechnology", true);
	}

	public void NPABBJGGCLN(JCBPGPOKLOP DMLAAAJAFLL)
	{
		EBHFAEMGONH.Add(DMLAAAJAFLL);
		Singleton<MessageSystemEx>.Instance.SendMessage(GKOJEFOGDGD.OnMainHintUpdate, null, null);
	}

	public void JPKCJJGHKEH()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.CommonBattlepass))
		{
			PGCDLFJOLEL.HOFNHGOGACB("ESMainPanelNewRedDotnewBp", true);
		}
	}

	private int KPADAMKMJCE(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		if (AMHLDHDOOGH == null)
		{
			AMHLDHDOOGH = new List<OMPPPPLGCLH>();
			LKPKEOCIFAI.HBDLHHPLNKP.ForcePreLoadAll();
			List<OMPPPPLGCLH> list = LKPKEOCIFAI.HBDLHHPLNKP.GetList();
			uint num = LKPKEOCIFAI.PBKDJDIEMAG.PCMMOEJPPCC;
			foreach (OMPPPPLGCLH item in list)
			{
				if (item.IHCHOJFOAAJ <= num && item.MJBEIBBKNIN.Count > 0)
				{
					AMHLDHDOOGH.Add(item);
				}
			}
		}
		int num2 = 0;
		foreach (OMPPPPLGCLH item2 in AMHLDHDOOGH)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.APLLMGLFJHI((int)item2.IHCHOJFOAAJ) == MHJIIPMGNOD.KJHOHHFCOOF.NeedClaim)
			{
				num2++;
			}
		}
		return num2;
	}

	public void DJAAOCDBCHP(int JFDBEBMJNEE)
	{
		EBHFAEMGONH.RemoveAt(JFDBEBMJNEE);
		Singleton<MessageSystemEx>.Instance.SendMessage(GKOJEFOGDGD.OnMainHintUpdate, null, null);
	}
}
