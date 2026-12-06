using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHMOGDEBBFI
{
	private Action<uint> LCFOKDFLPPJ;

	public uint NAJIIMOICOE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private Animator KNLOEPNJDIK;

	private Text GAPBBEOBNKF;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HKBGGDMJFKF;

	private RectTransform MKLLFHOCHEB;

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		LCFOKDFLPPJ?.Invoke(NAJIIMOICOE);
	}

	public void HIBKCJLJIOC(bool IDJOLHPECMD)
	{
		MKLLFHOCHEB.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public KHMOGDEBBFI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LCFOKDFLPPJ?.Invoke(NAJIIMOICOE);
		};
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint NAJIIMOICOE, int DCNCKLOKFJM, bool KNFEIEGADEF, Action<uint> JJKNCOLEFOO)
	{
		this.NAJIIMOICOE = NAJIIMOICOE;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(2026002, NAJIIMOICOE);
		KNLOEPNJDIK.SetInteger("Switch", DCNCKLOKFJM);
		HDNOCBKKKCH.KJKHOEOBEPE(KNFEIEGADEF);
		HKBGGDMJFKF.KJKHOEOBEPE(NAJIIMOICOE == Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP);
	}

	public void NKKEJDKGIKJ(bool AEGBDPPNNHC)
	{
		HBIKALEDCHO.interactable = !AEGBDPPNNHC;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
