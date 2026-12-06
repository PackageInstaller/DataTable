using System;
using GF.DarKov.EnvironmentAudio;
using UnityEngine;

public static class JHABCNAKKML
{
	public static bool PLMECNDKEAI(string OAMIGAHCEPF, out DarKovEnvironmentAudioConfig OHOBGIGFMNL, out string PGJKIKKCAPJ)
	{
		OHOBGIGFMNL = null;
		if (!OLCGCEBEIBO.BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ))
		{
			return false;
		}
		string text = FFHMEDHDOCG.DFMAJNGFHOI(OAMIGAHCEPF);
		try
		{
			TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
			if (textAsset == null)
			{
				PGJKIKKCAPJ = "Configuration not found: " + text;
				return false;
			}
			if (!DarKovEnvironmentAudioConfig.TryDeserializeCurrent(textAsset.text, out OHOBGIGFMNL, out var error))
			{
				PGJKIKKCAPJ = "Invalid configuration JSON or schema: " + text + ". " + error;
				return false;
			}
			if (!string.Equals(OHOBGIGFMNL.sceneName, OAMIGAHCEPF, StringComparison.Ordinal))
			{
				PGJKIKKCAPJ = "Configuration sceneName=" + OHOBGIGFMNL.sceneName + " does not match Scene key=" + OAMIGAHCEPF + ": " + text;
				OHOBGIGFMNL = null;
				return false;
			}
			if (OHOBGIGFMNL.schemaVersion == 5 && OHOBGIGFMNL.rooms.Count > 0)
			{
				NPHNCBNECPA.PLMECNDKEAI(OAMIGAHCEPF, out var OHOBGIGFMNL2, out var PGJKIKKCAPJ2);
				foreach (string item in OHOBGIGFMNL.ResolveIndoorRegions(OHOBGIGFMNL2))
				{
					Debug.LogWarning("[DarKovEnvironmentAudio][Scene=" + OAMIGAHCEPF + "] " + item + " " + PGJKIKKCAPJ2);
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			OHOBGIGFMNL = null;
			PGJKIKKCAPJ = "Failed to load configuration: " + text + ", " + ex.Message;
			return false;
		}
	}

	public static bool KLFOPOFAHDH(uint PAPNJOHELJJ, out DarKovEnvironmentAudioConfig OHOBGIGFMNL, out string PGJKIKKCAPJ)
	{
		OHOBGIGFMNL = null;
		PGJKIKKCAPJ = string.Empty;
		if (PAPNJOHELJJ == 0)
		{
			PGJKIKKCAPJ = "当前 StageId 为空";
			return false;
		}
		string text = FFHMEDHDOCG.ENEIGNIPMAG(PAPNJOHELJJ);
		TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
		if (textAsset == null)
		{
			PGJKIKKCAPJ = "配置不存在: " + text;
			return false;
		}
		try
		{
			if (!DarKovEnvironmentAudioConfig.TryDeserializeCurrent(textAsset.text, out OHOBGIGFMNL, out var error))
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
