using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMPNNFFANLC : LAFHHMMEIFI
{
	private List<HPFELHCIGEN> JEHDDLLNDOP = new List<HPFELHCIGEN>();

	private AJKNCHEJGEA BDDPNCGIGON;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private Component JANNAICKDJP;

	private Image GBPKIOJKBPO;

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
				HPFELHCIGEN item = new HPFELHCIGEN(MLFEFOEBGHP.GHHMGPGKEBD());
				JEHDDLLNDOP.Add(item);
			}
			HPFELHCIGEN hPFELHCIGEN = JEHDDLLNDOP.get_Item(i);
			hPFELHCIGEN.PKBKGFGNFBL(FNGJOOCFPDL, dataById, INGDNGOJBEE, APEJLAGPNBJ);
			hPFELHCIGEN.ELGBDMANPHM(KDPEEOEGMLB);
		}
		JEHDDLLNDOP.Sort((HPFELHCIGEN a, HPFELHCIGEN b) => a.MHKCMOAAGHP().CompareTo(b.MHKCMOAAGHP()));
		for (int num2 = 0; num2 < JEHDDLLNDOP.Count; num2++)
		{
			JEHDDLLNDOP.get_Item(num2).IGPGPFPFPKL()?.SetAsLastSibling();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void CBNHIAGIGNK()
	{
		if (BDDPNCGIGON != null)
		{
			BDDPNCGIGON.OFCHJEBIIKP();
			BDDPNCGIGON = null;
		}
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void LIDGPDFIAII(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, BBAHFHJFANH);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public PMPNNFFANLC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		if (BDDPNCGIGON != null)
		{
			BDDPNCGIGON.OFCHJEBIIKP();
			BDDPNCGIGON = null;
		}
		BDDPNCGIGON = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object BPHHALPPCME) =>
		{
			BBAHFHJFANH();
		});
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

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void DKOECEMCMDE(object BPHHALPPCME)
	{
		BBAHFHJFANH();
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
}
