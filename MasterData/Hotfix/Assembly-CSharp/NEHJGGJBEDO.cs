using CommonFrameWork;

public class NEHJGGJBEDO : Singleton<NEHJGGJBEDO>
{
	private const string HKCFEDFDCPH = "AVGSetting/SubtitlesSpeed";

	private const string MILHPFFODAE = "Assets/Utage/BuildResources/AVGSubtitlesSpeedSetting.asset";

	private AVGSubtitlesSpeed HCNECKINELP;

	public static int EDGAIPJLBJO
	{
		get
		{
			if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF == null)
			{
				Singleton<NEHJGGJBEDO>.MJOMJIHFBFF = new NEHJGGJBEDO();
			}
			if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP == null)
			{
				Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.IJHBLBJLCHB();
			}
			if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP != null)
			{
				return Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP.MinSpeed;
			}
			return 10;
		}
	}

	public static int BIFFBGBMLDE
	{
		get
		{
			if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF == null)
			{
				Singleton<NEHJGGJBEDO>.MJOMJIHFBFF = new NEHJGGJBEDO();
			}
			if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP == null)
			{
				Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.IJHBLBJLCHB();
			}
			if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP != null)
			{
				return Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP.MaxSpeed;
			}
			return 100;
		}
	}

	public static void ANNMHDHFJCK(int IMBDBDFDNLH)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("AVGSetting/SubtitlesSpeed", IMBDBDFDNLH);
	}

	public static int OBMOBGIMDIG()
	{
		int num = PGCDLFJOLEL.OOCOIBFDPPE("AVGSetting/SubtitlesSpeed");
		if (num == 0 && GameRoot.Instance != null)
		{
			return CBLDDEDLAKD(GameRoot.Instance.LanguageType);
		}
		return num;
	}

	public static int CBLDDEDLAKD(DMKMMCGGAKC GGJODPLAGIM)
	{
		if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF == null)
		{
			Singleton<NEHJGGJBEDO>.MJOMJIHFBFF = new NEHJGGJBEDO();
		}
		if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP == null)
		{
			Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.IJHBLBJLCHB();
		}
		if (Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP != null && Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP.LanguageOverrides != null)
		{
			foreach (AVGSubtitlesSpeed.Config languageOverride in Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP.LanguageOverrides)
			{
				if (languageOverride.Language == GGJODPLAGIM)
				{
					return languageOverride.Speed;
				}
			}
			return Singleton<NEHJGGJBEDO>.MJOMJIHFBFF.HCNECKINELP.DefaultSpeed;
		}
		return 30;
	}

	public static void ANNMHDHFJCK(float IMBDBDFDNLH)
	{
		PGCDLFJOLEL.JLMFMPLFJFL("AVGSetting/SubtitlesSpeed", (int)CGEMHMDNGBH.AFNKAFAGNIB(EDGAIPJLBJO, BIFFBGBMLDE, IMBDBDFDNLH));
	}

	public static void NPEKLFNBIJH(DMKMMCGGAKC GGJODPLAGIM)
	{
		ANNMHDHFJCK(CBLDDEDLAKD(GGJODPLAGIM));
	}

	private void IJHBLBJLCHB()
	{
		AVGSubtitlesSpeed aVGSubtitlesSpeed = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AVGSubtitlesSpeed>("Assets/Utage/BuildResources/AVGSubtitlesSpeedSetting.asset");
		if (aVGSubtitlesSpeed != null)
		{
			HCNECKINELP = aVGSubtitlesSpeed;
		}
	}
}
