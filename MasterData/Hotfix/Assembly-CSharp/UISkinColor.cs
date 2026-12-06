using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UISkinColor : MonoBehaviour
{
	public Graphic[] replaceColors;

	public void OPACLMJBNOH(Color DEMILDDLMBN)
	{
		if (replaceColors == null)
		{
			return;
		}
		for (int i = 0; i < replaceColors.Length; i++)
		{
			Graphic graphic = replaceColors[i];
			if (!(graphic == null))
			{
				DEMILDDLMBN.a = graphic.color.a;
				graphic.color = DEMILDDLMBN;
			}
		}
	}

	public UISkinColor()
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
