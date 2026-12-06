using System;
using System.Collections.Generic;
using GF.DarKov.IndoorRegion;

public static class JKNPCEIAHPC
{
	public static bool BMAKFEGJBII(List<JGLBIJBMODM> EKHPKDCJEEC)
	{
		return EKHPKDCJEEC?.Exists((JGLBIJBMODM x) => x.LJGBNPFFJDM == DNMAGLAGKHN.Error) ?? false;
	}

	private static bool INHPOOJPCNB(DarKovIndoorFloat3 IMBDBDFDNLH)
	{
		if (INHPOOJPCNB(IMBDBDFDNLH.x) && INHPOOJPCNB(IMBDBDFDNLH.y))
		{
			return INHPOOJPCNB(IMBDBDFDNLH.z);
		}
		return false;
	}

	public static bool KABPPECBFNI(DarKovIndoorRegionDefinition OFFJPDGKNDL, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = "Indoor region ID or geometry is invalid.";
		if (OFFJPDGKNDL == null || string.IsNullOrWhiteSpace(OFFJPDGKNDL.id) || OFFJPDGKNDL.boxes == null || OFFJPDGKNDL.boxes.Count == 0)
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (DarKovIndoorBoxConfig box in OFFJPDGKNDL.boxes)
		{
			if (box == null || string.IsNullOrWhiteSpace(box.id) || !hashSet.Add(box.id) || !INHPOOJPCNB(box.center) || !INHPOOJPCNB(box.size) || !INHPOOJPCNB(box.rotationEuler) || box.size.x <= 0f || box.size.y <= 0f || box.size.z <= 0f)
			{
				return false;
			}
		}
		PGJKIKKCAPJ = string.Empty;
		return true;
	}

	private static bool INHPOOJPCNB(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	public static List<JGLBIJBMODM> PDEGLHNPKNJ(DarKovIndoorRegionConfig OHOBGIGFMNL, string OAMIGAHCEPF)
	{
		List<JGLBIJBMODM> list = new List<JGLBIJBMODM>();
		if (OHOBGIGFMNL == null)
		{
			list.Add(new JGLBIJBMODM("config", "配置为空"));
			return list;
		}
		OHOBGIGFMNL.EnsureDefaults();
		if (!ACEIBCFJFLL.BBANAEOCGGG(OAMIGAHCEPF, out var PGJKIKKCAPJ))
		{
			list.Add(new JGLBIJBMODM("sceneName", PGJKIKKCAPJ));
		}
		if (!string.Equals(OHOBGIGFMNL.sceneName, OAMIGAHCEPF, StringComparison.Ordinal))
		{
			list.Add(new JGLBIJBMODM("sceneName", "配置与 Scene key 不一致"));
		}
		if (OHOBGIGFMNL.schemaVersion != 1)
		{
			list.Add(new JGLBIJBMODM("schemaVersion", "配置版本不受支持"));
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		for (int i = 0; i < OHOBGIGFMNL.regions.Count; i++)
		{
			DarKovIndoorRegionDefinition darKovIndoorRegionDefinition = OHOBGIGFMNL.regions.get_Item(i);
			if (!KABPPECBFNI(darKovIndoorRegionDefinition, out PGJKIKKCAPJ))
			{
				list.Add(new JGLBIJBMODM($"regions[{i}]", PGJKIKKCAPJ));
			}
			if (darKovIndoorRegionDefinition != null && !hashSet.Add(darKovIndoorRegionDefinition.id ?? string.Empty))
			{
				list.Add(new JGLBIJBMODM($"regions[{i}].id", "区域 ID 重复"));
			}
		}
		return list;
	}
}
