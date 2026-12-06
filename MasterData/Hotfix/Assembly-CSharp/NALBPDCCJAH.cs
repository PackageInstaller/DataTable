using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class NALBPDCCJAH : Singleton<NALBPDCCJAH>, EPHGNHELIJI
{
	private bool DLBMCFGOBAB;

	public uint PFINJNBFBFG;

	public uint HADLJHNHFNC;

	[CompilerGenerated]
	private long NAOHFMAMAEN__BackingField;

	[CompilerGenerated]
	private long KCJKAALEAFC__BackingField;

	private readonly Dictionary<uint, bool> HPBCCOONBHM = new Dictionary<uint, bool>();

	private readonly Dictionary<uint, uint> KJCFEKCPIJF = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> BJPIPJJJABL = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> KDEJGALAICC = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> FAHMNKHKBFH = new Dictionary<uint, uint>();

	public long ONICPOLHFEP
	{
		[CompilerGenerated]
		get
		{
			return NAOHFMAMAEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NAOHFMAMAEN__BackingField = value;
		}
	}

	public long INGKKACELNO
	{
		[CompilerGenerated]
		get
		{
			return KCJKAALEAFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCJKAALEAFC__BackingField = value;
		}
	}

	public DICHBKPMNOC EGLPDPCLLEL => LKPKEOCIFAI.HMFIPOCOPNO.GetDataById(HADLJHNHFNC);

	private void LEMDFKONFLD(KJMMGIAKGMG PCDMMJHAEDB)
	{
		if (PCDMMJHAEDB.EOPPDDPFHHN == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, BIJEFKJBKGI.FEJGOHGFLLM.JPBEJAFKCCE> item in PCDMMJHAEDB.EOPPDDPFHHN.HPOFMLPILJM)
		{
			HPBCCOONBHM.set_Item(item.Key, item.Value.IDHNKHMOEHN);
			KJCFEKCPIJF.set_Item(item.Key, item.Value.JPHBINHCMEL);
			BJPIPJJJABL.set_Item(item.Key, item.Value.PLELILHFDON);
			KDEJGALAICC.set_Item(item.Key, item.Value.BMEIDPOBFAE);
		}
		DLBMCFGOBAB = true;
	}

	public bool FIHBBJAHPIM()
	{
		DICHBKPMNOC dataById = LKPKEOCIFAI.HMFIPOCOPNO.GetDataById(HADLJHNHFNC);
		if (dataById == null)
		{
			return false;
		}
		JGGABICAJGB dataById2 = LKPKEOCIFAI.CPBAIFJILOF.GetDataById(dataById.MBGCGHNLCCB);
		if (dataById2 == null || dataById2.GICFPAGICGE == null)
		{
			return false;
		}
		long num = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(PFINJNBFBFG).INGKKACELNO;
		foreach (uint item in dataById2.GICFPAGICGE)
		{
			AOPONOIBMIH dataById3 = LKPKEOCIFAI.NHDPBBIHNDA.GetDataById(item);
			if (dataById3 == null)
			{
				return false;
			}
			if (DGBDMECCNMH(item) && num + 3600 * dataById3.EAFGFACGJOP - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= 0 && PGCDLFJOLEL.OOCOIBFDPPE("CardFlipEnterItemRedPoint" + item) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public uint MMPEBAHFKCC(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return 0u;
		}
		if (KDEJGALAICC.ContainsKey(PAPNJOHELJJ))
		{
			return KDEJGALAICC.get_Item(PAPNJOHELJJ);
		}
		return 0u;
	}

	public bool AAIJGCGCEKM(uint PAPNJOHELJJ, int JFDBEBMJNEE)
	{
		uint num = MMPEBAHFKCC(PAPNJOHELJJ);
		switch (JFDBEBMJNEE)
		{
		case 0:
			if (num != 1 && num != 3 && num != 5)
			{
				return num == 7;
			}
			return true;
		case 1:
			if (num != 2 && num != 3 && num != 6)
			{
				return num == 7;
			}
			return true;
		case 2:
			if (num != 4 && num != 5 && num != 6)
			{
				return num == 7;
			}
			return true;
		default:
			Debug.LogError($"index:{JFDBEBMJNEE} > 2 in NetCmdCardFlipData.GetTargetFinished()!");
			return false;
		}
	}

	private void LIIIJDOGNNP(LLHAMHOIJGJ ADBMFNPFDBH)
	{
	}

	private void DNMBGNEOJPI()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KJMMGIAKGMG>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, LEMDFKONFLD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLHAMHOIJGJ>(AFKDMDMGOAJ.MsgScThemeMiniGameStart, LIIIJDOGNNP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PPIFEDELPAI>(AFKDMDMGOAJ.MsgScThemeMiniGameFinish, JCALMPPPDBC);
	}

	public Dictionary<uint, uint> HFKDJLBDDED()
	{
		return FAHMNKHKBFH;
	}

	public void KHKBLAPHDOF(uint LCHBIFICKIB, uint BBADBPKMNDA)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(LCHBIFICKIB);
		if (dataById != null)
		{
			MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
			if (dataById2 != null)
			{
				foreach (KeyValuePair<uint, uint> item in dataById2.HOADMGEFGNP)
				{
					if (item.Key.Equals(23003u))
					{
						PFINJNBFBFG = item.Value;
						FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(item.Value);
						INGKKACELNO = dataById3.INGKKACELNO;
						ONICPOLHFEP = dataById3.ONICPOLHFEP;
						break;
					}
				}
				foreach (KeyValuePair<uint, uint> item2 in dataById2.IHKPHLFBMKJ)
				{
					if (item2.Key.Equals(23003u))
					{
						HADLJHNHFNC = item2.Value;
						break;
					}
				}
			}
		}
		HNDFANIKKLI(LCHBIFICKIB, 23003u);
	}

	private void JCALMPPPDBC(PPIFEDELPAI LNDCGAJDHKF)
	{
		if (LNDCGAJDHKF.DDOLBPDKLFN == null)
		{
			return;
		}
		KJCFEKCPIJF.set_Item(LNDCGAJDHKF.GICFPAGICGE, LNDCGAJDHKF.JPHBINHCMEL);
		BJPIPJJJABL.set_Item(LNDCGAJDHKF.GICFPAGICGE, LNDCGAJDHKF.DDOLBPDKLFN.PLELILHFDON);
		KDEJGALAICC.set_Item(LNDCGAJDHKF.GICFPAGICGE, LNDCGAJDHKF.DDOLBPDKLFN.BMEIDPOBFAE);
		FAHMNKHKBFH.Clear();
		foreach (KeyValuePair<uint, uint> item in LNDCGAJDHKF.DDOLBPDKLFN.CDLGLPAMBLK)
		{
			FAHMNKHKBFH.set_Item(item.Key, item.Value);
		}
	}

	public long IPCGEHDMACD()
	{
		return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(PFINJNBFBFG).ONICPOLHFEP;
	}

	public void DACBMJGCAPK()
	{
		JELBJONPGEB();
	}

	public void LPGHBBNLIFA()
	{
		DLBMCFGOBAB = false;
		DNMBGNEOJPI();
	}

	public uint JJHMDBNFLGB(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return 0u;
		}
		if (KJCFEKCPIJF.ContainsKey(PAPNJOHELJJ))
		{
			return KJCFEKCPIJF.get_Item(PAPNJOHELJJ);
		}
		return 0u;
	}

	public uint OLAENDLDPNA(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return 0u;
		}
		if (BJPIPJJJABL.ContainsKey(PAPNJOHELJJ))
		{
			return BJPIPJJJABL.get_Item(PAPNJOHELJJ);
		}
		return 0u;
	}

	public void HNDFANIKKLI(uint LCHBIFICKIB, uint ABKAHAEHLPC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DLBMCFGOBAB = false;
		EJNKCOBINJP eJNKCOBINJP = new EJNKCOBINJP();
		eJNKCOBINJP.FHIJJKLFAHG = LCHBIFICKIB;
		eJNKCOBINJP.HGECGHMPGJA = ABKAHAEHLPC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJNKCOBINJP, JJKNCOLEFOO);
	}

	public void PAFDPLKGPAO(uint LCHBIFICKIB, uint ABKAHAEHLPC, uint PAPNJOHELJJ, uint MKLGCENPBKL, uint CFPDINLKEEA, uint CLJAGNNBCDP, uint PLDNADKNAIA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GNIEOEBLNPD gNIEOEBLNPD = new GNIEOEBLNPD();
		gNIEOEBLNPD.FHIJJKLFAHG = LCHBIFICKIB;
		gNIEOEBLNPD.HGECGHMPGJA = ABKAHAEHLPC;
		gNIEOEBLNPD.GICFPAGICGE = PAPNJOHELJJ;
		gNIEOEBLNPD.FHGFCABIMMN = MKLGCENPBKL;
		gNIEOEBLNPD.OOPCDMFNNIE = CFPDINLKEEA;
		gNIEOEBLNPD.DDOLBPDKLFN = new GNIEOEBLNPD.LFGLPOBHNFJ.CBIEIEPGIOG();
		gNIEOEBLNPD.DDOLBPDKLFN.DNGKFEIIPPF = CLJAGNNBCDP;
		gNIEOEBLNPD.DDOLBPDKLFN.KMJFHKHIHJC = PLDNADKNAIA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gNIEOEBLNPD, JJKNCOLEFOO);
	}

	private void JELBJONPGEB()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KJMMGIAKGMG>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, LEMDFKONFLD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LLHAMHOIJGJ>(AFKDMDMGOAJ.MsgScThemeMiniGameStart, LIIIJDOGNNP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PPIFEDELPAI>(AFKDMDMGOAJ.MsgScThemeMiniGameFinish, JCALMPPPDBC);
	}

	public void CMEGDLFBICN(uint LCHBIFICKIB, uint ABKAHAEHLPC, uint PAPNJOHELJJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		/*Error near IL_000b: Invalid branch target*/;
	}

	public bool DGBDMECCNMH(uint PAPNJOHELJJ)
	{
		if (!DLBMCFGOBAB)
		{
			return false;
		}
		if (HPBCCOONBHM.ContainsKey(PAPNJOHELJJ))
		{
			return HPBCCOONBHM.get_Item(PAPNJOHELJJ);
		}
		return false;
	}
}
