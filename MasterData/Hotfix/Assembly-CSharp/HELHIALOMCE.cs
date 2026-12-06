using System;
using System.Collections.Generic;
using System.Reflection;

public static class HELHIALOMCE
{
	private static readonly Dictionary<Type, string[]> CHKLBPEMAAL = new Dictionary<Type, string[]>();

	public static string BHEOKIBOMJF(Enum IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH == null)
		{
			return string.Empty;
		}
		string[] array = EELLHHJCGBI(IMBDBDFDNLH.GetType());
		int num = Convert.ToInt32(IMBDBDFDNLH);
		if (array == null || num < 0 || num >= array.Length || array[num] == null)
		{
			return IMBDBDFDNLH.ToString();
		}
		return array[num];
	}

	private static string[] LCDPGLOIAGK(Type DADOPOJBBPO)
	{
		FieldInfo[] fields = DADOPOJBBPO.GetFields(BindingFlags.Static | BindingFlags.Public);
		int num = -1;
		for (int i = 0; i < fields.Length; i++)
		{
			int num2 = Convert.ToInt32(fields[i].GetRawConstantValue());
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (num < 0)
		{
			return new string[0];
		}
		string[] array = new string[num + 1];
		for (int j = 0; j < fields.Length; j++)
		{
			int num3 = Convert.ToInt32(fields[j].GetRawConstantValue());
			if (num3 >= 0 && num3 < array.Length)
			{
				HBLEDPEGPKF customAttribute = fields[j].GetCustomAttribute<HBLEDPEGPKF>();
				array[num3] = ((customAttribute != null) ? customAttribute.ODABMLGKIBL : fields[j].Name);
			}
		}
		return array;
	}

	public static string[] EELLHHJCGBI(Type DADOPOJBBPO)
	{
		if (DADOPOJBBPO == null || !DADOPOJBBPO.IsEnum)
		{
			return null;
		}
		if (CHKLBPEMAAL.TryGetValue(DADOPOJBBPO, out var value))
		{
			return value;
		}
		value = LCDPGLOIAGK(DADOPOJBBPO);
		CHKLBPEMAAL.set_Item(DADOPOJBBPO, value);
		return value;
	}
}
