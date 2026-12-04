using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class DynMainCityRegion : IReusableClass
{
	public CfgRegionInstance cfgRegion { get; private set; }

	public MainCitySceneConfig gameplayConfig { get; private set; }

	public MainCityRegionData regionSaveData { get; private set; }

	public uint MaxStore => 1u;

	public static DynMainCityRegion Create(CfgRegionInstance cfgRegion, MainCitySceneConfig gameplayConfig, MainCityRegionData regionSaveData)
	{
		DynMainCityRegion dynMainCityRegion = ClassPool<DynMainCityRegion>.Get();
		dynMainCityRegion.cfgRegion = cfgRegion;
		dynMainCityRegion.gameplayConfig = gameplayConfig;
		dynMainCityRegion.regionSaveData = regionSaveData;
		return dynMainCityRegion;
	}

	public void Release()
	{
		ClassPool<DynMainCityRegion>.Put(this);
	}

	public void OnReset()
	{
		cfgRegion = null;
		gameplayConfig = null;
		regionSaveData = null;
	}
}
