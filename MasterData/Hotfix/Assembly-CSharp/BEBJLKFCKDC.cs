using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEBJLKFCKDC
{
	private Action<uint> LMCKCJKIKMD;

	private uint HHIGMHJBDFC;

	public Transform IIOABMACGMK;

	protected LuaBindingNew EBPOFLJGDIC;

	protected GFButton JLJLPHODLMM;

	protected Animator ONHPFNJHMBJ;

	protected RectTransform HDNOCBKKKCH;

	protected Text OGMDGHNGGLD;

	public uint BJHIGAPDGBP => HHIGMHJBDFC;

	public void MHEEICBDOEE()
	{
	}

	public void OHCIPMJEGKO(bool KGLHBNLBMMA)
	{
		HDNOCBKKKCH.gameObject.SetActive(KGLHBNLBMMA);
	}

	public void LNNKGPBOHMF(bool KGLHBNLBMMA)
	{
	}

	public virtual void LPGHBBNLIFA(uint DONIJOKCEHD)
	{
		HHIGMHJBDFC = DONIJOKCEHD;
		NIMFIAEKFGM dataById = LKPKEOCIFAI.PCCKOCJNBOJ.GetDataById(HHIGMHJBDFC);
		OGMDGHNGGLD.text = dataById.DPFGPFKGCJO.EFBNCCHMFCE;
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, DIMDDAKHCEB.CJBCGJHDBII(HHIGMHJBDFC));
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLJLPHODLMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrBarrackTopBarItemV3");
		ONHPFNJHMBJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrBarrackTopBarItemV3");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OGMDGHNGGLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuestName");
	}

	public void CPLMKGKHOAA(bool KGLHBNLBMMA)
	{
	}

	public void BIAOPJMJOEO(Action<uint> PJOEPJLIBJB)
	{
		LMCKCJKIKMD = PJOEPJLIBJB;
	}

	public BEBJLKFCKDC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ONHPFNJHMBJ.keepAnimatorControllerStateOnDisable = true;
		MHCKECCEIAH.DCCGIKDBLPO(JLJLPHODLMM).onClick = MMCAMNHHCKN;
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		JLJLPHODLMM.interactable = !GFDABLKFBKG;
	}

	protected virtual void MMCAMNHHCKN(GameObject BPNAMLNEDMJ)
	{
		LMCKCJKIKMD?.Invoke(HHIGMHJBDFC);
	}

	public void LPPAJJGAGKC(int DCNCKLOKFJM)
	{
		ONHPFNJHMBJ.SetInteger("State", DCNCKLOKFJM);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
