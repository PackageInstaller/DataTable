using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMNPBELOJGN
{
	private int GBFDGLCHEBG;

	private uint FFEKBIMOLKK;

	private Action<int, uint> MICFLECLMIN;

	private FDHCMHILANM KOBCDOCHBOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform NFKEDKEPCNP;

	private RectTransform BJDDELDBFJK;

	private RectTransform GMJGMENDLDL;

	private RectTransform HDNOCBKKKCH;

	private GFButton FFMKONOGMHJ;

	private Animator ECGHONOLNHH;

	private Text NNDLPBCCKGK;

	private Text JGEHIHCNFBA;

	private Text KNIPCPHEENA;

	private Text HGKACBFAIJO;

	private Text MEKOPBNDLLI;

	private Text AIJFBKGMIHM;

	private Text EDHJCLDHMNP;

	private RectTransform AHJPPIBLFJI;

	private RectTransform JJNNBIEELPD;

	private RectTransform JKOHDPMFACP;

	private void LMBGJPIIDMJ()
	{
		BJDDELDBFJK.gameObject.SetActive(value: true);
		int num = Singleton<KILGDGPEMBF>.Instance.KHKMMMPFIJG();
		int num2 = Singleton<KILGDGPEMBF>.Instance.LKKCGHJFOKJ();
		int num3 = Singleton<KILGDGPEMBF>.Instance.MLDBPKMMPDG();
		int num4 = Singleton<KILGDGPEMBF>.Instance.KEMCBHIADKE();
		int num5 = (int)Singleton<KILGDGPEMBF>.Instance.AMEPHJEIIMP();
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(num2 >= num5);
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(num2 < num5);
		JJNNBIEELPD.gameObject.SetActive(num2 > 0);
		HGKACBFAIJO.text = num.ToString();
		MEKOPBNDLLI.text = "/" + num3;
		AIJFBKGMIHM.text = num2.ToString();
		EDHJCLDHMNP.text = "/" + num4;
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<KILGDGPEMBF>.Instance.BEJMJAJHKFM());
	}

	private void NCPLMLOKECI()
	{
		NFKEDKEPCNP.gameObject.SetActive(value: true);
		uint num = Singleton<LMKIDGKIIJK>.Instance.CLAMAMILAMP();
		uint num2 = Singleton<LMKIDGKIIJK>.Instance.JJOCIIEIDHM();
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(560031);
		int num3 = Singleton<HNKJJLDNLFI>.Instance.DLJNBHIBLEC();
		int num4 = Singleton<HNKJJLDNLFI>.Instance.BBKDKLLFKHB();
		JGEHIHCNFBA.text = num.ToString();
		KNIPCPHEENA.text = "/" + num2;
		bool flag = Singleton<LMKIDGKIIJK>.Instance.AMEPILAAIAB();
		bool flag2 = num4 >= num3;
		bool flag3 = flag & flag2;
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(flag3);
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(!flag3);
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<HNKJJLDNLFI>.Instance.BEJMJAJHKFM() || Singleton<LMKIDGKIIJK>.Instance.NJDMPAIDLJC());
	}

	private void NOFJGLCJHEP()
	{
		NFKEDKEPCNP.gameObject.SetActive(value: true);
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(396052);
		uint dDBFNFMKLKJ = Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ;
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		JGEHIHCNFBA.text = "<color=#F0AF14>" + dDBFNFMKLKJ + "</color>";
		KNIPCPHEENA.text = "/" + num;
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(dDBFNFMKLKJ >= num);
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(dDBFNFMKLKJ < num);
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<BNBBMLJDNKF>.Instance.ELLOEOPJNMO(null) > 0);
	}

	public DMNPBELOJGN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = EMEDFKPNLHK;
	}

	private void HBMDKAKOKDN()
	{
		NFKEDKEPCNP.gameObject.SetActive(value: true);
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(396032);
		if (Singleton<BGOLELMCJCK>.Instance.JDBFMIGPJJM())
		{
			int num = Singleton<BGOLELMCJCK>.Instance.EKCJHIMNOJO();
			int num2 = Singleton<BGOLELMCJCK>.Instance.MNNCOKHIJHP();
			int num3 = Singleton<BGOLELMCJCK>.Instance.GDAGAEMDJBN();
			int num4 = Singleton<BGOLELMCJCK>.Instance.DANLIBPHAIJ();
			int num5 = num + num2;
			int num6 = num3 + num4;
			JGEHIHCNFBA.text = num6.ToString();
			KNIPCPHEENA.text = "/" + num5;
			GMJGMENDLDL.gameObject.JMHGAPHAOEO(num6 >= num5);
			JKOHDPMFACP.gameObject.JMHGAPHAOEO(num6 < num5);
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<BGOLELMCJCK>.Instance.EMKDEOLPNKE() > 0);
		}
	}

	public void LANGPACDPED()
	{
		switch (KOBCDOCHBOO.MIDLIMHLJLE)
		{
		case 33001u:
			LMBGJPIIDMJ();
			break;
		case 11009u:
			JJDCGCACFIH();
			break;
		case 19000u:
			HBMDKAKOKDN();
			break;
		case 28000u:
			JOKHCDPNBON();
			break;
		case 11008u:
			HPDPDIDHJDK();
			break;
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IHCHOJFOAAJ, Action<int, uint> JKEIMGHIGGF)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		FFEKBIMOLKK = IHCHOJFOAAJ;
		MICFLECLMIN = JKEIMGHIGGF;
		KOBCDOCHBOO = LKPKEOCIFAI.GGBJPBJMCFA.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = KOBCDOCHBOO.MOLMKCBPIAH.EFBNCCHMFCE;
		NFKEDKEPCNP.gameObject.SetActive(value: false);
		BJDDELDBFJK.gameObject.SetActive(value: false);
		switch (KOBCDOCHBOO.MIDLIMHLJLE)
		{
		case 33001u:
			LMBGJPIIDMJ();
			break;
		case 11009u:
			JJDCGCACFIH();
			break;
		case 19000u:
			HBMDKAKOKDN();
			break;
		case 28000u:
			JOKHCDPNBON();
			break;
		case 11008u:
			HPDPDIDHJDK();
			break;
		case 44004u:
			NOFJGLCJHEP();
			break;
		}
	}

	private void HPDPDIDHJDK()
	{
		NFKEDKEPCNP.gameObject.SetActive(value: true);
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(396010);
		int num = Singleton<KILGDGPEMBF>.Instance.MNEMNDAEAIN();
		int num2 = Singleton<KILGDGPEMBF>.Instance.BJFDKDPGIEL();
		JGEHIHCNFBA.text = (num2 - num).ToString();
		KNIPCPHEENA.text = "/" + num2;
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(num <= 0);
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(num > 0);
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<KILGDGPEMBF>.Instance.FIHBBJAHPIM());
	}

	private void EMEDFKPNLHK(GameObject PJIBLJBPEAO)
	{
		MICFLECLMIN?.Invoke(GBFDGLCHEBG, FFEKBIMOLKK);
	}

	public void GHFBIPNAGJM(bool NECKPKCEBJM)
	{
		FFMKONOGMHJ.interactable = NECKPKCEBJM;
	}

	private void JJDCGCACFIH()
	{
		if (Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
		{
			NCPLMLOKECI();
			return;
		}
		NFKEDKEPCNP.gameObject.SetActive(value: true);
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(396018);
		int num = Singleton<HNKJJLDNLFI>.Instance.DLJNBHIBLEC();
		int num2 = Singleton<HNKJJLDNLFI>.Instance.BBKDKLLFKHB();
		JGEHIHCNFBA.text = num2.ToString();
		KNIPCPHEENA.text = "/" + num;
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(num2 >= num);
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(num2 < num);
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(Singleton<HNKJJLDNLFI>.Instance.BEJMJAJHKFM());
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NFKEDKEPCNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalTypeNum");
		BJDDELDBFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UniteType");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
		NNDLPBCCKGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalType");
		JGEHIHCNFBA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum1");
		KNIPCPHEENA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum2");
		HGKACBFAIJO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UniteNum1_1");
		MEKOPBNDLLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UniteNum1_2");
		AIJFBKGMIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UniteNum2_1");
		EDHJCLDHMNP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UniteNum2_2");
		AHJPPIBLFJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UniteType_Normal");
		JJNNBIEELPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UniteType_Ex");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JOKHCDPNBON()
	{
		NFKEDKEPCNP.gameObject.SetActive(value: true);
		if (PNOCAGFGFKB.BHJMNHPMLHE() && (EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.KIHBECLLEMO() < 100 || EDHAMJHELMD.IMEHFOJFKKB.PLJAKHHNJGO.get_Item(NDEFOAFPFPE.Egg).KIHBECLLEMO() != 100 || EDHAMJHELMD.IMEHFOJFKKB.PLJAKHHNJGO.get_Item(NDEFOAFPFPE.Gold).KIHBECLLEMO() != 100))
		{
			NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(540045);
			JGEHIHCNFBA.text = EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.DNKINNAGKKE.ToString();
			KNIPCPHEENA.text = "/" + EDHAMJHELMD.IMEHFOJFKKB.ANJHCFNJLEO.ECFJNJHLJDG;
			if (PLFFLBMABNE.HIIEBPJCGFN())
			{
				HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (PLFFLBMABNE.EMDOPJFCKIN())
			{
				HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else
			{
				HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			GMJGMENDLDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		NNDLPBCCKGK.text = HOMJKCMHFCE.OEFJKLGKDEC(396042);
		var (num, num2) = PLFFLBMABNE.ELOINOJCFKK();
		JGEHIHCNFBA.text = num.ToString();
		KNIPCPHEENA.text = "/" + num2;
		List<(string, bool)> list = PLFFLBMABNE.LEALLLBDBLN();
		int num3 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Item2)
			{
				num3++;
			}
		}
		bool flag = num >= num2 && num3 >= list.Count;
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(flag);
		JKOHDPMFACP.gameObject.JMHGAPHAOEO(!flag);
		HDNOCBKKKCH.gameObject.JMHGAPHAOEO(PLFFLBMABNE.EMDOPJFCKIN());
	}
}
