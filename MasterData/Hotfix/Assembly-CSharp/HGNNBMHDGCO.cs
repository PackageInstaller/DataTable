using System.Collections.Generic;
using DayNightWeather;

public static class HGNNBMHDGCO
{
	public struct ENJOBIPJJOJ
	{
		public bool MEDMEBJJNHF;

		public string DFOLFFDEBGF;

		public string NENLAPFHDKJ;

		public TimeWeatherSetting CKNFBMKHKPC;

		public TimeWeatherSetting KKHMBLCBNBO;

		public float GKMIOCEDNDN;
	}

	private static bool LFKCLLDBILL(float CHELPAKEKJD, float EKPMHKMLOEB, float IAPOHFABMKD)
	{
		if (IAPOHFABMKD <= 24f)
		{
			if (CHELPAKEKJD >= EKPMHKMLOEB)
			{
				return CHELPAKEKJD < IAPOHFABMKD;
			}
			return false;
		}
		if (!(CHELPAKEKJD >= EKPMHKMLOEB))
		{
			return CHELPAKEKJD < IAPOHFABMKD - 24f;
		}
		return true;
	}

	public static float HDGKHAIIDFN(float CHELPAKEKJD)
	{
		while (CHELPAKEKJD < 0f)
		{
			CHELPAKEKJD += 24f;
		}
		while (CHELPAKEKJD >= 24f)
		{
			CHELPAKEKJD -= 24f;
		}
		return CHELPAKEKJD;
	}

	public static bool CNLIKIMLMEE(DayNightWeatherProfileSO EMFHHFBJIBH, float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED, out ENJOBIPJJOJ PLDNADKNAIA)
	{
		PLDNADKNAIA = default;
		if (EMFHHFBJIBH == null)
		{
			return false;
		}
		List<PhaseDefinition> phaseDefinitions = EMFHHFBJIBH.phaseDefinitions;
		if (phaseDefinitions == null || phaseDefinitions.Count == 0)
		{
			return false;
		}
		CHELPAKEKJD = HDGKHAIIDFN(CHELPAKEKJD);
		int count = phaseDefinitions.Count;
		for (int i = 0; i < count; i++)
		{
			PhaseDefinition phaseDefinition = phaseDefinitions.get_Item(i);
			PhaseDefinition phaseDefinition2 = phaseDefinitions.get_Item((i + 1) % count);
			if (phaseDefinition == null || phaseDefinition2 == null)
			{
				continue;
			}
			float anchorHour = phaseDefinition.anchorHour;
			float num = ((i == count - 1) ? (phaseDefinitions.get_Item(0).anchorHour + 24f) : phaseDefinition2.anchorHour);
			if (LFKCLLDBILL(CHELPAKEKJD, anchorHour, num))
			{
				TimeWeatherSetting timeWeatherSetting = EMFHHFBJIBH.JFEMOLAGPKP(phaseDefinition.id, APHNAKNEGED);
				TimeWeatherSetting timeWeatherSetting2 = EMFHHFBJIBH.JFEMOLAGPKP(phaseDefinition2.id, APHNAKNEGED);
				PLDNADKNAIA.MEDMEBJJNHF = true;
				PLDNADKNAIA.DFOLFFDEBGF = phaseDefinition.id;
				PLDNADKNAIA.NENLAPFHDKJ = phaseDefinition2.id;
				PLDNADKNAIA.CKNFBMKHKPC = timeWeatherSetting;
				PLDNADKNAIA.KKHMBLCBNBO = timeWeatherSetting2;
				if (timeWeatherSetting == null || timeWeatherSetting2 == null)
				{
					return false;
				}
				float iFAGJKJMGBH = num - anchorHour;
				float kNMCGJAEHNB = ((CHELPAKEKJD >= anchorHour) ? (CHELPAKEKJD - anchorHour) : (24f - anchorHour + CHELPAKEKJD));
				PLDNADKNAIA.GKMIOCEDNDN = EMFHHFBJIBH.NJIBNOIJJDH(kNMCGJAEHNB, iFAGJKJMGBH);
				return true;
			}
		}
		return false;
	}
}
