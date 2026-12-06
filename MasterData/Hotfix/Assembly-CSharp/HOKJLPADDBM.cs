using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;

public class HOKJLPADDBM
{
	public const string LLAPLPPMMCG = "Assets/Config/HIDInput/Common.inputactions";

	public static BaseInputModule CINDLEJOHKD;

	public Dictionary<int, HIDInputBindMainPage> FKIPFGCCIMG = new Dictionary<int, HIDInputBindMainPage>
	{
		{ 1, null },
		{ 2, null },
		{ 64, null },
		{ 4, null },
		{ 32, null },
		{ 128, null },
		{ 8, null },
		{ 16, null },
		{ 1024, null },
		{ 256, null }
	};

	public Dictionary<CNEOEMPICIF, KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, KOOODOBOGBA.OFPKOLFGBEM>> FDCLHHODDIM = new Dictionary<CNEOEMPICIF, KeyValuePair<NDLPBGGFIIO.HACJFDKDGEB, KOOODOBOGBA.OFPKOLFGBEM>>();

	public HashSet<HIDInputActionBinding> MKFLFCFBFGH = new HashSet<HIDInputActionBinding>();

	public HIDGlobalBindPage CCHPBMLEGCN;

	public NDJHGLCBJBB HBMHOPPOHKC;

	public static EventSystem CANGCCCPKMH;

	public static bool FBOEBPJGJEM = false;

	public Dictionary<NDLPBGGFIIO.HACJFDKDGEB, PDKPKBLKGHG> GNGFBFEFDFF;

	public static GFSelectableProxy LJONJKIOOFP;

	public static Vector3 AEJBPJFNEIJ;

	public HIDDebugCursor DKADGPCFCKI;

	public HIDDebugGamepadMouse FKPDDJGLDFN;

	public PlatformInputModuleBase PAJDABDHGFB;

	public NDLPBGGFIIO.FGBGIFJMMGI FLKDMMHGDBG;

	public Dictionary<int, HIDInputActionBinding> NLIFOLMEPFL = new Dictionary<int, HIDInputActionBinding>();

	public HashSet<HIDInputActionBinding> DJEFAKJMNGF = new HashSet<HIDInputActionBinding>();

	public HashSet<int> IMLIPGLAMAM = new HashSet<int>();

	public static NKFPKMBFENG JBJPNEGHECE = NKFPKMBFENG.Keyboard;

	public KOOODOBOGBA.OFPKOLFGBEM FFGNOENFMLM;

	public bool ECKGFICPNKE;

	public KOOODOBOGBA.OFPKOLFGBEM EFAGJGAFFPB;

	public static Camera NIKHJKOPHEJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public static void NHFGIOCJKHO(KOOODOBOGBA.OFPKOLFGBEM NLNIODAMACF)
	{
		if (NLNIODAMACF != 0 && Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().FKIPFGCCIMG.ContainsKey((int)NLNIODAMACF))
		{
			Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().FKIPFGCCIMG.set_Item((int)NLNIODAMACF, (HIDInputBindMainPage)null);
		}
	}

	public static void HNCMNMGHGKA(HIDInputBindMainPage MAHPHEKDJFC)
	{
		if (!(MAHPHEKDJFC == null) && MAHPHEKDJFC.UIGroup != 0 && Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().FKIPFGCCIMG.ContainsKey((int)MAHPHEKDJFC.UIGroup))
		{
			Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().FKIPFGCCIMG.set_Item((int)MAHPHEKDJFC.UIGroup, MAHPHEKDJFC);
		}
	}

	public static HIDInputBindMainPage OAHODFNJPPH(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
	{
		if (Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().FKIPFGCCIMG.TryGetValue((int)EPCAPMFKLCA, out var value))
		{
			return value;
		}
		return null;
	}

	public static HIDInputSystemConfig ACPEPGHJCDB()
	{
		return Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().CCHPBMLEGCN.systemConfig;
	}

	public static void KAJBADABNCJ(int JFDBEBMJNEE, Vector3 IGMLPMEPABC)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public static PointerEventData GBJOEDOMCAO()
	{
		/*Error: Read out of bounds.*/;
	}

	public static void EMDDJJHHCEM(Vector3 IGMLPMEPABC)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}
}
