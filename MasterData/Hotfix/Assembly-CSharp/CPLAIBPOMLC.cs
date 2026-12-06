using System;
using System.Collections.Generic;
using GF.DarKov.PlayerLighting;

public static class CPLAIBPOMLC
{
	public static bool BMAKFEGJBII(List<KHPMDILLBII> EKHPKDCJEEC)
	{
		if (EKHPKDCJEEC == null)
		{
			return false;
		}
		for (int i = 0; i < EKHPKDCJEEC.Count; i++)
		{
			if (EKHPKDCJEEC.get_Item(i).LJGBNPFFJDM == POEFEOBIPJB.Error)
			{
				return true;
			}
		}
		return false;
	}

	private static void IMKMMAJEDCL(string IHCHOJFOAAJ, HashSet<string> CJNGNFKPNBF, string LJOKKHADJFE, List<KHPMDILLBII> PLDNADKNAIA)
	{
		if (string.IsNullOrWhiteSpace(IHCHOJFOAAJ))
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "标识不能为空");
		}
		else if (!CJNGNFKPNBF.Add(IHCHOJFOAAJ))
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "标识重复");
		}
	}

	private static void GOIJNBHMFKJ(List<DarKovPlayerLightingBoxConfig> IKMMIINHKJK, string LJOKKHADJFE, List<KHPMDILLBII> PLDNADKNAIA)
	{
		if (IKMMIINHKJK == null || IKMMIINHKJK.Count == 0)
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "至少需要一个 OBB");
			return;
		}
		HashSet<string> cJNGNFKPNBF = new HashSet<string>();
		for (int i = 0; i < IKMMIINHKJK.Count; i++)
		{
			DarKovPlayerLightingBoxConfig darKovPlayerLightingBoxConfig = IKMMIINHKJK.get_Item(i);
			string text = $"{LJOKKHADJFE}[{i}]";
			if (darKovPlayerLightingBoxConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "OBB 为空");
				continue;
			}
			IMKMMAJEDCL(darKovPlayerLightingBoxConfig.id, cJNGNFKPNBF, text + ".id", PLDNADKNAIA);
			if (darKovPlayerLightingBoxConfig.size.x <= 0f || darKovPlayerLightingBoxConfig.size.y <= 0f || darKovPlayerLightingBoxConfig.size.z <= 0f)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".size", "OBB 尺寸必须全部大于 0");
			}
		}
	}

	public static List<KHPMDILLBII> PDEGLHNPKNJ(DarKovPlayerLightingConfig OHOBGIGFMNL, string ALLPIJAAKPC)
	{
		List<KHPMDILLBII> list = new List<KHPMDILLBII>();
		if (OHOBGIGFMNL == null)
		{
			EHPHMEKJBAD(list, "config", "配置为空");
			return list;
		}
		OHOBGIGFMNL.EnsureDefaults();
		if (!DarKovPlayerLightingConfig.IsSupportedSchemaVersion(OHOBGIGFMNL.schemaVersion))
		{
			EHPHMEKJBAD(list, "schemaVersion", $"不支持的配置版本 {OHOBGIGFMNL.schemaVersion}");
		}
		if (!IHICMKFGLID.BBANAEOCGGG(ALLPIJAAKPC, out var PGJKIKKCAPJ))
		{
			EHPHMEKJBAD(list, "sceneName", PGJKIKKCAPJ);
		}
		if (!string.Equals(OHOBGIGFMNL.sceneName, ALLPIJAAKPC, StringComparison.Ordinal))
		{
			EHPHMEKJBAD(list, "sceneName", "配置场景 " + OHOBGIGFMNL.sceneName + " 与当前 Scene key " + ALLPIJAAKPC + " 不一致");
		}
		OMGBHGKMPDP(OHOBGIGFMNL.shadowSettings, list);
		KIKKPOBBJPI(OHOBGIGFMNL.indoorRegions, list);
		if (OHOBGIGFMNL.schemaVersion == 2 && OHOBGIGFMNL.indoorRegions != null)
		{
			for (int i = 0; i < OHOBGIGFMNL.indoorRegions.Count; i++)
			{
				DarKovPlayerLightingRegionConfig darKovPlayerLightingRegionConfig = OHOBGIGFMNL.indoorRegions.get_Item(i);
				if (darKovPlayerLightingRegionConfig != null && (string.IsNullOrWhiteSpace(darKovPlayerLightingRegionConfig.regionId) || darKovPlayerLightingRegionConfig.boxes == null || darKovPlayerLightingRegionConfig.boxes.Count == 0))
				{
					EHPHMEKJBAD(list, $"indoorRegions[{i}].regionId", "公共室内区域引用无效或几何不可用");
				}
			}
		}
		return list;
	}

	private static void LNFMMEIKOIJ(float IMBDBDFDNLH, string LJOKKHADJFE, List<KHPMDILLBII> PLDNADKNAIA)
	{
		if (float.IsNaN(IMBDBDFDNLH) || float.IsInfinity(IMBDBDFDNLH))
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "Shadow 参数必须是有限数");
		}
		else if (IMBDBDFDNLH < 0f || IMBDBDFDNLH > 1f)
		{
			EHPHMEKJBAD(PLDNADKNAIA, LJOKKHADJFE, "Shadow 参数必须位于 [0,1]");
		}
	}

	private static void OMGBHGKMPDP(DarKovPlayerLightingShadowSettings JLGHAFBMMJN, List<KHPMDILLBII> PLDNADKNAIA)
	{
		if (JLGHAFBMMJN == null)
		{
			EHPHMEKJBAD(PLDNADKNAIA, "shadowSettings", "Player Shadow 配置为空");
			return;
		}
		LNFMMEIKOIJ(JLGHAFBMMJN.playerShadowStrength, "shadowSettings.playerShadowStrength", PLDNADKNAIA);
		LNFMMEIKOIJ(JLGHAFBMMJN.indoorBakedGIShadowStrength, "shadowSettings.indoorBakedGIShadowStrength", PLDNADKNAIA);
	}

	public static List<KHPMDILLBII> DPDOMOFBFAB(DarKovPlayerLightingConfig OHOBGIGFMNL, uint LDMFHALCHMD = 0u, string KFDLDBJEKKP = null)
	{
		List<KHPMDILLBII> list = new List<KHPMDILLBII>();
		if (OHOBGIGFMNL == null)
		{
			EHPHMEKJBAD(list, "config", "配置为空");
			return list;
		}
		OHOBGIGFMNL.EnsureDefaults();
		if (!DarKovPlayerLightingConfig.IsSupportedSchemaVersion(OHOBGIGFMNL.schemaVersion))
		{
			EHPHMEKJBAD(list, "schemaVersion", $"不支持的配置版本 {OHOBGIGFMNL.schemaVersion}");
		}
		if (OHOBGIGFMNL.stageId == 0)
		{
			EHPHMEKJBAD(list, "stageId", "StageId 必须大于 0");
		}
		if (LDMFHALCHMD != 0 && OHOBGIGFMNL.stageId != LDMFHALCHMD)
		{
			EHPHMEKJBAD(list, "stageId", $"配置 StageId={OHOBGIGFMNL.stageId} 与当前 StageId={LDMFHALCHMD} 不一致");
		}
		if (string.IsNullOrWhiteSpace(OHOBGIGFMNL.sceneName))
		{
			EHPHMEKJBAD(list, "sceneName", "sceneName 不能为空");
		}
		if (!string.IsNullOrEmpty(KFDLDBJEKKP) && !string.Equals(OHOBGIGFMNL.sceneName, KFDLDBJEKKP, StringComparison.Ordinal))
		{
			EHPHMEKJBAD(list, "sceneName", "配置场景 " + OHOBGIGFMNL.sceneName + " 与当前 Stage 场景 " + KFDLDBJEKKP + " 不一致");
		}
		OMGBHGKMPDP(OHOBGIGFMNL.shadowSettings, list);
		KIKKPOBBJPI(OHOBGIGFMNL.indoorRegions, list);
		return list;
	}

	private static void KIKKPOBBJPI(List<DarKovPlayerLightingRegionConfig> NKJJGLOLOFM, List<KHPMDILLBII> PLDNADKNAIA)
	{
		if (NKJJGLOLOFM == null)
		{
			return;
		}
		HashSet<string> cJNGNFKPNBF = new HashSet<string>();
		for (int i = 0; i < NKJJGLOLOFM.Count; i++)
		{
			DarKovPlayerLightingRegionConfig darKovPlayerLightingRegionConfig = NKJJGLOLOFM.get_Item(i);
			string text = $"indoorRegions[{i}]";
			if (darKovPlayerLightingRegionConfig == null)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text, "Region 为空");
				continue;
			}
			IMKMMAJEDCL(darKovPlayerLightingRegionConfig.id, cJNGNFKPNBF, text + ".id", PLDNADKNAIA);
			if (darKovPlayerLightingRegionConfig.transitionTime < 0f)
			{
				EHPHMEKJBAD(PLDNADKNAIA, text + ".transitionTime", "过渡时间不能小于 0");
			}
			GOIJNBHMFKJ(darKovPlayerLightingRegionConfig.boxes, text + ".boxes", PLDNADKNAIA);
		}
	}

	private static void EHPHMEKJBAD(List<KHPMDILLBII> PLDNADKNAIA, string LJOKKHADJFE, string DKMPBDOFJNA)
	{
		PLDNADKNAIA.Add(new KHPMDILLBII(POEFEOBIPJB.Error, LJOKKHADJFE, DKMPBDOFJNA));
	}
}
