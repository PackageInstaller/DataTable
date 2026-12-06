using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONPDBPDADDJ
{
	public enum AAIDJFALLLI
	{
		Lock,
		Unlock,
		ReceivedReward
	}

	private uint JJDBINEHHEK;

	private List<MJHJCPICCOD> FJCKKPPFOEF = new List<MJHJCPICCOD>();

	private Action<uint> MJOIPNPBIKH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private ScrollListChild LBFCLLPICCC;

	private RectTransform GNMDEMAPHGN;

	private RectTransform DLKGNKNFGEA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		LBFCLLPICCC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Reward");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
	}

	public ONPDBPDADDJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LPPAJJGAGKC(AAIDJFALLLI DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case AAIDJFALLLI.Lock:
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNMDEMAPHGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case AAIDJFALLLI.Unlock:
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			GNMDEMAPHGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case AAIDJFALLLI.ReceivedReward:
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			GNMDEMAPHGN.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void IHFNCJFDNOJ(GameObject ILBHDFODPJI)
	{
		MJOIPNPBIKH?.Invoke(JJDBINEHHEK);
	}

	public void GBMPDFHFBCG(Action<uint> JJKNCOLEFOO)
	{
		MJOIPNPBIKH = JJKNCOLEFOO;
	}

	public void PKBKGFGNFBL(CBEBKBDMHEK DMLAAAJAFLL)
	{
		JJDBINEHHEK = DMLAAAJAFLL.BJHIGAPDGBP;
		JDHONFBEKIM.text = OKIDDACBIPG.LPLOLEKPNGK(JJDBINEHHEK);
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>();
		for (int i = 0; i < DMLAAAJAFLL.FEHPNFMGNLD.OMLJOLDNBOE.Count; i++)
		{
			list.Add(new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)DMLAAAJAFLL.FEHPNFMGNLD.OMLJOLDNBOE[i],
				INBEPFFJIJG = (int)DMLAAAJAFLL.FEHPNFMGNLD.DNKINNAGKKE[i]
			});
		}
		for (int j = 0; j < list.Count; j++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (j < FJCKKPPFOEF.Count)
			{
				mJHJCPICCOD = FJCKKPPFOEF.get_Item(j);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(LBFCLLPICCC.JBJILGPFMHJ());
				FJCKKPPFOEF.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			mJHJCPICCOD.OEFDOBHINHI((uint)list.get_Item(j).IMJMMNPMIEH, list.get_Item(j).INBEPFFJIJG, 0L);
		}
		for (int k = list.Count; k < FJCKKPPFOEF.Count; k++)
		{
			FJCKKPPFOEF.get_Item(k).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
