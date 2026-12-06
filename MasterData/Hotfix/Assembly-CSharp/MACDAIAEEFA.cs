using System;
using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MACDAIAEEFA
{
	private ALMABEBNFEE OMHKNCEOJCI;

	private PNJFNFMIEAA NLEILGAPBPP;

	private List<MJHJCPICCOD> NMADCNHILHG = new List<MJHJCPICCOD>();

	private Action ECAOBGBFAAL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button NMLEDDFACCG;

	private ScrollListChild PDBBBKKLNBD;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private void PCHJACLDKCP()
	{
		MapField<uint, uint> mapField = OMHKNCEOJCI.BAAFFGEDLBK;
		if (mapField == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			uint key = item.Key;
			uint value = item.Value;
			MJHJCPICCOD mJHJCPICCOD = null;
			if (NMADCNHILHG.Count <= num)
			{
				mJHJCPICCOD = new MJHJCPICCOD(PDBBBKKLNBD.transform, OCGOGGDCOFE: true);
				NMADCNHILHG.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = NMADCNHILHG.get_Item(num);
			}
			mJHJCPICCOD.OEFDOBHINHI(key, (int)value, 0L);
			mJHJCPICCOD.FJMNGEOGJKF(NLEILGAPBPP == PNJFNFMIEAA.Received);
		}
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, OMHKNCEOJCI.IHCHOJFOAAJ, KGEBJEPDMPI);
	}

	public void PKBKGFGNFBL(uint HNPMAKOFEGO, Action ECAOBGBFAAL)
	{
		OMHKNCEOJCI = LKPKEOCIFAI.LJOMIMPPEJH.GetDataById(HNPMAKOFEGO);
		this.ECAOBGBFAAL = ECAOBGBFAAL;
		ALECGJNLLNK.text = OMHKNCEOJCI.PKIFLAKFLGJ.EFBNCCHMFCE;
		NLEILGAPBPP = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, HNPMAKOFEGO);
		GMJGMENDLDL.KJKHOEOBEPE(NLEILGAPBPP == PNJFNFMIEAA.Received);
		BPANIINPJPH.KJKHOEOBEPE(NLEILGAPBPP == PNJFNFMIEAA.NotComplete);
		NMLEDDFACCG.KJKHOEOBEPE(NLEILGAPBPP == PNJFNFMIEAA.CanReceive);
		PCHJACLDKCP();
	}

	public MACDAIAEEFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = OJCCDAKGFGH;
	}

	private void KGEBJEPDMPI(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, ECAOBGBFAAL);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			if (NMADCNHILHG.get_Item(i) != null)
			{
				NMADCNHILHG.get_Item(i).MHEEICBDOEE();
			}
		}
		NMADCNHILHG.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		PDBBBKKLNBD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardItem");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}
}
