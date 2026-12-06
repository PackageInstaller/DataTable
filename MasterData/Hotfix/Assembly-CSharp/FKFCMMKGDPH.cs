using CommonFrameWork;
using UnityEngine;

public static class FKFCMMKGDPH
{
	public const string HPIBGADOGEN = "_LevelNode";

	public const string FIEAKABBNLL = "_LevelNode.prefab";

	public const string OFJHNJDAPEK = "_LevelNode(Clone)";

	public static string GGPNPIPIGGG(string IGCJFEMAFAG)
	{
		return "Assets/ConfigPrefab/DarKov/LevelNode/" + IGCJFEMAFAG + "_LevelNode.prefab";
	}

	public static GameObject GHHMGPGKEBD(string IGCJFEMAFAG, Vector3 HIBJHKBGELE)
	{
		string text = FGOAJKHCOFK();
		if (!string.IsNullOrEmpty(IGCJFEMAFAG))
		{
			string text2 = GGPNPIPIGGG(IGCJFEMAFAG);
			if (Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text2))
			{
				text = text2;
			}
		}
		GameObject gameObject = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(text);
		if (gameObject == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[LevelNode] prefab missing: " + text);
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		gameObject2.name = "_LevelNode(Clone)";
		gameObject2.transform.position = HIBJHKBGELE;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Scene);
		return gameObject2;
	}

	public static string FGOAJKHCOFK()
	{
		return "Assets/ConfigPrefab/DarKov/LevelNode/_LevelNode.prefab";
	}
}
