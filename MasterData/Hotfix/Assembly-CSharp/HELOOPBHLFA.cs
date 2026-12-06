using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HELOOPBHLFA : LAFHHMMEIFI
{
	private static readonly string BDEPGMICPMP = "Activity/SignIn/Peri/Img_ActivitySignInItem_Peri_{0}";

	private List<MMBIAJFGGPB> JEHDDLLNDOP = new List<MMBIAJFGGPB>();

	protected string IIIOMDMNBOA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private Component JANNAICKDJP;

	private Image GBPKIOJKBPO;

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

	protected virtual void HHCKIEFMPCL()
	{
		IIIOMDMNBOA = BDEPGMICPMP;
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

	[CompilerGenerated]
	private void AHIPADHJAFN(object BPHHALPPCME)
	{
		BBAHFHJFANH();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void MHEEICBDOEE()
	{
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
				MMBIAJFGGPB mMBIAJFGGPB = new MMBIAJFGGPB(MLFEFOEBGHP.GHHMGPGKEBD());
				mMBIAJFGGPB.GAOIHBNJOGP(IIIOMDMNBOA);
				JEHDDLLNDOP.Add(mMBIAJFGGPB);
			}
			MMBIAJFGGPB mMBIAJFGGPB2 = JEHDDLLNDOP.get_Item(i);
			mMBIAJFGGPB2.PKBKGFGNFBL(FNGJOOCFPDL, dataById, INGDNGOJBEE, APEJLAGPNBJ);
			mMBIAJFGGPB2.ELGBDMANPHM(KDPEEOEGMLB);
		}
		JEHDDLLNDOP.Sort((MMBIAJFGGPB a, MMBIAJFGGPB b) => a.MHKCMOAAGHP().CompareTo(b.MHKCMOAAGHP()));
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
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object BPHHALPPCME) =>
		{
			BBAHFHJFANH();
		});
	}

	public HELOOPBHLFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HHCKIEFMPCL();
	}

	[CompilerGenerated]
	private void LJLFJPKKEME(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BBAHFHJFANH);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
