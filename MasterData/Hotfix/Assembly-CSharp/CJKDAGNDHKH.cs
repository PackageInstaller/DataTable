using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJKDAGNDHKH
{
	private Action LCFOKDFLPPJ;

	private GameObject IGLMCEFDDDB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private ScrollListChild PKEPNPFENMG;

	public void MHEEICBDOEE()
	{
		if (IGLMCEFDDDB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IGLMCEFDDDB);
			IGLMCEFDDDB = null;
		}
	}

	public void LPJEEHFHDKG()
	{
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "Main/Activity/Activity_GuildWar/Root");
	}

	public void OGGCIBGBFGL(string FGEANDDHBBM)
	{
		DCLHIBHKHKB.text = FGEANDDHBBM;
	}

	public CJKDAGNDHKH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CEPPPPGCPDB();
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
	}

	public void DHDDIAKBKOB(int BLBAOLKJKLI)
	{
		KNLOEPNJDIK?.Play((BLBAOLKJKLI == 1) ? "FadeOut" : "FadeIn");
	}

	private void HINMNOLNBDG()
	{
		if (IGLMCEFDDDB != null)
		{
			return;
		}
		uint num = Singleton<DJPFBGFCPHG>.Instance.OFJPHPJPFCF();
		IGLMCEFDDDB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD($"Assets/_UI/CommandCenter/GuildWar/CommandCenterGuildWarItem_{num}.prefab");
		if (IGLMCEFDDDB != null)
		{
			IGLMCEFDDDB.transform.SetParent(PKEPNPFENMG.transform);
			RectTransform rectTransform = IGLMCEFDDDB.transform as RectTransform;
			IGLMCEFDDDB.transform.localPosition = Vector3.zero;
			IGLMCEFDDDB.transform.localRotation = Quaternion.identity;
			IGLMCEFDDDB.transform.localScale = Vector3.one;
			if (rectTransform != null)
			{
				rectTransform.anchorMin = new Vector2(0f, 0f);
				rectTransform.anchorMax = new Vector2(1f, 1f);
				rectTransform.offsetMin = new Vector2(0f, 0f);
				rectTransform.offsetMax = new Vector2(1f, 1f);
			}
		}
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
}
