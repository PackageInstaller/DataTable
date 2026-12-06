using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCBIIIMOBAB
{
	private int GBFBICMOPJB;

	private LEHCMJDBEJD LPHKDODGNGA;

	private Dictionary<int, string> IINKDKDFMHK = new Dictionary<int, string>
	{
		{ 1, "Icon_DormEnter_Dorm" },
		{ 2, "Icon_DormEnter_ControlRoom" },
		{ 3, "Icon_DormEnter_WeaponShow" },
		{ 4, "Icon_DormEnter_Handmade" },
		{ 5, "Icon_DormEnter_WeaponShow" }
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	private RectTransform JHDCMNKNMNF;

	private RectTransform KPCKEDONDFO;

	private RectTransform ADJPNNADOCP;

	private Image DFPALKFMADL;

	private Image IACGPIFINCP;

	private TextImgColorList FDBBOPGJFGJ;

	private TextImgColorList FEJEJAOOFPN;

	private RectTransform NNHNGEOAEHF;

	private RectTransform MJKKGFGJOCD;

	private RectTransform GAHKCHLJDOJ;

	public void PKBKGFGNFBL(int DFPJBGBJDEE)
	{
		GBFBICMOPJB = DFPJBGBJDEE;
		LPHKDODGNGA = LKPKEOCIFAI.GPDLOFGGDLB.GetDataById(DFPJBGBJDEE);
		DCLHIBHKHKB.text = LPHKDODGNGA.KKOEHKINBAI.EFBNCCHMFCE;
		if (IINKDKDFMHK.ContainsKey(GBFBICMOPJB))
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.LKBEIJALECG(IINKDKDFMHK.get_Item(GBFBICMOPJB));
		}
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = HHJADDMPJLL;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(LPHKDODGNGA.IDHNKHMOEHN))
		{
			KNLOEPNJDIK.SetBool("UnLock", value: false);
		}
		else
		{
			KNLOEPNJDIK.SetBool("UnLock", value: true);
		}
	}

	public HCBIIIMOBAB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void NCNJAKPJELF()
	{
		if (GBFBICMOPJB == 5)
		{
			int num = Singleton<ELCLECKEIGP>.Instance.CFMAALMNJFH();
			bool flag = (num & 2) > 0;
			bool flag2 = (num & 4) > 0;
			NNHNGEOAEHF.gameObject.JMHGAPHAOEO(flag | flag2);
			MJKKGFGJOCD.gameObject.JMHGAPHAOEO(flag);
			GAHKCHLJDOJ.gameObject.JMHGAPHAOEO(flag2);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		KPCKEDONDFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Resource");
		ADJPNNADOCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stamina");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		IACGPIFINCP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar1");
		FDBBOPGJFGJ = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBar");
		FEJEJAOOFPN = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBar1");
		NNHNGEOAEHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEvent");
		MJKKGFGJOCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Event1");
		GAHKCHLJDOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Event2");
	}

	public void ACOPPHBBEJO(float EGFNLOJKJML, float KIGFCKJIJIA)
	{
		JHDCMNKNMNF.KJKHOEOBEPE(EGFNLOJKJML >= 0f || KIGFCKJIJIA >= 0f);
		KPCKEDONDFO.KJKHOEOBEPE(EGFNLOJKJML >= 0f);
		ADJPNNADOCP.KJKHOEOBEPE(KIGFCKJIJIA >= 0f);
		DFPALKFMADL.fillAmount = EGFNLOJKJML;
		DFPALKFMADL.color = ((Math.Abs(EGFNLOJKJML - 1f) < 1E-07f) ? FDBBOPGJFGJ.ImageColor.get_Item(1) : FDBBOPGJFGJ.ImageColor.get_Item(0));
		IACGPIFINCP.fillAmount = KIGFCKJIJIA;
		IACGPIFINCP.color = ((Math.Abs(KIGFCKJIJIA - 1f) < 1E-07f) ? FEJEJAOOFPN.ImageColor.get_Item(1) : FEJEJAOOFPN.ImageColor.get_Item(0));
	}

	private void HHJADDMPJLL(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(LPHKDODGNGA.IDHNKHMOEHN))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN((PIMBOIHDNAI)LPHKDODGNGA.AKJFLNJEBCF);
			if (!(text == ""))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return;
		}
		switch (LPHKDODGNGA.IHCHOJFOAAJ)
		{
		case 1u:
			Singleton<CBKFICBBIIB>.Instance.LCNCFPIEJHL();
			break;
		case 2u:
			Singleton<MAIACLPCDLN>.Instance.HOEPCLKPICE((int no) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					if ((int)/*Error near IL_0017: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0019: Stack underflow*/ == /*Error near IL_0019: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((sbyte[])/*Error near IL_001b: Stack underflow*/)[/*Error near IL_001b: Stack underflow*/] = (sbyte)/*Error near IL_0019: ldarg 2 (out-of-bounds)*/;
					if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_001d: stloc 19 (out-of-bounds)*/;
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
			break;
		case 3u:
			Singleton<JAFOLEPKFME>.Instance.GGEGOOGOIFA((int no) =>
			{
				if (no == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowPanel);
				}
			});
			break;
		case 4u:
			Singleton<JAFOLEPKFME>.Instance.GGEGOOGOIFA((int no) =>
			{
				if (no == -1000001)
				{
					Singleton<OCOKBDONLOK>.Instance.OEMIEOCKPLK((int num) =>
					{
						if (num == -1000001)
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeShowPanel);
						}
					});
				}
			});
			break;
		case 5u:
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
			break;
		}
	}

	public void LIECKMJFODD(bool GIPKNPHAONB)
	{
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(GIPKNPHAONB);
	}

	public void OKDGDDLGOAH(bool MDGMOALONOI)
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
