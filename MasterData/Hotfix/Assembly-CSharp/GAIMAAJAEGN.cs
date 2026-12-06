using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using MiniGames.Motorcycle;
using UnityEngine;

public class GAIMAAJAEGN : Singleton<GAIMAAJAEGN>
{
	private MapField<uint, GBBFEFKBNKJ.NCHCMKFKMBF.AGIGCLBHAHL> PLIAKPIMEOB;

	private MapField<uint, GBBFEFKBNKJ.NCHCMKFKMBF.EHDKGFENNCJ> DPEPHAICLOO;

	private RepeatedField<uint> MHOJIKNJPBK;

	public uint HCHOJKCPCED;

	private Dictionary<uint, List<DEPHOBFOHLE>> HNAPKJDICOP = new Dictionary<uint, List<DEPHOBFOHLE>>();

	private Dictionary<uint, DEPHOBFOHLE> FOBMLJOLBPK = new Dictionary<uint, DEPHOBFOHLE>();

	private Dictionary<uint, int> ADGLLNOOJID = new Dictionary<uint, int>();

	private Dictionary<uint, uint> PBFFLPBPMPN = new Dictionary<uint, uint>();

	public int FLMKGJKCFIM(uint OIALAHJEHLH)
	{
		if (ADGLLNOOJID.TryGetValue(OIALAHJEHLH, out var value))
		{
			return value;
		}
		return -1;
	}

	public void LEBPGINMLOI(List<uint> BBEKCCNFLEE)
	{
		BBEKCCNFLEE.Sort();
		string text = "";
		for (int i = 0; i < BBEKCCNFLEE.Count; i++)
		{
			text += BBEKCCNFLEE.get_Item(i);
			if (i < BBEKCCNFLEE.Count - 1)
			{
				text += ",";
			}
		}
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MotorcycleAlEnterLevel", text);
	}

	public DEPHOBFOHLE JJDPKHDIBEP(uint OIALAHJEHLH)
	{
		if (FOBMLJOLBPK.TryGetValue(OIALAHJEHLH, out var value))
		{
			return value;
		}
		return null;
	}

	public bool MMJAKCLEFKK(uint KDABBICNPDJ)
	{
		GHMPEKMPECH(KDABBICNPDJ, out var _, out var LFEJAICLDNI);
		if (LFEJAICLDNI == null)
		{
			return false;
		}
		foreach (uint item in LKPKEOCIFAI.DBFFBOCJFMG.GetDataById(LFEJAICLDNI.HEOMBCLODDG).BJHIGAPDGBP)
		{
			DBIEOBGFFDG dataById = LKPKEOCIFAI.GFADDMEBGAC.GetDataById(item);
			GBBFEFKBNKJ.NCHCMKFKMBF.EHDKGFENNCJ eHDKGFENNCJ = CFFKLEFDHLP(dataById.IHCHOJFOAAJ);
			bool flag = true;
			if (dataById.CDGJHGFFKEB != 0)
			{
				GBBFEFKBNKJ.NCHCMKFKMBF.EHDKGFENNCJ eHDKGFENNCJ2 = CFFKLEFDHLP(dataById.CDGJHGFFKEB);
				if (eHDKGFENNCJ2 == null || !eHDKGFENNCJ2.GPKEJKMJNEA)
				{
					flag = false;
				}
			}
			if (eHDKGFENNCJ == null || !eHDKGFENNCJ.IDHNKHMOEHN)
			{
				flag = false;
			}
			if (flag && !eHDKGFENNCJ.GPKEJKMJNEA && HCHOJKCPCED >= dataById.EOKJPKGMDDH)
			{
				return true;
			}
		}
		return false;
	}

