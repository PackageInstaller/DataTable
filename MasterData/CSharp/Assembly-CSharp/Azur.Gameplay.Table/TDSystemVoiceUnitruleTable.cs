using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDSystemVoiceUnitruleTable : TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>
{
	private Dictionary<VString, int> m_DataIdDic;

	protected override string tableName => "system_voice_unitrule";

	protected override string fingerprint => "c6374cc54a14ada73c42dafacd35ca8d";

	protected override void ClearExtend()
	{
		if (m_DataIdDic != null)
		{
			m_DataIdDic.Clear();
			m_DataIdDic = null;
		}
	}

	protected override void CompleteRowAdd(TDSystemVoiceUnitrule tdData)
	{
		if (m_DataIdDic == null)
		{
			m_DataIdDic = new Dictionary<VString, int>();
		}
		VString voiceKeyVStr = tdData.voiceKeyVStr;
		if (!m_DataIdDic.ContainsKey(voiceKeyVStr))
		{
			m_DataIdDic.Add(voiceKeyVStr, tdData.id);
		}
	}

	public static TDSystemVoiceUnitrule GetData(string key)
	{
		if (TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().m_DataIdDic == null || TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().m_DataIdDic.Count == 0)
		{
			TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().EnsureDataParsed();
		}
		return TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetData(TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().m_DataIdDic.get_Item(key.ToVString()));
	}

	protected override TDSystemVoiceUnitrule OnGenData(TDSystemVoiceUnitrule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "voiceKey", 1 },
			{ "ruleType", 2 },
			{ "eventType", 3 },
			{ "eventParameter", 4 },
			{ "triggerProbability", 5 },
			{ "blockTriggerDuration", 6 },
			{ "VoiceTagType", 7 },
			{ "VoiceTag", 8 },
			{ "VoiceGroup", 9 },
			{ "VoiceId", 10 },
			{ "VoiceType", 11 },
			{ "VoiceTime", 12 },
			{ "priority", 13 },
			{ "text", 14 }
		};
	}
}
