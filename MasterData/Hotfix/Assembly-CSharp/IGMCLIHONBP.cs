using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGMCLIHONBP : LAFHHMMEIFI
{
	private List<PKNECNKJECC> JEHDDLLNDOP = new List<PKNECNKJECC>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private Component JANNAICKDJP;

	private Image GBPKIOJKBPO;

	public IGMCLIHONBP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void KDPEEOEGMLB()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<MLNAEGGEIGI>.Instance.KACEHGJNFHL(FNGJOOCFPDL, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BBAHFHJFANH);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void KPFCKIMNNHE(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BBAHFHJFANH);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void BBAHFHJFANH()
	{
		if (IIOABMACGMK == null)
		{
			return;
		}
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(FNGJOOCFPDL, out var INGDNGOJBEE, out var APEJLAGPNBJ);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DGLNCNNFAGD.GetDataById(FNGJOOCFPDL).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			IDHAOOPBNPL dataById = LKPKEOCIFAI.OBKMHBMKKKP.GetDataById(num);
			if (i >= JEHDDLLNDOP.Count)
			{
				PKNECNKJECC item = new PKNECNKJECC(MLFEFOEBGHP.GHHMGPGKEBD());
				JEHDDLLNDOP.Add(item);
			}
			PKNECNKJECC pKNECNKJECC = JEHDDLLNDOP.get_Item(i);
			pKNECNKJECC.PKBKGFGNFBL(FNGJOOCFPDL, dataById, INGDNGOJBEE, APEJLAGPNBJ);
			pKNECNKJECC.ELGBDMANPHM(KDPEEOEGMLB);
		}
		JEHDDLLNDOP.Sort((PKNECNKJECC a, PKNECNKJECC b) => a.MHKCMOAAGHP().CompareTo(b.MHKCMOAAGHP()));
		for (int num2 = 0; num2 < JEHDDLLNDOP.Count; num2++)
		{
			JEHDDLLNDOP.get_Item(num2).IGPGPFPFPKL()?.SetAsLastSibling();
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		BBAHFHJFANH();
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_RewardList");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<Component>("mScroll_Reward");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}
}
