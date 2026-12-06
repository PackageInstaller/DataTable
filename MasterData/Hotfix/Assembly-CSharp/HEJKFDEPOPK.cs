using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;

public class HEJKFDEPOPK
{
	public class JENLFOCPKCF : KOOODOBOGBA.CEPFGOGEGON
	{
		private static string LJEDDFFDHIH = "UICommonFramework/CommonHintCanvas.prefab";

		protected internal override void FJCKNDEFDKB()
		{
			base.FJCKNDEFDKB();
			if (NPPKNPJMJNP == null)
			{
				NPPKNPJMJNP = MDEPMEOHBIF().gameObject;
			}
		}

		public JENLFOCPKCF(KOOODOBOGBA HDDMNHHEMBO, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xEE*/;
		}
	}

	private static readonly int EBCJNBAPGBF = 5;

	private static Queue<FPNHGDNLGHA> LEFAGOMEBKH;

	private static GameObject JFEFNCCFHGI;

	public static GameObject NPPKNPJMJNP;

	private static JENLFOCPKCF BJOBECAENLP;

	private static Queue<FPNHGDNLGHA> GHFAIGLLOKC
	{
		get
		{
			if (LEFAGOMEBKH == null)
			{
				LEFAGOMEBKH = new Queue<FPNHGDNLGHA>(EBCJNBAPGBF);
			}
			return LEFAGOMEBKH;
		}
	}

	public static GameObject LOKHNPPMBFN
	{
		get
		{
			if (JFEFNCCFHGI == null)
			{
				JFEFNCCFHGI = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).FCAFBHNFJAB.gameObject;
			}
			return JFEFNCCFHGI;
		}
	}

	public static void DLPJCGHFIBL(PointerEventData IKDKPBFGCLO)
	{
		DLPJCGHFIBL(HGBHBOAEHGJ(IKDKPBFGCLO));
	}

	public static Vector2 HGBHBOAEHGJ(PointerEventData IKDKPBFGCLO)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(LOKHNPPMBFN.GetComponent<RectTransform>(), IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
		return localPoint;
	}

	public static void DLPJCGHFIBL(Vector2 OPADFCOKLIM)
	{
		IFAHFLNJCLO();
		OCGANDALBAF(OPADFCOKLIM);
	}

	public HEJKFDEPOPK()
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

	public static int CMJNDFOPAML()
	{
		if (GHFAIGLLOKC == null)
		{
			return 0;
		}
		int num = 0;
		foreach (FPNHGDNLGHA item in GHFAIGLLOKC)
		{
			if (item.MMFGANLNBLJ())
			{
				num++;
			}
		}
		return num;
	}

	private static void IFAHFLNJCLO()
	{
		if (BJOBECAENLP == null)
		{
			BJOBECAENLP = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.TouchEffect) as JENLFOCPKCF;
		}
	}

	private static void OCGANDALBAF(Vector2 OPADFCOKLIM)
	{
		FPNHGDNLGHA fPNHGDNLGHA;
		if (GHFAIGLLOKC.Count >= EBCJNBAPGBF)
		{
			fPNHGDNLGHA = GHFAIGLLOKC.Dequeue();
			fPNHGDNLGHA.ANHEPEABKHK();
		}
		else
		{
			fPNHGDNLGHA = new FPNHGDNLGHA();
		}
		fPNHGDNLGHA.PKBKGFGNFBL(OPADFCOKLIM);
		GHFAIGLLOKC.Enqueue(fPNHGDNLGHA);
		fPNHGDNLGHA.BCHALHMDDGC();
	}
}
