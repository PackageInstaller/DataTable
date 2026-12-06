using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOOGGDLHBHF
{
	private Action LCFOKDFLPPJ;

	private Transform PMPBDDFOKEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private ScrollListChild PKEPNPFENMG;

	private RectTransform HOAHMJLPDMD;

	private RectTransform EAAPMIDDMPC;

	private void CEPPPPGCPDB()
	{
		HINMNOLNBDG();
		LPJEEHFHDKG();
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				LCFOKDFLPPJ?.Invoke();
			}
		};
	}

	public void DHDDIAKBKOB(int BLBAOLKJKLI)
	{
		KNLOEPNJDIK?.Play((BLBAOLKJKLI == 1) ? "FadeOut" : "FadeIn");
	}

	[CompilerGenerated]
	private void PFFNDNBICBK(GameObject BPHHALPPCME)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			LCFOKDFLPPJ?.Invoke();
		}
	}

	public void MHEEICBDOEE()
	{
		if ((bool)PMPBDDFOKEE)
		{
			UnityEngine.Object.Destroy(PMPBDDFOKEE.gameObject);
		}
	}

	public void LPJEEHFHDKG()
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "Main/Activity/EndlessTower");
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		HOAHMJLPDMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextChallenge");
		EAAPMIDDMPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextSettlemrnt");
	}

	public void CDCNNFAABNH()
	{
		uint num = Singleton<EFEPLNMFCBB>.Instance.KENOIEPMJFP();
		if (num == 0)
		{
			HOAHMJLPDMD.KJKHOEOBEPE(JLDANEKNAAH: false);
			EAAPMIDDMPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			bool flag = Singleton<EFEPLNMFCBB>.Instance.ONEJMEOFALM(num);
			HOAHMJLPDMD.KJKHOEOBEPE(flag);
			EAAPMIDDMPC.KJKHOEOBEPE(!flag);
		}
	}

	private void HINMNOLNBDG()
	{
		PMPBDDFOKEE = PKEPNPFENMG.GHHMGPGKEBD();
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		DCLHIBHKHKB.text = FGEANDDHBBM;
	}

	public NOOGGDLHBHF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CEPPPPGCPDB();
	}
}
