namespace IQIGame.Onigao.GamePlay;

public abstract class HomeLandSubBaseCtrl : TModuleController
{
	protected HomeLandMainCtrl homeLandMainCtrl => FindFloorCtrl();

	private HomeLandMainCtrl FindFloorCtrl()
	{
		TController tController = parent;
		while (tController != null && !(tController is HomeLandMainCtrl))
		{
			tController = tController.parent;
		}
		return tController as HomeLandMainCtrl;
	}
}
