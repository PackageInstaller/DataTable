using System;
using UnityEngine;

public static class PMNJINJACJO
{
	public static readonly Color LOGCFMONPNP = new Color32(0, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly Color LHLODPIPDPE = new Color32(0, 0, 0, byte.MaxValue);

	public static readonly Color EEPJCGMGHCP = new Color32(0, 0, byte.MaxValue, byte.MaxValue);

	public static readonly Color AMKIHBIOHFG = new Color32(165, 42, 42, byte.MaxValue);

	public static readonly Color HGHKEHJEJPF = new Color32(0, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly Color KGJMJAIGGNP = new Color32(0, 0, 160, byte.MaxValue);

	public static readonly Color ADPIHAOODBK = new Color32(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);

	public static readonly Color HIAKOMLDLHH = new Color32(0, 128, 0, byte.MaxValue);

	public static readonly Color HANFJBBALAF = new Color32(128, 128, 128, byte.MaxValue);

	public static readonly Color ACDIHOALJEP = new Color32(173, 216, 230, byte.MaxValue);

	public static readonly Color DGHLGFEPBAH = new Color32(0, byte.MaxValue, 0, byte.MaxValue);

	public static readonly Color NKBHGBIFFMP = new Color32(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);

	public static readonly Color OIDIMDCHNKM = new Color32(128, 0, 0, byte.MaxValue);

	public static readonly Color ILNEEDKBKIB = new Color32(0, 0, 128, byte.MaxValue);

	public static readonly Color MEJOJAEEOPD = new Color32(128, 128, 0, byte.MaxValue);

	public static readonly Color DLOFKGAPGMF = new Color32(byte.MaxValue, 165, 0, byte.MaxValue);

	public static readonly Color OHEANPMGDHB = new Color32(128, 0, 128, byte.MaxValue);

	public static readonly Color MLGJMEFACCN = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

	public static readonly Color MLAJDMDIICB = new Color32(192, 192, 192, byte.MaxValue);

	public static readonly Color MCJFBDPPDMB = new Color32(0, 128, 128, byte.MaxValue);

	public static readonly Color CHFMPOPDHCC = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public static readonly Color MGFCJAMCHDF = new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);

	public static Color BCPJEEBHFKL(string EFAOABPGIJN)
	{
		Color DEMILDDLMBN = Color.white;
		if (HNCAKOMPGOM(EFAOABPGIJN, ref DEMILDDLMBN))
		{
			return DEMILDDLMBN;
		}
		throw new Exception(HLCAHHLCMJC.CGPDPKIIMGC(EALCEFFJAND.ColorParseError, EFAOABPGIJN));
	}

	public static string HIPLCEEJLOJ(string EFBNCCHMFCE, string EANFLOLANAJ)
	{
		return string.Format("<color={1}>{0}</color>", EFBNCCHMFCE, EANFLOLANAJ);
	}

	public static string HIPLCEEJLOJ(string EFBNCCHMFCE, Color DEMILDDLMBN)
	{
		return HIPLCEEJLOJ(EFBNCCHMFCE, "#" + BBPCBHKBIMP(DEMILDDLMBN));
	}

	public static string MCPDMEMPEIG(Color DEMILDDLMBN)
	{
		int num = (int)(255f * DEMILDDLMBN.r);
		int num2 = (int)(255f * DEMILDDLMBN.g);
		int num3 = (int)(255f * DEMILDDLMBN.b);
		return ((num << 16) + (num2 << 8) + num3).ToString("X6").ToLower();
	}

	private static bool DJDGLOOMFNN(string EFAOABPGIJN, ref Color DEMILDDLMBN)
	{
		try
		{
			if (EFAOABPGIJN.Length == 6)
			{
				int num = Convert.ToInt32(EFAOABPGIJN, 16);
				float r = (float)((num & 0xFF0000) >> 16) / 255f;
				float g = (float)((num & 0xFF00) >> 8) / 255f;
				float b = (float)(num & 0xFF) / 255f;
				DEMILDDLMBN = new Color(r, g, b);
				return true;
			}
			if (EFAOABPGIJN.Length == 8)
			{
				int num2 = Convert.ToInt32(EFAOABPGIJN, 16);
				float r2 = (float)((num2 & 0xFF000000u) >> 24) / 255f;
				float g2 = (float)((num2 & 0xFF0000) >> 16) / 255f;
				float b2 = (float)((num2 & 0xFF00) >> 8) / 255f;
				float a = (float)(num2 & 0xFF) / 255f;
				DEMILDDLMBN = new Color(r2, g2, b2, a);
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool HNCAKOMPGOM(string EFAOABPGIJN, ref Color DEMILDDLMBN)
	{
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return false;
		}
		if (EFAOABPGIJN.get_Chars(0) == '#')
		{
			return DJDGLOOMFNN(EFAOABPGIJN.Substring(1), ref DEMILDDLMBN);
		}
		switch (EFAOABPGIJN)
		{
		case "aqua":
			DEMILDDLMBN = HGHKEHJEJPF;
			break;
		case "black":
			DEMILDDLMBN = LHLODPIPDPE;
			break;
		case "blue":
			DEMILDDLMBN = EEPJCGMGHCP;
			break;
		case "brown":
			DEMILDDLMBN = AMKIHBIOHFG;
			break;
		case "cyan":
			DEMILDDLMBN = HGHKEHJEJPF;
			break;
		case "darkblue":
			DEMILDDLMBN = KGJMJAIGGNP;
			break;
		case "fuchsia":
			DEMILDDLMBN = NKBHGBIFFMP;
			break;
		case "green":
			DEMILDDLMBN = HIAKOMLDLHH;
			break;
		case "grey":
			DEMILDDLMBN = HANFJBBALAF;
			break;
		case "lightblue":
			DEMILDDLMBN = ACDIHOALJEP;
			break;
		case "lime":
			DEMILDDLMBN = DGHLGFEPBAH;
			break;
		case "magenta":
			DEMILDDLMBN = NKBHGBIFFMP;
			break;
		case "maroon":
			DEMILDDLMBN = OIDIMDCHNKM;
			break;
		case "navy":
			DEMILDDLMBN = ILNEEDKBKIB;
			break;
		case "olive":
			DEMILDDLMBN = MEJOJAEEOPD;
			break;
		case "orange":
			DEMILDDLMBN = DLOFKGAPGMF;
			break;
		case "purple":
			DEMILDDLMBN = OHEANPMGDHB;
			break;
		case "red":
			DEMILDDLMBN = MLGJMEFACCN;
			break;
		case "silver":
			DEMILDDLMBN = MLAJDMDIICB;
			break;
		case "teal":
			DEMILDDLMBN = MCJFBDPPDMB;
			break;
		case "white":
			DEMILDDLMBN = CHFMPOPDHCC;
			break;
		case "yellow":
			DEMILDDLMBN = MGFCJAMCHDF;
			break;
		default:
			return false;
		}
		return true;
	}

	public static string BBPCBHKBIMP(Color DEMILDDLMBN)
	{
		int num = (int)(255f * DEMILDDLMBN.r);
		int num2 = (int)(255f * DEMILDDLMBN.g);
		int num3 = (int)(255f * DEMILDDLMBN.b);
		int num4 = (int)(255f * DEMILDDLMBN.a);
		return ((num << 24) + (num2 << 16) + (num3 << 8) + num4).ToString("X8").ToLower();
	}
}
