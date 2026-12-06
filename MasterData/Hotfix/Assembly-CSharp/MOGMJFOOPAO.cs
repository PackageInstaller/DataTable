using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MOGMJFOOPAO
{
	private Text JEFNCPAIKOK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton LKOCLLANNLM;

	private ScrollListChild IKLOPAMNBPF;

	private Image GEIMLLHGDCC;

	private Image JBOALMDMKFM;

	public void KMBGFDBIFNH(ButtonEventTriggerListener.KLCLKGNOJHB JCHIPHEOOJO)
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(LKOCLLANNLM);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, JCHIPHEOOJO);
	}

	public void KPGDDECJGOJ(Sprite HJANMMINPGN)
	{
		GEIMLLHGDCC.sprite = HJANMMINPGN;
	}

	public void GLNEKDDNEHC(string MFEDIPDEJIO)
	{
		JEFNCPAIKOK.text = MFEDIPDEJIO;
	}

	public void FLLLJNALEPL(string BDCDGEHFBAO)
	{
		ALECGJNLLNK.text = BDCDGEHFBAO;
	}

	public void KEKADFLNGOO(Color DEMILDDLMBN)
	{
		JBOALMDMKFM.color = DEMILDDLMBN;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MOGMJFOOPAO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JEFNCPAIKOK = IKLOPAMNBPF.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LKOCLLANNLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RogueSettlementChrItem");
		IKLOPAMNBPF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStage");
		GEIMLLHGDCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Char");
		JBOALMDMKFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Line");
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void COPPOHOEKHK(ButtonEventTriggerListener.KLCLKGNOJHB JCHIPHEOOJO)
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(LKOCLLANNLM);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Remove(buttonEventTriggerListener.onClick, JCHIPHEOOJO);
	}

	public void MHEEICBDOEE()
	{
		IKLOPAMNBPF.PNIJEOPHBEE();
	}
}
