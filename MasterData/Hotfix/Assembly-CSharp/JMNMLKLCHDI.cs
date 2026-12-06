using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMNMLKLCHDI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ENOMEGJALCI;

	private Text GFOPNMLJHJF;

	private Text GAPBBEOBNKF;

	public JMNMLKLCHDI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LAOHAIGECEA()
	{
		if (Singleton<KILGDGPEMBF>.Instance.MDEMDFINAHI())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeeklyEnterPanel);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(396030));
		}
	}

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		int num = Singleton<KILGDGPEMBF>.Instance.IGIFFFCLGGO();
		int num2 = Singleton<KILGDGPEMBF>.Instance.KDLHEGJGMFH();
		ENOMEGJALCI.text = num.ToString();
		GFOPNMLJHJF.text = "/" + num2;
		string text = Singleton<KILGDGPEMBF>.Instance.NFPBMIKGLLE();
		GAPBBEOBNKF.text = text;
		if (text.StartsWith(HOMJKCMHFCE.OEFJKLGKDEC(108100)))
		{
			GAPBBEOBNKF.color = INHJLCAAIPN.GMHADONGPNB;
		}
		else
		{
			GAPBBEOBNKF.color = INHJLCAAIPN.MLALHPNPMHN;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ENOMEGJALCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LayerNum1_1");
		GFOPNMLJHJF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LayerNum1_2");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
	}

	public void MHEEICBDOEE()
	{
	}
}
