using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIHoldButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private Image IJEADOJLBIJ;

	private Image PIHHBJKBOLO;

	private Image KFMEAFOECCK;

	private TextMeshProUGUI FIBFLFHGLKK;

	private bool PLCMLFFECCK;

	[CompilerGenerated]
	private bool EMDPENNAMPE__BackingField;

	private static readonly Color FJCEFGPBFMO = Color.white;

	private static readonly Color FENBMACAJEM = new Color(0.62f, 0.82f, 1f, 1f);

	private static readonly Color NDHLGPKJLKF = new Color(1f, 1f, 1f, 0.16f);

	private static readonly Color NPBHHINEIFH = new Color(0.29f, 0.6f, 1f, 0.6f);

	private static readonly Color DMKEIHNOHBJ = new Color(0.8f, 0.92f, 1f, 0.95f);

	private static readonly Color ANIMOILMAMP = new Color(0.86f, 0.91f, 0.98f, 0.85f);

	private static readonly Color CONMBCIOLGL = new Color(0.05f, 0.11f, 0.19f, 1f);

	private static readonly Color BLGAHEJGBDH = new Color(0.73f, 0.76f, 0.8f, 1f);

	private static readonly Color GEPMFABAFLN = new Color(0.05f, 0.11f, 0.19f, 1f);

	public bool FEDDFGHEIIO
	{
		[CompilerGenerated]
		get
		{
			return EMDPENNAMPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EMDPENNAMPE__BackingField = value;
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		FEDDFGHEIIO = true;
		PDIIABMGDHO(BMOHPPJLGFH: true);
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0005: Stack underflow*/ * 31) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != (ushort)6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private void PDIIABMGDHO(bool BMOHPPJLGFH)
	{
		if (IJEADOJLBIJ != null)
		{
			IJEADOJLBIJ.color = (BMOHPPJLGFH ? FENBMACAJEM : FJCEFGPBFMO);
		}
		if (PIHHBJKBOLO != null)
		{
			Image pIHHBJKBOLO = PIHHBJKBOLO;
			Color color;
			if (BMOHPPJLGFH)
			{
				color = DMKEIHNOHBJ;
			}
			else
			{
				color = (PLCMLFFECCK ? NPBHHINEIFH : NDHLGPKJLKF);
			}
			pIHHBJKBOLO.color = color;
		}
		if (KFMEAFOECCK != null)
		{
			KFMEAFOECCK.color = (BMOHPPJLGFH ? CONMBCIOLGL : ANIMOILMAMP);
		}
		if (FIBFLFHGLKK != null)
		{
			FIBFLFHGLKK.color = (BMOHPPJLGFH ? GEPMFABAFLN : BLGAHEJGBDH);
		}
	}

	public void LPGHBBNLIFA(Image OFCGONAHHGK, Image MNDHNOJCOIH, Image HJANMMINPGN, TextMeshProUGUI NKBLLIDEIHL, bool FPIHFMIBJEI)
	{
		IJEADOJLBIJ = OFCGONAHHGK;
		PIHHBJKBOLO = MNDHNOJCOIH;
		KFMEAFOECCK = HJANMMINPGN;
		FIBFLFHGLKK = NKBLLIDEIHL;
		PLCMLFFECCK = FPIHFMIBJEI;
		PDIIABMGDHO(BMOHPPJLGFH: false);
	}

	private void OnDisable()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0005: Stack underflow*/ * 31) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != (ushort)6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public UIHoldButton()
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
}
