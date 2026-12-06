using UnityEngine;
using UnityEngine.UI;

public class AJKMIHBFLBC
{
	public static string BAGOILIHKAF(Text EFAOABPGIJN, float AADGDGLMPFC)
	{
		Font font = EFAOABPGIJN.font;
		float num = 0f;
		int num2 = -1;
		float num3 = (float)EFAOABPGIJN.resizeTextMinSize * 0.6f;
		if (font != null)
		{
			font.RequestCharactersInTexture(EFAOABPGIJN.text, EFAOABPGIJN.resizeTextMinSize, FontStyle.Normal);
			for (int i = 0; i < EFAOABPGIJN.text.Length; i++)
			{
				font.GetCharacterInfo(EFAOABPGIJN.text.get_Chars(i), out var info, EFAOABPGIJN.resizeTextMinSize);
				num += (float)info.advance;
				if (num + num3 > AADGDGLMPFC)
				{
					num2 = i;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			return EFAOABPGIJN.text;
		}
		return EFAOABPGIJN.text.Substring(0, num2) + "...";
	}

	public static bool DKNADNIKAPO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static string HGBDGIMGNBA(Text EFAOABPGIJN, string IHIJNGMLPPK, float AADGDGLMPFC)
	{
		Font font = EFAOABPGIJN.font;
		float num = 0f;
		int num2 = -1;
		_ = EFAOABPGIJN.fontSize;
		if (font != null)
		{
			font.RequestCharactersInTexture(IHIJNGMLPPK, EFAOABPGIJN.fontSize, FontStyle.Normal);
			for (int i = 0; i < IHIJNGMLPPK.Length; i++)
			{
				font.GetCharacterInfo(IHIJNGMLPPK.get_Chars(i), out var info, EFAOABPGIJN.fontSize);
				num += (float)info.advance;
				if (num > AADGDGLMPFC)
				{
					num2 = i;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			return IHIJNGMLPPK;
		}
		return IHIJNGMLPPK.Substring(0, num2 - 1) + "...";
	}

	public static string HGBDGIMGNBA(Text EFAOABPGIJN, float AADGDGLMPFC)
	{
		Font font = EFAOABPGIJN.font;
		float num = 0f;
		int num2 = -1;
		_ = EFAOABPGIJN.fontSize;
		if (font != null)
		{
			font.RequestCharactersInTexture(EFAOABPGIJN.text, EFAOABPGIJN.fontSize, FontStyle.Normal);
			for (int i = 0; i < EFAOABPGIJN.text.Length; i++)
			{
				font.GetCharacterInfo(EFAOABPGIJN.text.get_Chars(i), out var info, EFAOABPGIJN.fontSize);
				num += (float)info.advance;
				if (num > AADGDGLMPFC)
				{
					num2 = i;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			return EFAOABPGIJN.text;
		}
		return EFAOABPGIJN.text.Substring(0, num2 - 1) + "...";
	}

	public AJKMIHBFLBC()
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
}
