using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CMMDNJOFAMB
{
	private uint HNPMAKOFEGO;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.TpsShoot;

	private List<MJHJCPICCOD> FJCKKPPFOEF = new List<MJHJCPICCOD>();

	private Action BDNLHIEKJLH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Button NMLEDDFACCG;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void DNKGBECKNJC(int JENJHNLHGFO)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (!(IIOABMACGMK == null))
			{
				PKBKGFGNFBL(HNPMAKOFEGO, BDNLHIEKJLH);
				BDNLHIEKJLH?.Invoke();
			}
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	public void PKBKGFGNFBL(uint DLAPGBMEGJK, Action LPPDFJOECHM)
	{
		HNPMAKOFEGO = DLAPGBMEGJK;
		BDNLHIEKJLH = LPPDFJOECHM;
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(EGMLJPAGJED, HNPMAKOFEGO);
		BPANIINPJPH.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		NMLEDDFACCG.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		KOAOKFEEHHA.PNIJEOPHBEE();
		FBDDIKKDPOG dataById = LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(DLAPGBMEGJK);
		if (dataById == null)
		{
			return;
		}
		JLANDIPLNBF.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
		string text = dataById.MJBEIBBKNIN;
		if (text.EndsWith(";"))
		{
			text = text.Remove(text.Length - 1);
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length >= 2)
			{
				uint.TryParse(array2[0], out var result);
				int.TryParse(array2[1], out var result2);
				if (result != 0)
				{
					MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.JBJILGPFMHJ());
					mJHJCPICCOD.OEFDOBHINHI(result, result2, 0L);
					mJHJCPICCOD.OEHACFHOMIH(pNJFNFMIEAA == PNJFNFMIEAA.Received);
				}
			}
		}
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(EGMLJPAGJED, HNPMAKOFEGO, (int JENJHNLHGFO) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				if (!(IIOABMACGMK == null))
				{
					PKBKGFGNFBL(HNPMAKOFEGO, BDNLHIEKJLH);
					BDNLHIEKJLH?.Invoke();
				}
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	[CompilerGenerated]
	private void LICGEOIFKAA()
	{
		if (!(IIOABMACGMK == null))
		{
			PKBKGFGNFBL(HNPMAKOFEGO, BDNLHIEKJLH);
			BDNLHIEKJLH?.Invoke();
		}
	}

	public CMMDNJOFAMB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = OJCCDAKGFGH;
	}
}
