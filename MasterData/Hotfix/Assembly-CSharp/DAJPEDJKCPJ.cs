using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

internal static class DAJPEDJKCPJ
{
	public static readonly Color IAEMHDLCLEH = new Color32(60, 224, 239, byte.MaxValue);

	public static readonly Color LENKAADIAIA = new Color32(183, 183, 183, byte.MaxValue);

	private static readonly HashSet<string> KEFGDJLIOBE = new HashSet<string>();

	private static readonly Dictionary<string, Color> LCDGLPNCGEH = new Dictionary<string, Color>();

	public static Color MCJIKJFDIIN(string IMBDBDFDNLH, string GJGAFAIKJLF, uint IMMJDDPMPDO)
	{
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return IAEMHDLCLEH;
		}
		if (LCDGLPNCGEH.TryGetValue(IMBDBDFDNLH, out var value))
		{
			return value;
		}
		string text = IMBDBDFDNLH.Trim().TrimStart('#');
		if (text.Length == 6 && uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			Color color = new Color32((byte)(result >> 16), (byte)(result >> 8), (byte)result, byte.MaxValue);
			LCDGLPNCGEH.set_Item(IMBDBDFDNLH, color);
			return color;
		}
		string item = $"{GJGAFAIKJLF}:{IMMJDDPMPDO}";
		if (KEFGDJLIOBE.Add(item))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] invalid map bubble color, type={GJGAFAIKJLF}, id={IMMJDDPMPDO}, value={IMBDBDFDNLH}.");
		}
		return IAEMHDLCLEH;
	}

	public static Color JLMICOGNMBA(Color DEMILDDLMBN)
	{
		if (!(DEMILDDLMBN.a > 0f))
		{
			return IAEMHDLCLEH;
		}
		return DEMILDDLMBN;
	}
}
