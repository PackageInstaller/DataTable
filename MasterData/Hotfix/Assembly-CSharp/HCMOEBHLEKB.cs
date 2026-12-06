using System.Text.RegularExpressions;
using UnityEngine.UI;

public static class HCMOEBHLEKB
{
	public static void JGOFGBGIEGH(this Text NKBLLIDEIHL, string EFAOABPGIJN, float GMLNMKJCLGK = 0.05f, TypeTextComponent.DBFHJJDPDNH NBMEINEPCOJ = null)
	{
		TypeTextComponent typeTextComponent = NKBLLIDEIHL.GetComponent<TypeTextComponent>();
		if (typeTextComponent == null)
		{
			typeTextComponent = NKBLLIDEIHL.gameObject.AddComponent<TypeTextComponent>();
		}
		typeTextComponent.MEGBENKDIPG(EFAOABPGIJN, GMLNMKJCLGK);
		typeTextComponent.DJELJJKIDAO(NBMEINEPCOJ);
	}

	public static string LEMMDIDJDFG(string EFAOABPGIJN)
	{
		string pattern = "<.*?>";
		return Regex.Replace(EFAOABPGIJN, pattern, string.Empty);
	}

	public static bool CHNPMKAMKOE(this Text NKBLLIDEIHL)
	{
		TypeTextComponent typeTextComponent = NKBLLIDEIHL.GetComponent<TypeTextComponent>();
		if (typeTextComponent == null)
		{
			typeTextComponent = NKBLLIDEIHL.gameObject.AddComponent<TypeTextComponent>();
		}
		return typeTextComponent.CHNPMKAMKOE();
	}

	public static int EDAIJGIOKJC(string EFAOABPGIJN)
	{
		string pattern = "<.*?>";
		return Regex.Replace(EFAOABPGIJN, pattern, string.Empty).Length;
	}

	public static void BBCPBFDBLBM(this Text NKBLLIDEIHL)
	{
		TypeTextComponent typeTextComponent = NKBLLIDEIHL.GetComponent<TypeTextComponent>();
		if (typeTextComponent == null)
		{
			typeTextComponent = NKBLLIDEIHL.gameObject.AddComponent<TypeTextComponent>();
		}
		typeTextComponent.isFinished = false;
	}

	public static void PHKFMLONHPL(this Text NKBLLIDEIHL)
	{
		TypeTextComponent typeTextComponent = NKBLLIDEIHL.GetComponent<TypeTextComponent>();
		if (typeTextComponent == null)
		{
			typeTextComponent = NKBLLIDEIHL.gameObject.AddComponent<TypeTextComponent>();
		}
		typeTextComponent.PHKFMLONHPL();
		typeTextComponent.isFinished = true;
	}

	public static bool ANCLLGMIGPE(this Text NKBLLIDEIHL)
	{
		TypeTextComponent typeTextComponent = NKBLLIDEIHL.GetComponent<TypeTextComponent>();
		if (typeTextComponent == null)
		{
			typeTextComponent = NKBLLIDEIHL.gameObject.AddComponent<TypeTextComponent>();
		}
		return typeTextComponent.isFinished;
	}
}
