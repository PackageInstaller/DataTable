using System.Globalization;
using UnityEngine;

internal static class MGHCAMHPCOB
{
	private static bool ICJANPIPHMB(string FCMKJABEDAA, out float IMBDBDFDNLH)
	{
		if (!float.TryParse(FCMKJABEDAA, NumberStyles.Float, CultureInfo.InvariantCulture, out IMBDBDFDNLH))
		{
			return float.TryParse(FCMKJABEDAA, NumberStyles.Float, CultureInfo.CurrentCulture, out IMBDBDFDNLH);
		}
		return true;
	}

	public static bool CHLEOGOIBPG(string FCMKJABEDAA, out Vector3 IMBDBDFDNLH)
	{
		IMBDBDFDNLH = Vector3.zero;
		if (string.IsNullOrEmpty(FCMKJABEDAA))
		{
			return false;
		}
		string[] array = FCMKJABEDAA.Split(',');
		if (array.Length != 3)
		{
			return false;
		}
		if (!ICJANPIPHMB(array[0], out var IMBDBDFDNLH2) || !ICJANPIPHMB(array[1], out var IMBDBDFDNLH3) || !ICJANPIPHMB(array[2], out var IMBDBDFDNLH4))
		{
			return false;
		}
		IMBDBDFDNLH = new Vector3(IMBDBDFDNLH2, IMBDBDFDNLH3, IMBDBDFDNLH4);
		return true;
	}
}
