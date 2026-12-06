using System;
using System.Text;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class NDLPBGGFIIO
{
	public enum HACJFDKDGEB
	{
		None = 0,
		Gamepad_Submit = 1,
		Gamepad_Cancel = 2,
		Gamepad_LeftStick_Up = 3,
		Gamepad_LeftStick_Down = 4,
		Gamepad_LeftStick_Left = 5,
		Gamepad_LeftStick_Right = 6,
		Gamepad_L3 = 7,
		Gamepad_R3 = 8,
		Gamepad_LT = 9,
		Gamepad_L2 = Gamepad_LT,
		Gamepad_RT = 10,
		Gamepad_R2 = Gamepad_RT,
		Gamepad_LB = 11,
		Gamepad_L1 = Gamepad_LB,
		Gamepad_RB = 12,
		Gamepad_R1 = Gamepad_RB,
		Gamepad_RightStick = 13,
		Gamepad_LeftStick = 14,
		Gamepad_Options = 15,
		Gamepad_DPad_Up = 16,
		Gamepad_DPad_Down = 17,
		Gamepad_DPad_Left = 18,
		Gamepad_DPad_Right = 19,
		Gamepad_Square = 20,
		Gamepad_Triangle = 21,
		Gamepad_Touchpad = 22,
		Gamepad_RightStick_Up = 23,
		Gamepad_RightStick_Down = 24,
		Gamepad_RightStick_Left = 25,
		Gamepad_RightStick_Right = 26,
		Gamepad_LeftStick_Vertical = 27,
		Gamepad_LeftStick_Horizontal = 28,
		Gamepad_RightStick_Vertical = 29,
		Gamepad_RightStick_Horizontal = 30,
		Gamepad_DPad_Horizontal = 31,
		Gamepad_DPad_Vertical = 32,
		Gamepad_DPad_FourDirection = 33,
		Gamepad_LB_RB = 34,
		Gamepad_L1_R1 = Gamepad_LB_RB,
		Gamepad_LT_RT = 35,
		Gamepad_L2_R2 = Gamepad_LT_RT,
		Gamepad_L1_DPad_Up = 101
	}

	public enum APACANAFENH
	{
		None = 0,
		LT_RT = 1,
		L2_R2 = LT_RT,
		LB_RB = 2,
		L1_R1 = LB_RB,
		L3_R3 = 3,
		RightStick_Vertical = 4,
		RightStick_Horizontal = 5,
		LeftStick_Vertical = 6,
		LeftStick_Horizontal = 7,
		DPad_Up_Down = 8,
		LeftStick = 9,
		RightStick = 10,
		R2 = 11,
		R1 = 12,
		CompositeKey_L1_DPadUp = 13,
		CompositeKey_L2_R1 = 14
	}

	public enum AMPBGAJFEGK
	{
		RightStick = 1,
		LeftStick,
		LT_RT,
		LB_RB,
		L3_R3
	}

	[Flags]
	public enum FGBGIFJMMGI
	{
		None = 0,
		Mobile = 2,
		Keyboard = 4,
		Gamepad = 8
	}

	public enum BMIKAFKBLKO
	{
		Hover,
		Click
	}

	[Flags]
	public enum KGDMOFABKKB
	{
		Keyboard = 1,
		Mouse = 2,
		DualSense = 4,
		DualShock = 8,
		XInput = 0x10,
		SwitchProController = 0x20,
		PS_Controller = DualSense | DualShock
	}

	[Flags]
	public enum LGLBLNOONJM
	{
		TutorialBaseFence = 1,
		ShowFence = 2,
		BgMask = TutorialBaseFence | ShowFence
	}

	public static Action JAOAACADJPO;

	public static FGBGIFJMMGI ABPCGKIAPNG;

	public static KGDMOFABKKB LNMKBCEGJEN = (KGDMOFABKKB)0;

	private static KGDMOFABKKB DOCEJEKNIPA = KGDMOFABKKB.PS_Controller | KGDMOFABKKB.XInput | KGDMOFABKKB.SwitchProController;

	public static void IDDLDMCCBCJ(float JFMIMBDKFNH, float GFPIGLHDFDK)
	{
	}

	public static void FKBBNOHOONI()
	{
	}

	public static void NODDLJGGCOI(HIDInputActionBinding PEGKPGKABMP, bool KJELEACLFJJ = false)
	{
	}

	public static bool PPPJBOFAAEK()
	{
		if ((LNMKBCEGJEN & KGDMOFABKKB.Mouse) > (KGDMOFABKKB)0)
		{
			return true;
		}
		return false;
	}

	public NDLPBGGFIIO()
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

	public static bool PJBPPFBCMOG(HACJFDKDGEB EKKHGACDHMG)
	{
		return NMEAPNCHJDD(EKKHGACDHMG);
	}

	private static HIDInputActionBinding KMFANHAMOEN(HIDInputBindMainPage MAHPHEKDJFC, Transform OFMMBJAKPIN)
	{
		if (OFMMBJAKPIN == null || MAHPHEKDJFC == null)
		{
			return null;
		}
		HIDInputActionBinding hIDInputActionBinding = null;
		foreach (HIDInputBindPage item in MAHPHEKDJFC.BDMNJIFIPMJ())
		{
			hIDInputActionBinding = item.NECICKGIIHB(OFMMBJAKPIN);
			if (hIDInputActionBinding != null)
			{
				break;
			}
		}
		return hIDInputActionBinding;
	}

	public static bool IFLEJJMAMAL()
	{
		return HOKJLPADDBM.JBJPNEGHECE == NKFPKMBFENG.Gamepad;
	}

	public static bool PNKGDOOEMNI()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static Vector2 NABAGNDJHEK(HACJFDKDGEB EKKHGACDHMG, out bool ADIKGLENNDB)
	{
		Vector2 zero = Vector2.zero;
		ADIKGLENNDB = false;
		return EKKHGACDHMG switch
		{
			HACJFDKDGEB.Gamepad_LeftStick => LHJOKAIEEHA(out ADIKGLENNDB), 
			HACJFDKDGEB.Gamepad_RightStick => EHHEMBBEEGM(out ADIKGLENNDB), 
			_ => zero, 
		};
	}

	public static void HNPOHKHPINL()
	{
		new StringBuilder();
		LNMKBCEGJEN = (KGDMOFABKKB)0;
	}

	public static void LMOMABHBDPI()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP() || SDKInputLayer.Instance != null)
		{
			return;
		}
		bool flag = false;
		Canvas[] array = Resources.FindObjectsOfTypeAll<Canvas>();
		foreach (Canvas canvas in array)
		{
			if (canvas != null && canvas.gameObject.name.StartsWith("SDKOverseaEnterCanvas"))
			{
				flag = true;
				canvas.gameObject.GGIKAPJFCNL<SDKInputLayer>();
				break;
			}
		}
		if (!flag)
		{
			Debug.LogError("InputSystem : Can't find SDK Root");
		}
	}

	public static bool FJOCHPDKOKN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static void KJKKLBOHBPB(CNEOEMPICIF JJKNCOLEFOO)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			Singleton<NNIJOGMCHKA>.Instance.KJKKLBOHBPB(JJKNCOLEFOO);
		}
	}

	public static bool CAFLFBKFPLM(HIDInputActionBinding PEGKPGKABMP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static void DLPNNLPJHHF(HACJFDKDGEB EKKHGACDHMG, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA, CNEOEMPICIF JJKNCOLEFOO)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			Singleton<NNIJOGMCHKA>.Instance.DLPNNLPJHHF(EKKHGACDHMG, EPCAPMFKLCA, JJKNCOLEFOO);
		}
	}

	public static T JKDLLCINJED<T>(HIDInputActionBinding PEGKPGKABMP) where T : unmanaged
	{
		return default;
	}

	public static HACJFDKDGEB PCKFKKCJPEA(Transform OFMMBJAKPIN)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return HACJFDKDGEB.None;
		}
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			return HACJFDKDGEB.None;
		}
		if (OFMMBJAKPIN == null)
		{
			return HACJFDKDGEB.Gamepad_Submit;
		}
		NavigableGridBase componentInParent = OFMMBJAKPIN.GetComponentInParent<NavigableGridBase>();
		if (componentInParent != null && componentInParent.MainPage != null)
		{
			if (componentInParent.focusMode == BMIKAFKBLKO.Click)
			{
				return HACJFDKDGEB.Gamepad_Submit;
			}
			if (componentInParent.focusMode == BMIKAFKBLKO.Hover)
			{
				return HACJFDKDGEB.Gamepad_Submit;
			}
		}
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (hIDInputBindMainPage != null && hIDInputBindMainPage.AFFJPPPMDLD() && (hIDInputBindMainPage.inputMode == LELEBEKFIDF.JIKOENPJPOK.All || hIDInputBindMainPage.inputMode == LELEBEKFIDF.JIKOENPJPOK.Menu))
			{
				HIDInputActionBinding hIDInputActionBinding = KMFANHAMOEN(hIDInputBindMainPage, OFMMBJAKPIN);
				if (hIDInputActionBinding != null)
				{
					return hIDInputActionBinding.PrimaryAction;
				}
			}
		}
		return HACJFDKDGEB.Gamepad_Submit;
	}

	public static FGBGIFJMMGI PNAHOBPOMKC()
	{
		return ABPCGKIAPNG;
	}

	public static bool CAFLFBKFPLM(HACJFDKDGEB EKKHGACDHMG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool NMEAPNCHJDD(HACJFDKDGEB EKKHGACDHMG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static Vector2 NABAGNDJHEK(AMPBGAJFEGK NLNIODAMACF, out bool ADIKGLENNDB)
	{
		Vector2 zero = Vector2.zero;
		ADIKGLENNDB = false;
		return NLNIODAMACF switch
		{
			AMPBGAJFEGK.LeftStick => LHJOKAIEEHA(out ADIKGLENNDB), 
			AMPBGAJFEGK.RightStick => EHHEMBBEEGM(out ADIKGLENNDB), 
			_ => zero, 
		};
	}

	public static bool DODJACBJEFM()
	{
		return PNAHOBPOMKC() == FGBGIFJMMGI.Gamepad;
	}

	private static Vector2 LHJOKAIEEHA(out bool ADIKGLENNDB)
	{
		Vector2 zero = Vector2.zero;
		ADIKGLENNDB = false;
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_LeftStick_Down))
		{
			ADIKGLENNDB = true;
			zero.y = 1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_LeftStick_Down))
		{
			zero.y = 1f;
			return zero;
		}
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_LeftStick_Up))
		{
			ADIKGLENNDB = true;
			zero.y = -1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_LeftStick_Up))
		{
			zero.y = -1f;
			return zero;
		}
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_LeftStick_Right))
		{
			ADIKGLENNDB = true;
			zero.x = 1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_LeftStick_Right))
		{
			zero.x = 1f;
			return zero;
		}
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_LeftStick_Left))
		{
			ADIKGLENNDB = true;
			zero.x = -1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_LeftStick_Left))
		{
			zero.x = -1f;
			return zero;
		}
		return zero;
	}

	public static bool PDGCIJBJAEI()
	{
		if ((LNMKBCEGJEN & KGDMOFABKKB.Keyboard) > (KGDMOFABKKB)0)
		{
			return true;
		}
		return false;
	}

	public static bool DHGBHGAOOCN(HACJFDKDGEB EKKHGACDHMG)
	{
		if ((uint)(EKKHGACDHMG - 7) <= 7u)
		{
			return true;
		}
		return false;
	}

	public static bool CCJEPMJEGJN(HACJFDKDGEB EKKHGACDHMG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static NKFPKMBFENG EAMOIBPNNFD()
	{
		return HOKJLPADDBM.JBJPNEGHECE;
	}

	public static bool HJNBMOAKBCH()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP())
		{
			return false;
		}
		if (SDKInputLayer.Instance != null && SDKInputLayer.Instance.isActiveAndEnabled)
		{
			return true;
		}
		return false;
	}

	public static bool LJPNOICFLEI(HACJFDKDGEB EKKHGACDHMG)
	{
		return CAFLFBKFPLM(EKKHGACDHMG);
	}

	public static T JKDLLCINJED<T>(HACJFDKDGEB EKKHGACDHMG) where T : unmanaged
	{
		return default;
	}

	public static void IHMEJCGAIDA(bool LDANIOHHOLC = false, NKFPKMBFENG ENLKNHMCIGL = NKFPKMBFENG.Keyboard)
	{
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			HOKJLPADDBM.JBJPNEGHECE = NKFPKMBFENG.Gamepad;
		}
		else if (LDANIOHHOLC)
		{
			if (GOMHEDIDMLM())
			{
				HOKJLPADDBM.JBJPNEGHECE = NKFPKMBFENG.Gamepad;
			}
			else
			{
				HOKJLPADDBM.JBJPNEGHECE = NKFPKMBFENG.Keyboard;
			}
		}
		else if (ENLKNHMCIGL == NKFPKMBFENG.Gamepad && GOMHEDIDMLM())
		{
			HOKJLPADDBM.JBJPNEGHECE = NKFPKMBFENG.Gamepad;
		}
		else
		{
			HOKJLPADDBM.JBJPNEGHECE = NKFPKMBFENG.Keyboard;
		}
	}

	private static Vector2 EHHEMBBEEGM(out bool ADIKGLENNDB)
	{
		Vector2 zero = Vector2.zero;
		ADIKGLENNDB = false;
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_RightStick_Down))
		{
			ADIKGLENNDB = true;
			zero.y = 1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_RightStick_Down))
		{
			zero.y = 1f;
			return zero;
		}
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_RightStick_Up))
		{
			ADIKGLENNDB = true;
			zero.y = -1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_RightStick_Up))
		{
			zero.y = -1f;
			return zero;
		}
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_RightStick_Right))
		{
			ADIKGLENNDB = true;
			zero.x = 1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_RightStick_Right))
		{
			zero.x = 1f;
			return zero;
		}
		if (PJBPPFBCMOG(HACJFDKDGEB.Gamepad_RightStick_Left))
		{
			ADIKGLENNDB = true;
			zero.x = -1f;
			return zero;
		}
		if (LJPNOICFLEI(HACJFDKDGEB.Gamepad_RightStick_Left))
		{
			zero.x = -1f;
			return zero;
		}
		return zero;
	}

	public static bool GOMHEDIDMLM()
	{
		if ((LNMKBCEGJEN & DOCEJEKNIPA) > (KGDMOFABKKB)0)
		{
			return true;
		}
		return false;
	}

	public static void KODNMAGGFAP(KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF, bool OLNJLCGMCGL)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			Singleton<NNIJOGMCHKA>.Instance.KODNMAGGFAP(NLNIODAMACF, OLNJLCGMCGL);
		}
	}

	public static void BGPEAPFFLBI(Transform IEELGIJIDAL, bool BBIDFCCAKMM = true)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		NavigableGridBase componentInParent = IEELGIJIDAL.transform.GetComponentInParent<NavigableGridBase>();
		Selectable componentInChildren = IEELGIJIDAL.GetComponentInChildren<Selectable>();
		if (componentInParent != null && componentInParent.MainPage != null)
		{
			componentInParent.MainPage.OJKIFHFNOOF()?.EBIKHOOHOCH();
			if (BBIDFCCAKMM)
			{
				PAHCEPANCHG.LLLNKOEOENH(componentInChildren);
			}
			else
			{
				PAHCEPANCHG.MEAAOJPGFPI(componentInChildren);
			}
		}
	}

	public static bool NMEAPNCHJDD(HIDInputActionBinding PEGKPGKABMP)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static void CGFADIAEFMG(bool OLNJLCGMCGL)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			Singleton<NNIJOGMCHKA>.Instance.CGFADIAEFMG(OLNJLCGMCGL);
		}
	}
}
