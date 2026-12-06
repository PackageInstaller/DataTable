using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MonsterInfoSceneCtrl : WMBaseDialog
{
	public RawImage BG;

	public GameObject Group;

	public RectTransform Content;

	public RawImage MapImage;

	public Text MaxCount;

	public RectTransform TextGroup;

	public GameObject[] Soliders;

	public Image[] SoliderImage;

	public Text[] SoliderNames;

	public RectTransform WeatherGroup;

	public WeatherInfoItemCtrl TimeItem;

	public WeatherInfoItemCtrl WeatherItem;

	public WeatherInfoItemCtrl TerrainItem;

	public WeatherInfoItemCtrl ClimateItem;

	private MapData _mapData;

	private float _leftHight = 620f;

	private float _rightHight = 26f;

	private float _beforeSize = 737f;

	private CallbackVoid _hideCallback;

	public static void Show(MapData mapData, CallbackVoid hideCallback = null, CallBackVoid openCallback = null)
	{
		MonsterInfoSceneCtrl monsterInfoSceneCtrl = LogicUtils.AddChild<MonsterInfoSceneCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterStoryLine/MonsterInfoScene.prefab", -1, string.Empty);
		monsterInfoSceneCtrl.Init(mapData, hideCallback, openCallback);
	}

	private void Init(MapData mapData, CallbackVoid hideCallback, CallBackVoid openCallback)
	{
		_mapData = mapData;
		_hideCallback = hideCallback;
		EffectUtils.ShowBlurEffect(gameObject, BG, openCallback);
		string[] array = _mapData.monsterInfo.Split(';');
		string[] array2 = _mapData.monsterIsNew.Split(';');
		_leftHight = 663f;
		for (int i = 0; i < array.Length; i++)
		{
			MonsterInfoItemCtrl monsterInfoItemCtrl = MonsterInfoItemCtrl.Show(Group);
			bool isNew = false;
			if (array2.Length <= i)
			{
				Debug.LogError("敌人信息配置错误");
			}
			else if (array2[i] == "1")
			{
				isNew = true;
			}
			monsterInfoItemCtrl.Init(array[i], isNew, _mapData.recommendElite, _mapData.recommendLevel);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(Group.GetComponent<RectTransform>());
		_rightHight = Group.GetComponent<LayoutGroup>().preferredHeight + 20f;
		MaxCount.text = string.Format(HotBehaviour.LANG("1631"), _mapData.limitUnitCount);
		WMResourcesHelper.LoadTextureToRawImage(MapImage, "Textures/BattleScreenShot/" + _mapData.id + ".png");
		if (string.IsNullOrEmpty(_mapData.RecommendSoldiers))
		{
			TextGroup.gameObject.SetActive(value: false);
			WeatherGroup.localPosition = TextGroup.localPosition;
		}
		else
		{
			string[] array3 = _mapData.RecommendSoldiers.Split(';');
			for (int j = 0; j < array3.Length && j < SoliderImage.Length; j++)
			{
				ArmySoldier armySoldier = (ArmySoldier)int.Parse(array3[j]);
				WMResourcesHelper.LoadSpriteToImage(SoliderImage[j], "SoldierType", StringConcatCache.GetArmySoldierImgName(armySoldier));
				SoliderImage[j].SetNativeSize();
				SoliderNames[j].text = Define.GetArmySoldierName((ArmySoldier)int.Parse(array3[j]));
				Soliders[j].SetActive(value: true);
			}
			WeatherGroup.localPosition = new Vector2(WeatherGroup.localPosition.x, TextGroup.localPosition.y - (float)array3.Length * 50f - 60f);
		}
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicMapEnvironmentConfig = LogicCache.DicMapEnvironmentConfig;
		BattleTime battleTime = _mapData.battleTime;
		int num = (int)battleTime;
		if (battleTime == BattleTime.NighttimeWithSkill)
		{
			num = 1;
			string imageName = "battleTime-" + num;
			string timeName = Define.GetTimeName(battleTime);
			string desc = dicMapEnvironmentConfig.get_Item(4 + "_" + (int)battleTime).get_Item("desc");
			TimeItem.Init(imageName, timeName, desc);
			_leftHight += TimeItem.GetSize();
		}
		else
		{
			TimeItem.gameObject.SetActive(value: false);
		}
		Weather weather = _mapData.weather;
		if (weather != Weather.Sandstorms)
		{
			WeatherItem.gameObject.SetActive(value: false);
		}
		else
		{
			string imageName2 = "weather-" + (int)weather;
			string weatherName = Define.GetWeatherName(weather);
			string desc2 = dicMapEnvironmentConfig.get_Item(1 + "_" + (int)weather).get_Item("desc");
			WeatherItem.Init(imageName2, weatherName, desc2);
			_leftHight += WeatherItem.GetSize();
		}
		Climate climate = _mapData.climate;
		if (climate == Climate.Temperate)
		{
			ClimateItem.gameObject.SetActive(value: false);
		}
		else
		{
			string imageName3 = "climate-" + (int)climate;
			string climateName = Define.GetClimateName(climate);
			string desc3 = dicMapEnvironmentConfig.get_Item(2 + "_" + (int)climate).get_Item("desc");
			ClimateItem.Init(imageName3, climateName, desc3);
			_leftHight += ClimateItem.GetSize();
		}
		Terrain terrain = _mapData.terrain;
		string imageName4 = "terrain-" + (int)terrain;
		string terrainName = Define.GetTerrainName(terrain);
		string desc4 = dicMapEnvironmentConfig.get_Item(3 + "_" + (int)terrain).get_Item("desc");
		TerrainItem.Init(imageName4, terrainName, desc4);
		_leftHight += TerrainItem.GetSize();
		float num2 = ((!(_leftHight >= _rightHight)) ? _rightHight : _leftHight);
		if (num2 > _beforeSize)
		{
			Content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
		}
	}

	public void OnClickClose()
	{
		if (_hideCallback != null)
		{
			_hideCallback();
		}
		HotBehaviour.Destroy(gameObject);
	}
}
