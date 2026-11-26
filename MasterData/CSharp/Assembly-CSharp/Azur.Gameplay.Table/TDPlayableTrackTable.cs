using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayableTrackTable : TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>
{
	private static HashSet<int> s_ByTypeMarkTypes;

	protected override string tableName => "playable_track";

	protected override string fingerprint => "56170bb5d7f0f84d545e8c127f0f031d";

	public static bool TryGetMarkTypeByObjectType(int objectType, out int markType)
	{
		markType = 0;
		TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDPlayableTrack> item in TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance())
		{
			TDPlayableTrack value = item.Value;
			if (value.playableType == objectType)
			{
				markType = value.markType;
				return true;
			}
		}
		return false;
	}

	public static HashSet<int> GetObjectTypesByMarkType(int markType)
	{
		HashSet<int> hashSet = new HashSet<int>();
		TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().EnsureDataParsed();
		foreach (KeyValuePair<int, TDPlayableTrack> item in TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance())
		{
			TDPlayableTrack value = item.Value;
			if (value.markType == markType)
			{
				hashSet.Add(value.playableType);
			}
		}
		return hashSet;
	}

	public static HashSet<int> GetMarkTypesForByTypeLogic()
	{
		if (s_ByTypeMarkTypes == null)
		{
			s_ByTypeMarkTypes = new HashSet<int>();
			TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().EnsureDataParsed();
			foreach (KeyValuePair<int, TDPlayableTrack> item in TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance())
			{
				s_ByTypeMarkTypes.Add(item.Value.markType);
			}
		}
		return s_ByTypeMarkTypes;
	}

	protected override void ClearExtend()
	{
		s_ByTypeMarkTypes = null;
	}

	protected override TDPlayableTrack OnGenData(TDPlayableTrack data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "playableType", 1 },
			{ "trackType", 2 },
			{ "markType", 3 }
		};
	}
}
