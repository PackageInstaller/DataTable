using UnityEngine;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiGallery")]
public class UtageUguiGallery : UguiView
{
	public UguiView[] views;

	protected int OFIODIIEEBC = -1;

	protected virtual void EBEDBEBLEND()
	{
		if (OFIODIIEEBC >= 0)
		{
			views[OFIODIIEEBC].ToggleOpen(isOpen: true);
		}
	}

	public unsafe virtual void KCMBLJEFCKF()
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void NNNKHBCGEKN(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= views.Length)
		{
			Debug.LogError("index < views.Length");
			return;
		}
		for (int i = 0; i < views.Length; i++)
		{
			if (i != JFDBEBMJNEE)
			{
				views[i].ToggleOpen(isOpen: false);
			}
		}
		views[JFDBEBMJNEE].ToggleOpen(isOpen: true);
		OFIODIIEEBC = JFDBEBMJNEE;
	}

	public virtual void LPOCJENGHDH()
	{
		gameObject.SetActive(value: true);
	}
}
