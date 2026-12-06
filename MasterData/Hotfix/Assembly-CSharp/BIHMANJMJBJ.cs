using System;
using GF.DarKov.PlayerLighting;
using UnityEngine;

public static class BIHMANJMJBJ
{
	public static bool PLMECNDKEAI(string OAMIGAHCEPF, out DarKovPlayerLightingConfig OHOBGIGFMNL, out string PGJKIKKCAPJ)
	{
		OHOBGIGFMNL = null;
		if (!IHICMKFGLID.BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ))
		{
			return false;
		}
		string text = FFHMEDHDOCG.MDODBGLCCBI(OAMIGAHCEPF);
		TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
		if (textAsset == null)
		{
			PGJKIKKCAPJ = "Configuration not found: " + text;
			return false;
		}
		if (!DarKovPlayerLightingConfig.TryDeserializeCurrent(textAsset.text, out OHOBGIGFMNL, out var _) || !string.Equals(OHOBGIGFMNL.sceneName, OAMIGAHCEPF, StringComparison.Ordinal))
		{
			PGJKIKKCAPJ = "Invalid configuration JSON, schema or scene identity: " + text;
			OHOBGIGFMNL = null;
			return false;
		}
		if (OHOBGIGFMNL.schemaVersion == 2 && OHOBGIGFMNL.indoorRegions.Count > 0)
		{
			NPHNCBNECPA.PLMECNDKEAI(OAMIGAHCEPF, out var OHOBGIGFMNL2, out var PGJKIKKCAPJ2);
			foreach (string item in OHOBGIGFMNL.ResolveIndoorRegions(OHOBGIGFMNL2))
			{
				Debug.LogWarning("[DarKovPlayerLighting][Scene=" + OAMIGAHCEPF + "] " + item + " " + PGJKIKKCAPJ2);
			}
		}
		return true;
	}

	public static bool KLFOPOFAHDH(uint PAPNJOHELJJ, out DarKovPlayerLightingConfig OHOBGIGFMNL, out string PGJKIKKCAPJ)
	{
		OHOBGIGFMNL = null;
		PGJKIKKCAPJ = string.Empty;
		if (PAPNJOHELJJ == 0)
		{
			PGJKIKKCAPJ = "当前 StageId 为空";
			return false;
		}
		string text = FFHMEDHDOCG.MDODBGLCCBI(PAPNJOHELJJ);
		TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
		if (textAsset == null)
		{
			PGJKIKKCAPJ = "配置不存在: " + text;
			return false;
		}
		try
		{
			if (!DarKovPlayerLightingConfig.TryDeserializeCurrent(textAsset.text, out OHOBGIGFMNL, out var error))
			{
				PGJKIKKCAPJ = "解析配置失败: " + text + ", " + error;
				OHOBGIGFMNL = null;
				return false;
			}
			if (OHOBGIGFMNL.stageId != PAPNJOHELJJ)
			{
				PGJKIKKCAPJ = $"配置 StageId={OHOBGIGFMNL.stageId} 与请求 StageId={PAPNJOHELJJ} 不一致: {text}";
				OHOBGIGFMNL = null;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "解析配置失败: " + text + ", " + ex.Message;
			OHOBGIGFMNL = null;
			return false;
		}
	}
}
