using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public static class PDJCJKCBEOC
{
	public static uint FADCOIMLLAP(uint AIHEPMBNIJA)
	{
		uint num = 0u;
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.GFGAGCCCFNG == AIHEPMBNIJA && dataById2.JJDBINEHHEK > num)
			{
				num = dataById2.JJDBINEHHEK;
			}
		}
		return num;
	}

	public static HECEJNCEHMN GDMHCEDJEGN(uint AIHEPMBNIJA, uint JNBGDIEACLI)
	{
		uint num = JNBGDIEACLI + 1;
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.GFGAGCCCFNG == AIHEPMBNIJA && dataById2.JJDBINEHHEK == num)
			{
				return dataById2;
			}
		}
		return null;
	}

	public static List<FDHODBAEACD> GALKFDMLOMN(HECEJNCEHMN OFKAECKPDPN)
	{
		List<FDHODBAEACD> list = new List<FDHODBAEACD>();
		if (OFKAECKPDPN == null)
		{
			return list;
		}
		uint num = OFKAECKPDPN.KOLJLNPNGCI;
		list.Add(new FDHODBAEACD
		{
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(2026016, num),
			CHBHOPHEGHL = (Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP >= num)
		});
		List<FDHODBAEACD> list2 = EDFCNHEAMJA(OFKAECKPDPN.FJPEDDJOIPP);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i));
		}
		return list;
	}

	public static void CPINBFGMJBH(FKLIBIJJEBO IFMGBIGDENN, Text EFCGPKMLKCM, Text KHCHCGHFOGI, Text EMHNPJOALFA, RectTransform LCOFFPNCPPF = null, Action<bool> HEDEDINKGJO = null)
	{
		if (IFMGBIGDENN == null)
		{
			return;
		}
		if (EFCGPKMLKCM != null)
		{
			EFCGPKMLKCM.text = IFMGBIGDENN.MOLMKCBPIAH ?? string.Empty;
		}
		if (IFMGBIGDENN.HMJCNFHDCII)
		{
			LCOFFPNCPPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEDEDINKGJO?.Invoke(obj: true);
			return;
		}
		HEDEDINKGJO?.Invoke(obj: false);
		if (!IFMGBIGDENN.PAEKJGNJAGC)
		{
			LCOFFPNCPPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		LCOFFPNCPPF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (KHCHCGHFOGI != null)
		{
			KHCHCGHFOGI.text = IFMGBIGDENN.FDIDEMEAMMC;
			if (IFMGBIGDENN.KHLJFDFLJDI)
			{
				KHCHCGHFOGI.color = IFMGBIGDENN.FABMAEBLDEA;
			}
		}
		if (EMHNPJOALFA != null)
		{
			EMHNPJOALFA.text = IFMGBIGDENN.BNLJPMNHNID;
			if (IFMGBIGDENN.KHLJFDFLJDI)
			{
				EMHNPJOALFA.color = IFMGBIGDENN.EJFGMDBABJG;
			}
		}
	}

	private static int EOAEHJHDDDF(AECCNIIGOJK OMDPMFDBGBO, uint BLBAOLKJKLI)
	{
		switch (OMDPMFDBGBO)
		{
		case AECCNIIGOJK.CraftableQuality:
			return (int)(LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(BLBAOLKJKLI, ignoreEmpty: true)?.ALKPMKDPIGE ?? 0);
		case AECCNIIGOJK.CraftSpeed:
		case AECCNIIGOJK.AllProductCraftSpeed:
		case AECCNIIGOJK.Yield:
		case AECCNIIGOJK.RepairableEquipQuality:
		case AECCNIIGOJK.ShopPurchaseLevel:
		case AECCNIIGOJK.BlackMarketPurchaseLevel:
		case AECCNIIGOJK.DismantleEquipQuality:
			return (int)(LKPKEOCIFAI.OIFFAPJPFLA.GetDataById((uint)OMDPMFDBGBO, ignoreEmpty: true)?.EMOKBDNACKN ?? 0);
		case AECCNIIGOJK.SystemInfoChange:
			return LKPKEOCIFAI.OGGODCNPFGP.GetDataById(BLBAOLKJKLI, ignoreEmpty: true)?.EMOKBDNACKN ?? 0;
		default:
			return 0;
		}
	}

	public static bool PDNHCCCIHAO(AECCNIIGOJK OMDPMFDBGBO)
	{
		if (OMDPMFDBGBO != AECCNIIGOJK.UnlockCraft && OMDPMFDBGBO != AECCNIIGOJK.UnlockRepair && OMDPMFDBGBO != AECCNIIGOJK.UnlockDisassemble && OMDPMFDBGBO != AECCNIIGOJK.UnlockShop && OMDPMFDBGBO != AECCNIIGOJK.UnlockBlackMarket && OMDPMFDBGBO != AECCNIIGOJK.UnlockShopSell && OMDPMFDBGBO != AECCNIIGOJK.UnlockShopBuy)
		{
			return OMDPMFDBGBO == AECCNIIGOJK.UnlockShopExchange;
		}
		return true;
	}

	private static bool FCFFDPEENJP(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.IFHPINAPFGI(), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = PKONEOBPEJM(DIIACNDBBAD),
			BNLJPMNHNID = PKONEOBPEJM(JNHENNBEPJA, KKDCDMHAMKF == HHLADDBPHEK.CurrentOnly && DIIACNDBBAD == 0)
		};
		return true;
	}

	private static bool JELEIOAJODG(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		ALJEEHMLBKB dataById = LKPKEOCIFAI.OGGODCNPFGP.GetDataById(GLPCPDGIGML.BLBAOLKJKLI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		OBPBFIJDEHI eFKLPICPEEE = (OBPBFIJDEHI)GLPCPDGIGML.BLBAOLKJKLI;
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM(eFKLPICPEEE), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.NALBOGJHKLA.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = MHJIIPMGNOD.NDPFIJAONAH(eFKLPICPEEE, DIIACNDBBAD),
			BNLJPMNHNID = MHJIIPMGNOD.NDPFIJAONAH(eFKLPICPEEE, JNHENNBEPJA)
		};
		return true;
	}

	private static bool DJOBCDGLIJM(HLHNPKHPMED GLPCPDGIGML, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE
		};
		return true;
	}

	public static bool MAEJABEIJJM(uint AIHEPMBNIJA)
	{
		uint jNBGDIEACLI = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(AIHEPMBNIJA);
		if (EPOCBKACDIF(AIHEPMBNIJA, jNBGDIEACLI) && KJKMDNLPNKO(AIHEPMBNIJA, jNBGDIEACLI))
		{
			return CJDAKBNOHDP(AIHEPMBNIJA, jNBGDIEACLI);
		}
		return false;
	}

	private static bool LGGHPNFKFBK(HLHNPKHPMED GLPCPDGIGML, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			HMJCNFHDCII = true
		};
		return true;
	}

	private static bool HBILDEFAGCK(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.LPNOCCPNNDP(), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			KHLJFDFLJDI = true,
			FDIDEMEAMMC = BJBBHIKLFPK(DIIACNDBBAD),
			BNLJPMNHNID = BJBBHIKLFPK(JNHENNBEPJA),
			FABMAEBLDEA = APCFNMEIDEM.DIEPFFBDJAJ(DIIACNDBBAD),
			EJFGMDBABJG = APCFNMEIDEM.DIEPFFBDJAJ(JNHENNBEPJA)
		};
		return true;
	}

	public static bool KJKMDNLPNKO(uint AIHEPMBNIJA, uint JNBGDIEACLI)
	{
		HECEJNCEHMN hECEJNCEHMN = GDMHCEDJEGN(AIHEPMBNIJA, JNBGDIEACLI);
		if (hECEJNCEHMN == null)
		{
			return false;
		}
		return Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP >= hECEJNCEHMN.KOLJLNPNGCI;
	}

	private static string PKONEOBPEJM(int IMBDBDFDNLH, bool MAADDODJEND = false)
	{
		if (MAADDODJEND || IMBDBDFDNLH == 0)
		{
			return "-";
		}
		return IMBDBDFDNLH.ToString();
	}

	public static bool GBDDAKPHGKA(uint AIHEPMBNIJA, uint JNBGDIEACLI)
	{
		if (JNBGDIEACLI != 0)
		{
			return GDMHCEDJEGN(AIHEPMBNIJA, JNBGDIEACLI) == null;
		}
		return false;
	}

	private static bool BJDNCPJLCDE(HLHNPKHPMED GLPCPDGIGML, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		FINNKCHDOKA dataById2 = LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(GLPCPDGIGML.BLBAOLKJKLI, ignoreEmpty: true);
		if (dataById == null || dataById2 == null)
		{
			return false;
		}
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = string.Format(dataById.CKDEHPPKOEB.EFBNCCHMFCE, dataById2.LOLMNEAPMIO.EFBNCCHMFCE),
			HMJCNFHDCII = true
		};
		return true;
	}

	private static void APLKIIGBPNK(int OPECJMCDENM, int DGHEHAMJDCI, HHLADDBPHEK KKDCDMHAMKF, out int DIIACNDBBAD, out int JNHENNBEPJA)
	{
		switch (KKDCDMHAMKF)
		{
		case HHLADDBPHEK.CurrentOnly:
			DIIACNDBBAD = OPECJMCDENM;
			JNHENNBEPJA = OPECJMCDENM;
			break;
		case HHLADDBPHEK.AfterUpgrade:
			JNHENNBEPJA = OPECJMCDENM;
			DIIACNDBBAD = OPECJMCDENM - DGHEHAMJDCI;
			break;
		default:
			DIIACNDBBAD = OPECJMCDENM;
			JNHENNBEPJA = OPECJMCDENM + DGHEHAMJDCI;
			break;
		}
	}

	public static bool NLALKPMNIMN(HLHNPKHPMED GLPCPDGIGML, EBOAPJKHDLL GGACIOJMJKF, out string LOFOELMBDBM)
	{
		LOFOELMBDBM = string.Empty;
		if (GLPCPDGIGML == null)
		{
			return false;
		}
		if (!KJDBAKIFPLE(GLPCPDGIGML, GGACIOJMJKF, HHLADDBPHEK.CurrentOnly, out var IFMGBIGDENN))
		{
			return false;
		}
		LOFOELMBDBM = IFMGBIGDENN.MOLMKCBPIAH ?? string.Empty;
		return true;
	}

	public static int FAAPEMLHBEK(uint AIHEPMBNIJA, uint KEGMPOBMLBO, AECCNIIGOJK OMDPMFDBGBO, uint BLBAOLKJKLI)
	{
		int num = EOAEHJHDDDF(OMDPMFDBGBO, BLBAOLKJKLI);
		if (KEGMPOBMLBO == 0)
		{
			return num;
		}
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.GFGAGCCCFNG != AIHEPMBNIJA || dataById2.JJDBINEHHEK == 0 || dataById2.JJDBINEHHEK > KEGMPOBMLBO || dataById2.CGACKCDAKAO == 0)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null && dataById4.BLKGMOMMADI == (uint)OMDPMFDBGBO && dataById4.BLBAOLKJKLI == BLBAOLKJKLI)
				{
					num += dataById4.DGHEHAMJDCI;
				}
			}
		}
		return num;
	}

	private static bool DCOMDPJJBIC(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.OKHHEJOOBPL(GLPCPDGIGML.BLBAOLKJKLI), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = LLNECLBAGPC(DIIACNDBBAD),
			BNLJPMNHNID = LLNECLBAGPC(JNHENNBEPJA)
		};
		return true;
	}

	public static bool CJDAKBNOHDP(uint AIHEPMBNIJA, uint JNBGDIEACLI)
	{
		HECEJNCEHMN hECEJNCEHMN = GDMHCEDJEGN(AIHEPMBNIJA, JNBGDIEACLI);
		if (hECEJNCEHMN == null)
		{
			return false;
		}
		List<FDHODBAEACD> list = EDFCNHEAMJA(hECEJNCEHMN.FJPEDDJOIPP);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list.get_Item(i).CHBHOPHEGHL)
			{
				return false;
			}
		}
		return true;
	}

	private static bool NKJPLMJKICI(string PFOFCACPCLG, out uint JIIPEPEMJPO)
	{
		JIIPEPEMJPO = 0u;
		if (string.IsNullOrWhiteSpace(PFOFCACPCLG))
		{
			return false;
		}
		string text = PFOFCACPCLG.Trim();
		int num = text.IndexOf(':');
		if (num < 0 || num >= text.Length - 1)
		{
			return false;
		}
		int num2 = text.IndexOf('-', num + 1);
		if (uint.TryParse(((num2 > num) ? text.Substring(num + 1, num2 - num - 1) : text.Substring(num + 1)).Trim(), out JIIPEPEMJPO))
		{
			return JIIPEPEMJPO != 0;
		}
		return false;
	}

	private static string LLNECLBAGPC(int IMBDBDFDNLH)
	{
		return IMBDBDFDNLH / 10 + "%";
	}

	private static bool KPNFIJJGAHC(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.KHCMJNPFGDN(), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			KHLJFDFLJDI = true,
			FDIDEMEAMMC = BJBBHIKLFPK(DIIACNDBBAD),
			BNLJPMNHNID = BJBBHIKLFPK(JNHENNBEPJA),
			FABMAEBLDEA = APCFNMEIDEM.DIEPFFBDJAJ(DIIACNDBBAD),
			EJFGMDBABJG = APCFNMEIDEM.DIEPFFBDJAJ(JNHENNBEPJA)
		};
		return true;
	}

	public static List<HLHNPKHPMED> EMHODHMLGEA(uint AIHEPMBNIJA, uint KEGMPOBMLBO)
	{
		List<HLHNPKHPMED> list = new List<HLHNPKHPMED>();
		HashSet<ulong> hashSet = new HashSet<ulong>();
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.GFGAGCCCFNG != AIHEPMBNIJA || dataById2.JJDBINEHHEK == 0 || dataById2.JJDBINEHHEK > KEGMPOBMLBO || dataById2.CGACKCDAKAO == 0)
			{
				continue;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null)
				{
					ulong item = ((ulong)dataById4.BLKGMOMMADI << 32) | dataById4.BLBAOLKJKLI;
					if (hashSet.Add(item))
					{
						list.Add(dataById4);
					}
				}
			}
		}
		return list;
	}

	private static bool CKNCICMPPNB(HLHNPKHPMED GLPCPDGIGML, EBOAPJKHDLL GGACIOJMJKF, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.IFOGBKOGMBJ(GGACIOJMJKF), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = PKONEOBPEJM(DIIACNDBBAD),
			BNLJPMNHNID = PKONEOBPEJM(JNHENNBEPJA, KKDCDMHAMKF == HHLADDBPHEK.CurrentOnly && DIIACNDBBAD == 0)
		};
		return true;
	}

	private static bool GMEHHNKNHLM(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.OIDHMHODNDL(), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = dataById.CKDEHPPKOEB.EFBNCCHMFCE,
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = PKONEOBPEJM(DIIACNDBBAD),
			BNLJPMNHNID = PKONEOBPEJM(JNHENNBEPJA, KKDCDMHAMKF == HHLADDBPHEK.CurrentOnly && DIIACNDBBAD == 0)
		};
		return true;
	}

	public static string BJBBHIKLFPK(int MFMILBNKCPM)
	{
		string text = LKPKEOCIFAI.AIMHKGACEAG.GetDataById(MFMILBNKCPM, ignoreEmpty: true)?.EFAOABPGIJN?.EFBNCCHMFCE;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "-";
	}

	public static bool PFJDJMLOMPG(uint AIHEPMBNIJA)
	{
		if (MAEJABEIJJM(AIHEPMBNIJA))
		{
			return true;
		}
		if (Singleton<MHJIIPMGNOD>.Instance.FNJHNNGFJHA(AIHEPMBNIJA))
		{
			return true;
		}
		switch ((EBOAPJKHDLL)AIHEPMBNIJA)
		{
		case EBOAPJKHDLL.EngineerDepart:
			if (!Singleton<MHJIIPMGNOD>.Instance.PDCKDNMAHOJ(LPFDAOHDINO.Repair))
			{
				return Singleton<MHJIIPMGNOD>.Instance.PDCKDNMAHOJ(LPFDAOHDINO.Disassemble);
			}
			return true;
		case EBOAPJKHDLL.TradeDepart:
			return Singleton<MHJIIPMGNOD>.Instance.PDCKDNMAHOJ(LPFDAOHDINO.Buy);
		default:
			return Singleton<MHJIIPMGNOD>.Instance.LKEMHKLCCBF(AIHEPMBNIJA);
		}
	}

	private static bool DHDJPBMMGKC(AECCNIIGOJK OMDPMFDBGBO)
	{
		if (OMDPMFDBGBO != AECCNIIGOJK.CraftableQuality && OMDPMFDBGBO != AECCNIIGOJK.RepairableEquipQuality)
		{
			return OMDPMFDBGBO == AECCNIIGOJK.DismantleEquipQuality;
		}
		return true;
	}

	private static bool FMAGODLNPAC(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		FINNKCHDOKA dataById2 = LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(GLPCPDGIGML.BLBAOLKJKLI, ignoreEmpty: true);
		if (dataById == null || dataById2 == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.DBDIECLFJLL(GLPCPDGIGML.BLBAOLKJKLI), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = string.Format(dataById.CKDEHPPKOEB.EFBNCCHMFCE, dataById2.LOLMNEAPMIO.EFBNCCHMFCE),
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = LLNECLBAGPC(DIIACNDBBAD),
			BNLJPMNHNID = LLNECLBAGPC(JNHENNBEPJA)
		};
		return true;
	}

	public static List<FDHODBAEACD> EDFCNHEAMJA(string FJPEDDJOIPP)
	{
		List<FDHODBAEACD> list = new List<FDHODBAEACD>();
		if (string.IsNullOrWhiteSpace(FJPEDDJOIPP))
		{
			return list;
		}
		string[] array = FJPEDDJOIPP.Split(new char[1] { '&' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (!NKJPLMJKICI(array[i], out var JIIPEPEMJPO))
			{
				continue;
			}
			HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(JIIPEPEMJPO, ignoreEmpty: true);
			string text = ((dataById != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
			string text2 = string.Empty;
			if (dataById != null)
			{
				JJDNACAAMLP dataById2 = LKPKEOCIFAI.BIPCBJDPAMO.GetDataById(dataById.PAPJDGEPNMB, ignoreEmpty: true);
				if (dataById2 != null)
				{
					text2 = dataById2.NALBOGJHKLA.EFBNCCHMFCE;
				}
			}
			list.Add(new FDHODBAEACD
			{
				BJJDGJBHGNC = JIIPEPEMJPO,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(2018069, text2, text),
				CHBHOPHEGHL = Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(JIIPEPEMJPO)
			});
		}
		return list;
	}

	public static bool EPOCBKACDIF(uint AIHEPMBNIJA, uint JNBGDIEACLI)
	{
		HECEJNCEHMN hECEJNCEHMN = GDMHCEDJEGN(AIHEPMBNIJA, JNBGDIEACLI);
		if (hECEJNCEHMN == null)
		{
			return false;
		}
		if (hECEJNCEHMN.HKFMKBEHIHI != null && hECEJNCEHMN.HKFMKBEHIHI.OMLJOLDNBOE != null)
		{
			for (int i = 0; i < hECEJNCEHMN.HKFMKBEHIHI.OMLJOLDNBOE.Count; i++)
			{
				uint kOKKEMABOMA = hECEJNCEHMN.HKFMKBEHIHI.OMLJOLDNBOE[i];
				uint num = hECEJNCEHMN.HKFMKBEHIHI.DNKINNAGKKE[i];
				if (Singleton<MHJIIPMGNOD>.Instance.LEMMOOEPCDK(kOKKEMABOMA) < num)
				{
					return false;
				}
			}
		}
		uint iHCHOJFOAAJ = LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM;
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L) < hECEJNCEHMN.IKPIJEEMLDI)
		{
			return false;
		}
		return true;
	}

	public static List<IKFBOMNOADN> NEPCOKEAHMK(uint AIHEPMBNIJA, uint KEGMPOBMLBO, bool KILJCMEFJEE = false)
	{
		List<IKFBOMNOADN> list = new List<IKFBOMNOADN>();
		List<HLHNPKHPMED> list2 = EMHODHMLGEA(AIHEPMBNIJA, KEGMPOBMLBO);
		for (int i = 0; i < list2.Count; i++)
		{
			HLHNPKHPMED hLHNPKHPMED = list2.get_Item(i);
			AECCNIIGOJK aECCNIIGOJK = (AECCNIIGOJK)hLHNPKHPMED.BLKGMOMMADI;
			if ((KILJCMEFJEE || !PDNHCCCIHAO(aECCNIIGOJK)) && NLALKPMNIMN(hLHNPKHPMED, (EBOAPJKHDLL)AIHEPMBNIJA, out var LOFOELMBDBM))
			{
				int num = FAAPEMLHBEK(AIHEPMBNIJA, KEGMPOBMLBO, aECCNIIGOJK, hLHNPKHPMED.BLBAOLKJKLI);
				if (aECCNIIGOJK == AECCNIIGOJK.SystemInfoChange)
				{
					num = IHCOJJIIKMN(AIHEPMBNIJA, KEGMPOBMLBO, hLHNPKHPMED.BLBAOLKJKLI, num);
				}
				string kCPECHFCGDA = ((aECCNIIGOJK != AECCNIIGOJK.SystemInfoChange) ? POLOMJODBCG(aECCNIIGOJK, num) : MHJIIPMGNOD.NDPFIJAONAH((OBPBFIJDEHI)hLHNPKHPMED.BLBAOLKJKLI, num));
				bool flag = DHDJPBMMGKC(aECCNIIGOJK);
				list.Add(new IKFBOMNOADN
				{
					MOLMKCBPIAH = LOFOELMBDBM,
					KCPECHFCGDA = kCPECHFCGDA,
					KHLJFDFLJDI = flag,
					HPDMKGMPCFA = (flag ? APCFNMEIDEM.DIEPFFBDJAJ(num) : Color.white)
				});
			}
		}
		return list;
	}

	private static int IHCOJJIIKMN(uint AIHEPMBNIJA, uint KEGMPOBMLBO, uint BLBAOLKJKLI, int GFLBOGODKFL)
	{
		if (BLBAOLKJKLI != 9001)
		{
			return GFLBOGODKFL;
		}
		uint num = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(AIHEPMBNIJA);
		int num2 = ((num == KEGMPOBMLBO) ? GFLBOGODKFL : FAAPEMLHBEK(AIHEPMBNIJA, num, AECCNIIGOJK.SystemInfoChange, BLBAOLKJKLI));
		return Singleton<MHJIIPMGNOD>.Instance.NNDOEBGABDM(OBPBFIJDEHI.StorageCapacity) + (GFLBOGODKFL - num2);
	}

	public static string POLOMJODBCG(AECCNIIGOJK OMDPMFDBGBO, int IMBDBDFDNLH)
	{
		switch (OMDPMFDBGBO)
		{
		case AECCNIIGOJK.CraftableQuality:
		case AECCNIIGOJK.RepairableEquipQuality:
		case AECCNIIGOJK.DismantleEquipQuality:
			return BJBBHIKLFPK(IMBDBDFDNLH);
		case AECCNIIGOJK.CraftSpeed:
		case AECCNIIGOJK.AllProductCraftSpeed:
		case AECCNIIGOJK.Yield:
			return LLNECLBAGPC(IMBDBDFDNLH);
		case AECCNIIGOJK.ShopPurchaseLevel:
		case AECCNIIGOJK.BlackMarketPurchaseLevel:
		case AECCNIIGOJK.ProductionSlotCount:
			return PKONEOBPEJM(IMBDBDFDNLH);
		case AECCNIIGOJK.SystemInfoChange:
			return IMBDBDFDNLH.ToString();
		default:
			return string.Empty;
		}
	}

	public static bool KJDBAKIFPLE(HLHNPKHPMED GLPCPDGIGML, EBOAPJKHDLL GGACIOJMJKF, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		if (GLPCPDGIGML == null)
		{
			return false;
		}
		switch ((AECCNIIGOJK)GLPCPDGIGML.BLKGMOMMADI)
		{
		case AECCNIIGOJK.UnlockCraft:
			return BJDNCPJLCDE(GLPCPDGIGML, out IFMGBIGDENN);
		case AECCNIIGOJK.UnlockRepair:
		case AECCNIIGOJK.UnlockDisassemble:
		case AECCNIIGOJK.UnlockShop:
		case AECCNIIGOJK.UnlockBlackMarket:
		case AECCNIIGOJK.UnlockShopSell:
		case AECCNIIGOJK.UnlockShopBuy:
		case AECCNIIGOJK.UnlockShopExchange:
			return LGGHPNFKFBK(GLPCPDGIGML, out IFMGBIGDENN);
		case AECCNIIGOJK.CraftableQuality:
			return FNNFECHKCCG(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.RepairableEquipQuality:
			return KPNFIJJGAHC(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.DismantleEquipQuality:
			return HBILDEFAGCK(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.CraftSpeed:
			return AIEALJFJAOP(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.AllProductCraftSpeed:
			return DCOMDPJJBIC(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.Yield:
			return FMAGODLNPAC(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.ProductionSlotCount:
			return CKNCICMPPNB(GLPCPDGIGML, GGACIOJMJKF, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.ShopPurchaseLevel:
			return GMEHHNKNHLM(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.BlackMarketPurchaseLevel:
			return FCFFDPEENJP(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		case AECCNIIGOJK.SystemInfoChange:
			return JELEIOAJODG(GLPCPDGIGML, KKDCDMHAMKF, out IFMGBIGDENN);
		default:
			return DJOBCDGLIJM(GLPCPDGIGML, out IFMGBIGDENN);
		}
	}

	private static bool AIEALJFJAOP(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		FINNKCHDOKA dataById2 = LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(GLPCPDGIGML.BLBAOLKJKLI, ignoreEmpty: true);
		if (dataById == null || dataById2 == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.PNKKOOECFOC(GLPCPDGIGML.BLBAOLKJKLI), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = string.Format(dataById.CKDEHPPKOEB.EFBNCCHMFCE, dataById2.LOLMNEAPMIO.EFBNCCHMFCE),
			PAEKJGNJAGC = true,
			FDIDEMEAMMC = LLNECLBAGPC(DIIACNDBBAD),
			BNLJPMNHNID = LLNECLBAGPC(JNHENNBEPJA)
		};
		return true;
	}

	public static string CLIAKGFMLPI(EBOAPJKHDLL GGACIOJMJKF)
	{
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById((uint)GGACIOJMJKF, ignoreEmpty: true);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.NALBOGJHKLA.EFBNCCHMFCE;
	}

	private static bool FNNFECHKCCG(HLHNPKHPMED GLPCPDGIGML, HHLADDBPHEK KKDCDMHAMKF, out FKLIBIJJEBO IFMGBIGDENN)
	{
		IFMGBIGDENN = null;
		APBFLAHCNOJ dataById = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(GLPCPDGIGML.BLKGMOMMADI, ignoreEmpty: true);
		FINNKCHDOKA dataById2 = LKPKEOCIFAI.BMDLIKFIMPJ.GetDataById(GLPCPDGIGML.BLBAOLKJKLI, ignoreEmpty: true);
		if (dataById == null || dataById2 == null)
		{
			return false;
		}
		APLKIIGBPNK(Singleton<MHJIIPMGNOD>.Instance.NDOANJGCHHI(GLPCPDGIGML.BLBAOLKJKLI), GLPCPDGIGML.DGHEHAMJDCI, KKDCDMHAMKF, out var DIIACNDBBAD, out var JNHENNBEPJA);
		IFMGBIGDENN = new FKLIBIJJEBO
		{
			MOLMKCBPIAH = string.Format(dataById.CKDEHPPKOEB.EFBNCCHMFCE, dataById2.LOLMNEAPMIO.EFBNCCHMFCE),
			PAEKJGNJAGC = true,
			KHLJFDFLJDI = true,
			FDIDEMEAMMC = BJBBHIKLFPK(DIIACNDBBAD),
			BNLJPMNHNID = BJBBHIKLFPK(JNHENNBEPJA),
			FABMAEBLDEA = APCFNMEIDEM.DIEPFFBDJAJ(DIIACNDBBAD),
			EJFGMDBABJG = APCFNMEIDEM.DIEPFFBDJAJ(JNHENNBEPJA)
		};
		return true;
	}
}
