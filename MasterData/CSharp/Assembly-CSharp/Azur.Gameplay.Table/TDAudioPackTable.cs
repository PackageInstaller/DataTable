using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDAudioPackTable : TDBaseTable<TDAudioPackTable, TDAudioPack, int>
{
	private readonly Dictionary<VString, int> m_Name2ID = new Dictionary<VString, int>();

	protected override string tableName => "audio_pack";

	protected override string fingerprint => "b204cf7c8571b5f0181135bfaa9ffda9";

	public static TDAudioPack GetAudioPack(string sfxName)
	{
		if (string.IsNullOrEmpty(sfxName))
		{
			return default;
		}
		TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetInstance().m_Name2ID.TryGetValue(sfxName.ToVString(), out var value))
		{
			return TDBaseTable<TDAudioPackTable, TDAudioPack, int>.GetData(value);
		}
		return default;
	}

	protected override void CompleteRowAdd(TDAudioPack tdData)
	{
		if (!tdData.sfxNameVStr.IsNullOrEmpty() && !m_Name2ID.ContainsKey(tdData.sfxNameVStr) && !m_Name2ID.TryAdd(tdData.sfxNameVStr, tdData.id))
		{
			MJLog.LogError("AudioPack的sfxName有重复key：{0}", tdData.sfxName, ELogModule.Config);
		}
	}

	protected override TDAudioPack OnGenData(TDAudioPack data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "sfxName", 1 },
			{ "sfxName3P", 2 },
			{ "cd", 3 },
			{ "sfxConfig", 4 }
		};
	}
}
