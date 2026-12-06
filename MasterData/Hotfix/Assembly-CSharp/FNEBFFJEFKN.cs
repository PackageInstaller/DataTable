using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNEBFFJEFKN : LAFHHMMEIFI
{
	private static readonly int AEKKIFDNCHB = Animator.StringToHash("Locked");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LALKKEHDAJD;

	private UICountdown IEDAMBOBOGE;

	private TextFit EANMNJCIKNF;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Animator KNLOEPNJDIK;

	private Text ALECGJNLLNK;

	private Image GCLAMIDCKEG;

	private GFButton LHPNPAALGIK;

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JMIMJLGFKGJ();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JMIMJLGFKGJ()
	{
		HCCCMKBBEIF.gameObject.SetActive(Singleton<LPLPFHDNJHM>.Instance.FIHBBJAHPIM(FNGJOOCFPDL) != 0);
		IBGJMHOLCHI dataById = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(FNGJOOCFPDL);
		if (dataById != null)
		{
			ALECGJNLLNK.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L).ToString();
		}
	}

	public FNEBFFJEFKN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		JMIMJLGFKGJ();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LALKKEHDAJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextAcName");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Info");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LHPNPAALGIK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpIcon");
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		JPMAEMHFPPK jPMAEMHFPPK = new JPMAEMHFPPK
		{
			HADLJHNHFNC = FNGJOOCFPDL,
			ONICPOLHFEP = DFENLGALDEA
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRubyStorePanel, jPMAEMHFPPK);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		LALKKEHDAJD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		IEDAMBOBOGE.GMBABDPHHIL(dataById.ONICPOLHFEP);
		KNLOEPNJDIK.SetBool(AEKKIFDNCHB, value: true);
		IBGJMHOLCHI dataById2 = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(FNGJOOCFPDL);
		if (dataById2 != null)
		{
			APCFNMEIDEM.KCDPEBICDPI((int)dataById2.CICBJAGANKJ, GCLAMIDCKEG);
		}
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = NFAMDIMLLCC;
		Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(LHPNPAALGIK.gameObject, dataById2.CICBJAGANKJ);
	}
}
