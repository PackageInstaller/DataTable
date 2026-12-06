using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOMNNIPMFEB
{
	private int GBFDGLCHEBG;

	private Action<int> NJGONCHEOBL;

	private List<MJHJCPICCOD> HKHDFAGOPLN = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text ALECGJNLLNK;

	private Image DFPALKFMADL;

	private ScrollListChild ECGBDKGILCI;

	private Button GHINPAFHJAJ;

	private RectTransform GMJGMENDLDL;

	private RectTransform LCJAPMKPHPL;

	public GOMNNIPMFEB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(GHINPAFHJAJ).onClick = JFNODGJEAMI;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		ECGBDKGILCI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Item");
		GHINPAFHJAJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReward");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		LCJAPMKPHPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotAchieved");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IKFDAONOKLM, Action<int> DECKPCJENLC, uint PDFAFCMDPPF)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		NJGONCHEOBL = DECKPCJENLC;
		INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(IKFDAONOKLM);
		MDPHBEDHNFI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		uint num = Singleton<DJPFBGFCPHG>.Instance.POLLIOIBDEG(PDFAFCMDPPF);
		uint num2 = Math.Min(num, dataById.PLBJLNMMDCI);
		ALECGJNLLNK.text = $"{num2}/{dataById.PLBJLNMMDCI}";
		DFPALKFMADL.fillAmount = (float)num * 1f / (float)dataById.PLBJLNMMDCI;
		bool flag = Singleton<DJPFBGFCPHG>.Instance.FIDLLFLDOLM(PDFAFCMDPPF)?.Contains(dataById.JJDBINEHHEK) ?? false;
		GMJGMENDLDL.KJKHOEOBEPE(flag);
		GHINPAFHJAJ.KJKHOEOBEPE(!flag && num >= dataById.PLBJLNMMDCI);
		LCJAPMKPHPL.KJKHOEOBEPE(!flag && num < dataById.PLBJLNMMDCI);
		for (int i = 0; i < HKHDFAGOPLN.Count; i++)
		{
			HKHDFAGOPLN.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		for (int j = 0; j < dataById.LIPOMOGFIOP.OMLJOLDNBOE.Count; j++)
		{
			if (j >= HKHDFAGOPLN.Count)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(ECGBDKGILCI.GHHMGPGKEBD());
				HKHDFAGOPLN.Add(item);
			}
			HKHDFAGOPLN.get_Item(j).OEFDOBHINHI(dataById.LIPOMOGFIOP.OMLJOLDNBOE[j], (int)dataById.LIPOMOGFIOP.DNKINNAGKKE[j], 0L);
			HKHDFAGOPLN.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: true);
			HKHDFAGOPLN.get_Item(j).FJMNGEOGJKF(flag);
		}
	}

	private void JFNODGJEAMI(GameObject PJIBLJBPEAO)
	{
		NJGONCHEOBL?.Invoke(GBFDGLCHEBG);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
