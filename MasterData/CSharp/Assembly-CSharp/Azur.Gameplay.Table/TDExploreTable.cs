using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExploreTable : TDBaseTable<TDExploreTable, TDExplore, int>
{
	private const int ExploreTypeCommonPet = 5;

	private Dictionary<int, List<TDExplore>> mapData = new Dictionary<int, List<TDExplore>>();

	private readonly HashSet<int> m_commonPetKiboIds = new HashSet<int>();

	protected override string tableName => "explore";

	protected override string fingerprint => "7262da9c0615dddfbd38a5ef28c28491";

	protected override void ClearExtend()
	{
		mapData.Clear();
		m_commonPetKiboIds.Clear();
	}

	protected override void CompleteRowAdd(TDExplore tdData)
	{
		if (!mapData.TryGetValue(tdData.regionid, out var value))
		{
			mapData.set_Item(tdData.regionid, value = new List<TDExplore>());
		}
		if (!value.Contains(tdData))
		{
			value.Add(tdData);
		}
		if (tdData.exploreType != 5)
		{
			return;
		}
		List<int> kibo = tdData.kibo;
		if (kibo != null)
		{
			for (int i = 0; i < kibo.Count; i++)
			{
				m_commonPetKiboIds.Add(kibo.get_Item(i));
			}
		}
	}

	public static bool ContainsCommonPetKibo(int petId)
	{
		TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().EnsureDataParsed();
		return TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().m_commonPetKiboIds.Contains(petId);
	}

	public static List<TDExplore> GetDataByMapId(int mapId, int? type = null)
	{
		TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().mapData.TryGetValue(mapId, out var value) || value == null || value.Count == 0)
		{
			return new List<TDExplore>();
		}
		if (type.HasValue)
		{
			List<TDExplore> list = new List<TDExplore>(value.Count);
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).category == type.Value)
				{
					list.Add(value.get_Item(i));
				}
			}
			return list;
		}
		return value;
	}

	public static List<TDExplore> GetExploreTplByMapId(int mapId, int? type = null)
	{
		return GetDataByMapId(mapId, type);
	}

	protected override TDExplore OnGenData(TDExplore data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "regionid", 1 },
			{ "areaid", 2 },
			{ "exploreType", 3 },
			{ "kibo", 4 },
			{ "category", 5 },
			{ "filler", 6 },
			{ "fillerspawner", 7 },
			{ "fillercount", 8 },
			{ "ExploreIcon", 9 },
			{ "ExploreTexture", 10 },
			{ "exploreName", 11 },
			{ "introducetext", 12 },
			{ "unlocktext", 13 },
			{ "condition", 14 },
			{ "exploreexp", 15 }
		};
	}
}
