using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditOtherSetting : HotBehaviour
{
	public Toggle fowToggle;

	public Toggle shadowToggle;

	public Toggle roguelike;

	public Toggle useCertainEnemyOrder;

	public Dropdown baseWeatherDropdown;

	public Text baseWeatherTip;

	public static List<string> WeatherTypeStrArr = new List<string> { "无", "晴天", "雨", "暴风雨", "雪", "暴风雪", "沙尘暴" };

	public GameObject otherWeatherTemp;

	public Transform otherWeatherAnchor;

	public InputField scanInOffset;

	public GameObject changeUnitCountGo;

	public InputField changeUnitCountInput;

	public InputField maxUnitCount;

	public Toggle changeUnitToggle;

	private MapGridData _mapGridData;

	public static BattleEditOtherSetting Show(Transform parent)
	{
		BattleEditOtherSetting battleEditOtherSetting = LogicUtils.AddChild<BattleEditOtherSetting>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditOtherSetting", -1, string.Empty);
		battleEditOtherSetting.Init();
		return battleEditOtherSetting;
	}

	public void Init()
	{
		_mapGridData = MapGridLayout.inst.gridData;
		fowToggle.isOn = _mapGridData.openFOW;
		fowToggle.onValueChanged.AddListener((bool check) =>
		{
			_mapGridData.openFOW = check;
		});
		shadowToggle.isOn = _mapGridData.openShadow;
		shadowToggle.onValueChanged.AddListener((bool check) =>
		{
			_mapGridData.openShadow = check;
		});
		roguelike.isOn = _mapGridData.openRoguelike;
		roguelike.onValueChanged.AddListener((bool check) =>
		{
			_mapGridData.openRoguelike = check;
			BattleEditScene.inst.battleEdit_RoguelikeInfo.RefreshRogueInfo();
		});
		useCertainEnemyOrder.isOn = _mapGridData.useCertainEnemyOrder;
		useCertainEnemyOrder.onValueChanged.AddListener((bool check) =>
		{
			_mapGridData.useCertainEnemyOrder = check;
		});
		scanInOffset.text = _mapGridData.scanInOffset;
		scanInOffset.onEndEdit.AddListener((string val) =>
		{
			_mapGridData.scanInOffset = val;
		});
		baseWeatherTip.text = WeatherTypeStrArr.get_Item((int)BattleEditScene.inst.mapData.weather);
		for (int num = 0; num < _mapGridData.weatherDatas.Count; num++)
		{
			WeatherData weatherData = _mapGridData.weatherDatas.get_Item(num);
			ShowExtraWeather(weatherData, () =>
			{
				_mapGridData.weatherDatas.Remove(weatherData);
			});
		}
		changeUnitCountGo.SetActive(_mapGridData.openChangeUnit);
		changeUnitCountInput.text = _mapGridData.changeUnitCount.ToString();
		changeUnitCountInput.onEndEdit.AddListener((string val) =>
		{
			_mapGridData.changeUnitCount = int.Parse(val);
		});
		changeUnitToggle.isOn = _mapGridData.openChangeUnit;
		changeUnitToggle.onValueChanged.AddListener((bool check) =>
		{
			_mapGridData.openChangeUnit = check;
			changeUnitCountGo.SetActive(_mapGridData.openChangeUnit);
		});
		maxUnitCount.text = _mapGridData.maxUnitCount.ToString();
		maxUnitCount.onEndEdit.AddListener((string val) =>
		{
			_mapGridData.maxUnitCount = int.Parse(val);
		});
	}

	private void ShowExtraWeather(WeatherData weatherData, CallbackVoid deleteCb)
	{
		GameObject gameObject = Object.Instantiate(otherWeatherTemp);
		gameObject.SetActive(value: true);
		gameObject.transform.SetParent(otherWeatherAnchor);
		gameObject.transform.localPosition = Vector3.zero;
		BattleEditWeatherSetting hotComponent = gameObject.GetHotComponent<BattleEditWeatherSetting>();
		hotComponent.Init(weatherData, deleteCb);
	}

	public void OnClickAddWeather()
	{
		WeatherData weatherData = new WeatherData();
		_mapGridData.weatherDatas.Add(weatherData);
		ShowExtraWeather(weatherData, () =>
		{
			_mapGridData.weatherDatas.Remove(weatherData);
		});
	}

	public void OnClickClose()
	{
		gameObject.SetActive(value: false);
	}
}
