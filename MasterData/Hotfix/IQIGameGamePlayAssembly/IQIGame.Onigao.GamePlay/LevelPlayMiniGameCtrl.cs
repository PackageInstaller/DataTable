namespace IQIGame.Onigao.GamePlay;

public class LevelPlayMiniGameCtrl : LevelPlaySubBaseCtrl
{
	public LevelPlayMiniGameCtrl()
	{
		AddSubControllers();
	}

	private void AddSubControllers()
	{
		AddSubController<LevelPlayPushEntityCtrl>();
		AddSubController<MiniGameNpcTailingCtrl>();
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
	}

	protected override void OnDispose()
	{
	}
}
