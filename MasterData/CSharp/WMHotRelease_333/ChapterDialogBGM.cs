using System.Collections.Generic;

public static class ChapterDialogBGM
{
	private static readonly Dictionary<string, string> _bgmDic = new Dictionary<string, string>
	{
		{ "4_1", "activity1_op" },
		{ "4_3", "activity1_op" },
		{ "11_50", "activity1_op" },
		{ "4_2", "activity2_op" },
		{ "4_4", "activity2_op" },
		{ "11_52", "activity2_op" },
		{ "14_1", "activity3_battle_01" },
		{ "14_2", "activity3_battle_01" },
		{ "11_51", "activity3_battle_01" },
		{ "4_6", "activity3_battle_01" },
		{ "4_5", "story_bgm_017" },
		{ "9_5", "story_bgm_017" },
		{ "4_8", "story_bgm_017" },
		{ "4_9", "story_bgm_017" },
		{ "11_53", "story_bgm_017" },
		{ "11_54", "story_bgm_017" },
		{ "11_55", "story_bgm_005" },
		{ "12_3", "story_bgm_017" },
		{ "7_20", "story_bgm_005" },
		{ "4_10", "story_bgm_005" },
		{ "4_11", "story_bgm_005" },
		{ "11_56", "story_bgm_005" },
		{ "11_57", "story_bgm_005" },
		{ "11_58", "story_bgm_005" },
		{ "12_4", "story_bgm_005" }
	};

	public static string GetValue(string key)
	{
		string value;
		return (!_bgmDic.TryGetValue(key, out value)) ? "home_bgm_01" : value;
	}

	public static bool TryGetValue(string key, out string value)
	{
		return _bgmDic.TryGetValue(key, out value);
	}
}
