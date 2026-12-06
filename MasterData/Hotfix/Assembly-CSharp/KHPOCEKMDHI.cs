using System.Collections.Generic;
using CommonFrameWork;
using GF2.Data;
using LogEngine;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class KHPOCEKMDHI
{
	private List<Transform> PKNEEHFPJOI = new List<Transform>();

	private Transform OKPBCDGKAED;

	private Transform NKBMNJHMIPB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OFCBCPLJACP;

	private RectTransform PCNMGJGBIDG;

	private RectTransform HGCDOCMJKJO;

	private Text MOEDAPCIJMG;

	private UIRichText BENCIODCELI;

	private Image GCLAMIDCKEG;

	private RectTransform EAKMIDEBFMN;

	private ScrollListChild JNMCKFODOBC;

	private ScrollListChild BBKOCPOIIHN;

	private ScrollListChild GHCLPDKDGIJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint JJHIEGJDPCP, bool GFDABLKFBKG, EOICOPLMKAL HFFBNOLPGEK, bool KMGFAAFKHKG = true)
	{
		EAKMIDEBFMN.gameObject.JMHGAPHAOEO(GFDABLKFBKG);
		NDODIDCKCDK dataById = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(JJHIEGJDPCP);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JJHIEGJDPCP);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.IDCLFCHCJHK(dataById2.BOBFHGFNCKJ, dataById2.HJANMMINPGN);
		string text = string.Empty;
		Dictionary<uint, double> dictionary = Singleton<IPOOJMGOLIE>.Instance.ABIFKDEEOJA(JJHIEGJDPCP, HFFBNOLPGEK);
		List<string> list = new List<string>();
		foreach (KeyValuePair<uint, double> item in dictionary)
		{
			DevelopProperty key = (DevelopProperty)item.Key;
			double value = item.Value;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(key.ToString());
			if (dOJMNCEFIOO != null)
			{
				string text2 = dOJMNCEFIOO.JCKKEMPFJOB.EFBNCCHMFCE;
				double num = value;
				string text3 = num.ToString("0.0");
				if (dOJMNCEFIOO.LHDBHFGNLEJ == 2)
				{
					text3 += "%";
				}
				text3 = ColorUtil.AddColorTag(text3, "#f26c1c");
				list.Add(text2 + text3);
			}
		}
		if (list.Count == 1)
		{
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390449), list.get_Item(0)) + "\n";
		}
		else if (list.Count == 2)
		{
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390450), list.get_Item(0), list.get_Item(1)) + "\n";
		}
		else if (list.Count == 3)
		{
			text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390451), list.get_Item(0), list.get_Item(1), list.get_Item(2)) + "\n";
		}
		else if (list.Count > 3)
		{
			LoggerHelper.Error("暂不支持属性超过三个");
		}
		if (dataById.OOOMLDFDAFD != 0)
		{
			GCBPHKHPKBE dataById3 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(dataById.OOOMLDFDAFD);
			MOEDAPCIJMG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById3.LOFOELMBDBM);
			if (dataById.KJIHEGPIOPH == 3 && Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(JJHIEGJDPCP))
			{
				GHCLPDKDGIJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint num2 = (HFFBNOLPGEK?.DHANAGEHHOM?.LPFHIBEHGEA ?? 0) + 1;
				for (int i = 1; i <= num2; i++)
				{
					if (PKNEEHFPJOI.Count < i)
					{
						PKNEEHFPJOI.Add(GHCLPDKDGIJ.GHHMGPGKEBD());
					}
					Transform transform = PKNEEHFPJOI.get_Item(i - 1);
					transform.Find("Text_Lv").GetComponent<Text>().text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592001), i);
					uint cMIJCFHPPEM = ((i <= 1) ? dataById.OOOMLDFDAFD : (Singleton<IPOOJMGOLIE>.Instance.KJAPCBIJKHP(JJHIEGJDPCP, (uint)i)?.OOOMLDFDAFD ?? 0));
					string text4 = HFFBNOLPGEK.DDMOCHKDFJL(cMIJCFHPPEM, JJHIEGJDPCP);
					transform.Find("Text_Info").GetComponent<UIRichText>().text = text4;
				}
			}
			else
			{
				GHCLPDKDGIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				string text5 = EOICOPLMKAL.JGDNDCLHBNO(dataById3.IHCHOJFOAAJ);
				text += text5;
			}
		}
		else
		{
			GHCLPDKDGIJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			MOEDAPCIJMG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MEKKFELAGEI);
		}
		BENCIODCELI.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(text));
		BENCIODCELI.text = text;
		if (dataById.KJIHEGPIOPH == 3 && Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(JJHIEGJDPCP))
		{
			OKPBCDGKAED.KJKHOEOBEPE(JLDANEKNAAH: true);
			OKPBCDGKAED.Find("Text_Lv").GetComponent<Text>().text = ((HFFBNOLPGEK?.DHANAGEHHOM?.LPFHIBEHGEA ?? 0) + 1).ToString();
		}
		else
		{
			OKPBCDGKAED.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if ((dataById.KJIHEGPIOPH == 4) & KMGFAAFKHKG)
		{
			NKBMNJHMIPB.KJKHOEOBEPE(JLDANEKNAAH: true);
			NKBMNJHMIPB.Find("Text_Num").GetComponent<Text>().text = HFFBNOLPGEK.OCKHIGMCDLE.ToString();
		}
		else
		{
			NKBMNJHMIPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public KHPOCEKMDHI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OKPBCDGKAED = JNMCKFODOBC.GHHMGPGKEBD();
		NKBMNJHMIPB = BBKOCPOIIHN.GHHMGPGKEBD();
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		PCNMGJGBIDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkillName");
		HGCDOCMJKJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Describe");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_Describe");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		JNMCKFODOBC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_spLv");
		BBKOCPOIIHN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_loveLv");
		GHCLPDKDGIJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_LvList");
	}
}
