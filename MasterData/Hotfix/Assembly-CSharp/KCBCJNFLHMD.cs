using System;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCBCJNFLHMD
{
	private static Color EKGGJKCGIEB = new Color(0.1019f, 0.1725f, 0.2f);

	private static Color KDOLEHAIGHA = CPCHHGOFGPK.CKOFAFELKOI("#F36C1D");

	private uint FFEKBIMOLKK;

	private Action<uint> LKABPMLEGBO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Image FOBCCEGPHCE;

	private Component DLABECIBKKA;

	private RectTransform HDNOCBKKKCH;

	private Text NKFLLBODAHL;

	private RectTransform ECJJMIACKLD;

	private GFButton ACDAIBDJGNO;

	private Text HDLPCNLFAGL;

	private RectTransform NLKNKCGKHNO;

	private RectTransform GNKBEFFADIE;

	private Text OFEODJKEJJB;

	public void HACMGHNIMIE(Sprite IFECOKPIPNB)
	{
		FOBCCEGPHCE.sprite = IFECOKPIPNB;
	}

	public void LIECKMJFODD(bool HJAADDBHFJK)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(HJAADDBHFJK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NKFLLBODAHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleName");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		ACDAIBDJGNO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BattleIndexBranchItem");
		HDLPCNLFAGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Process");
		NLKNKCGKHNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Parent");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		OFEODJKEJJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HugeNum");
	}

	public KCBCJNFLHMD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(ACDAIBDJGNO).onClick = NIKANBHBPND;
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		CMBFPNALIKG dataById = LKPKEOCIFAI.GFLKGBHNDDD.GetDataById(FFEKBIMOLKK);
		string text = $"{dataById.HDLBLNMJEIF:00}";
		LDIMAGLOLCN.text = text;
		OFEODJKEJJB.text = text;
		if (dataById.PAPJDGEPNMB == 1)
		{
			NKFLLBODAHL.text = HOMJKCMHFCE.OEFJKLGKDEC(655001) + "·" + dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else if (dataById.PAPJDGEPNMB == 2)
		{
			NKFLLBODAHL.text = HOMJKCMHFCE.OEFJKLGKDEC(655002) + "·" + dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		int num = 0;
		OKMGEHFELJB dataById2 = LKPKEOCIFAI.KCHHLMOHPOM.GetDataById(dataById.FCOKPLKDGLF);
		if (dataById2 != null)
		{
			RepeatedField<uint> repeatedField = dataById2.IDKCAJBPGAD;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint num4 = repeatedField[i];
				HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num4);
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num4);
				if (dataById3.EODFAJBFABI.Count > 0)
				{
					num2 += (int)oJKLJBHFLLF.IFLDLMDLHID;
					num3 += dataById3.EODFAJBFABI.Count;
					continue;
				}
				if (oJKLJBHFLLF.IGAHIEELFOG > 0)
				{
					num2++;
				}
				num3++;
			}
			num = ((num3 > 0) ? (num2 * 100 / num3) : 0);
		}
		HDLPCNLFAGL.text = HOMJKCMHFCE.OEFJKLGKDEC(655005, num);
		if (num > 0)
		{
			HDLPCNLFAGL.color = KDOLEHAIGHA;
			GNKBEFFADIE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HDLPCNLFAGL.color = EKGGJKCGIEB;
			GNKBEFFADIE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(ACDAIBDJGNO).onClick = null;
	}

	private void NIKANBHBPND(GameObject ILBHDFODPJI)
	{
		LIECKMJFODD(HJAADDBHFJK: false);
		LKABPMLEGBO?.Invoke(FFEKBIMOLKK);
	}

	public void JHMPJCBCGLM(Action<uint> FAPMMFAGJFE)
	{
		LKABPMLEGBO = FAPMMFAGJFE;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
