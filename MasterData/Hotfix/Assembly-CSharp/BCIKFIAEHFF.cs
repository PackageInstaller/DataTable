using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BCIKFIAEHFF
{
	private uint FEEJPBCIBEL;

	private bool GJBFALGEICP;

	private Action<uint> LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton AKIEJHMGMNG;

	private Text DCLHIBHKHKB;

	private Animator JLCHHEBJILJ;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	private RectTransform OKDDFIBONLK;

	private MGJFKCGNEBJ BLFOEJILJML => LKPKEOCIFAI.NONLAAPKMGM.GetDataById(FEEJPBCIBEL);

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AKIEJHMGMNG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DormArchivesCenterTabItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLCHHEBJILJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DormArchivesCenterTabItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke(FEEJPBCIBEL);
	}

	public void PKBKGFGNFBL(uint EEIHBPMCIGP, Action<uint> JJKNCOLEFOO)
	{
		FEEJPBCIBEL = EEIHBPMCIGP;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		DCLHIBHKHKB.IADCEMBKBHK(BLFOEJILJML.LOFOELMBDBM.EFBNCCHMFCE);
		JMIMJLGFKGJ();
	}

	public void MKHOMKGKKHK(bool JMIBAFKJDJF)
	{
		GJBFALGEICP = JMIBAFKJDJF;
		HDNOCBKKKCH.KJKHOEOBEPE(GJBFALGEICP);
	}

	public BCIKFIAEHFF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MKHOMKGKKHK(JMIBAFKJDJF: false);
		ButtonEventTriggerListener.GMBACJEEACH(AKIEJHMGMNG).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke(FEEJPBCIBEL);
		};
	}

	public bool HIIEBPJCGFN()
	{
		return GJBFALGEICP;
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void JMIMJLGFKGJ()
	{
		MKHOMKGKKHK(Singleton<DJPFBGFCPHG>.Instance.POPHFOBBINK(FEEJPBCIBEL));
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		AKIEJHMGMNG.interactable = !JGOFOKFGDKI;
	}
}
