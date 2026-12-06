using System;
using System.Collections.Generic;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class DGAKHINIGEH
{
	private readonly Dictionary<uint, DarKovCutsceneData> CHKLBPEMAAL = new Dictionary<uint, DarKovCutsceneData>(8);

	public void NIJCKENBIHJ()
	{
		CHKLBPEMAAL.Clear();
	}

	public bool KLFOPOFAHDH(uint IHCHOJFOAAJ, out DarKovCutsceneData DMLAAAJAFLL, out string PGJKIKKCAPJ)
	{
		DMLAAAJAFLL = null;
		PGJKIKKCAPJ = string.Empty;
		if (IHCHOJFOAAJ == 0)
		{
			PGJKIKKCAPJ = "cutscene id is 0";
			return false;
		}
		if (CHKLBPEMAAL.TryGetValue(IHCHOJFOAAJ, out DMLAAAJAFLL) && DMLAAAJAFLL != null)
		{
			return true;
		}
		string text = FFHMEDHDOCG.AABEKHOAHHM(IHCHOJFOAAJ);
		TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
		if (textAsset == null)
		{
			PGJKIKKCAPJ = "cutscene json not found, path=" + text;
			return false;
		}
		string text2 = textAsset.text;
		PBBDCHLHEGL.DEAGFOOGAHP(textAsset);
		if (string.IsNullOrEmpty(text2))
		{
			PGJKIKKCAPJ = "cutscene json empty, path=" + text;
			return false;
		}
		try
		{
			DMLAAAJAFLL = JsonUtility.FromJson<DarKovCutsceneData>(text2);
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "cutscene json parse failed, path=" + text + ", err=" + ex.Message;
			DMLAAAJAFLL = null;
			return false;
		}
		if (DMLAAAJAFLL == null)
		{
			PGJKIKKCAPJ = "cutscene json deserialized to null, path=" + text;
			return false;
		}
		DMLAAAJAFLL.id = IHCHOJFOAAJ;
		CHKLBPEMAAL.set_Item(IHCHOJFOAAJ, DMLAAAJAFLL);
		return true;
	}
}
