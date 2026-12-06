using CommonFrameWork;

public static class PGCDLFJOLEL
{
	public const string KGGHKENMPDN = "PrivateTalentKeyUnread{0}{1}";

	public const string HIPGGDBEDBB = "SPTalentKeyUnread{0}{1}";

	public const string MODPHODDKEK = "PublicTalentKeyUnread{0}";

	public const string DDIJDCOOPNN = "LoveTalentKeyUnread{0}";

	public const string IDEJHNCGEAG = "DarkTutorialCache3";

	public const string DDABBPIDDID = "SystemTutorialCache";

	public const string BFNDDHJNKKO = "AppFirstStart2";

	public const string JBNPBGBPGMB = "StoryDifficultyId";

	public const string PDMHLPFHIEI = "ChapterIdByGroup{0}";

	public const string LDIKKDJILPI = "CrashReported{0}";

	public const string DECIHABNOAK = "WatchedBarrackFirstAvg";

	public const string FBMEFFFJPIB = "WatchedMainScreenAvg";

	public const string HBPAFPPIMBA = "CrashReportModValue";

	public const string ICMOFEAPJGF = "EnteredTalentPanel{0}";

	public const string OELKMKGFGJK = "PrevLoginUid";

	public const string PGKNOIONKME = "IsNewOpenOfPuzzleStage{0}{1}";

	public const string PADGBBKAEHM = "RogueFleetGunList";

	public const string CENAFHDJIMF = "IsHaveVisitedByChipItemId{0}";

	public const string BIJMDIMBPCC = "IsHaveVisitedByBuildSkillId{0}";

	public const string AAODKCEOFMJ = "IsHaveVisitedByDifficultyId{0}-{1}";

	public const string FKGIDHJMGPM = "IsNewLoadingPicture{0}";

	public const string MPGOLCNOJBF = "IsEnteredRougeMainPanel";

	public const string IAOCJJGBKAB = "TestFlag_0_IsWorldBossSupportEntryOperated";

	public const string INNIEAHGNOF = "TestFlag_0_IsWorldBossEndEntryOperated";

	public const string JJMGOEANABB = "TestFlag_0_IsWorldBossEndDialogChecked";

	public const string CCDBENFJDOG = "TestFlag_0_IsWorldBossStateAVGChecked";

	public const string JLEFOMJCAFO = "TestFlag_0_IsGuildWarAVGChecked";

	public static readonly GCECCEEJGHJ FAKOFOLONOK = new GCECCEEJGHJ();

	public static void JPCNGMNFEIE(string MDODOCLDJJO, params object[] FJOHFBDLKDH)
	{
		GameSettingConfig.DeleteKey(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH));
	}

	public static void HOFNHGOGACB(string MDODOCLDJJO, bool IMBDBDFDNLH, params object[] FJOHFBDLKDH)
	{
		GameSettingConfig.SetBool(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), IMBDBDFDNLH);
	}

	public static int OOCOIBFDPPE(string MDODOCLDJJO, int ILCDJPJKMIA, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.GetInt(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), ILCDJPJKMIA);
	}

	public static string IEHPKLPNECJ(string MDODOCLDJJO, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.GetString(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH));
	}

	public static float EMNDFIBKDBE(string MDODOCLDJJO, float ILCDJPJKMIA, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.GetFloat(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), ILCDJPJKMIA);
	}

	public static void MGHDDJJGMBG(string MDODOCLDJJO, float IMBDBDFDNLH, params object[] FJOHFBDLKDH)
	{
		GameSettingConfig.SetFloat(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), IMBDBDFDNLH);
	}

	public static void IAJOODHADFC(string MDODOCLDJJO, string IMBDBDFDNLH, params object[] FJOHFBDLKDH)
	{
		GameSettingConfig.SetString(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), IMBDBDFDNLH);
	}

	public static bool DJBIKILEOPP(string MDODOCLDJJO, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.HasKey(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH));
	}

	public static bool HMJGALHBBFB(string MDODOCLDJJO, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.GetBool(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH));
	}

	public static void JLMFMPLFJFL(string MDODOCLDJJO, int IMBDBDFDNLH, params object[] FJOHFBDLKDH)
	{
		GameSettingConfig.SetInt(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), IMBDBDFDNLH);
	}

	public static int OOCOIBFDPPE(string MDODOCLDJJO, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.GetInt(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH));
	}

	public static bool HMJGALHBBFB(string MDODOCLDJJO, bool ILCDJPJKMIA, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.GetBool(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH), ILCDJPJKMIA);
	}

	public static void JOGAPCJPGCF()
	{
		FAKOFOLONOK.GGMBBFPLMHH();
	}

	private static string ONLCPOPOLIN(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		string text2 = BBKGLKJHKAJ;
		if (FJOHFBDLKDH != null && FJOHFBDLKDH.Length != 0)
		{
			text2 = string.Format(BBKGLKJHKAJ, FJOHFBDLKDH);
		}
		return text + text2;
	}

	public static bool LJKDKLIKALA(string MDODOCLDJJO, params object[] FJOHFBDLKDH)
	{
		return GameSettingConfig.CheckHasAttribute(ONLCPOPOLIN(MDODOCLDJJO, FJOHFBDLKDH));
	}
}
