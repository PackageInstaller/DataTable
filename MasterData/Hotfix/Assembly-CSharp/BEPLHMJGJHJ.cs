using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEPLHMJGJHJ
{
	private LuaBindingNew FOJAPKNNALL;

	private Animator KCLMMBOGOJC;

	private Animator EKAECFJCGIB;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Text GELHFCNDIFB;

	public BEPLHMJGJHJ()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GCOIBHGFMOC()
	{
	}

	public void AKDEGHJPFDD(bool MKHDLMMIPJG)
	{
		KCLMMBOGOJC?.SetBool("Bool", MKHDLMMIPJG);
	}

	public void GDCNKNLNPAN(LuaBindingNew FOJAPKNNALL)
	{
		FOJAPKNNALL.DEEGNNPPAOH<Animator>("mAni_Boss", out KCLMMBOGOJC, GFNKLLBLKLK: false);
		FOJAPKNNALL.DEEGNNPPAOH<Animator>("mAni_Chest", out EKAECFJCGIB, GFNKLLBLKLK: false);
		FOJAPKNNALL.DEEGNNPPAOH<Text>("mText_Num1", out PGNJGOFEKHH, GFNKLLBLKLK: false);
		FOJAPKNNALL.DEEGNNPPAOH<Text>("mText_Num2", out CACFOENHGOB, GFNKLLBLKLK: false);
		FOJAPKNNALL.DEEGNNPPAOH<Text>("mText_Num3", out GELHFCNDIFB, GFNKLLBLKLK: false);
	}

	public void GKIGIDGGCCB(bool MKHDLMMIPJG)
	{
		EKAECFJCGIB?.SetBool("Bool", MKHDLMMIPJG);
	}

	public void EBKAFAJCEOA(string NDOBIAFECEO, string MCIBPOANICH, string NCMJPFBLOLB)
	{
		PGNJGOFEKHH.text = NDOBIAFECEO;
		CACFOENHGOB.text = MCIBPOANICH;
		GELHFCNDIFB.text = NCMJPFBLOLB;
	}
}
