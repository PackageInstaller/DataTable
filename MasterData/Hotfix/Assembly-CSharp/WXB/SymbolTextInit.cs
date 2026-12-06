using System.Collections.Generic;
using UnityEngine;

namespace WXB;

public class SymbolTextInit : MonoBehaviour
{
	private static Dictionary<string, Font> PLPCOGEBBGD;

	private static Dictionary<string, DSprite> PKFPBPGLCII;

	private static Dictionary<string, Cartoon> DBPDGENNECI;

	[SerializeField]
	private Font[] fonts;

	[SerializeField]
	private Sprite[] sprites;

	[SerializeField]
	private Cartoon[] cartoons;

	public static HFMKEFCNACE CBCCOEEJCOB(string LOFOELMBDBM)
	{
		if (PKFPBPGLCII == null)
		{
			LPGHBBNLIFA();
		}
		if (PKFPBPGLCII.TryGetValue(LOFOELMBDBM, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CKAJOMMBKGK(List<Cartoon> GBDMHJNMMIK)
	{
		if (DBPDGENNECI == null)
		{
			LPGHBBNLIFA();
		}
		foreach (KeyValuePair<string, Cartoon> item in DBPDGENNECI)
		{
			GBDMHJNMMIK.Add(item.Value);
		}
	}

	public static Cartoon KACGDENFJDE(string LOFOELMBDBM)
	{
		if (DBPDGENNECI == null)
		{
			LPGHBBNLIFA();
		}
		if (DBPDGENNECI.TryGetValue(LOFOELMBDBM, out var value))
		{
			return value;
		}
		return null;
	}

	public static Font BDLOLCOEHLF(string LOFOELMBDBM)
	{
		if (PLPCOGEBBGD == null)
		{
			LPGHBBNLIFA();
		}
		if (PLPCOGEBBGD.TryGetValue(LOFOELMBDBM, out var value))
		{
			return value;
		}
		return null;
	}

	private void FLAMEJAMMIM()
	{
		if (PLPCOGEBBGD == null)
		{
			PLPCOGEBBGD = new Dictionary<string, Font>();
		}
		else
		{
			PLPCOGEBBGD.Clear();
		}
		if (fonts != null)
		{
			for (int i = 0; i < fonts.Length; i++)
			{
				PLPCOGEBBGD.Add(fonts[i].name, fonts[i]);
			}
		}
		if (PKFPBPGLCII == null)
		{
			PKFPBPGLCII = new Dictionary<string, DSprite>();
		}
		else
		{
			PKFPBPGLCII.Clear();
		}
		if (sprites != null)
		{
			for (int j = 0; j < sprites.Length; j++)
			{
				PKFPBPGLCII.Add(sprites[j].name, new DSprite(sprites[j]));
			}
		}
		if (DBPDGENNECI == null)
		{
			DBPDGENNECI = new Dictionary<string, Cartoon>();
		}
		else
		{
			DBPDGENNECI.Clear();
		}
		if (cartoons != null)
		{
			for (int k = 0; k < cartoons.Length; k++)
			{
				DBPDGENNECI.Add(cartoons[k].name, cartoons[k]);
			}
		}
	}

	public SymbolTextInit()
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

	private static void LPGHBBNLIFA()
	{
		Resources.Load<SymbolTextInit>("SymbolTextInit").FLAMEJAMMIM();
	}
}
