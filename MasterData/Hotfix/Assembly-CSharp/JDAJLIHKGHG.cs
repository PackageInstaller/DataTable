using System;
using GF.DarKov.Nav;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class JDAJLIHKGHG
{
	public const string NGECPGJGGNN = "Assets/ArtsResource/Scene/ES/{0}/Common";

	public const string CLFJHKPJCNM = "Assets/ArtsResource/Scene/ES/{0}/Common/Nav.prefab";

	public const string CELMADNFGEG = "Assets/ArtsResource/Scene/ES/{0}/Common/RecastNav.prefab";

	public const string FNIAMGJKGIC = "Assets/ArtsResource/Scene/ES/{0}/Common/RecastNav.bytes";

	private static RecastNavData IAOGLLPHLGP;

	private static string POJMDEEICON;

	public static RecastNavData FABMMKGEBPG()
	{
		if (IAOGLLPHLGP != null && IAOGLLPHLGP.navmeshData != null)
		{
			return IAOGLLPHLGP;
		}
		RecastNavData recastNavData = UnityEngine.Object.FindObjectOfType<RecastNavData>();
		if (recastNavData != null && recastNavData.navmeshData != null)
		{
			return recastNavData;
		}
		return DNKICOCLBHA(KLDEALEHDHI(SceneManager.GetActiveScene()));
	}

	private static RecastNavData CDOIBKFDFNC(string LJOKKHADJFE)
	{
		GameObject gameObject = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(LJOKKHADJFE);
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.GetComponent<RecastNavData>();
	}

	public static RecastNavData DNKICOCLBHA(string IGCJFEMAFAG)
	{
		IAOGLLPHLGP = CDOIBKFDFNC($"Assets/ArtsResource/Scene/ES/{IGCJFEMAFAG}/Common/RecastNav.prefab");
		POJMDEEICON = IGCJFEMAFAG;
		if (IAOGLLPHLGP == null && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Nav))
		{
			Debug.Log("[RecastNav] 场景 \"" + IGCJFEMAFAG + "\" 没有 Recast 寻路数据(路径约定: " + $"Assets/ArtsResource/Scene/ES/{IGCJFEMAFAG}/Common/RecastNav.prefab" + ")");
		}
		return IAOGLLPHLGP;
	}

	public static string KLDEALEHDHI(Scene NKLOIHCAJOG)
	{
		string path = NKLOIHCAJOG.path;
		if (!string.IsNullOrEmpty(path))
		{
			int num = path.IndexOf("/Scene/ES/", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				int num2 = num + "/Scene/ES/".Length;
				int num3 = path.IndexOf('/', num2);
				if (num3 > num2)
				{
					return path.Substring(num2, num3 - num2);
				}
			}
		}
		return NKLOIHCAJOG.name;
	}

	public static void NIJCKENBIHJ()
	{
		IAOGLLPHLGP = null;
		POJMDEEICON = null;
	}
}
