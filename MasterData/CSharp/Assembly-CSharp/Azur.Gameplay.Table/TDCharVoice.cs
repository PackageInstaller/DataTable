using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCharVoice
{
	public int rowOffset;

	public int id => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString title => Singleton<TableMgr>.Instance.GetLangStr("char_voice", TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("char_voice", TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 2));

	public string audioEvent => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString audioEventVStr => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 3);

	public string action => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString actionVStr => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 4);

	public string unlockCondition => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString unlockConditionVStr => TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 5);

	public List<LangString> unlockConditionText => Singleton<TableMgr>.Instance.GetListLangStr("char_voice", TDBaseTable<TDCharVoiceTable, TDCharVoice, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDCharVoice left, TDCharVoice right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCharVoice left, TDCharVoice right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCharVoice? left, TDCharVoice? right)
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

	public static bool operator !=(TDCharVoice? left, TDCharVoice? right)
	{
		return !(left == right);
	}
}
