using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class GKCDCMLKJON : Singleton<GKCDCMLKJON>
{
	private Dictionary<uint, List<KIPPJKJMLFE>> ONFAGLJMOED;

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

	private bool OPPJKNLHICD()
	{
		foreach (KeyValuePair<uint, List<KIPPJKJMLFE>> item in ONFAGLJMOED)
		{
			bool flag = true;
			foreach (KIPPJKJMLFE item2 in item.Value)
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

	public List<KIPPJKJMLFE> PICCMMAIKFP(uint GEGHENLENEF)
	{
		if (!ONFAGLJMOED.TryGetValue(GEGHENLENEF, out var value))
		{
			return null;
		}
		value.Sort((KIPPJKJMLFE l, KIPPJKJMLFE r) => l.JJJALFFELEN() - r.JJJALFFELEN());
		return value;
	}

	public bool EABELMJBJIH(uint MMFBODLGBOG)
	{
		return Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PvpGuide, MMFBODLGBOG);
	}

	public bool EIFJHKHAKLF()
	{
		return JJCGJDIFGJE(JPOKLPIGEBM());
	}

	public bool JJCGJDIFGJE(uint AMBEGJFIDFJ)
	{
		if (ONFAGLJMOED == null || !ONFAGLJMOED.ContainsKey(AMBEGJFIDFJ))
		{
			return false;
		}
		bool flag = true;
		foreach (KIPPJKJMLFE item in ONFAGLJMOED.get_Item(AMBEGJFIDFJ))
		{
			if (item.PNPKGJGDIMB && !item.CEBFNMDHFAA)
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

	public bool GMFONBFGLAG(KIPPJKJMLFE DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			if (KAIFBANEJLP(DMLAAAJAFLL))
			{
				return true;
			}
			if (DMLAAAJAFLL.OIKKCBJGPPP() >= 1f)
			{
				return true;
			}
		}
		return false;
	}

	private void LHHNKLBJCJM(MapField<ulong, JHMIBOOBGDB> CEBPNNOPPPJ, MapField<ulong, JHMIBOOBGDB> AKJFFELAHPP)
	{
		if (AKJFFELAHPP == null || CEBPNNOPPPJ == null)
		{
			return;
		}
		foreach (ulong key in AKJFFELAHPP.Keys)
		{
			if (CEBPNNOPPPJ.ContainsKey(key))
			{
				CEBPNNOPPPJ[key] = AKJFFELAHPP[key];
			}
			else
			{
				CEBPNNOPPPJ.Add(key, AKJFFELAHPP[key]);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		ONFAGLJMOED = new Dictionary<uint, List<KIPPJKJMLFE>>();
		Singleton<MessageSystemEx>.Instance.AddListener(6005u, MOFCONBGMND);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
	}

	private void MOFCONBGMND(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null)
		{
			uint num = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
			uint num2 = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(0u);
			if (num == 2)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1190u, num2);
			}
		}
	}

	public uint JPOKLPIGEBM()
	{
		List<FJEKOPKMGFC> list = LKPKEOCIFAI.MAJCGFAMFPN.GetList();
		if (list.Count == 0)
		{
			return 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!EABELMJBJIH(list.get_Item(i).IHCHOJFOAAJ))
			{
				return list.get_Item(i).IHCHOJFOAAJ;
			}
		}
		return list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	public int MAIFJPCNBGP()
	{
		int num = 0;
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Nrtpvp) && EIFJHKHAKLF())
		{
			num++;
		}
		return num;
	}

	public void HIEEPMPIBJD()
	{
	}

	public void OGCGMPJLLOK(uint MMFBODLGBOG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PvpGuide, MMFBODLGBOG, JJKNCOLEFOO);
	}

	public void JCNNMALPNOG(uint[] MHCGPJJGOCF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PvpGuide, MHCGPJJGOCF, JJKNCOLEFOO);
	}

	public bool KAIFBANEJLP(KIPPJKJMLFE DMLAAAJAFLL)
	{
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PvpGuide, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public bool MOJOCPKNKLC(KIPPJKJMLFE DMLAAAJAFLL)
	{
		return true;
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MPCNKJNKGOL();
	}

	public int EFBAKFBEODP()
	{
		List<FJEKOPKMGFC> list = LKPKEOCIFAI.MAJCGFAMFPN.GetList();
		if (list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (EABELMJBJIH(list.get_Item(i).IHCHOJFOAAJ))
			{
				num++;
			}
		}
		return num;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6005u, MOFCONBGMND);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
	}

	public uint CFGCPCKAMNN(uint JJHIEGJDPCP)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PvpGuide, JJHIEGJDPCP);
	}

	public void MPCNKJNKGOL()
	{
		if (ONFAGLJMOED == null)
		{
			ONFAGLJMOED = new Dictionary<uint, List<KIPPJKJMLFE>>();
		}
		else
		{
			ONFAGLJMOED.Clear();
		}
		for (int i = 0; i < LKPKEOCIFAI.LNBDODHBBHL.Count; i++)
		{
			KIPPJKJMLFE kIPPJKJMLFE = new KIPPJKJMLFE(LKPKEOCIFAI.LNBDODHBBHL[i]);
			if (!ONFAGLJMOED.ContainsKey(kIPPJKJMLFE.PAPJDGEPNMB))
			{
				ONFAGLJMOED.set_Item(kIPPJKJMLFE.PAPJDGEPNMB, new List<KIPPJKJMLFE>());
			}
			ONFAGLJMOED.get_Item(kIPPJKJMLFE.PAPJDGEPNMB).Add(kIPPJKJMLFE);
		}
	}
}
