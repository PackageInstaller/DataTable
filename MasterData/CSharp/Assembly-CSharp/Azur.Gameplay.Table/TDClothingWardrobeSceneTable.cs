using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDClothingWardrobeSceneTable : TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>
{
	protected override string tableName => "clothing_wardrobe_scene";

	protected override string fingerprint => "7a25365239b5dbbda958bc28e45f5b24";

	public static List<TDClothingWardrobeScene> GetFilteredListByOnShelveKey(int onShelveKey = 0)
	{
		List<TDClothingWardrobeScene> list = new List<TDClothingWardrobeScene>();
		foreach (KeyValuePair<int, TDClothingWardrobeScene> item in TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance())
		{
			if (item.Value.onShelves.Contains(onShelveKey))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	protected override TDClothingWardrobeScene OnGenData(TDClothingWardrobeScene data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "clothingOrder", 1 },
			{ "wardrobeOrder", 2 },
			{ "SkinOrder", 3 },
			{ "onShelves", 4 },
			{ "icon", 5 },
			{ "scenesName", 6 },
			{ "SceneResource", 7 },
			{ "mobileSceneResource", 8 },
			{ "SkinCameraLeft", 9 },
			{ "SkinCameraCenter", 10 }
		};
	}
}
