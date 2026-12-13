using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Utility;

public class LocalConfigData
{
	public bool MusicOn = true;

	public bool SoundOn = true;

	public bool VoiceOn = true;

	public float MusicVolume = -1f;

	public float SoundVolumn = -1f;

	public float VoiceVolume = -1f;

	public int[] RecentLoginServerIDs;

	public bool PowerSaveModeOn;

	public bool ScreenRecordOn;

	public bool ColorWeaknessOn;

	public bool Energy;

	public bool Delegate;

	public string AccountName = string.Empty;

	public string Password = string.Empty;

	public Dictionary<string, DateTime> ChatComplaintPlayers;

	public int AdvertiseMode;

	public int LoginVideoId = 9999997;

	public int LoginVideoForceChangeFlag;

	public bool GetColorWeakness()
	{
		return ColorWeaknessOn;
	}

	public void SetColorWeakness(bool _1)
	{
		if (_1 != ColorWeaknessOn)
		{
			ColorWeaknessOn = _1;
			Singleton<EventManager>.Instance._0024RNb(EventID.ColorWeakness_Change);
		}
	}
}
