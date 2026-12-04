namespace IQIGame.Onigao.GamePlay;

public class MainCityEntityPathNavigationComponent : EntityPathNavigationComponent
{
	protected override float WaitMaxDistance => 3f;

	protected override float DontWaitDistance2FinalPos => 1f;

	protected override float LateralToleranceDistance => 4f;

	protected override void BeforeStart()
	{
		(_entity as MainCityNormalEntity)?.StopAI();
	}

	protected override void OnNormallyEnd()
	{
		(_entity as MainCityNormalEntity)?.TryTriggerService(MainCityTriggerType.NavigationArrived, out var _);
	}
}
