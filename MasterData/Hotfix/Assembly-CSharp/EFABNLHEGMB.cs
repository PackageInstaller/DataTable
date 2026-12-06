using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EFABNLHEGMB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MNDFAHNGBEG;

	private RectTransform BJNPDDBBHKI;

	private Text GOGFFPHPLBJ;

	private RectTransform GKMJNAFDGCI;

	private RectTransform NMGPMCFBCOH;

	private Text KICKAFFBGLO;

	private Text IMOCKFKJCPK;

	private RectTransform PGLFJGGNPHA;

	private Image NJPKPPBCMJJ;

	private Image PBCOBIBLGHP;

	private Image EIKMIEJPNEG;

	public void NHGKEIIFJHN(bool PAKENBFMBAL)
	{
		MNDFAHNGBEG.KJKHOEOBEPE(PAKENBFMBAL);
		BJNPDDBBHKI.KJKHOEOBEPE(PAKENBFMBAL);
		KICKAFFBGLO.KJKHOEOBEPE(PAKENBFMBAL);
		PGLFJGGNPHA.KJKHOEOBEPE(PAKENBFMBAL);
	}

	private void JPIMLGGIJFF(uint CJMOHNKPPKA)
	{
		if (!(EIKMIEJPNEG == null))
		{
			EIKMIEJPNEG.NOKAKOLECDM(APCFNMEIDEM.CJNGONEAOEM("Weapon", $"Icon_ESWeapon_Quality_{CJMOHNKPPKA + 1}"));
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EFABNLHEGMB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LHIJBCPMLDH(uint CJMOHNKPPKA, bool PAKENBFMBAL)
	{
		GKMJNAFDGCI.KJKHOEOBEPE(JLDANEKNAAH: true);
		NMGPMCFBCOH.KJKHOEOBEPE(JLDANEKNAAH: false);
		HJMPGCNIDCM hJMPGCNIDCM = MHJIIPMGNOD.LLBMBJJKAPH(CJMOHNKPPKA);
		string text = ((hJMPGCNIDCM?.JKNIMHKGECN != null) ? hJMPGCNIDCM.JKNIMHKGECN.EFBNCCHMFCE : string.Empty);
		if (GOGFFPHPLBJ != null)
		{
			GOGFFPHPLBJ.text = text;
		}
		NHGKEIIFJHN(PAKENBFMBAL);
		GMPEPDKBNJB(CJMOHNKPPKA, JMMGMPFNAPJ: false);
		JPIMLGGIJFF(CJMOHNKPPKA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void GMPEPDKBNJB(uint CJMOHNKPPKA, bool JMMGMPFNAPJ)
	{
		if (JMMGMPFNAPJ || NJPKPPBCMJJ == null)
		{
			return;
		}
		HJMPGCNIDCM hJMPGCNIDCM = MHJIIPMGNOD.LLBMBJJKAPH(CJMOHNKPPKA);
		if (hJMPGCNIDCM != null && !string.IsNullOrEmpty(hJMPGCNIDCM.MKAOMPJHEMF))
		{
			string text = hJMPGCNIDCM.MKAOMPJHEMF;
			if (!text.StartsWith("#"))
			{
				text = "#" + text;
			}
			if (ColorUtility.TryParseHtmlString(text, out var color))
			{
				NJPKPPBCMJJ.color = color;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MNDFAHNGBEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalWeaponTextLv");
		BJNPDDBBHKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalWeaponImgLine");
		GOGFFPHPLBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalWeaponName");
		GKMJNAFDGCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalWeapon");
		NMGPMCFBCOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExclusiveWeapon");
		KICKAFFBGLO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExclusiveWeaponTextLv");
		IMOCKFKJCPK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExclusiveWeaponTextName");
		PGLFJGGNPHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExclusiveWeaponImgLine");
		NJPKPPBCMJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NormalWeaponQualityBg");
		PBCOBIBLGHP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExclusiveWeaponQualityBg");
		EIKMIEJPNEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityArrow");
	}

	public void PKBKGFGNFBL(uint EICKOKPLAJM, bool PAKENBFMBAL, uint PCMONGNHBAH = 0u)
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		GKMJNAFDGCI.KJKHOEOBEPE(!flag);
		NMGPMCFBCOH.KJKHOEOBEPE(flag);
		uint cJMOHNKPPKA = 99u;
		if (!flag)
		{
			cJMOHNKPPKA = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
		}
		HJMPGCNIDCM hJMPGCNIDCM = MHJIIPMGNOD.LLBMBJJKAPH(cJMOHNKPPKA);
		string text = ((hJMPGCNIDCM?.JKNIMHKGECN != null) ? hJMPGCNIDCM.JKNIMHKGECN.EFBNCCHMFCE : string.Empty);
		if (GOGFFPHPLBJ != null)
		{
			GOGFFPHPLBJ.text = text;
		}
		if (IMOCKFKJCPK != null)
		{
			IMOCKFKJCPK.text = text;
		}
		uint num = PCMONGNHBAH;
		if (num == 0 && Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
			if (nJEDNGHNLKB?.PEHCALJNMGF != null)
			{
				num = nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE;
			}
		}
		string text2 = "Lv." + num;
		if (MNDFAHNGBEG != null)
		{
			MNDFAHNGBEG.text = text2;
		}
		if (KICKAFFBGLO != null)
		{
			KICKAFFBGLO.text = text2;
		}
		NHGKEIIFJHN(PAKENBFMBAL);
		GMPEPDKBNJB(cJMOHNKPPKA, flag);
		if (!flag)
		{
			JPIMLGGIJFF(cJMOHNKPPKA);
		}
	}
}
