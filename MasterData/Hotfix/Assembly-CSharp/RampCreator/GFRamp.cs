using UnityEngine;

namespace RampCreator;

public class GFRamp : ScriptableObject
{
	public CustomGradient gradientR;

	public CustomGradient gradientG;

	public CustomGradient gradientB;

	public GFRamp()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PMCMEMPGGBF(Texture2D AJFJAIAOOCK)
	{
		int width = AJFJAIAOOCK.width;
		Color[] array = new Color[width];
		Color[] FCCBAOGFLFI = new Color[width];
		Color[] FCCBAOGFLFI2 = new Color[width];
		Color[] FCCBAOGFLFI3 = new Color[width];
		gradientR.GMNOFAJHLEO(ref FCCBAOGFLFI);
		gradientG.GMNOFAJHLEO(ref FCCBAOGFLFI2);
		gradientB.GMNOFAJHLEO(ref FCCBAOGFLFI3);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Color(FCCBAOGFLFI[i].r, FCCBAOGFLFI2[i].r, FCCBAOGFLFI3[i].r);
		}
		AJFJAIAOOCK.SetPixels(array);
		AJFJAIAOOCK.Apply();
	}

	public void LPGHBBNLIFA()
	{
		gradientR = ScriptableObject.CreateInstance<CustomGradient>();
		gradientR.LPGHBBNLIFA();
		gradientR.name = "R";
		gradientG = ScriptableObject.CreateInstance<CustomGradient>();
		gradientG.LPGHBBNLIFA();
		gradientG.name = "G";
		gradientB = ScriptableObject.CreateInstance<CustomGradient>();
		gradientB.LPGHBBNLIFA();
		gradientB.name = "B";
	}
}
