using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using LogEngine;
using MICASDK;

public class GAGOEMAOEOB : global::IDMLPJNFGGC<GAGOEMAOEOB>
{
	private Dictionary<uint, AJGHEDLHPEJ> AJHDMFNEGHA = new Dictionary<uint, AJGHEDLHPEJ>();

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		if (!uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			LoggerHelper.Error("Activity param2(" + dataById.NEFPHCKAMHC + ") can't be convert to int for goodsId");
			return 0u;
		}
		uint num = EOJMDFBCMHJ(result);
		int num2 = PGCDLFJOLEL.OOCOIBFDPPE($"SkinBargainActivity{BBADBPKMNDA}", 0);
		if (num <= num2)
		{
			return 0u;
		}
		return 1u;
	}

	public override void PDMONGPIPCG()
	{
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		if (!uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			LoggerHelper.Error("Activity param2(" + dataById.NEFPHCKAMHC + ") can't be convert to int for goodsId");
			return false;
		}
		return MBJDDDOOAKG(result);
	}

	public override void FCJANODCMOJ()
	{
		JCIPKKOICPN dKMPBDOFJNA = new JCIPKKOICPN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		ClientConfig.TryRequireOssResUrl();
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/SkinBargain";
	}

	public override void HIEEPMPIBJD()
	{
		AJHDMFNEGHA.Clear();
	}

	public JDJKFDGCPJN CBHELCKBLBK(uint LBDGPDDJFGL)
	{
		JDJKFDGCPJN jDJKFDGCPJN = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL).EKBNLNNDDCP();
		jDJKFDGCPJN.FAFFJAMCEKH = AJGCCJJMBOE(LBDGPDDJFGL);
		jDJKFDGCPJN.DFNOLPEKFBA = GBDPLFKJECP(LBDGPDDJFGL);
		jDJKFDGCPJN.HBJAPAPCCEB = jDJKFDGCPJN.FAFFJAMCEKH.ToString();
		if (jDJKFDGCPJN.FAFFJAMCEKH < jDJKFDGCPJN.DFNOLPEKFBA)
		{
			jDJKFDGCPJN.PJFHEMCFMOC = true;
		}
		return jDJKFDGCPJN;
	}

	public void KANIBGJLAED(uint BBADBPKMNDA, uint LBDGPDDJFGL)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(BBADBPKMNDA))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(450006));
			return;
		}
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.LCHJEDDDPLP, 0L);
		uint num2 = AJGCCJJMBOE(LBDGPDDJFGL);
		if (num < num2)
		{
			IJEJOMCEIAJ.OALOAIOFAPG(num2 - num);
			return;
		}
		BHDOBHGIAPE bHDOBHGIAPE = new BHDOBHGIAPE();
		bHDOBHGIAPE.KPHCPDGPJBC = BBADBPKMNDA;
		bHDOBHGIAPE.MFBEFLKHIHE = LBDGPDDJFGL;
		bHDOBHGIAPE.HEINIMMPOCG = AJGCCJJMBOE(LBDGPDDJFGL);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bHDOBHGIAPE);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void KOJJLEODKIB(KDAJCJGJAFI IHIJNGMLPPK)
	{
		if (!AJHDMFNEGHA.TryGetValue(IHIJNGMLPPK.GNFCOGGNDKE.MFBEFLKHIHE, out var value))
		{
			value = new AJGHEDLHPEJ(IHIJNGMLPPK.GNFCOGGNDKE.MFBEFLKHIHE, IHIJNGMLPPK.KPHCPDGPJBC);
			AJHDMFNEGHA.Add(IHIJNGMLPPK.GNFCOGGNDKE.MFBEFLKHIHE, value);
		}
		LoggerHelper.Info($"[SkinBargain]Update bargain info:\nGoodId: Activity: {IHIJNGMLPPK.KPHCPDGPJBC}, {IHIJNGMLPPK.GNFCOGGNDKE.MFBEFLKHIHE}, AssistedNum: {IHIJNGMLPPK.GNFCOGGNDKE.HMDNBAFCKDC}, price:{IHIJNGMLPPK.GNFCOGGNDKE.KBEJIBLKNKM}, lastUpdateTime: {IHIJNGMLPPK.GNFCOGGNDKE.CINGKCFMPDI}");
		if (value.APLONJLGGIF(IHIJNGMLPPK.GNFCOGGNDKE.HMDNBAFCKDC, IHIJNGMLPPK.GNFCOGGNDKE.KBEJIBLKNKM, IHIJNGMLPPK.GNFCOGGNDKE.CINGKCFMPDI))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5011u, null, IHIJNGMLPPK.GNFCOGGNDKE);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
		}
	}

	public uint AJGCCJJMBOE(uint LBDGPDDJFGL)
	{
		if (AJHDMFNEGHA.TryGetValue(LBDGPDDJFGL, out var value) && value.FEHLFNOKAJO != 0 && Singleton<AGGGDPHMFMI>.Instance.JOOBFFIAAOM(value.HADLJHNHFNC))
		{
			return value.KOCHLLCBFOB;
		}
		return GBDPLFKJECP(LBDGPDDJFGL);
	}

	public uint GBDPLFKJECP(uint LBDGPDDJFGL)
	{
		return Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(LBDGPDDJFGL)?.LJIKGLFJAPD ?? 0;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BJIFGMFNMEA>(AFKDMDMGOAJ.MsgScActivitySkinBargainBuy, MKECOKKDAJN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KDAJCJGJAFI>(AFKDMDMGOAJ.MsgScActivitySkinBargainUpdate, KOJJLEODKIB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LGBOHFLIEHC>(AFKDMDMGOAJ.MsgScActivitySkinBargainInfo, DMAHGICNGKN);
	}

	public uint EOJMDFBCMHJ(uint LBDGPDDJFGL)
	{
		if (AJHDMFNEGHA.TryGetValue(LBDGPDDJFGL, out var value))
		{
			return value.FEHLFNOKAJO;
		}
		return 0u;
	}

	public bool MBJDDDOOAKG(uint LBDGPDDJFGL)
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		if (dataById == null)
		{
			return true;
		}
		MFBEAGHDPJH mFBEAGHDPJH = Singleton<OILGONAIODM>.Instance.GKODIPMBEDL(LBDGPDDJFGL);
		if (mFBEAGHDPJH == null)
		{
			return false;
		}
		return mFBEAGHDPJH.PLOJGEPEHHL >= dataById.JEOOIECEMAO;
	}

	private void MKECOKKDAJN(BJIFGMFNMEA IHIJNGMLPPK)
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		Singleton<MessageSystemEx>.Instance.SendMessage(5012u, null);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BJIFGMFNMEA>(AFKDMDMGOAJ.MsgScActivitySkinBargainBuy, MKECOKKDAJN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KDAJCJGJAFI>(AFKDMDMGOAJ.MsgScActivitySkinBargainUpdate, KOJJLEODKIB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LGBOHFLIEHC>(AFKDMDMGOAJ.MsgScActivitySkinBargainInfo, DMAHGICNGKN);
	}

	private void DMAHGICNGKN(LGBOHFLIEHC IHIJNGMLPPK)
	{
		foreach (KeyValuePair<uint, EFDNPMPHOHD> item in IHIJNGMLPPK.GNFCOGGNDKE)
		{
			EFDNPMPHOHD.NLKNHPGDKJB.HLAJGBKMLBA hLAJGBKMLBA = item.Value.AHAJGMLIJFK;
			if (!AJHDMFNEGHA.TryGetValue(hLAJGBKMLBA.MFBEFLKHIHE, out var value))
			{
				value = new AJGHEDLHPEJ(hLAJGBKMLBA.MFBEFLKHIHE, item.Key);
				AJHDMFNEGHA.Add(hLAJGBKMLBA.MFBEFLKHIHE, value);
			}
			value.APLONJLGGIF(hLAJGBKMLBA.HMDNBAFCKDC, hLAJGBKMLBA.KBEJIBLKNKM, hLAJGBKMLBA.CINGKCFMPDI);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
	}

	public void JDKGBIKFKBN(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		if (!uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			LoggerHelper.Error("Activity param2(" + dataById.NEFPHCKAMHC + ") can't be convert to int for goodsId");
			return;
		}
		int num = (int)EOJMDFBCMHJ(result);
		int num2 = PGCDLFJOLEL.OOCOIBFDPPE($"SkinBargainActivity{BBADBPKMNDA}", 0);
		if (num != num2)
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"SkinBargainActivity{BBADBPKMNDA}", num);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
		}
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.EventBargain;
	}

	public void KPAINPNLFCE(uint BBADBPKMNDA)
	{
		string platformUrl = ClientConfig.GetPlatformUrl("skin_bargain_web_url");
		if (platformUrl == null)
		{
			LoggerHelper.Info("砍价活动的url为空！将尝试重新获取url");
			ClientConfig.TryRequireOssResUrl();
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(279019));
			return;
		}
		platformUrl = platformUrl + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token);
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.SkinBargainAssist, null, null);
	}
}
