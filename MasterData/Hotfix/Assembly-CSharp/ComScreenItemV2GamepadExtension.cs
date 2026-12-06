using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ComScreenItemV2GamepadExtension : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PKNNIJBFNGC
	{
		public HIDInputBindMainPage mainPage;

		public ComScreenItemV2GamepadExtension _003C_003E4__this;

		internal void ENEHFBGANIG()
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (mainPage != null && _003C_003E4__this.JJGLLFPJOEI != null && _003C_003E4__this.JJGLLFPJOEI.RootPage != null)
			{
				mainPage.PDBJPKHGLPH();
				mainPage.NPNHEOBJNNI(ENEHFBGANIG);
			}
		}

		public PKNNIJBFNGC()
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

		internal void EFEBFLBPEJO()
		{
			if (!(mainPage != null) || !(_003C_003E4__this.JJGLLFPJOEI != null) || !(_003C_003E4__this.JJGLLFPJOEI.RootPage != null))
			{
				return;
			}
			mainPage.PDBJPKHGLPH();
			mainPage.NPNHEOBJNNI(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (mainPage != null && _003C_003E4__this.JJGLLFPJOEI != null && _003C_003E4__this.JJGLLFPJOEI.RootPage != null)
				{
					mainPage.PDBJPKHGLPH();
					mainPage.NPNHEOBJNNI(ENEHFBGANIG);
				}
			});
			_003C_003E4__this.CAHMHEKBNNL?.Invoke();
		}
	}

	private GameObject IIOABMACGMK;

	private LuaBindingNew CHGDHFKLIFB;

	protected HIDInputBindPage JJGLLFPJOEI;

	private HIDInputActionBinding NNGCFGGKDIM;

	private HIDInputActionBinding EHEJLHHHEGP;

	private HIDInputActionBinding INFBAIBIHMC;

	private HIDInputActionBinding PGAKGGHDLNH;

	private HIDInputActionBinding BFGOLICMCNE;

	private bool HPIFEMHEEMJ;

	private GameObject BNBHDDCLPAJ;

	private Action CAHMHEKBNNL;

	public ComScreenItemV2GamepadExtension()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LJOLGHOCGPA()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || !(JJGLLFPJOEI != null) || !(JJGLLFPJOEI.RootPage != null) || !(BNBHDDCLPAJ != null))
		{
			return;
		}
		PKNNIJBFNGC CS_0024_003C_003E8__locals26 = new PKNNIJBFNGC();
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		CS_0024_003C_003E8__locals26.mainPage = BNBHDDCLPAJ.GetComponentInChildren<HIDInputBindMainPage>();
		CS_0024_003C_003E8__locals26.mainPage.IBNJIPPNIJI(JJGLLFPJOEI.RootPage.UIGroup);
		CS_0024_003C_003E8__locals26.mainPage.gameObject.GGIKAPJFCNL<HIDInputBindPage>();
		CS_0024_003C_003E8__locals26.mainPage.CommonEscSupport = true;
		CS_0024_003C_003E8__locals26.mainPage.GMNOJACAHDO(() =>
		{
			if (CS_0024_003C_003E8__locals26.mainPage != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI.RootPage != null)
			{
				CS_0024_003C_003E8__locals26.mainPage.PDBJPKHGLPH();
				CS_0024_003C_003E8__locals26.mainPage.NPNHEOBJNNI(() =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					if (CS_0024_003C_003E8__locals26.mainPage != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI.RootPage != null)
					{
						CS_0024_003C_003E8__locals26.mainPage.PDBJPKHGLPH();
						CS_0024_003C_003E8__locals26.mainPage.NPNHEOBJNNI(CS_0024_003C_003E8__locals26.ENEHFBGANIG);
					}
				});
				CS_0024_003C_003E8__locals26._003C_003E4__this.CAHMHEKBNNL?.Invoke();
			}
		}, PPMBNIEFEDN.Common_Filter_Back_1);
		CS_0024_003C_003E8__locals26.mainPage.FOIOAHNMJNP(() =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (CS_0024_003C_003E8__locals26.mainPage != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI.RootPage != null)
			{
				CS_0024_003C_003E8__locals26.mainPage.PDBJPKHGLPH();
				CS_0024_003C_003E8__locals26.mainPage.NPNHEOBJNNI(CS_0024_003C_003E8__locals26.ENEHFBGANIG);
			}
		});
		CS_0024_003C_003E8__locals26.mainPage.LOBPLAJMABN();
	}

	public void HCFEICIIMAA(GameObject JJOJAPPPGBB, Action JBNPAKKELLH)
	{
		CAHMHEKBNNL = JBNPAKKELLH;
		BNBHDDCLPAJ = JJOJAPPPGBB;
	}

	public void LPGHBBNLIFA(GameObject IIHMKDNGOAA, NDLPBGGFIIO.HACJFDKDGEB FINAIGKJKMA = NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Down, NDLPBGGFIIO.HACJFDKDGEB GLFPPKINMIF = NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right, NDLPBGGFIIO.HACJFDKDGEB OLCKFIEOFJM = NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, NDLPBGGFIIO.HACJFDKDGEB CKKHHAKPGMK = NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Up)
	{
		if (!HPIFEMHEEMJ)
		{
			HPIFEMHEEMJ = true;
			IIOABMACGMK = IIHMKDNGOAA;
			JJGLLFPJOEI = IIHMKDNGOAA.GGIKAPJFCNL<HIDInputBindPage>();
			JJGLLFPJOEI.ILLIIPANEOH();
			CHGDHFKLIFB = IIOABMACGMK.GetComponent<LuaBindingNew>();
			GFButton gFButton = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Sort") as GFButton;
			if (gFButton != null)
			{
				EHEJLHHHEGP = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, FINAIGKJKMA, gFButton, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_DropdownPs") as RectTransform);
			}
			GFButton gFButton2 = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Ascend") as GFButton;
			if (gFButton2 != null)
			{
				INFBAIBIHMC = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, GLFPPKINMIF, gFButton2, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ScreenPs") as RectTransform);
			}
			GFButton gFButton3 = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_TypeScreen") as GFButton;
			if (gFButton3 != null)
			{
				PGAKGGHDLNH = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, OLCKFIEOFJM, gFButton3, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_TypeScreenPs") as RectTransform);
			}
			GFButton gFButton4 = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Close") as GFButton;
			if (gFButton4 != null)
			{
				BFGOLICMCNE = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, CKKHHAKPGMK, gFButton4, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_TypeScreenClosePs") as RectTransform);
			}
		}
	}

	public void CBJEPAHEAGE()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && JJGLLFPJOEI != null && JJGLLFPJOEI.RootPage != null)
		{
			JJGLLFPJOEI.RootPage.LOBPLAJMABN();
		}
	}

	public void ABDJHMBFMBN(bool LHAKAMMMCHM)
	{
		JJGLLFPJOEI.enabled = LHAKAMMMCHM;
	}
}