	public void AFDAGLBPEAL(uint LCHBIFICKIB, uint CMIJCFHPPEM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BKCPELLKOPD bKCPELLKOPD = new BKCPELLKOPD();
		bKCPELLKOPD.FHIJJKLFAHG = LCHBIFICKIB;
		bKCPELLKOPD.HGECGHMPGJA = MotorcycleGameManager.moduleId;
		bKCPELLKOPD.BOEJKPDMCBH = CMIJCFHPPEM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bKCPELLKOPD, JJKNCOLEFOO);
	}

	public bool KCNBAOONAFK(uint KDABBICNPDJ)
	{
		GHMPEKMPECH(KDABBICNPDJ, out var _, out var LFEJAICLDNI);
		if (LFEJAICLDNI == null)
		{
			return false;
		}
		foreach (uint item in LKPKEOCIFAI.NLNNLDNOOAC.GetDataById(LFEJAICLDNI.OLJNLKIMMFB).BJHIGAPDGBP)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Motorcycle, item) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	private void EBAGLLCHGGF(KJMMGIAKGMG IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.HGECGHMPGJA == MotorcycleGameManager.moduleId)
		{
			PLIAKPIMEOB = IHIJNGMLPPK.IDCIIJFKKNA.HPOFMLPILJM;
			DPEPHAICLOO = IHIJNGMLPPK.IDCIIJFKKNA.PJOFGPJCPND;
			MHOJIKNJPBK = IHIJNGMLPPK.IDCIIJFKKNA.IGGMDFIFEJF;
			HCHOJKCPCED = IHIJNGMLPPK.IDCIIJFKKNA.EMBCIGDFDOG;
			Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnReceiveMotorcycleInfo, null, IHIJNGMLPPK);
		}
	}

	public List<DEPHOBFOHLE> HKFMGHEMMND(uint OIALAHJEHLH)
	{
		if (HNAPKJDICOP.TryGetValue(OIALAHJEHLH, out var value))
		{
			return value;
		}
		return null;
	}

	public void JHGJNLEJNJJ(uint LCHBIFICKIB, uint PAPNJOHELJJ, uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DACIMHJKPEK dACIMHJKPEK = new DACIMHJKPEK();
		dACIMHJKPEK.FHIJJKLFAHG = LCHBIFICKIB;
		dACIMHJKPEK.HGECGHMPGJA = MotorcycleGameManager.moduleId;
		dACIMHJKPEK.GICFPAGICGE = PAPNJOHELJJ;
		dACIMHJKPEK.FFALIINJPKO = new DACIMHJKPEK.HNCKGFEMLDG.MANGGLJFENI();
		dACIMHJKPEK.FFALIINJPKO.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dACIMHJKPEK, JJKNCOLEFOO);
	}

	public bool HIIEBPJCGFN(uint KDABBICNPDJ)
	{
		if (LIFMBOENCAO(KDABBICNPDJ))
		{
			return true;
		}
		if (KCNBAOONAFK(KDABBICNPDJ))
		{
			return true;
		}
		return false;
	}

	public bool BLHPDNMJEON(uint NAJIIMOICOE)
	{
		if (PLIAKPIMEOB == null)
		{
			return false;
		}
		if (PLIAKPIMEOB.TryGetValue(NAJIIMOICOE, out var value))
		{
			return value.JPHBINHCMEL != 0;
		}
		return false;
	}

	public void HBDIFHCAPMC(uint LCHBIFICKIB, uint PAPNJOHELJJ, uint MKLGCENPBKL, uint PDEGNBPGNMB, uint CFPDINLKEEA, uint PLDNADKNAIA, uint JKGKBGCPPDN, Dictionary<uint, uint> OFDHDFDPPEP, Dictionary<uint, uint> JCLEMAAJNMD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GNIEOEBLNPD gNIEOEBLNPD = new GNIEOEBLNPD();
		gNIEOEBLNPD.FHIJJKLFAHG = LCHBIFICKIB;
		gNIEOEBLNPD.HGECGHMPGJA = MotorcycleGameManager.moduleId;
		gNIEOEBLNPD.GICFPAGICGE = PAPNJOHELJJ;
		gNIEOEBLNPD.FHGFCABIMMN = MKLGCENPBKL;
		gNIEOEBLNPD.OOPCDMFNNIE = CFPDINLKEEA;
		gNIEOEBLNPD.FFALIINJPKO = new GNIEOEBLNPD.LFGLPOBHNFJ.MBDBHAKHMKJ();
		gNIEOEBLNPD.FFALIINJPKO.KMJFHKHIHJC = PLDNADKNAIA;
		gNIEOEBLNPD.FFALIINJPKO.LFBGOBBCKDE = JKGKBGCPPDN;
		gNIEOEBLNPD.FFALIINJPKO.PEKNBPKFMBB = PDEGNBPGNMB;
		foreach (KeyValuePair<uint, uint> item in OFDHDFDPPEP)
		{
			gNIEOEBLNPD.FFALIINJPKO.CBIMAIIILPB[item.Key] = item.Value;
		}
		foreach (KeyValuePair<uint, uint> item2 in JCLEMAAJNMD)
		{
			gNIEOEBLNPD.FFALIINJPKO.JCDENBABKEK[item2.Key] = item2.Value;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gNIEOEBLNPD, JJKNCOLEFOO);
	}

	public bool JBCLJKHDFHI(uint NAJIIMOICOE)
	{
		if (PLIAKPIMEOB == null)
		{
			return false;
		}
		if (PLIAKPIMEOB.TryGetValue(NAJIIMOICOE, out var value))
		{
			return value.IDHNKHMOEHN;
		}
		return false;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KJMMGIAKGMG>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, EBAGLLCHGGF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LLHAMHOIJGJ>(AFKDMDMGOAJ.MsgScThemeMiniGameStart, ECMMJEPBHBC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PPIFEDELPAI>(AFKDMDMGOAJ.MsgScThemeMiniGameFinish, GEJAJELABPP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JABKDKLPKKF>(AFKDMDMGOAJ.MsgScThemeMiniGameGetSkill, GDGGLLBGFLM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DHIDHKENBKA>(AFKDMDMGOAJ.MsgScThemeMiniGameRank, NJIABFBMCJN);
	}

	public void ENOCFDDPMIC()
	{
		string text = "";
		for (int i = 0; i < MHOJIKNJPBK.Count; i++)
		{
			text += MHOJIKNJPBK[i];
			if (i < MHOJIKNJPBK.Count - 1)
			{
				text += ",";
			}
		}
		PlayerPrefs.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MotorcycleUnlockGun", text);
	}

	public GBBFEFKBNKJ.NCHCMKFKMBF.AGIGCLBHAHL GILKPHKEFKK(uint NAJIIMOICOE)
	{
		if (PLIAKPIMEOB == null)
		{
			return null;
		}
		if (PLIAKPIMEOB.TryGetValue(NAJIIMOICOE, out var value))
		{
			return value;
		}
		return null;
	}

	public void LBANFKMELCF(uint LCHBIFICKIB, uint OIALAHJEHLH, RepeatedField<ulong> CLBDNLJNFBD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PMFHCFENMKK pMFHCFENMKK = new PMFHCFENMKK();
		pMFHCFENMKK.FHIJJKLFAHG = LCHBIFICKIB;
		pMFHCFENMKK.HGECGHMPGJA = MotorcycleGameManager.moduleId;
		pMFHCFENMKK.AHLAFIEFBED = (PMFHCFENMKK.DKCFJJKBLNO.KHGNPCLMOCH)OIALAHJEHLH;
		if (CLBDNLJNFBD != null)
		{
			foreach (ulong item in CLBDNLJNFBD)
			{
				pMFHCFENMKK.DCJJADHDICH.Add(item);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pMFHCFENMKK, JJKNCOLEFOO);
	}

	private void ECMMJEPBHBC(LLHAMHOIJGJ IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.HGECGHMPGJA == MotorcycleGameManager.moduleId)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnReceiveMotorcycleStart, null, IHIJNGMLPPK);
		}
	}

	private void GEJAJELABPP(PPIFEDELPAI IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.HGECGHMPGJA != MotorcycleGameManager.moduleId)
		{
			return;
		}
		if (PLIAKPIMEOB != null && PLIAKPIMEOB.TryGetValue(IHIJNGMLPPK.GICFPAGICGE, out var value))
		{
			value.JPHBINHCMEL = IHIJNGMLPPK.JPHBINHCMEL;
			value.FHGFCABIMMN = IHIJNGMLPPK.FFALIINJPKO.FHGFCABIMMN;
			value.LFBGOBBCKDE = IHIJNGMLPPK.FFALIINJPKO.LFBGOBBCKDE;
			value.CBIMAIIILPB = IHIJNGMLPPK.FFALIINJPKO.CBIMAIIILPB;
			value.CHFHKLJOIHI = IHIJNGMLPPK.FFALIINJPKO.CHFHKLJOIHI;
		}
		HCHOJKCPCED = IHIJNGMLPPK.FFALIINJPKO.EMBCIGDFDOG;
		foreach (uint item in IHIJNGMLPPK.FFALIINJPKO.IGGMDFIFEJF)
		{
			if (!MHOJIKNJPBK.Contains(item))
			{
				MHOJIKNJPBK.Add(item);
			}
		}
		foreach (uint item2 in IHIJNGMLPPK.FFALIINJPKO.OEACFCPECHE)
		{
			if (DPEPHAICLOO != null && DPEPHAICLOO.TryGetValue(item2, out var value2))
			{
				value2.IDHNKHMOEHN = true;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnReceiveMotorcycleFinish, null, IHIJNGMLPPK);
	}

	private void NJIABFBMCJN(DHIDHKENBKA IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.HGECGHMPGJA != MotorcycleGameManager.moduleId)
		{
			return;
		}
		uint key = (uint)IHIJNGMLPPK.AHLAFIEFBED;
		if (!HNAPKJDICOP.ContainsKey(key))
		{
			HNAPKJDICOP.Add(key, new List<DEPHOBFOHLE>());
		}
		else
		{
			HNAPKJDICOP.get_Item(key).Clear();
		}
		for (int i = 0; i < IHIJNGMLPPK.NGBCLNIBILH.Count; i++)
		{
			if (IHIJNGMLPPK.NGBCLNIBILH[i].OOPCDMFNNIE != 0)
			{
				HNAPKJDICOP.get_Item(key).Add(IHIJNGMLPPK.NGBCLNIBILH[i]);
			}
		}
		HNAPKJDICOP.get_Item(key).Sort((DEPHOBFOHLE x, DEPHOBFOHLE y) => (x.OOPCDMFNNIE == y.OOPCDMFNNIE) ? x.PMBNHFBBLDJ.CompareTo(y.PMBNHFBBLDJ) : (-x.OOPCDMFNNIE.CompareTo(y.OOPCDMFNNIE)));
		int num = HNAPKJDICOP.get_Item(key).FindIndex((DEPHOBFOHLE dEPHOBFOHLE) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		ADGLLNOOJID.set_Item(key, num);
		if (num >= 0)
		{
			FOBMLJOLBPK.set_Item(key, HNAPKJDICOP.get_Item(key).get_Item(num));
		}
		else
		{
			FOBMLJOLBPK.set_Item(key, (DEPHOBFOHLE)null);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnReceiveMotorcycleRank, null, IHIJNGMLPPK);
		Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnRefreshRank, null, null);
	}

	public bool MIKGLDMEJFD(uint GLMHFKJLMDP)
	{
		if (MHOJIKNJPBK == null)
		{
			return false;
		}
		foreach (uint item in MHOJIKNJPBK)
		{
			if (item == GLMHFKJLMDP)
			{
				return true;
			}
		}
		return false;
	}

	public GBBFEFKBNKJ.NCHCMKFKMBF.EHDKGFENNCJ CFFKLEFDHLP(uint CMIJCFHPPEM)
	{
		if (DPEPHAICLOO == null)
		{
			return null;
		}
		if (DPEPHAICLOO.TryGetValue(CMIJCFHPPEM, out var value))
		{
			return value;
		}
		return null;
	}

	public void LLCOGEEMFGA(uint LCHBIFICKIB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EJNKCOBINJP eJNKCOBINJP = new EJNKCOBINJP();
		eJNKCOBINJP.FHIJJKLFAHG = LCHBIFICKIB;
		eJNKCOBINJP.HGECGHMPGJA = MotorcycleGameManager.moduleId;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJNKCOBINJP, JJKNCOLEFOO);
	}

	private void GHMPEKMPECH(uint KDABBICNPDJ, out MFNFLIEADHP AIEEOHNGEGG, out IFHGDIKDEGJ LFEJAICLDNI)
	{
		AIEEOHNGEGG = null;
		LFEJAICLDNI = null;
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (dataById == null)
		{
			return;
		}
		AIEEOHNGEGG = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		if (AIEEOHNGEGG == null)
		{
			return;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in AIEEOHNGEGG.IHKPHLFBMKJ)
		{
			if (item.Key == MotorcycleGameManager.moduleId)
			{
				num = item.Value;
				break;
			}
		}
		if (num != 0)
		{
			LFEJAICLDNI = LKPKEOCIFAI.KBLFLAJMEKK.GetDataById(num);
			_ = LFEJAICLDNI;
		}
	}

	private void GDGGLLBGFLM(JABKDKLPKKF IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.HGECGHMPGJA == MotorcycleGameManager.moduleId)
		{
			HCHOJKCPCED = IHIJNGMLPPK.FFALIINJPKO.EMBCIGDFDOG;
			if (DPEPHAICLOO != null && DPEPHAICLOO.TryGetValue(IHIJNGMLPPK.BOEJKPDMCBH, out var value))
			{
				value.GPKEJKMJNEA = true;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnReceiveMotorcycleGetSkill, null, IHIJNGMLPPK);
		}
	}

	public bool LIFMBOENCAO(uint KDABBICNPDJ)
	{
		GHMPEKMPECH(KDABBICNPDJ, out var AIEEOHNGEGG, out var LFEJAICLDNI);
		if (LFEJAICLDNI == null)
		{
			return false;
		}
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(AIEEOHNGEGG.HOADMGEFGNP[MotorcycleGameManager.moduleId]);
		if (dataById == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - dataById.PJGLDKEOBNI;
		foreach (uint item in LKPKEOCIFAI.DECDAEHLEBB.GetDataById(LFEJAICLDNI.KGGMGNODPBD).BJHIGAPDGBP)
		{
			if (!BLHPDNMJEON(item))
			{
				uint num2 = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(item).AONOBFFFPFK * 60;
				bool num3 = num >= 0 && num >= num2;
				bool flag = JBCLJKHDFHI(item);
				if ((num3 & flag) && !PMOKKLEKJKH().Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<uint> PMOKKLEKJKH()
	{
		string[] array = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MotorcycleAlEnterLevel").Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public List<uint> BMEIAICENEO()
	{
		if (DPEPHAICLOO == null)
		{
			return null;
		}
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, GBBFEFKBNKJ.NCHCMKFKMBF.EHDKGFENNCJ> item in DPEPHAICLOO)
		{
			if (item.Value.GPKEJKMJNEA)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KJMMGIAKGMG>(AFKDMDMGOAJ.MsgScThemeMiniGameInfo, EBAGLLCHGGF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LLHAMHOIJGJ>(AFKDMDMGOAJ.MsgScThemeMiniGameStart, ECMMJEPBHBC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PPIFEDELPAI>(AFKDMDMGOAJ.MsgScThemeMiniGameFinish, GEJAJELABPP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JABKDKLPKKF>(AFKDMDMGOAJ.MsgScThemeMiniGameGetSkill, GDGGLLBGFLM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DHIDHKENBKA>(AFKDMDMGOAJ.MsgScThemeMiniGameRank, NJIABFBMCJN);
	}

	public void EGKBCMLAAKK(uint LCHBIFICKIB, uint OIALAHJEHLH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!PBFFLPBPMPN.ContainsKey(OIALAHJEHLH))
		{
			PBFFLPBPMPN.Add(OIALAHJEHLH, 0u);
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - PBFFLPBPMPN.get_Item(OIALAHJEHLH) <= 5)
		{
			JJKNCOLEFOO?.Invoke(-1000001);
			Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnRefreshRank, null, null);
			return;
		}
		if (OIALAHJEHLH == 1)
		{
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
		}
		LBANFKMELCF(LCHBIFICKIB, OIALAHJEHLH, null, JJKNCOLEFOO);
		PBFFLPBPMPN.set_Item(OIALAHJEHLH, DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public List<uint> DPADONIHPJJ()
	{
		string[] array = PlayerPrefs.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_MotorcycleUnlockGun").Split(',');
		List<uint> list = new List<uint>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (uint.TryParse(array2[i], out var result))
			{
				list.Add(result);
			}
		}
		List<uint> list2 = new List<uint>();
		if (MHOJIKNJPBK != null)
		{
			for (int j = 0; j < MHOJIKNJPBK.Count; j++)
			{
				uint num = MHOJIKNJPBK[j];
				if (!list.Contains(num))
				{
					ANNJDADDKMH dataById = LKPKEOCIFAI.KIFGLCLNHPN.GetDataById(num);
					if (dataById != null && dataById.AKJFLNJEBCF != 0)
					{
						list2.Add(num);
					}
				}
			}
		}
		return list2;
	}
}
