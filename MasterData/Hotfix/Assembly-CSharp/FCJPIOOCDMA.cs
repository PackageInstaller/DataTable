using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCJPIOOCDMA
{
	private List<LFLIFMFLAFL> AMFFGHPLMIB;

	private Action<uint> IBIKLPBBCEJ;

	private uint BGFFMIMABCB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KAJIADBBMCL;

	private Button OMFMGBIJFIM;

	private Animator GKLHOGEIMKG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (IDJOLHPECMD && AMFFGHPLMIB == null)
		{
			AMFFGHPLMIB = new List<LFLIFMFLAFL>(6);
			for (int i = 0; i < 6; i++)
			{
				Transform iIHMKDNGOAA = UnityEngine.Object.Instantiate(KAJIADBBMCL.childItem, KAJIADBBMCL.transform);
				AMFFGHPLMIB.Add(new LFLIFMFLAFL(iIHMKDNGOAA, (uint)(i + 1), IBIKLPBBCEJ));
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
		GKLHOGEIMKG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Close");
	}

	public void KFEHMMKEJLO(Action<uint> FAPMMFAGJFE)
	{
		IBIKLPBBCEJ = FAPMMFAGJFE;
	}

	public void JPBELFLMLHE()
	{
		GKLHOGEIMKG.ResetTrigger("FadeIn");
		GKLHOGEIMKG.SetTrigger("FadeOut");
	}

	public void MHEEICBDOEE()
	{
		foreach (LFLIFMFLAFL item in AMFFGHPLMIB)
		{
			item.MHEEICBDOEE();
		}
		IBIKLPBBCEJ = null;
	}

	public FCJPIOOCDMA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OMFMGBIJFIM.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnControlDiceHide, null, null);
		});
	}

	public void HMBIJPOJCFA()
	{
		GKLHOGEIMKG.ResetTrigger("FadeOut");
		GKLHOGEIMKG.SetTrigger("FadeIn");
	}
}
