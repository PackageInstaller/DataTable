using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNNNMMFBFAI
{
	private int[] MHDHNOPLDAN = new int[3] { 103201, 103202, 103203 };

	private int JFDBEBMJNEE;

	private Action<int> INKJLLOFKPI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABFJBFIIGFE;

	private Text LDIMAGLOLCN;

	private Image FOBCCEGPHCE;

	private RectTransform DLABECIBKKA;

	private RectTransform HDNOCBKKKCH;

	private Text NKFLLBODAHL;

	private RectTransform LJHLCHOKNEP;

	private RectTransform ECJJMIACKLD;

	private GFButton ACDAIBDJGNO;

	private Text HDLPCNLFAGL;

	private RectTransform NLKNKCGKHNO;

	private RectTransform AKBKPCAODFF;

	public void GGMBBFPLMHH(int LMOJOLOLOCJ)
	{
		JFDBEBMJNEE = LMOJOLOLOCJ;
		FOBCCEGPHCE.gameObject.SetActive(value: false);
		ABFJBFIIGFE.gameObject.SetActive(value: false);
		LJHLCHOKNEP.gameObject.SetActive(value: true);
		ECJJMIACKLD.gameObject.SetActive(value: false);
		DLABECIBKKA.gameObject.SetActive(value: false);
		HDNOCBKKKCH.gameObject.SetActive(value: false);
	}

	private string NNHJKJFNPCO(uint BJEEGFCHKDB)
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(MHDHNOPLDAN[BJEEGFCHKDB]);
	}

	public void OIFFPFCMLCE(string EFAOABPGIJN)
	{
		LDIMAGLOLCN.text = EFAOABPGIJN;
	}

	public void PKBKGFGNFBL(AAINJJBBNDM DMLAAAJAFLL, bool OLNJLCGMCGL, AAINJJBBNDM IAODALOHIHI, int LMOJOLOLOCJ)
	{
		JFDBEBMJNEE = LMOJOLOLOCJ;
		string text = HOMJKCMHFCE.OEFJKLGKDEC(210009);
		NKFLLBODAHL.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		FOBCCEGPHCE.sprite = APCFNMEIDEM.JHNAGPKCIKA(DMLAAAJAFLL.IENFAKKIPEM);
		LJHLCHOKNEP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ECJJMIACKLD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ABFJBFIIGFE.gameObject.JMHGAPHAOEO(OLNJLCGMCGL);
		FOBCCEGPHCE.gameObject.SetActive(value: true);
		AKBKPCAODFF.gameObject.JMHGAPHAOEO(DMLAAAJAFLL.IPHJBJOICJD == 1);
		if (OLNJLCGMCGL)
		{
			HDLPCNLFAGL.text = "";
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else if (DMLAAAJAFLL.INJMNEOMHJB.Count > 0)
		{
			bool flag = Singleton<MGAKAMGODCN>.Instance.LHFLOLMCGLG(DMLAAAJAFLL.IHCHOJFOAAJ, null, null, HIHEFJJNAHF: true);
			AAINJJBBNDM aAINJJBBNDM = Singleton<ANLAMDLLMCM>.Instance.CPBDEJODHNC(DMLAAAJAFLL, 2u);
			int num = Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(DMLAAAJAFLL.IHCHOJFOAAJ);
			int num2 = ((aAINJJBBNDM != null) ? Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(aAINJJBBNDM.IHCHOJFOAAJ) : 0);
			num += num2;
			int num3 = 0;
			if (aAINJJBBNDM != null && aAINJJBBNDM.INJMNEOMHJB.Count > 0)
			{
				num3 = (int)aAINJJBBNDM.INJMNEOMHJB[aAINJJBBNDM.INJMNEOMHJB.Count - 1];
			}
			long num4 = DMLAAAJAFLL.INJMNEOMHJB[DMLAAAJAFLL.INJMNEOMHJB.Count - 1] + num3;
			uint num5 = Singleton<MGAKAMGODCN>.Instance.ALHMNHBAOBG(IAODALOHIHI.IHCHOJFOAAJ);
			if (num == 0 || num4 == 0L)
			{
				HDLPCNLFAGL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(210011), text + "0%");
				HDNOCBKKKCH.gameObject.JMHGAPHAOEO((Singleton<MGAKAMGODCN>.Instance.PHLCHDNBAPN() < 0) | flag);
				return;
			}
			if (num5 == 1)
			{
				string arg = "<color=#f26c1c>" + text + Mathf.CeilToInt((float)num * 1f / (float)num4 * 100f) + "%</color>";
				HDLPCNLFAGL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(210011), arg);
			}
			else
			{
				string arg2 = text + Mathf.CeilToInt((float)num * 1f / (float)num4 * 100f) + "%";
				HDLPCNLFAGL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(210011), arg2);
			}
			bool flag2 = aAINJJBBNDM != null && Singleton<MGAKAMGODCN>.Instance.ONBAMADCPKL(aAINJJBBNDM.BJHIGAPDGBP) == -1 && DMLAAAJAFLL.NLCEOGLCJCH != 3;
			bool flag3 = Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(DMLAAAJAFLL.IHCHOJFOAAJ) != 0;
			bool flag4 = aAINJJBBNDM != null && Singleton<ANLAMDLLMCM>.Instance.JDOCHIBBGDP(aAINJJBBNDM.IHCHOJFOAAJ) != 0;
			bool flag5 = Singleton<MGAKAMGODCN>.Instance.PHLCHDNBAPN() < 0;
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(flag2 | flag3 | flag4 | flag5 | flag);
		}
		else
		{
			List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(IAODALOHIHI.IHCHOJFOAAJ);
			uint num6 = Singleton<ANLAMDLLMCM>.Instance.OGHADLEKMNL(IAODALOHIHI.IHCHOJFOAAJ);
			if (list != null)
			{
				string arg3 = text + Mathf.CeilToInt((float)num6 * 1f / (float)list.Count * 100f) + "%";
				HDLPCNLFAGL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(210011), arg3);
			}
			else
			{
				HDLPCNLFAGL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(210011), text + "0%");
			}
			HDNOCBKKKCH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DNNNMMFBFAI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AKBKPCAODFF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(ACDAIBDJGNO).onClick = FJNHIPFPBME;
	}

	public void MHEEICBDOEE()
	{
	}

	public void JDOPPIJILLP(bool KGLHBNLBMMA)
	{
		DLABECIBKKA.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	private void FJNHIPFPBME(GameObject PJIBLJBPEAO)
	{
		INKJLLOFKPI?.Invoke(JFDBEBMJNEE);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NKFLLBODAHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleName");
		LJHLCHOKNEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotAccess");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		ACDAIBDJGNO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BattleIndexBranchItem");
		HDLPCNLFAGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Process");
		NLKNKCGKHNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Parent");
		AKBKPCAODFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mental");
	}

	internal void BIAOPJMJOEO(Action<int> JELPAFPAFID)
	{
		INKJLLOFKPI = JELPAFPAFID;
	}
}
