using UnityEngine.UI;
using XLua.LuaUiBind;

public class CAMKCMEPGBJ : AKKFPAFPIJA
{
	private ScrollListChild FDJLMDPABHK;

	public GFButton NOLGKFBCGEI;

	public GFButton FLKOPJMHCJJ;

	public GFButton EIFJHMICJMP;

	private Image FDDLDACIDGD;

	private Text ALECGJNLLNK;

	private Image IKLAPENDAKE;

	private Text CACFOENHGOB;

	public FJBKPGJHANE FLFJNKKPLDJ()
	{
		return new FJBKPGJHANE(FDJLMDPABHK.JBJILGPFMHJ());
	}

	private static void MBKJMCHIMMD(Image HOLIGFLIEDK, Text CCFNJIAIHMB, uint KOKKEMABOMA, int INBEPFFJIJG)
	{
		bool flag = KOKKEMABOMA != 0;
		HOLIGFLIEDK.KJKHOEOBEPE(flag);
		CCFNJIAIHMB.KJKHOEOBEPE(flag);
		if (flag)
		{
			HOLIGFLIEDK.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(KOKKEMABOMA));
			CCFNJIAIHMB.text = INBEPFFJIJG.ToString();
		}
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_RadialMenu", out FDJLMDPABHK);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_UseItem", out NOLGKFBCGEI);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_UseItem2", out FLKOPJMHCJJ);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Reload", out EIFJHMICJMP);
		KMEADOJHMCE(NOLGKFBCGEI, out FDDLDACIDGD, out ALECGJNLLNK);
		KMEADOJHMCE(FLKOPJMHCJJ, out IKLAPENDAKE, out CACFOENHGOB);
	}

	private static void KMEADOJHMCE(GFButton IGFOELMFLOP, out Image HOLIGFLIEDK, out Text CCFNJIAIHMB)
	{
		LuaBindingNew component = IGFOELMFLOP.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Image>("mImg_Item", out HOLIGFLIEDK);
		component.DEEGNNPPAOH<Text>("mText_Num", out CCFNJIAIHMB);
	}

	public void MBKJMCHIMMD(int ALJDBNHNNIB, uint KOKKEMABOMA, int INBEPFFJIJG)
	{
		switch (ALJDBNHNNIB)
		{
		case 0:
			MBKJMCHIMMD(FDDLDACIDGD, ALECGJNLLNK, KOKKEMABOMA, INBEPFFJIJG);
			break;
		case 1:
			MBKJMCHIMMD(IKLAPENDAKE, CACFOENHGOB, KOKKEMABOMA, INBEPFFJIJG);
			break;
		}
	}

	public unsafe CAMKCMEPGBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
