using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Table;

public class TDStoryTextTable : TDBaseTable<TDStoryTextTable, TDStoryText, int>
{
	private Dictionary<VString, int> m_VoiceEventIdToIdDict;

	protected override string tableName => "story_text";

	protected override string fingerprint => "59fb9c4008a629dc266ce190978dd5d2";

	protected override void ClearExtend()
	{
		m_VoiceEventIdToIdDict?.Clear();
		m_VoiceEventIdToIdDict = null;
	}

	public static int GetIdByVoiceEventId(string voiceEvent)
	{
		if (string.IsNullOrEmpty(voiceEvent))
		{
			return 0;
		}
		TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().m_VoiceEventIdToIdDict == null)
		{
			TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().m_VoiceEventIdToIdDict = new Dictionary<VString, int>(TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().count);
			foreach (KeyValuePair<int, TDStoryText> item in TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance())
			{
				TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().m_VoiceEventIdToIdDict.set_Item(item.Value.voiceEventIdVStr, item.Key);
			}
		}
		Dictionary<VString, int> voiceEventIdToIdDict = TDBaseTable<TDStoryTextTable, TDStoryText, int>.GetInstance().m_VoiceEventIdToIdDict;
		if (voiceEventIdToIdDict.TryGetValue(voiceEvent.ToVString(), out var value))
		{
			return value;
		}
		string voiceEventIdBySex = StoryRuntimeHelper.GetVoiceEventIdBySex(isMale: true, voiceEvent);
		if (voiceEventIdBySex != voiceEvent && voiceEventIdToIdDict.TryGetValue(voiceEventIdBySex.ToVString(), out value))
		{
			return value;
		}
		string voiceEventIdBySex2 = StoryRuntimeHelper.GetVoiceEventIdBySex(isMale: false, voiceEvent);
		if (voiceEventIdBySex2 != voiceEvent && voiceEventIdToIdDict.TryGetValue(voiceEventIdBySex2.ToVString(), out value))
		{
			return value;
		}
		return 0;
	}

	protected override TDStoryText OnGenData(TDStoryText data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "Type", 1 },
			{ "Speaker_Name", 2 },
			{ "Dialog_Detail", 3 },
			{ "VoiceEventId", 4 },
			{ "Option0", 5 },
			{ "Option1", 6 },
			{ "Option2", 7 },
			{ "Option3", 8 },
			{ "Option4", 9 },
			{ "Option5", 10 },
			{ "Option6", 11 },
			{ "Option7", 12 }
		};
	}
}
