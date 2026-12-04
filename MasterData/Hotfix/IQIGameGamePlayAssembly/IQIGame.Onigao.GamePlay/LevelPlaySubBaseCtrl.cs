namespace IQIGame.Onigao.GamePlay;

public abstract class LevelPlaySubBaseCtrl : TModuleController
{
	protected LevelPlayController levelPlayCtrl => regionCtrl.levelPlayCtrl;

	protected LevelPlayRegionController regionCtrl => FindRegionCtrl();

	private LevelPlayRegionController FindRegionCtrl()
	{
		TController tController = parent;
		while (tController != null && !(tController is LevelPlayRegionController))
		{
			tController = tController.parent;
		}
		return tController as LevelPlayRegionController;
	}
}
