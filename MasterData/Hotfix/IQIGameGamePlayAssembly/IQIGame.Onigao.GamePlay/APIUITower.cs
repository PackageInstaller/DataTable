namespace IQIGame.Onigao.GamePlay;

public class APIUITower
{
	public static string GetTowerLayerString(int lalyer)
	{
		return string.Format(UIAPI.GetText(1000226), lalyer);
	}

	public static string GetTowerRefreshEffectPath()
	{
		return "Res/03_Prefabs/Effect/UI_Effect/FX_UI_UITower_01.prefab";
	}
}
