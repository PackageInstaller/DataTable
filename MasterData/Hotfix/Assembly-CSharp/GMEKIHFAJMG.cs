using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMEKIHFAJMG
{
	public enum DHHOEHKPDGJ
	{
		FadeIn,
		FadeOut,
		NewIn,
		NoneState,
		Done,
		DoneFadeOut,
		DoneFadeIn
	}

	private const string GJMONMBIEML = "Switch";

	public GameObject HKHNLOMKDMN;

	public Animator EOBHELMIIEL;

	public Text IOJBJAMMPDH;

	public UIAniEventReceive IOGDKHGNBCJ;

	public Animator KCLMMBOGOJC;

	public Animator EKAECFJCGIB;

	private DHHOEHKPDGJ AGJGCDIDOIH;

	private DHHOEHKPDGJ EGHBFBFALFE;

	private DHHOEHKPDGJ KGIFEFCNAIA;

	public GMEKIHFAJMG()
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

	public void OOMGLKDAPBM(DHHOEHKPDGJ DCNCKLOKFJM)
	{
		if (EGHBFBFALFE != DCNCKLOKFJM || (!(KCLMMBOGOJC == null) && KCLMMBOGOJC.GetInteger("Switch") != (int)DCNCKLOKFJM))
		{
			EGHBFBFALFE = DCNCKLOKFJM;
			if (KCLMMBOGOJC != null)
			{
				KCLMMBOGOJC.SetInteger("Switch", (int)DCNCKLOKFJM);
			}
		}
	}

	public void KIBJBMIBIIO(DHHOEHKPDGJ DCNCKLOKFJM)
	{
		if (KGIFEFCNAIA != DCNCKLOKFJM || (!(EKAECFJCGIB == null) && EKAECFJCGIB.GetInteger("Switch") != (int)DCNCKLOKFJM))
		{
			KGIFEFCNAIA = DCNCKLOKFJM;
			if (EKAECFJCGIB != null)
			{
				EKAECFJCGIB.SetInteger("Switch", (int)DCNCKLOKFJM);
			}
		}
	}

	public void LPPAJJGAGKC(DHHOEHKPDGJ DCNCKLOKFJM)
	{
		if (AGJGCDIDOIH != DCNCKLOKFJM)
		{
			AGJGCDIDOIH = DCNCKLOKFJM;
			if (EOBHELMIIEL != null)
			{
				EOBHELMIIEL.SetInteger("Switch", (int)DCNCKLOKFJM);
			}
		}
	}

	public void BFELELLJBPF(string FCMKJABEDAA)
	{
		if (IOJBJAMMPDH != null)
		{
			IOJBJAMMPDH.text = FCMKJABEDAA;
		}
	}

	public void FJCKNDEFDKB(bool ECACABAAFDJ)
	{
		HKHNLOMKDMN.SetActive(ECACABAAFDJ);
	}

	public void GDCNKNLNPAN(LuaBindingNew JFECKPKINIC)
	{
		HKHNLOMKDMN = JFECKPKINIC.gameObject;
		JFECKPKINIC.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL, GFNKLLBLKLK: false);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Target", out IOJBJAMMPDH, GFNKLLBLKLK: false);
		if (EOBHELMIIEL != null)
		{
			IOGDKHGNBCJ = EOBHELMIIEL.gameObject.GetComponent<UIAniEventReceive>();
		}
		JFECKPKINIC.DEEGNNPPAOH<Animator>("mAni_Boss", out KCLMMBOGOJC, GFNKLLBLKLK: false);
		if (KCLMMBOGOJC != null)
		{
			KCLMMBOGOJC.keepAnimatorControllerStateOnDisable = true;
		}
		JFECKPKINIC.DEEGNNPPAOH<Animator>("mAni_Chest", out EKAECFJCGIB, GFNKLLBLKLK: false);
		if (EKAECFJCGIB != null)
		{
			EKAECFJCGIB.keepAnimatorControllerStateOnDisable = true;
		}
	}
}
