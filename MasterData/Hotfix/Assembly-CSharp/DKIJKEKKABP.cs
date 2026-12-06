using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKIJKEKKABP : AKKFPAFPIJA
{
	private ScrollListChild FIADCHLCLKP;

	private Text AJDJMANMECO;

	private RectTransform LLCJDEOPGAP;

	private Text FCJGBLAINCN;

	private Color NNILHFOOILB;

	private Color CAEEDEDNBCM;

	public unsafe DKIJKEKKABP()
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

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		if (JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Gun", out var LFMBGFBHEBI))
		{
			LFMBGFBHEBI.DEEGNNPPAOH<ScrollListChild>("mChild_Gun", out FIADCHLCLKP);
			LFMBGFBHEBI.DEEGNNPPAOH<Text>("mText_GunInfo", out AJDJMANMECO);
			LFMBGFBHEBI.DEEGNNPPAOH<RectTransform>("mKey_Gun", out LLCJDEOPGAP);
			FCJGBLAINCN = MHCKECCEIAH.HHLHDJKKDAG(LLCJDEOPGAP);
		}
		float a = AJDJMANMECO.color.a;
		NNILHFOOILB = DNGPEKOHODC.LPKFLHDINCD(a);
		CAEEDEDNBCM = BJELBPNBMGF.JPDCCPKBBJJ("EFEFEF", a);
	}

	public void HEJLGBHDDDD(string CBJNHMPKKCN)
	{
		AJDJMANMECO.text = CBJNHMPKKCN;
	}

	public void IEIGPKOKJHI(bool IDJOLHPECMD)
	{
		LLCJDEOPGAP.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void OHDMAJGCOJG(KeyCode CLPIBAHMDDP)
	{
		FCJGBLAINCN.KOBKKHFICPO(CLPIBAHMDDP);
	}

	public ODLMPJEGDJJ BEMGCFCOPNN()
	{
		return new ODLMPJEGDJJ(FIADCHLCLKP.JBJILGPFMHJ());
	}

	public void PGMHPAGCLML(bool GPELKOHMLCG)
	{
		Color color = (GPELKOHMLCG ? NNILHFOOILB : CAEEDEDNBCM);
		AJDJMANMECO.color = color;
	}
}
