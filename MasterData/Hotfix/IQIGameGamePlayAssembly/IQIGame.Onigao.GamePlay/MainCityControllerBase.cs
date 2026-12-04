namespace IQIGame.Onigao.GamePlay;

public abstract class MainCityControllerBase : TModuleController
{
	public MainCityRegionCtrl regionCtrl => parent as MainCityRegionCtrl;

	public MainCityController mainCityCtrl => regionCtrl.parent as MainCityController;
}
