using System;
using System.Collections.Generic;
using System.Reflection;
using GF2.Data;
using ProtoObject;

public static class FCFGBJGCAKC
{
	private static char[] CGNKFDCJAJD = new char[4] { '/', ' ', '_', '.' };

	private static Dictionary<string, string> KKBJMOPEEMJ = new Dictionary<string, string>();

	private static Dictionary<DevelopProperty, global::PKMFJOPIJPH<Property, int>> JGBMHCOGAAO = new Dictionary<DevelopProperty, global::PKMFJOPIJPH<Property, int>>();

	private static Dictionary<DevelopProperty, global::PKMFJOPIJPH<Property, int>> HLKMOLLBMMM = new Dictionary<DevelopProperty, global::PKMFJOPIJPH<Property, int>>();

	private static Dictionary<DevelopProperty, global::PKMFJOPIJPH<InheritProperty, int>> MLAJAGDLILD = new Dictionary<DevelopProperty, global::PKMFJOPIJPH<InheritProperty, int>>();

	private static Dictionary<DevelopProperty, global::PKMFJOPIJPH<PropertyData, int>> CPJHFMOGJMP = new Dictionary<DevelopProperty, global::PKMFJOPIJPH<PropertyData, int>>();

	private static Dictionary<DevelopProperty, global::PKMFJOPIJPH<EnemyBalanceData, int>> GHGIDFKIOKP = new Dictionary<DevelopProperty, global::PKMFJOPIJPH<EnemyBalanceData, int>>();

	private static void HLCGALDAHOO<T>(Dictionary<DevelopProperty, global::PKMFJOPIJPH<T, int>> KGNMBIOBCLO)
	{
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanRead && propertyInfo.CanWrite && Enum.TryParse<DevelopProperty>(propertyInfo.Name, out var result) && !KGNMBIOBCLO.ContainsKey(result))
			{
				KGNMBIOBCLO.Add(result, OEOBENLFAFH.FIJPPBJPBFB<T, int>(propertyInfo));
			}
		}
	}

	private static void GLGAELDFPAB()
	{
		GLGAELDFPAB(JGBMHCOGAAO, JIJKHDMFGDN.NormalProperty);
		GLGAELDFPAB(MLAJAGDLILD, JIJKHDMFGDN.InheritProperty);
	}

	private static void JJLLEBJODID()
	{
		HLCGALDAHOO(CPJHFMOGJMP);
		HLCGALDAHOO(GHGIDFKIOKP);
	}

	public static bool DCEFHFBPCKK(this InheritProperty EFKLPICPEEE, DevelopProperty IAAFGOJKEDN)
	{
		return MLAJAGDLILD.ContainsKey(IAAFGOJKEDN);
	}

	public static bool IMDALOLJIIH(DevelopProperty PDEEOEDOEGA)
	{
		return CPJHFMOGJMP.ContainsKey(PDEEOEDOEGA);
	}

	public static int NDJKIMIILAN(this PropertyData FHMAHPLLGCK, DevelopProperty PDEEOEDOEGA)
	{
		if (CPJHFMOGJMP.TryGetValue(PDEEOEDOEGA, out var value))
		{
			return value?.GMBACJEEACH(FHMAHPLLGCK) ?? 0;
		}
		return 0;
	}

	public static bool DCEFHFBPCKK(this LFDNCDBCDAB EFKLPICPEEE, int IAAFGOJKEDN)
	{
		return EFKLPICPEEE.OPPJLAANDMD.ContainsKey(IAAFGOJKEDN);
	}

	private static void FJMODFIKJHJ()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public static int NDJKIMIILAN(this Property EFKLPICPEEE, DevelopProperty IAAFGOJKEDN)
	{
		if (JGBMHCOGAAO.TryGetValue(IAAFGOJKEDN, out var value))
		{
			return value?.GMBACJEEACH(EFKLPICPEEE) ?? 0;
		}
		return 0;
	}

	private static void GLGAELDFPAB<T>(Dictionary<DevelopProperty, global::PKMFJOPIJPH<T, int>> LFDMOFIHHII, JIJKHDMFGDN BKMBELHDLIN)
	{
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!propertyInfo.CanRead || !propertyInfo.CanWrite)
			{
				continue;
			}
			switch (BKMBELHDLIN)
			{
			case JIJKHDMFGDN.NormalProperty:
			case JIJKHDMFGDN.InheritProperty:
			{
				if (Enum.TryParse<DevelopProperty>(propertyInfo.Name, out var result2) && !LFDMOFIHHII.ContainsKey(result2))
				{
					LFDMOFIHHII.Add(result2, OEOBENLFAFH.FIJPPBJPBFB<T, int>(propertyInfo));
				}
				break;
			}
			case JIJKHDMFGDN.PercentProperty:
			{
				string name = propertyInfo.Name;
				if (KKBJMOPEEMJ.ContainsKey(name) && Enum.TryParse<DevelopProperty>(KKBJMOPEEMJ.get_Item(name), out var result) && !LFDMOFIHHII.ContainsKey(result))
				{
					LFDMOFIHHII.Add(result, OEOBENLFAFH.FIJPPBJPBFB<T, int>(propertyInfo));
				}
				break;
			}
			}
		}
	}

	public static int NDJKIMIILAN(this EnemyBalanceData FHMAHPLLGCK, DevelopProperty PDEEOEDOEGA)
	{
		if (GHGIDFKIOKP.TryGetValue(PDEEOEDOEGA, out var value))
		{
			return value?.GMBACJEEACH(FHMAHPLLGCK) ?? 0;
		}
		return 0;
	}

	public static int EIJJDIDEHFN(this Property EFKLPICPEEE, DevelopProperty IAAFGOJKEDN)
	{
		if (HLKMOLLBMMM.TryGetValue(IAAFGOJKEDN, out var value))
		{
			return value?.GMBACJEEACH(EFKLPICPEEE) ?? 0;
		}
		return 0;
	}

	private static string OGDHPKOKGOO(string EFBNCCHMFCE)
	{
		string[] array = EFBNCCHMFCE.Split(CGNKFDCJAJD);
		string text = "";
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			char[] array3 = array2[i].ToCharArray();
			array3[0] = char.ToUpper(array3[0]);
			for (int j = 1; j < array3.Length; j++)
			{
				array3[j] = char.ToLower(array3[j]);
			}
			text += new string(array3);
		}
		return text;
	}

	public static int NDJKIMIILAN(this InheritProperty EFKLPICPEEE, DevelopProperty IAAFGOJKEDN)
	{
		if (MLAJAGDLILD.TryGetValue(IAAFGOJKEDN, out var value))
		{
			return value?.GMBACJEEACH(EFKLPICPEEE) ?? 0;
		}
		return 0;
	}

	public static void DINPBADKNJN()
	{
		GLGAELDFPAB();
		JJLLEBJODID();
		FJMODFIKJHJ();
	}

	public static bool JKGJFJLBMNB(this Property EFKLPICPEEE, DevelopProperty IAAFGOJKEDN)
	{
		return HLKMOLLBMMM.ContainsKey(IAAFGOJKEDN);
	}
}
