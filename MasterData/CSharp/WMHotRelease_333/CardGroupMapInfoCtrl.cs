using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupMapInfoCtrl : HotBehaviour
{
	public RectTransform ChapterGroup;

	public Text ChapterName;

	public Text ChapterNumber;

	public Text StoryName;

	public GameObject Line;

	public Text StoryNumber;

	public Text MapName;

	public Image LineBG;

	public GameObject[] LimitTypes;

	public Text LimitCount;

	public GameObject Ordinary;

	public GameObject Elite;

	public Image[] Stars;

	public Text WinText;

	public Text FirstText;

	public Text SecondText;

	public Text ThirdText;

	public Text Lv;

	public RawImage MapPicture;

	public Image TimeImage;

	public Image WeatherImage;

	public Image TerrainImage;

	public Image ClimateImage;

	public GameObject ResGroup;

	public GameObject[] BossChangeHideObj;

	public Transform BossInfoLoadAnthor;

	public GameObject ResAwardParent;

	public GameObject MultiRaidBuff;

	public Text MultiRaidBuffDesc;

	private MapData _mapData;

	private string _typeId;

	private IReadOnlyDictionary<string, string> _mapConfig;

	private string[] _resFirst;

	private string[] _resThree;

	private string[] _resTwo;

	private string[] _resOne;

	private string[] _resArry;

	private MapRecord _mapRecordInfo;

	private Transform _parent;

	private List<string> resList = new List<string>();

	private Dictionary<string, int> resPercent = new Dictionary<string, int>();

	private int _eliteLvOver;

	private int _lvOver;

	private List<ArmyType> _needArmyType = new List<ArmyType>();

	private List<ArmySoldier> _needArmySolider = new List<ArmySoldier>();

	private string colorString = "<color=#dc9321>";

	public void Show(MapData mapData, MapRecord mapRecordInfo, Transform parent)
	{
		_parent = parent;
		_mapData = mapData;
		_mapRecordInfo = mapRecordInfo;
		_mapConfig = LogicCache.GetMapsDicByKey(_mapData.id);
		int type = (int)_mapData.type;
		_typeId = type.ToString();
		MultiRaidBuff.SetActive(value: false);
		if (_mapData.type == MapType.BossChallenge)
		{
			GameObject[] bossChangeHideObj = BossChangeHideObj;
			foreach (GameObject gameObject in bossChangeHideObj)
			{
				gameObject.SetActive(value: false);
			}
			BossInfoLoadAnthor.gameObject.SetActive(value: true);
			BossSuggestBuffPanelCtrl.Show(BossInfoLoadAnthor, _mapData);
		}
		else if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			ResAwardParent.SetActive(value: false);
			MultiRaidBuff.SetActive(value: true);
			IReadOnlyDictionary<string, string> multiRaidAddBuff = MultiRaidSceneCtrl.GetMultiRaidAddBuff(_mapData.id);
			if (multiRaidAddBuff.ContainsKey("desc") && !string.IsNullOrEmpty(multiRaidAddBuff.get_Item("desc")))
			{
				MultiRaidBuffDesc.text = multiRaidAddBuff.get_Item("desc");
			}
		}
		Ordinary.SetActive(!mapRecordInfo.IsElite);
		Elite.SetActive(mapRecordInfo.IsElite);
		Refresh();
		if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			List<IReadOnlyDictionary<string, string>> list = LogicCache.DicMultiRaidMapsConfigByStoryNode.get_Item(_mapData.storyLineID + "_" + _mapData.nodeId);
			foreach (IReadOnlyDictionary<string, string> item in list)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = item;
				switch (int.Parse(readOnlyDictionary.get_Item("fixed_or_except")))
				{
				case 1:
					Ordinary.SetActive(value: true);
					Elite.SetActive(value: false);
					goto end_IL_024b;
				case 2:
					Ordinary.SetActive(value: false);
					Elite.SetActive(value: true);
					goto end_IL_024b;
				}
				continue;
				end_IL_024b:
				break;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ChapterGroup);
		MapName.text = _mapData.mapName;
		string[] array = _mapData.limitArmyTypeParam.Split(';');
		if (array.Length >= 2)
		{
			LimitTypes[0].SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(LineBG, "CardGroupV3", "ui-zy-3");
		}
		else if (array[0] == "1")
		{
			LimitTypes[1].SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(LineBG, "CardGroupV3", "ui-zy-1");
		}
		else if (array[0] == "2")
		{
			LimitTypes[2].SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(LineBG, "CardGroupV3", "ui-zy-2");
		}
		for (int j = 0; j < Stars.Length; j++)
		{
			if (mapRecordInfo.Stars > j)
			{
				WMResourcesHelper.LoadSpriteToImage(Stars[j], "ChapterStoryLine", "ui-zy-gk-lb-x-1");
			}
			else
			{
				WMResourcesHelper.LoadSpriteToImage(Stars[j], "ChapterStoryLine", "ui-zy-gk-lb-x-2");
			}
			Stars[j].SetNativeSize();
		}
		WinText.text = _mapData.desc;
		FirstText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(_mapData.star1Desc));
		SecondText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(_mapData.star2Desc));
		ThirdText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(_mapData.star3Desc));
		FirstText.text = _mapData.star1Desc;
		SecondText.text = _mapData.star2Desc;
		ThirdText.text = _mapData.star3Desc;
		LimitCount.text = string.Format(HotBehaviour.LANG("1348"), _mapData.limitUnitCount.ToString());
		CheckCardLvIsWeak();
		if (_mapData.recommendElite == 0)
		{
			Lv.text = "<color=#908f8a>" + HotBehaviour.LANG("947") + "</color>" + colorString + HotBehaviour.LANG("20") + _mapData.recommendLevel + "</color>";
		}
		else
		{
			Lv.text = "<color=#908f8a>" + HotBehaviour.LANG("947") + "</color>" + colorString + HotBehaviour.LANG("47") + _mapData.recommendElite + "-" + HotBehaviour.LANG("20") + _mapData.recommendLevel + "</color>";
		}
		WMResourcesHelper.LoadTextureToRawImage(MapPicture, "Textures/ChapterStoryLine/" + _mapConfig.get_Item("map_info_picture") + ".png", (Texture tex) =>
		{
			MapPicture.SetNativeSize();
		});
		int num = (int)_mapData.battleTime;
		if (_mapData.battleTime == BattleTime.NighttimeWithSkill)
		{
			num = 1;
		}
		WMResourcesHelper.LoadSpriteToImage(TimeImage, "WeatherType", "battleTime-" + num);
		if (_mapData.weather == Weather.None)
		{
			WeatherImage.gameObject.SetActive(value: false);
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(WeatherImage, "WeatherType", "weather-" + _mapConfig.get_Item("weather"));
		}
		WMResourcesHelper.LoadSpriteToImage(ClimateImage, "WeatherType", "climate-" + _mapConfig.get_Item("climate"));
		WMResourcesHelper.LoadSpriteToImage(TerrainImage, "WeatherType", "terrain-" + _mapConfig.get_Item("terrain"));
		_resFirst = _mapConfig.get_Item("first_winReward").Split(';');
		_resThree = _mapConfig.get_Item("threeStarts_winReward").Split(';');
		_resTwo = _mapConfig.get_Item("twoStarts_winReward").Split(';');
		_resOne = _mapConfig.get_Item("oneStarts_winReward").Split(';');
		_resArry = _mapConfig.get_Item("winReward").Split(';');
		ShowRes(_resFirst, _resThree, _resArry);
		base.gameObject.SetActive(value: true);
	}

	public void Refresh()
	{
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(int.Parse(_typeId), int.Parse(_mapData.chapterId), _mapData.storyLineID);
		if (storyLineConfigByKey.ContainsKey("left_map_info_1") && !string.IsNullOrEmpty(storyLineConfigByKey.get_Item("left_map_info_1")))
		{
			ChapterNumber.text = storyLineConfigByKey.get_Item("left_map_info_1");
			ChapterName.text = storyLineConfigByKey.get_Item("left_map_info_2");
			StoryName.text = storyLineConfigByKey.get_Item("left_map_info_3");
			StoryName.gameObject.SetActive(value: true);
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary;
		if (_mapData.type != MapType.Gainden && _mapData.type != MapType.GaindenElite)
		{
			if (_mapData.type == MapType.Resource)
			{
				readOnlyDictionary = LogicCache.DicResourcesChapterConfigByTypeChapter.get_Item(_typeId + "_" + _mapData.chapterId);
			}
			else if (_mapData.type == MapType.Activity)
			{
				readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(_typeId + "_" + _mapData.chapterId);
			}
			else if (_mapData.type == MapType.BossChallenge)
			{
				readOnlyDictionary = LogicCache.DicBossChapterConfigByTypeChapter.get_Item(_typeId + "_" + _mapData.chapterId);
			}
			else if (_mapData.type != MapType.MultiRaid && _mapData.type != MapType.MultiRaidHard)
			{
				if (_mapData.type != MapType.Secret && _mapData.type != MapType.SecretElite)
				{
					readOnlyDictionary = ((_mapData.type != MapType.AdvancedWars && _mapData.type != MapType.AdvancedWarsElite) ? LogicCache.DicChapterConfigByTypeChapter.get_Item(_typeId + "_" + _mapData.chapterId) : LogicCache.DicAdvancedWarsChapterConfig.get_Item(_typeId + "_" + _mapData.chapterId));
				}
				else
				{
					readOnlyDictionary = LogicCache.DicSecretChapterConfigByTypeChapter.get_Item(_typeId + "_" + _mapData.chapterId);
				}
			}
			else
			{
				readOnlyDictionary = LogicCache.DicMultiRaidConfigByType.get_Item(_typeId + "_" + _mapData.chapterId);
			}
		}
		else
		{
			readOnlyDictionary = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_typeId + "_" + _mapData.chapterId);
		}
		ChapterNumber.text = readOnlyDictionary.get_Item("chapterNumber");
		ChapterName.text = readOnlyDictionary.get_Item("chapterName");
		if (storyLineConfigByKey.get_Item("name") == HotBehaviour.LANG("789"))
		{
			StoryName.gameObject.SetActive(value: false);
			Line.SetActive(value: false);
		}
		else if (_mapData.type == MapType.Resource || _mapData.type == MapType.Activity || _mapData.type == MapType.BossChallenge)
		{
			StoryName.gameObject.SetActive(value: false);
			Line.SetActive(value: false);
		}
		else
		{
			StoryName.text = storyLineConfigByKey.get_Item("name");
			StoryName.gameObject.SetActive(value: true);
			Line.SetActive(value: true);
		}
		StoryNumber.text = storyLineConfigByKey.get_Item("id");
	}

	public void ShowMonsterInfo()
	{
		if (!string.IsNullOrEmpty(_mapConfig.get_Item("monster_info")))
		{
			MonsterInfoSceneCtrl.Show(_mapData, () =>
			{
				_parent.localScale = Vector3.one;
			}, () =>
			{
				_parent.localScale = new Vector3(0f, 1f, 0f);
			});
		}
	}

	public void OnClickShowRes()
	{
		MapDropSceneCtrl.Show(_mapRecordInfo, _resFirst, _resThree, _resTwo, _resOne, _resArry, null);
	}

	private void ShowRes(string[] resFirst, string[] resThree, string[] resArry)
	{
		resList.Clear();
		resPercent.Clear();
		int num = 1;
		if (!_mapRecordInfo.HaveWin)
		{
			for (int i = 0; i < resFirst.Length; i++)
			{
				if (num > 3)
				{
					break;
				}
				if (!string.IsNullOrEmpty(resFirst[i]))
				{
					CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(ResGroup);
					itemParent = CommonResItemCtrl.Init(itemParent, (int resId) =>
					{
					});
					itemParent.gameObject.SetActive(value: true);
					itemParent.ShowResUIMapInfo(resFirst[i], HotBehaviour.LANG("384"), useNew: true);
					num++;
					itemParent.transform.SetAsLastSibling();
				}
			}
		}
		else if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			for (int num2 = 0; num2 < resFirst.Length; num2++)
			{
				if (num > 3)
				{
					break;
				}
				if (!string.IsNullOrEmpty(resFirst[num2]))
				{
					CommonResItemCtrl itemParent2 = CommonResItemCtrl.GetItemParent(ResGroup);
					itemParent2 = CommonResItemCtrl.Init(itemParent2, (int resId) =>
					{
					});
					itemParent2.gameObject.SetActive(value: true);
					itemParent2.ShowResUIMapInfo(resFirst[num2], HotBehaviour.LANG("384"), useNew: true);
					if (_mapRecordInfo.HaveWin)
					{
						itemParent2.ShowMapInfoHaveGotMask();
					}
					else
					{
						itemParent2.HideMapInfoHaveGotMask();
					}
					num++;
					itemParent2.transform.SetAsLastSibling();
				}
			}
		}
		for (int num3 = 0; num3 < resThree.Length; num3++)
		{
			if (num > 3)
			{
				break;
			}
			if (!string.IsNullOrEmpty(resThree[num3]))
			{
				CommonResItemCtrl itemParent3 = CommonResItemCtrl.GetItemParent(ResGroup);
				CommonResItemCtrl.Init(itemParent3, (int resId) =>
				{
				});
				itemParent3.gameObject.SetActive(value: true);
				itemParent3.ShowResUIMapInfo(resThree[num3], HotBehaviour.LANG("394"), useNew: true);
				if (_mapRecordInfo.Stars >= 3)
				{
					itemParent3.ShowMapInfoHaveGotMask();
				}
				else
				{
					itemParent3.HideMapInfoHaveGotMask();
				}
				num++;
				itemParent3.transform.SetAsLastSibling();
			}
		}
		for (int num4 = 0; num4 < resArry.Length; num4++)
		{
			if (!string.IsNullOrEmpty(resArry[num4]))
			{
				resList.Add(resArry[num4].Split(',')[0]);
				resPercent.Add(resArry[num4].Split(',')[0], int.Parse(resArry[num4].Split(',')[1]));
			}
		}
		resList.Sort(SortResRarity);
		for (int num5 = 0; num5 < resList.Count; num5++)
		{
			if (num > 3)
			{
				break;
			}
			if (!string.IsNullOrEmpty(resList.get_Item(num5)))
			{
				CommonResItemCtrl itemParent4 = CommonResItemCtrl.GetItemParent(ResGroup);
				CommonResItemCtrl.Init(itemParent4, (int resId) =>
				{
				});
				itemParent4.gameObject.SetActive(value: true);
				string type = ((resPercent.get_Item(resList.get_Item(num5)) != 100) ? HotBehaviour.LANG("386") : HotBehaviour.LANG("1036"));
				itemParent4.ShowResUIMapInfo(resList.get_Item(num5), type, useNew: true);
				num++;
				itemParent4.transform.SetAsLastSibling();
			}
		}
	}

	private int SortResRarity(string rea_a, string res_b)
	{
		int num = int.Parse(rea_a.Split('-')[1]);
		int num2 = int.Parse(res_b.Split('-')[1]);
		int num3 = int.Parse(LogicCache.DicResInfo.get_Item(num).get_Item("rarity"));
		int num4 = int.Parse(LogicCache.DicResInfo.get_Item(num2).get_Item("rarity"));
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return num2 - num;
	}

	private void CheckCardLvIsWeak()
	{
		_needArmyType.Clear();
		_needArmySolider.Clear();
		string[] array = _mapData.limitArmyTypeParam.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			_needArmyType.Add((ArmyType)int.Parse(array[i]));
		}
		if (_mapConfig.ContainsKey("limit_soldier_type") && !string.IsNullOrEmpty(_mapConfig.get_Item("limit_soldier_type")))
		{
			string[] array2 = _mapConfig.get_Item("limit_soldier_type").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				_needArmySolider.Add((ArmySoldier)int.Parse(array2[j]));
			}
		}
		int num = int.Parse(_mapConfig.get_Item("elite_level"));
		int num2 = int.Parse(_mapConfig.get_Item("level"));
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		foreach (KeyValuePair<int, CardBaseModel> item in dicCardIdCards)
		{
			CardBaseModel value = item.Value;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(value.CardId);
			if (readOnlyDictionary.get_Item("is_open") == "0" || !CheckCardCanEnterBattle(value.ArmyTypes) || !CheckCardCanEnterBattleBySolider(value.ArmySoldier) || value.Elite + _eliteLvOver < num || (value.Elite + _eliteLvOver == num && value.Level + _lvOver < num2))
			{
				continue;
			}
			colorString = "<color=#dc9321>";
			return;
		}
		colorString = "<color=#e31717>";
	}

	private bool CheckCardCanEnterBattle(List<ArmyType> types)
	{
		for (int i = 0; i < types.Count; i++)
		{
			if (_needArmyType.Contains(types.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckCardCanEnterBattleBySolider(ArmySoldier type)
	{
		if (_needArmySolider.Count == 0)
		{
			return true;
		}
		if (_needArmySolider.Contains(type))
		{
			return true;
		}
		return false;
	}
}
