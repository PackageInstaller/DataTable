using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAJOOAELIGJ : DBOOHNKJMPC
{
	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public Animator BOEHHJNMLAE;

	public Image JLAOPHIJGLJ;

	public ScrollListChild HBBDFHFLGKA;

	public Image GEJDEBKKECA;

	public Text DCLHIBHKHKB;

	public Text BALPIFAECBK;

	public override void BECGLGNGOJH()
	{
		IIOABMACGMK = GLBFMEOGCKC;
		EBPOFLJGDIC = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		BOEHHJNMLAE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HBBDFHFLGKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Vow");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public NAJOOAELIGJ(GameObject MLJDJMHELDN)
		: base(MLJDJMHELDN)
	{
	}
}
