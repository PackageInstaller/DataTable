namespace IQIGame.Onigao.GamePlay;

public abstract class TModuleController : TController
{
	protected override void OnControllerEvent(TControllerEvent evt)
	{
		switch (evt)
		{
		case TControllerEvent.OnModuleGameplayInit:
			OnModuleGameplayInit();
			break;
		case TControllerEvent.OnSceneLoaded:
			OnSceneLoaded();
			break;
		}
	}

	protected abstract void OnModuleGameplayInit();

	protected abstract void OnSceneLoaded();
}
