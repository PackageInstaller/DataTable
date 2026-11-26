using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDMediaPackTable : TDBaseTable<TDMediaPackTable, TDMediaPack, int>
{
	private readonly Dictionary<VString, int> m_MediaPackKeys = new Dictionary<VString, int>();

	protected override string tableName => "media_pack";

	protected override string fingerprint => "2724100a68a6cb09079a512af40bbb74";

	public static TDMediaPack GetMediaPack(string mediaPackName)
	{
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return default;
		}
		if (TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().m_MediaPackKeys.Count == 0)
		{
			TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().m_MediaPackKeys.EnsureCapacity(TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().count);
		}
		TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetInstance().m_MediaPackKeys.TryGetValue(mediaPackName.ToVString(), out var value))
		{
			return TDBaseTable<TDMediaPackTable, TDMediaPack, int>.GetData(value);
		}
		return default;
	}

	public static bool TryGetVfxPrefab(string mediaPackName, out string vfxPrefab)
	{
		vfxPrefab = string.Empty;
		TDMediaPack mediaPack = GetMediaPack(mediaPackName);
		if (mediaPack == null)
		{
			MJLog.LogError("MediaPack不存在：{0}", mediaPackName, ELogModule.Config);
			return false;
		}
		string[] vfxPrefab2 = mediaPack.vfxPrefab;
		if (vfxPrefab2 == null || vfxPrefab2.Length == 0 || string.IsNullOrEmpty(vfxPrefab2[0]))
		{
			MJLog.LogError("MediaPack的VfxPrefab为空：{0}", mediaPackName, ELogModule.Config);
			return false;
		}
		vfxPrefab = vfxPrefab2[0];
		return true;
	}

	protected override void ClearExtend()
	{
		m_MediaPackKeys.Clear();
	}

	protected override void CompleteRowAdd(TDMediaPack tdData)
	{
		if (tdData.mediaPackNameVStr.IsNullOrEmpty())
		{
			MJLog.LogError("TDMediaPack:{0}-Name为空", tdData.id, ELogModule.Config);
		}
		else if (!m_MediaPackKeys.ContainsKey(tdData.mediaPackNameVStr) && !m_MediaPackKeys.TryAdd(tdData.mediaPackNameVStr, tdData.id))
		{
			MJLog.LogError("MediaPack的mediaPackName有重复key：{0}", tdData.mediaPackName, ELogModule.Config);
		}
	}

	protected override TDMediaPack OnGenData(TDMediaPack data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "mediaPackName", 1 },
			{ "vfxPrefab", 2 },
			{ "vfxHide", 3 },
			{ "vfxTime", 4 },
			{ "vfxMissle", 5 },
			{ "sfxName", 6 },
			{ "sfxName3P", 7 },
			{ "sfxConfig", 8 }
		};
	}
}
