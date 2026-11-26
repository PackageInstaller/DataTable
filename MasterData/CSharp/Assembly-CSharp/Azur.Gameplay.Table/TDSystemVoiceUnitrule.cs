using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSystemVoiceUnitrule
{
	public int rowOffset;

	public IReadOnlyList<int> listEventParameter => eventParameter;

	public IReadOnlyList<string> listVoiceTag => voiceTag;

	public IReadOnlyList<string> listVoiceId => voiceId;

	public int id => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 0);

	public string voiceKey => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString voiceKeyVStr => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetVString(rowOffset, 1);

	public int ruleType => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 2);

	public int eventType => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> eventParameter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetVString(rowOffset, 4));

	public int triggerProbability => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 5);

	public int blockTriggerDuration => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 6);

	public int voiceTagType => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 7);

	public List<string> voiceTag => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetVString(rowOffset, 8));

	public int voiceGroup => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 9);

	public List<string> voiceId => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetVString(rowOffset, 10));

	public int voiceType => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 11);

	public int voiceTime => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 12);

	public int priority => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 13);

	public int text => TDBaseTable<TDSystemVoiceUnitruleTable, TDSystemVoiceUnitrule, int>.GetInstance().GetInt(rowOffset, 14);

	public string GetVoiceId(int index)
	{
		return listVoiceId.get_Item(index);
	}

	public static bool operator ==(TDSystemVoiceUnitrule left, TDSystemVoiceUnitrule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemVoiceUnitrule left, TDSystemVoiceUnitrule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemVoiceUnitrule? left, TDSystemVoiceUnitrule? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDSystemVoiceUnitrule? left, TDSystemVoiceUnitrule? right)
	{
		return !(left == right);
	}
}
