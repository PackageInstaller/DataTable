using System;
using System.Collections.Generic;
using System.IO;
using AVG3D.Common;
using UnityEngine;

public static class OFKNNADBBEH
{
	private static HashSet<int> EABGJJJGOAO;

	private static bool BFFJPKDPDLH;

	private static HashSet<int> GNPJCOOPJKG()
	{
		string path = CKCIFMPFGID();
		if (!File.Exists(path))
		{
			return new HashSet<int>();
		}
		try
		{
			string text = File.ReadAllText(path);
			if (string.IsNullOrEmpty(text))
			{
				return new HashSet<int>();
			}
			AVG3DRaycastFurnitureWhitelistData aVG3DRaycastFurnitureWhitelistData = JsonUtility.FromJson<AVG3DRaycastFurnitureWhitelistData>(text);
			if (aVG3DRaycastFurnitureWhitelistData == null || aVG3DRaycastFurnitureWhitelistData.furnitureIds == null)
			{
				return new HashSet<int>();
			}
			return new HashSet<int>(aVG3DRaycastFurnitureWhitelistData.furnitureIds);
		}
		catch (Exception ex)
		{
			Debug.LogError("读取射线检测家具白名单失败: " + ex);
			return new HashSet<int>();
		}
	}

	public static void OKHHPCNMIAC()
	{
		EABGJJJGOAO = GNPJCOOPJKG();
		BFFJPKDPDLH = true;
	}

	public static string GNILMBKOJGK()
	{
		return "Assets/AVG3D/Config/Result/RaycastFurnitureWhitelist.json";
	}

	public static bool IHGCLIIHMKD(int FCPGFIFHLFO)
	{
		return HCNACLAIJAB().Contains(FCPGFIFHLFO);
	}

	public static string CKCIFMPFGID()
	{
		return Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Assets/AVG3D/Config/Result/RaycastFurnitureWhitelist.json");
	}

	public static HashSet<int> HCNACLAIJAB()
	{
		if (BFFJPKDPDLH && EABGJJJGOAO != null)
		{
			return EABGJJJGOAO;
		}
		EABGJJJGOAO = GNPJCOOPJKG();
		BFFJPKDPDLH = true;
		return EABGJJJGOAO;
	}
}
