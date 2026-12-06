using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KMKBDEOCMGL<T> : global::ILIPKMFINDP<T> where T : Enum
{
	private RectTransform IIHMKDNGOAA;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private Text NGKBJFMIKIF;

	private RectTransform NGAHDLCHJLE;

	private RectTransform NLKNKCGKHNO;

	private Animator EOBHELMIIEL;

	protected override void IBFLLHDMMKE()
	{
	}

	public KMKBDEOCMGL(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
		HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		NGKBJFMIKIF = componentInChildren.GMBACJEEACH<Text>("mText_RandomNum");
		NGAHDLCHJLE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Locked");
		NLKNKCGKHNO = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Parent");
		EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void FEHDHJECLIB(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		IIHMKDNGOAA.KJKHOEOBEPE(ECACABAAFDJ);
	}
}
