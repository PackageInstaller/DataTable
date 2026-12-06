using System;
using System.Globalization;
using UnityEngine;

internal static class COENBJAJIHK
{
	private const int JEJIDGGADDJ = 1;

	public static bool JJGMGPPKDDG(string MCKHOKCGENJ, out BJGJCOHLBAE JJHIEGJDPCP)
	{
		JJHIEGJDPCP = default;
		if (string.IsNullOrEmpty(MCKHOKCGENJ))
		{
			return false;
		}
		try
		{
			PlayerDetailsMapMarkerTrackSaveData playerDetailsMapMarkerTrackSaveData = JsonUtility.FromJson<PlayerDetailsMapMarkerTrackSaveData>(MCKHOKCGENJ);
			return playerDetailsMapMarkerTrackSaveData != null && playerDetailsMapMarkerTrackSaveData.Version == 1 && BJGJCOHLBAE.HLCMLHODOEA((GMKOGKNBNCK)playerDetailsMapMarkerTrackSaveData.PointType, (LCMMKKCAJMI)playerDetailsMapMarkerTrackSaveData.SourceKind, playerDetailsMapMarkerTrackSaveData.SourceId, out JJHIEGJDPCP);
		}
		catch (Exception)
		{
			JJHIEGJDPCP = default;
			return false;
		}
	}

	public static string NDOOMPLEEBK(BJGJCOHLBAE JJHIEGJDPCP)
	{
		if (!JJHIEGJDPCP.AFFJPPPMDLD)
		{
			return string.Empty;
		}
		return JsonUtility.ToJson(new PlayerDetailsMapMarkerTrackSaveData
		{
			Version = 1,
			PointType = (int)JJHIEGJDPCP.AFCKCGOPEPP,
			SourceKind = (int)JJHIEGJDPCP.DKGIBBBELLD,
			SourceId = JJHIEGJDPCP.PMFHNCIIDAG.ToString(CultureInfo.InvariantCulture)
		});
	}
}
