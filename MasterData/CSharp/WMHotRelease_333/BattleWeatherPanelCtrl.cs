using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleWeatherPanelCtrl : HotBehaviour
{
	public Image Weather;

	public Image Climate;

	public Image Terrain;

	public Image BattleTime;

	public Text WeatherText;

	public Text ClimateText;

	public Text TerrainText;

	public Text BattleTimeText;

	public GameObject SpecialPannel;

	private bool _needShowPanel;

	public void Init(MapData mapdata)
	{
		WMResourcesHelper.LoadSpriteToImage(Weather, "WeatherType", "hj-" + 1 + "_" + (int)mapdata.weather);
		Weather.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(Climate, "WeatherType", "hj-" + 2 + "_" + (int)mapdata.climate);
		Climate.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(Terrain, "WeatherType", "hj-" + 3 + "_" + (int)mapdata.terrain);
		Terrain.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(BattleTime, "WeatherType", "hj-" + 4 + "_" + (int)mapdata.battleTime);
		BattleTime.SetNativeSize();
		ClimateText.text = Define.GetClimateName(mapdata.climate);
		BattleTimeText.text = Define.GetTimeName(mapdata.battleTime);
		TerrainText.text = Define.GetTerrainName(mapdata.terrain);
		WeatherText.text = Define.GetWeatherName(mapdata.weather);
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicMapEnvironmentConfig = LogicCache.DicMapEnvironmentConfig;
		_needShowPanel = false;
		if (mapdata.weather == global::Weather.Sandstorms)
		{
			_needShowPanel = true;
			SpecialEnvironmentItemCtrl.Show(SpecialPannel.transform, Define.GetWeatherName(mapdata.weather), dicMapEnvironmentConfig.get_Item(1 + "_" + (int)mapdata.weather).get_Item("desc"));
		}
		if (mapdata.climate == global::Climate.Frigid || mapdata.climate == global::Climate.Tropic)
		{
			_needShowPanel = true;
			SpecialEnvironmentItemCtrl.Show(SpecialPannel.transform, Define.GetClimateName(mapdata.climate), dicMapEnvironmentConfig.get_Item(2 + "_" + (int)mapdata.climate).get_Item("desc"));
		}
		if (mapdata.battleTime == global::BattleTime.NighttimeWithSkill)
		{
			_needShowPanel = true;
			BattleTimeText.text = HotBehaviour.LANG("188");
			SpecialEnvironmentItemCtrl.Show(SpecialPannel.transform, Define.GetTimeName(mapdata.battleTime), dicMapEnvironmentConfig.get_Item(4 + "_" + (int)mapdata.battleTime).get_Item("desc"));
		}
		SpecialPannel.SetActive(_needShowPanel);
	}
}
