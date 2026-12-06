using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class MGPGAIFINMN : Singleton<MGPGAIFINMN>
{
	public enum NABAAOBLGDE
	{
		GuildWar = 1
	}

	private Dictionary<uint, List<BADCBGPKNCM>> KOLFNKGHGPH;

	private Dictionary<uint, List<LGDONJHMKFM>> ONFAGLJMOED;

	private RepeatedField<uint> FLBAIDNNLKK;

	private MapField<uint, bool> MKFOHBBDMIH;

	private uint NCHGJPAPHGJ;

	public void IJEAJKBBINE(JJJMFAELAMM FJIJPJEHALB)
	{
		foreach (uint item in FJIJPJEHALB.DDAJLKDBOMP)
		{
			if (!MKFOHBBDMIH.ContainsKey(item))
			{
				MKFOHBBDMIH.Add(item, value: true);
			}
		}
	}

	public MapField<uint, bool> CCIGJJPHFGF()
	{
		return Singleton<JIOGEJPBIEP>.Instance.GOOBPODMGPE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PvpGuide);
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null)
		{
			uint num = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
			DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
			if (num == 12)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(260000u, "Daily");
			}
		}
	}

	public void DDAJLKDBOMP(RepeatedField<uint> BNNFDFJMDGK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LEEKGDIDMIH lEEKGDIDMIH = new LEEKGDIDMIH();
		lEEKGDIDMIH.DDAJLKDBOMP.AddRange(BNNFDFJMDGK);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lEEKGDIDMIH, JJKNCOLEFOO);
	}

	public bool KAIFBANEJLP(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, IHCHOJFOAAJ);
	}

	private bool AMHOGNCNAND()
	{
		if (Singleton<KILGDGPEMBF>.Instance.BEJMJAJHKFM())
		{
			return true;
		}
		if (Singleton<HNKJJLDNLFI>.Instance.BEJMJAJHKFM() || Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC())
		{
			return true;
		}
		if (Singleton<BGOLELMCJCK>.Instance.EMKDEOLPNKE() > 0)
		{
			return true;
		}
		if (PLFFLBMABNE.EMDOPJFCKIN())
		{
			return true;
		}
		if (Singleton<KILGDGPEMBF>.Instance.FIHBBJAHPIM())
		{
			return true;
		}
		return false;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LBGPOBDBGOB>(AFKDMDMGOAJ.MsgScQuestCount, KBDFBHFACEJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JJJMFAELAMM>(AFKDMDMGOAJ.MsgScReadNewDailyQuest, IJEAJKBBINE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ENPOPACHBNJ>(AFKDMDMGOAJ.MsgScResetDailyRewardsGroup, CJLDGCALLHN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, MOFCONBGMND);
	}

	public void OGCGMPJLLOK(uint MMFBODLGBOG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, MMFBODLGBOG, JJKNCOLEFOO);
	}

	public List<CANGFAFCLFG> CDAPILCINGO()
	{
		List<CANGFAFCLFG> list = new List<CANGFAFCLFG>();
		APJJDNKLCGD dataById = LKPKEOCIFAI.ILNJNMLIICI.GetDataById(NCHGJPAPHGJ);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.BAAFFGEDLBK)
		{
			CANGFAFCLFG dataById2 = LKPKEOCIFAI.LJFCKJMFBGI.GetDataById(item);
			if (dataById2 != null)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public int CJEPBHAHAIJ()
	{
		int num = 0;
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.QuestGuide) && EIFJHKHAKLF(3u))
		{
			num++;
		}
		return num;
	}

	public uint GEDMIPBEBED()
	{
		uint num = JPOKLPIGEBM();
		DGEDBKFHPIN dataById = LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(num);
		if (dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0u;
		}
		uint result = 0u;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num2 = dataById.BJHIGAPDGBP[i];
			BICHEFOHBHG dataById2 = LKPKEOCIFAI.GBCMHPCMLON.GetDataById(num2);
			if (!KAIFBANEJLP(num2) && dataById2.NLCEOGLCJCH == 1)
			{
				return dataById.BJHIGAPDGBP[i];
			}
			if (dataById2.NLCEOGLCJCH == 1)
			{
				result = num2;
			}
		}
		return result;
	}

	public bool EIFJHKHAKLF(uint PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case 1u:
		{
			if (KOLFNKGHGPH == null)
			{
				return false;
			}
			if (KOLFNKGHGPH.ContainsKey(PAPJDGEPNMB))
			{
				foreach (BADCBGPKNCM item in KOLFNKGHGPH.get_Item(PAPJDGEPNMB))
				{
					if (item.PNPKGJGDIMB && !item.CEBFNMDHFAA)
					{
						return true;
					}
				}
			}
			uint BFMPJPGMEJJ = 0u;
			bool KOHLAEGPAID = false;
			LIFEABCABAK(out BFMPJPGMEJJ, out KOHLAEGPAID);
			if (!KOHLAEGPAID && BFMPJPGMEJJ != 0)
			{
				return true;
			}
			if (Singleton<MAIACLPCDLN>.Instance.GGLIODGANBO())
			{
				return true;
			}
			break;
		}
		case 2u:
			return AMHOGNCNAND();
		case 3u:
			return JJCGJDIFGJE(JPOKLPIGEBM());
		case 4u:
			return Singleton<MGBNOPPFPEK>.Instance.MMHKPEPPICO();
		case 5u:
			return Singleton<MGBNOPPFPEK>.Instance.PJDOBIFHIMF();
		}
		return false;
	}

	public uint IAAFEOBGLGK()
	{
		uint num = JPOKLPIGEBM();
		DGEDBKFHPIN dataById = LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(num);
		if (dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0u;
		}
		uint num2 = 0u;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.GBCMHPCMLON.GetDataById(num3).NLCEOGLCJCH == 1)
			{
				num2++;
			}
		}
		return num2;
	}

	public unsafe List<LGDONJHMKFM> FLNEGAHMBIE(uint GEGHENLENEF)
	{
		if (!ONFAGLJMOED.TryGetValue(GEGHENLENEF, out var value))
		{
			return null;
		}
		value.Sort((LGDONJHMKFM left, LGDONJHMKFM right) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((uint)(/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0009: Stack underflow*/ = /*Error near IL_0009: Stack underflow*/;
			/*Error near IL_0009: Unknown opcode: 0xBB*/;
		});
		return value;
	}

	private void LHHNKLBJCJM(MapField<uint, bool> CEBPNNOPPPJ, MapField<uint, bool> AKJFFELAHPP)
	{
		//Discarded unreachable code: IL_0013, IL_001b, IL_001d, IL_001f, IL_003e, IL_004a
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_000d->IL004a: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_001b*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Could not find block for branch target IL_003e*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ > 6)
		{
			/*Error: Could not find block for branch target IL_001f*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ < (int)checked((byte)unchecked((nint)checked((nuint)/*Error near IL_000a: Stack underflow*/))))
		{
			/*Error: Could not find block for branch target IL_004a*/;
		}
		if ((int)/*Error near IL_0014: Stack underflow*/ > (int)checked((short)unchecked(/*Error near IL_000e: Stack underflow*/ * /*Error near IL_000e: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0017: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0017: Unknown opcode: 0xA8*/;
	}

	public void LIFEABCABAK(out uint BFMPJPGMEJJ, out bool KOHLAEGPAID)
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(8000u, 0L);
		BFMPJPGMEJJ = 0u;
		List<CANGFAFCLFG> list = CDAPILCINGO();
		int num2 = 0;
		foreach (CANGFAFCLFG item in list)
		{
			if (num >= item.DNKINNAGKKE && !KFGPGBIBILG(item.BJHIGAPDGBP))
			{
				BFMPJPGMEJJ = item.BJHIGAPDGBP;
				if (Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily, item.BJHIGAPDGBP))
				{
					num2++;
					BFMPJPGMEJJ = 0u;
				}
			}
		}
		KOHLAEGPAID = num2 == list.Count;
	}

	public void MPCNKJNKGOL()
	{
		if (KOLFNKGHGPH == null)
		{
			KOLFNKGHGPH = new Dictionary<uint, List<BADCBGPKNCM>>();
		}
		else
		{
			KOLFNKGHGPH.Clear();
		}
		for (int i = 0; i < LKPKEOCIFAI.LIPPKHELDNA.Count; i++)
		{
			BADCBGPKNCM bADCBGPKNCM = new BADCBGPKNCM(LKPKEOCIFAI.LIPPKHELDNA[i]);
			if (!KOLFNKGHGPH.ContainsKey(bADCBGPKNCM.PAPJDGEPNMB))
			{
				KOLFNKGHGPH.set_Item(bADCBGPKNCM.PAPJDGEPNMB, new List<BADCBGPKNCM>());
			}
			KOLFNKGHGPH.get_Item(bADCBGPKNCM.PAPJDGEPNMB).Add(bADCBGPKNCM);
		}
		if (ONFAGLJMOED == null)
		{
			ONFAGLJMOED = new Dictionary<uint, List<LGDONJHMKFM>>();
		}
		else
		{
			ONFAGLJMOED.Clear();
		}
		for (int j = 0; j < LKPKEOCIFAI.GBCMHPCMLON.Count; j++)
		{
			LGDONJHMKFM lGDONJHMKFM = new LGDONJHMKFM(LKPKEOCIFAI.GBCMHPCMLON[j]);
			if (!ONFAGLJMOED.ContainsKey(lGDONJHMKFM.PAPJDGEPNMB))
			{
				ONFAGLJMOED.set_Item(lGDONJHMKFM.PAPJDGEPNMB, new List<LGDONJHMKFM>());
			}
			ONFAGLJMOED.get_Item(lGDONJHMKFM.PAPJDGEPNMB).Add(lGDONJHMKFM);
		}
	}

	private bool OPPJKNLHICD()
	{
		foreach (KeyValuePair<uint, List<LGDONJHMKFM>> item in ONFAGLJMOED)
		{
			bool flag = true;
			foreach (LGDONJHMKFM item2 in item.Value)
			{
				if (item2.PNPKGJGDIMB && !item2.CEBFNMDHFAA)
				{
					return true;
				}
				if (!item2.PNPKGJGDIMB || !item2.CEBFNMDHFAA)
				{
					flag = false;
				}
			}
			if (flag && !EABELMJBJIH(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public int OFIEPGPEHOL()
	{
		uint num = JPOKLPIGEBM();
		DGEDBKFHPIN dataById = LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(num);
		if (dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0;
		}
		int num2 = 0;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById.BJHIGAPDGBP[i];
			BICHEFOHBHG dataById2 = LKPKEOCIFAI.GBCMHPCMLON.GetDataById(num3);
			if (!KAIFBANEJLP(num3) && dataById2.NLCEOGLCJCH == 1)
			{
				return num2 + 1;
			}
			if (dataById2.NLCEOGLCJCH == 1)
			{
				num2++;
			}
		}
		return num2;
	}

	public uint EJFGGMMJLLB()
	{
		List<BGLPIEGMLGM> list = LKPKEOCIFAI.FPNGIGMFBFG.GetList();
		return list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	public uint JPOKLPIGEBM()
	{
		List<BGLPIEGMLGM> list = LKPKEOCIFAI.FPNGIGMFBFG.GetList();
		if (list.Count == 0)
		{
			return 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			DGEDBKFHPIN dataById = LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(list.get_Item(i).BJHIGAPDGBP);
			for (int j = 0; j < dataById.BJHIGAPDGBP.Count; j++)
			{
				if (!KAIFBANEJLP(dataById.BJHIGAPDGBP[j]))
				{
					return list.get_Item(i).IHCHOJFOAAJ;
				}
			}
			if (!EABELMJBJIH(list.get_Item(i).IHCHOJFOAAJ))
			{
				return list.get_Item(i).IHCHOJFOAAJ;
			}
		}
		return list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	public uint DAPAANOBLBO(uint JIIPEPEMJPO, uint JFGFCAEPGNK, uint PAPJDGEPNMB)
	{
		JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP jDHFDOCGBMJ = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily;
		switch (PAPJDGEPNMB)
		{
		case 1u:
			jDHFDOCGBMJ = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily;
			break;
		case 2u:
			jDHFDOCGBMJ = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Week;
			break;
		}
		if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(jDHFDOCGBMJ, JIIPEPEMJPO))
		{
			return JFGFCAEPGNK;
		}
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(jDHFDOCGBMJ, JIIPEPEMJPO);
		if (num > JFGFCAEPGNK)
		{
			num = JFGFCAEPGNK;
		}
		return num;
	}

	public bool EABELMJBJIH(uint MMFBODLGBOG)
	{
		return Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, MMFBODLGBOG);
	}

	private bool MGPDJJJKHFE(uint PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		if (PAPJDGEPNMB == 1)
		{
			MBODMMLLPAP mBODMMLLPAP = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME;
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (mBODMMLLPAP == null || num < mBODMMLLPAP.OLFFCCHBKAN || num >= mBODMMLLPAP.OLHCEDOOEKK)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public LGDONJHMKFM KLFKNBLEPDK()
	{
		uint num = GEDMIPBEBED();
		uint num2 = JPOKLPIGEBM();
		LGDONJHMKFM lGDONJHMKFM = null;
		if (ONFAGLJMOED.TryGetValue(num2, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).BJHIGAPDGBP == num)
				{
					lGDONJHMKFM = value.get_Item(i);
					break;
				}
			}
		}
		if (lGDONJHMKFM == null)
		{
			DGEDBKFHPIN dataById = LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(num2);
			if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
			{
				uint num3 = dataById.BJHIGAPDGBP[0];
				lGDONJHMKFM = new LGDONJHMKFM(LKPKEOCIFAI.GBCMHPCMLON.GetDataById(num3));
			}
		}
		return lGDONJHMKFM;
	}

	public void JCNNMALPNOG(uint[] MHCGPJJGOCF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, MHCGPJJGOCF, JJKNCOLEFOO);
	}

	private void MOFCONBGMND(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null)
		{
			uint num = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
			uint num2 = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
			if (num == 11)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1138u, num2);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		KOLFNKGHGPH = new Dictionary<uint, List<BADCBGPKNCM>>();
		ONFAGLJMOED = new Dictionary<uint, List<LGDONJHMKFM>>();
		FLBAIDNNLKK = new RepeatedField<uint>();
		MKFOHBBDMIH = new MapField<uint, bool>();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LBGPOBDBGOB>(AFKDMDMGOAJ.MsgScQuestCount, KBDFBHFACEJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JJJMFAELAMM>(AFKDMDMGOAJ.MsgScReadNewDailyQuest, IJEAJKBBINE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ENPOPACHBNJ>(AFKDMDMGOAJ.MsgScResetDailyRewardsGroup, CJLDGCALLHN);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, MOFCONBGMND);
	}

	public List<uint> IMJILODPJOC()
	{
		List<uint> list = new List<uint>();
		LKPKEOCIFAI.GGBJPBJMCFA.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.GGBJPBJMCFA.Count; i++)
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(LKPKEOCIFAI.GGBJPBJMCFA[i].OAAKLNNDLNH))
			{
				continue;
			}
			switch (LKPKEOCIFAI.GGBJPBJMCFA[i].OAAKLNNDLNH)
			{
			case 19000u:
				if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0 && Singleton<BGOLELMCJCK>.Instance.JDBFMIGPJJM())
				{
					list.Add(LKPKEOCIFAI.GGBJPBJMCFA[i].BJHIGAPDGBP);
				}
				break;
			case 33001u:
				if (Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO() != null)
				{
					list.Add(LKPKEOCIFAI.GGBJPBJMCFA[i].BJHIGAPDGBP);
				}
				break;
			case 28000u:
				if (!Singleton<LCHCJLPEHJI>.Instance.DCLLBKHHCDG())
				{
					list.Add(LKPKEOCIFAI.GGBJPBJMCFA[i].BJHIGAPDGBP);
				}
				break;
			default:
				list.Add(LKPKEOCIFAI.GGBJPBJMCFA[i].BJHIGAPDGBP);
				break;
			}
		}
		return list;
	}

	public bool KFGPGBIBILG(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily, IHCHOJFOAAJ);
	}

	public int MAIFJPCNBGP()
	{
		int num = 0;
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.QuestDaily) && EIFJHKHAKLF(1u))
		{
			num++;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.QuestDaily) && EIFJHKHAKLF(2u))
		{
			num++;
		}
		return num;
	}

	public bool JJCGJDIFGJE(uint AMBEGJFIDFJ)
	{
		if (ONFAGLJMOED == null)
		{
			LoggerHelper.Error("没收到网络消息前, 访问了该方法???");
			return false;
		}
		if (!ONFAGLJMOED.ContainsKey(AMBEGJFIDFJ))
		{
			return false;
		}
		bool flag = true;
		foreach (LGDONJHMKFM item in ONFAGLJMOED.get_Item(AMBEGJFIDFJ))
		{
			if (item == null)
			{
				LoggerHelper.Error("newbieQuestData is null ???");
				continue;
			}
			if (item.PNPKGJGDIMB && !item.CEBFNMDHFAA && ((item.JDHFDOCGBMJ == 1 && item.BJHIGAPDGBP == GEDMIPBEBED()) || item.JDHFDOCGBMJ == 2))
			{
				return true;
			}
			if (!item.PNPKGJGDIMB || !item.CEBFNMDHFAA)
			{
				flag = false;
			}
		}
		if (flag && !EABELMJBJIH(AMBEGJFIDFJ))
		{
			return true;
		}
		return false;
	}

	public void KAKCJILEFJA(uint[] BNNFDFJMDGK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily, BNNFDFJMDGK, JJKNCOLEFOO);
	}

	public float OIKKCBJGPPP(uint JIIPEPEMJPO, uint JFGFCAEPGNK, uint PAPJDGEPNMB)
	{
		return Mathf.Min((float)DAPAANOBLBO(JIIPEPEMJPO, JFGFCAEPGNK, PAPJDGEPNMB) * 1f / (float)JFGFCAEPGNK, 1f);
	}

	public bool ILHHHFJDEOA(BADCBGPKNCM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			if (DMLAAAJAFLL.PAPJDGEPNMB == 1)
			{
				if (LGFOFLHBBGN(DMLAAAJAFLL))
				{
					return true;
				}
				if (DMLAAAJAFLL.OIKKCBJGPPP() >= 1f)
				{
					return true;
				}
			}
			else if (DMLAAAJAFLL.PAPJDGEPNMB == 2)
			{
				if (LGFOFLHBBGN(DMLAAAJAFLL))
				{
					return true;
				}
				if (DMLAAAJAFLL.OIKKCBJGPPP() >= 1f)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CJLDGCALLHN(ENPOPACHBNJ FJIJPJEHALB)
	{
		NCHGJPAPHGJ = FJIJPJEHALB.MBMJKPHGIHI;
	}

	public List<uint> FODEHCDGICH()
	{
		List<uint> list = new List<uint>();
		List<BADCBGPKNCM> list2 = GGNKEKKJFPH();
		if (list2 == null)
		{
			return list;
		}
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		for (int i = 0; i < list2.Count; i++)
		{
			BADCBGPKNCM bADCBGPKNCM = list2.get_Item(i);
			if (bADCBGPKNCM.NNKOAHKALBK != 0 && !MKFOHBBDMIH.ContainsKey(bADCBGPKNCM.BJHIGAPDGBP))
			{
				list.Add((uint)(i + 1));
				repeatedField.Add(bADCBGPKNCM.BJHIGAPDGBP);
			}
		}
		if (repeatedField.Count > 0)
		{
			DDAJLKDBOMP(repeatedField);
		}
		return list;
	}

	public bool GMFONBFGLAG(LGDONJHMKFM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, DMLAAAJAFLL.BJHIGAPDGBP) == PNJFNFMIEAA.Received || Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, DMLAAAJAFLL.BJHIGAPDGBP) == PNJFNFMIEAA.CanReceive))
		{
			return true;
		}
		return false;
	}

	public bool NCAKLDJNFDC(uint IHCHOJFOAAJ)
	{
		foreach (uint item in FLBAIDNNLKK)
		{
			if (item == IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	public void KHDBCLJDKGA(uint[] JBCIIOFOBAC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily, JBCIIOFOBAC, JJKNCOLEFOO);
	}

	public bool CJAHFMGJGKO()
	{
		return EABELMJBJIH(EJFGGMMJLLB());
	}

	public List<BADCBGPKNCM> GGNKEKKJFPH()
	{
		List<BADCBGPKNCM> list = new List<BADCBGPKNCM>();
		KOLFNKGHGPH.TryGetValue(1u, out var value);
		if (value == null)
		{
			return list;
		}
		foreach (BADCBGPKNCM item in value)
		{
			if (NCAKLDJNFDC(item.BJHIGAPDGBP) || (item.NNKOAHKALBK != 0 && !Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(item.NNKOAHKALBK)))
			{
				continue;
			}
			if (item.LIBJHDKCLGM.OMBPLMEOGJG.OMLJOLDNBOE.Count > 0)
			{
				uint pAPJDGEPNMB = item.LIBJHDKCLGM.OMBPLMEOGJG.OMLJOLDNBOE[0];
				uint iMBDBDFDNLH = item.LIBJHDKCLGM.OMBPLMEOGJG.DNKINNAGKKE[0];
				if (!MGPDJJJKHFE(pAPJDGEPNMB, iMBDBDFDNLH))
				{
					continue;
				}
			}
			list.Add(item);
		}
		list.Sort((BADCBGPKNCM left, BADCBGPKNCM right) =>
		{
			if (left.JJJALFFELEN() > right.JJJALFFELEN())
			{
				return 1;
			}
			if (left.JJJALFFELEN() == right.JJJALFFELEN())
			{
				if (left.GMMDDKGEFAI < right.GMMDDKGEFAI)
				{
					return -1;
				}
				if (left.GMMDDKGEFAI > right.GMMDDKGEFAI)
				{
					return 1;
				}
				return (int)(left.BJHIGAPDGBP - right.BJHIGAPDGBP);
			}
			return -1;
		});
		return list;
	}

	private void KBDFBHFACEJ(LBGPOBDBGOB FJIJPJEHALB)
	{
		NCHGJPAPHGJ = FJIJPJEHALB.ACKBJCHJADL.DENABBJPBLC;
		FLBAIDNNLKK = FJIJPJEHALB.ACKBJCHJADL.LFNKODCDLDE;
		MKFOHBBDMIH = new MapField<uint, bool>();
		foreach (uint item in FJIJPJEHALB.ACKBJCHJADL.PNCJDINIMHN)
		{
			if (!MKFOHBBDMIH.ContainsKey(item))
			{
				MKFOHBBDMIH.Add(item, value: true);
			}
		}
		MPCNKJNKGOL();
	}

	public unsafe void PICCMMAIKFP(uint GEGHENLENEF, int PAPJDGEPNMB, List<LGDONJHMKFM> PLDNADKNAIA)
	{
		if (!ONFAGLJMOED.TryGetValue(GEGHENLENEF, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).JDHFDOCGBMJ == PAPJDGEPNMB)
			{
				PLDNADKNAIA.Add(value.get_Item(i));
			}
		}
		PLDNADKNAIA.Sort((LGDONJHMKFM left, LGDONJHMKFM right) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((uint)(/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0009: Stack underflow*/ = /*Error near IL_0009: Stack underflow*/;
			/*Error near IL_0009: Unknown opcode: 0xBB*/;
		});
	}

	public bool MOJOCPKNKLC(LGDONJHMKFM DMLAAAJAFLL)
	{
		return true;
	}

	public MapField<uint, bool> KCNNMBEJEDO()
	{
		return Singleton<JIOGEJPBIEP>.Instance.FHHMMPJPLKD(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily);
	}

	public bool LGFOFLHBBGN(BADCBGPKNCM DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			if (DMLAAAJAFLL.PAPJDGEPNMB == 1)
			{
				return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Daily, DMLAAAJAFLL.BJHIGAPDGBP);
			}
			if (DMLAAAJAFLL.PAPJDGEPNMB == 2)
			{
				return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Week, DMLAAAJAFLL.BJHIGAPDGBP);
			}
		}
		return false;
	}

	public int EFBAKFBEODP()
	{
		List<BGLPIEGMLGM> list = LKPKEOCIFAI.FPNGIGMFBFG.GetList();
		if (list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			bool flag = true;
			DGEDBKFHPIN dataById = LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(list.get_Item(i).BJHIGAPDGBP);
			for (int j = 0; j < dataById.BJHIGAPDGBP.Count; j++)
			{
				if (!KAIFBANEJLP(dataById.BJHIGAPDGBP[j]))
				{
					flag = false;
					break;
				}
			}
			if (EABELMJBJIH(list.get_Item(i).IHCHOJFOAAJ) & flag)
			{
				num++;
			}
		}
		return num;
	}

	public bool KAIFBANEJLP(LGDONJHMKFM DMLAAAJAFLL)
	{
		if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Guide, DMLAAAJAFLL.BJHIGAPDGBP) == PNJFNFMIEAA.Received)
		{
			return true;
		}
		return false;
	}

	public void DPGJBJNNIGD()
	{
	}
}
