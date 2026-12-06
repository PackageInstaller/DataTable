using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDCJDDNAONP
{
	private Text DCLHIBHKHKB;

	private Text DCMBJCNLOPN;

	private Animator IIELBLPBLKC;

	public void GDCNKNLNPAN(LuaBindingNew NMKEGBHPFGC)
	{
		NMKEGBHPFGC.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
		NMKEGBHPFGC.DEEGNNPPAOH<Text>("mText_Desc", out DCMBJCNLOPN);
		NMKEGBHPFGC.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
	}

	public MDCJDDNAONP()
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

	internal void LDFDMMFCLHL(IMGGJKFFJEB OENGKMOEBDK, int JFDBEBMJNEE)
	{
		string[] array = null;
		switch (JFDBEBMJNEE)
		{
		case 0:
			array = OENGKMOEBDK.FKCHMPPMNEH.EFBNCCHMFCE.Split('|');
			break;
		case 1:
			array = OENGKMOEBDK.MEEFOMKPGGO.EFBNCCHMFCE.Split('|');
			break;
		case 2:
			array = OENGKMOEBDK.LCHLIKCCHMD.EFBNCCHMFCE.Split('|');
			break;
		case 3:
			array = OENGKMOEBDK.IEJIDMJLDPD.EFBNCCHMFCE.Split('|');
			break;
		case 4:
			array = OENGKMOEBDK.DIBKOLGIKOM.EFBNCCHMFCE.Split('|');
			break;
		case 5:
			array = OENGKMOEBDK.PPJKMIDBJDN.EFBNCCHMFCE.Split('|');
			break;
		}
		if (array == null || array.Length != 2)
		{
			AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, "Error !");
			AGAKLCLLJEN.MEGBENKDIPG(DCMBJCNLOPN, "Check Config !");
		}
		else
		{
			AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, array[0]);
			AGAKLCLLJEN.MEGBENKDIPG(DCMBJCNLOPN, array[1]);
		}
	}

	public void BELHMFKCNDA(bool IMBDBDFDNLH)
	{
		AGAKLCLLJEN.HOFNHGOGACB(IIELBLPBLKC, "Now", IMBDBDFDNLH);
	}
}
