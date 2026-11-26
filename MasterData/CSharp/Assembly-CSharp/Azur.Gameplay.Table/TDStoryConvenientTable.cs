using System.Collections.Generic;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Table;

public class TDStoryConvenientTable : TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>
{
	private Dictionary<int, List<int>> m_CacheStoryDict;

	protected override string tableName => "story_convenient";

	protected override string fingerprint => "064444b0243cb603bb7b08a57a7494e0";

	private void InitCacheStoryDict()
	{
		EnsureDataParsed();
		if (m_CacheStoryDict != null)
		{
			return;
		}
		m_CacheStoryDict = new Dictionary<int, List<int>>();
		using (TableEnumerator tableEnumerator = GetEnumerator())
		{
			while (tableEnumerator.MoveNext())
			{
				TDStoryConvenient value = tableEnumerator.Current.Value;
				int story_id = value.story_id;
				if (!m_CacheStoryDict.TryGetValue(story_id, out var value2))
				{
					value2 = new List<int>();
					m_CacheStoryDict.Add(story_id, value2);
				}
				value2.Add(value.id);
			}
		}
		foreach (List<int> value3 in m_CacheStoryDict.Values)
		{
			value3.Sort();
		}
	}

	protected override void ClearExtend()
	{
		m_CacheStoryDict = null;
	}

	public static List<int> GetIdListByStoryId(int storyId)
	{
		TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().InitCacheStoryDict();
		TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().m_CacheStoryDict.TryGetValue(storyId, out var value);
		return value;
	}

	public static bool HasStoryId(int storyId)
	{
		TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().InitCacheStoryDict();
		return TDBaseTable<TDStoryConvenientTable, TDStoryConvenient, int>.GetInstance().m_CacheStoryDict.ContainsKey(storyId);
	}

	public static DialogUIStyle ConvertType(int type)
	{
		return type switch
		{
			1 => DialogUIStyle.kNormal, 
			2 => DialogUIStyle.kBlackScreen, 
			3 => DialogUIStyle.textSubtitle, 
			4 => DialogUIStyle.textAvatar, 
			5 => DialogUIStyle.subtitleTalk, 
			_ => DialogUIStyle.kNormal, 
		};
	}

	public static int ParseHeroId(string heroIdStr)
	{
		if (string.IsNullOrEmpty(heroIdStr))
		{
			return 0;
		}
		int num = heroIdStr.IndexOf('_');
		if (!int.TryParse((num > 0) ? heroIdStr.Substring(0, num) : heroIdStr, out var result))
		{
			return 0;
		}
		return result;
	}

	public static string ParseHeroEmotionId(string heroIdStr)
	{
		if (string.IsNullOrEmpty(heroIdStr))
		{
			return string.Empty;
		}
		int num = heroIdStr.IndexOf('_');
		if (num <= 0)
		{
			return string.Empty;
		}
		return heroIdStr.Substring(num + 1);
	}

	protected override TDStoryConvenient OnGenData(TDStoryConvenient data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(34)
		{
			{ "id", 0 },
			{ "story_id", 1 },
			{ "type", 2 },
			{ "Next_ID", 3 },
			{ "hero_id", 4 },
			{ "Speaker_Name", 5 },
			{ "Dialog_Detail", 6 },
			{ "Option1", 7 },
			{ "Option1_GotoiD", 8 },
			{ "Option2", 9 },
			{ "Option2_GotoiD", 10 },
			{ "Option3", 11 },
			{ "Option3_GotoiD", 12 },
			{ "Option4", 13 },
			{ "Option4_GotoiD", 14 },
			{ "Option5", 15 },
			{ "Option5_GotoiD", 16 },
			{ "option_unlockcondition", 17 },
			{ "player_position", 18 },
			{ "player_rotation", 19 },
			{ "turn", 20 },
			{ "forceSwitchProtagonist", 21 },
			{ "ForceDismount", 22 },
			{ "play_anim", 23 },
			{ "expandld", 24 },
			{ "expandParams", 25 },
			{ "tag_id", 26 },
			{ "type_callback", 27 },
			{ "VoiceEventId", 28 },
			{ "sound", 29 },
			{ "VoiceNpcType", 30 },
			{ "VoiceNpcId", 31 },
			{ "FadeIn", 32 },
			{ "FadeOut", 33 }
		};
	}
}
