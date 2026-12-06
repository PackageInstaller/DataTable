using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MultiRaidMapItemCtrl : HotBehaviour
{
	public Text[] Stars;

	public Text MapName;

	private Color _hideColor;

	private Color _lightColor;

	private MapData _mapData;

	private IReadOnlyDictionary<string, string> _mapConfig;

	public static MultiRaidMapItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterStoryLine/MultiRaidMapItem.prefab", -1, string.Empty).GetHotComponent<MultiRaidMapItemCtrl>();
	}

	public void Show(MapRecord mapRecord, string mapId)
	{
		ColorUtility.TryParseHtmlString("#504e4a", out _hideColor);
		ColorUtility.TryParseHtmlString("#faf7ef", out _lightColor);
		_mapConfig = LogicCache.GetMapsDicByKey(mapId);
		_mapData = new MapData(mapId);
		MapName.text = _mapConfig.get_Item("mapName");
		gameObject.SetActive(value: true);
		if (mapRecord == null)
		{
			for (int i = 0; i < Stars.Length; i++)
			{
				Stars[i].color = _hideColor;
			}
			return;
		}
		for (int j = 0; j < Stars.Length; j++)
		{
			if (mapRecord.Stars > j)
			{
				Stars[j].color = _lightColor;
			}
			else
			{
				Stars[j].color = _hideColor;
			}
		}
	}

	public void ShowMonsterInfo()
	{
		if (!string.IsNullOrEmpty(_mapConfig.get_Item("monster_info")))
		{
			MonsterInfoSceneCtrl.Show(_mapData, () =>
			{
			}, () =>
			{
			});
		}
	}
}
