using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGPGCLFOFPJ
{
	private uint HNPMAKOFEGO;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Motorcycle;

	private List<MJHJCPICCOD> FJCKKPPFOEF = new List<MJHJCPICCOD>();

	private Action BDNLHIEKJLH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private Text PDBODOOLDOD;

	private GFButton NMLEDDFACCG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnReceive");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void MHEEICBDOEE()
	{
	}

	public HGPGCLFOFPJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = OJCCDAKGFGH;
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
		FAALMOIFKAC.PNIJEOPHBEE();
		EEOGNMEANHK dataById = LKPKEOCIFAI.OFJBAELPLDF.GetDataById(DLAPGBMEGJK);
		if (dataById == null)
		{
			return;
		}
		EGGFMCMCMOK.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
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
					MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ());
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
}
