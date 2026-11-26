using System.Collections.Generic;
using System.Linq.Extensions;

namespace Azur.Gameplay.Table;

public class TDHomeDormFurnitureTable : TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>
{
	private readonly Dictionary<int, List<int>> m_heroFurnitureDic = new Dictionary<int, List<int>>();

	public static Dictionary<int, List<int>> m_heroId2RealFurnitureIdListDic = new Dictionary<int, List<int>>();

	public static Dictionary<int, Dictionary<int, List<int>>> heroId2SceneId2FurnitureIdListDicDic = new Dictionary<int, Dictionary<int, List<int>>>();

	public static Dictionary<int, List<int>> HeroFurnitureDic
	{
		get
		{
			TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().EnsureDataParsed();
			return TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().m_heroFurnitureDic;
		}
	}

	protected override string tableName => "home_dorm_furniture";

	protected override string fingerprint => "62d2af5779af1ceaa0d7d31bebf8ae8e";

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDHomeDormFurniture tdData)
	{
		int heroId = tdData.heroId;
		if (!m_heroFurnitureDic.ContainsKey(heroId))
		{
			m_heroFurnitureDic.Add(heroId, new List<int>());
		}
		m_heroFurnitureDic.get_Item(heroId).Add(tdData.id);
		if (!m_heroId2RealFurnitureIdListDic.ContainsKey(heroId))
		{
			m_heroId2RealFurnitureIdListDic.Add(heroId, new List<int>());
		}
		if (tdData.isFurniture)
		{
			m_heroId2RealFurnitureIdListDic.get_Item(heroId).Add(tdData.id);
		}
		ParseRowSceneId2FurnitureIdData(tdData);
	}

	private void ParseRowSceneId2FurnitureIdData(TDHomeDormFurniture tdData)
	{
		int heroId = tdData.heroId;
		int sceneId = tdData.sceneId;
		if (!heroId2SceneId2FurnitureIdListDicDic.ContainsKey(heroId))
		{
			heroId2SceneId2FurnitureIdListDicDic.TryAdd(heroId, new Dictionary<int, List<int>>());
		}
		if (!heroId2SceneId2FurnitureIdListDicDic.get_Item(heroId).ContainsKey(sceneId))
		{
			heroId2SceneId2FurnitureIdListDicDic.get_Item(heroId).TryAdd(sceneId, new List<int>());
		}
		int id = tdData.id;
		heroId2SceneId2FurnitureIdListDicDic.get_Item(heroId).get_Item(sceneId).TryAdd(id);
	}

	public static List<int> GetHeroFurnitureList(int heroId)
	{
		TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().EnsureDataParsed();
		HeroFurnitureDic.TryGetValue(heroId, out var value);
		return value;
	}

	public static List<int> GetHeroRealFurnitureIdList(int heroId)
	{
		TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().EnsureDataParsed();
		m_heroId2RealFurnitureIdListDic.TryGetValue(heroId, out var value);
		return value;
	}

	public static List<int> GetFurnitureIdList(int heroId, int sceneId)
	{
		TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetInstance().EnsureDataParsed();
		if (!heroId2SceneId2FurnitureIdListDicDic.ContainsKey(heroId))
		{
			return new List<int>();
		}
		if (!heroId2SceneId2FurnitureIdListDicDic.get_Item(heroId).ContainsKey(sceneId))
		{
			return new List<int>();
		}
		return heroId2SceneId2FurnitureIdListDicDic.get_Item(heroId).get_Item(sceneId);
	}

	public static void ReadAllTableData()
	{
	}

	protected override TDHomeDormFurniture OnGenData(TDHomeDormFurniture data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "heroId", 2 },
			{ "isLookatOpen", 3 },
			{ "isFurniture", 4 },
			{ "shopIcon", 5 },
			{ "shopPic", 6 },
			{ "objId", 7 },
			{ "interactIdleAnimateName", 8 },
			{ "furnitureMontageName", 9 },
			{ "interactPos", 10 },
			{ "pos", 11 },
			{ "cameraId", 12 },
			{ "interactWeight", 13 },
			{ "value", 14 },
			{ "type", 15 },
			{ "defaultFragId", 16 },
			{ "worldFragId", 17 },
			{ "editorId", 18 },
			{ "interactPoint", 19 },
			{ "sceneId", 20 }
		};
	}
}
