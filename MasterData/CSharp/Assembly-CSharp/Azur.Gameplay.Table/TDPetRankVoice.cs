using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetRankVoice
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] timeline => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetVString(rowOffset, 1));

	public List<string> stage => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetVString(rowOffset, 2));

	public string audioEvent => TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString audioEventVStr => TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetVString(rowOffset, 3);

	public string bgmEvent => TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString bgmEventVStr => TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDPetRankVoice left, TDPetRankVoice right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetRankVoice left, TDPetRankVoice right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetRankVoice? left, TDPetRankVoice? right)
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

	public static bool operator !=(TDPetRankVoice? left, TDPetRankVoice? right)
	{
		return !(left == right);
	}
}
