using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEFFALBNMGM
{
	private List<OJCKAPJJMJO> DLAAPJDMJPJ = new List<OJCKAPJJMJO>();

	private List<RectTransform> IMKBOEADOKB = new List<RectTransform>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private SmoothMask FDFENBKFLKN;

	private RectTransform BPHFDKHMCAP;

	private RectTransform GBHNIGDIFJE;

	private RectTransform MFJFMNPODGO;

	private RectTransform JLEBOFHJCLG;

	private RectTransform PFLACCMOCNA;

	private RectTransform HNNMFLMICDO;

	public void LAOHAIGECEA()
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!(text == ""))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
		}
	}

	private GDANBLNFMNO DGDGFEGHLPG(OJCKAPJJMJO ILIEJECHCID)
	{
		GDANBLNFMNO gDANBLNFMNO = GDANBLNFMNO.NotComplete;
		if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < ILIEJECHCID.KDJGOMNJJDG)
		{
			return GDANBLNFMNO.NotComplete;
		}
		if (Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(ILIEJECHCID.BJHIGAPDGBP))
		{
			return GDANBLNFMNO.Received;
		}
		return GDANBLNFMNO.CanReceive;
	}

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		uint dDBFNFMKLKJ = Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ;
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		ALECGJNLLNK.text = $"<color=#F0AF14>{dDBFNFMKLKJ.ToString()}</color>/{num}";
		float fillAmount = 0f;
		if (num != 0)
		{
			fillAmount = (float)dDBFNFMKLKJ * 1f / (float)num;
		}
		FDFENBKFLKN.FillAmount = fillAmount;
		float num2 = FDFENBKFLKN.rectTransform.rect.width * FDFENBKFLKN.FillAmount;
		float num3 = 3f;
		BPHFDKHMCAP.anchoredPosition = new Vector2(num2 - num3, 0f);
		BPHFDKHMCAP.KJKHOEOBEPE(dDBFNFMKLKJ != 0 && dDBFNFMKLKJ < num);
		for (int i = 0; i < DLAAPJDMJPJ.Count; i++)
		{
			bool jLDANEKNAAH = DGDGFEGHLPG(DLAAPJDMJPJ.get_Item(i)) == GDANBLNFMNO.CanReceive || DGDGFEGHLPG(DLAAPJDMJPJ.get_Item(i)) == GDANBLNFMNO.Received;
			if (IMKBOEADOKB.Count > i)
			{
				IMKBOEADOKB.get_Item(i).KJKHOEOBEPE(jLDANEKNAAH);
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		GBHNIGDIFJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot1");
		MFJFMNPODGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot2");
		JLEBOFHJCLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot3");
		PFLACCMOCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot4");
		HNNMFLMICDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot5");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public JEFFALBNMGM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DLAAPJDMJPJ.Clear();
		foreach (OJCKAPJJMJO item in LKPKEOCIFAI.NICFBNOONBK.GetList())
		{
			DLAAPJDMJPJ.Add(LKPKEOCIFAI.NICFBNOONBK.GetDataById(item.BJHIGAPDGBP));
		}
		DLAAPJDMJPJ.Sort((OJCKAPJJMJO x, OJCKAPJJMJO y) =>
		{
			int num = Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(x.BJHIGAPDGBP).CompareTo(Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(y.BJHIGAPDGBP));
			return (num != 0) ? num : x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP);
		});
		IMKBOEADOKB.Clear();
		IMKBOEADOKB.Add(GBHNIGDIFJE);
		IMKBOEADOKB.Add(MFJFMNPODGO);
		IMKBOEADOKB.Add(JLEBOFHJCLG);
		IMKBOEADOKB.Add(PFLACCMOCNA);
		IMKBOEADOKB.Add(HNNMFLMICDO);
	}
}
