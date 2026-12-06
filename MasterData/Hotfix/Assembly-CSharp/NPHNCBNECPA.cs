using System;
using GF.DarKov.IndoorRegion;
using UnityEngine;

public static class NPHNCBNECPA
{
	public static bool PLMECNDKEAI(string OAMIGAHCEPF, out DarKovIndoorRegionConfig OHOBGIGFMNL, out string PGJKIKKCAPJ)
	{
		OHOBGIGFMNL = null;
		if (!ACEIBCFJFLL.BBANAEOCGGG(OAMIGAHCEPF, out PGJKIKKCAPJ))
		{
			return false;
		}
		string text = FFHMEDHDOCG.BKKOKLDHBCC(OAMIGAHCEPF);
		try
		{
			TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text);
			if (textAsset == null)
			{
				PGJKIKKCAPJ = "Indoor region configuration not found: " + text;
				return false;
			}
			if (!DarKovIndoorRegionConfig.TryDeserializeCurrent(textAsset.text, out OHOBGIGFMNL, out PGJKIKKCAPJ))
			{
				return false;
			}
			if (!string.Equals(OHOBGIGFMNL.sceneName, OAMIGAHCEPF, StringComparison.Ordinal))
			{
				OHOBGIGFMNL = null;
				PGJKIKKCAPJ = "Indoor region scene identity does not match: " + text;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			OHOBGIGFMNL = null;
			PGJKIKKCAPJ = "Failed to load indoor regions: " + text + ", " + ex.Message;
			return false;
		}
	}
}
