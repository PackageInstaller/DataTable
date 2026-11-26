using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDMediaPackExtend
{
	public static Dictionary<int, int> GetSfxConfig(this TDMediaPack td)
	{
		return td.sfxConfig;
	}

	public static string GetVfxPrefab(this TDMediaPack td, int index)
	{
		string[] vfxPrefab = td.vfxPrefab;
		if (vfxPrefab == null || vfxPrefab.Length <= index)
		{
			return string.Empty;
		}
		return vfxPrefab[index];
	}

	public static string GetSfxName(this TDMediaPack td, bool isMainControl)
	{
		if (Application.isMobilePlatform && !isMainControl)
		{
			return null;
		}
		if (!isMainControl)
		{
			return td.sfxName3P;
		}
		return td.sfxName;
	}
}
