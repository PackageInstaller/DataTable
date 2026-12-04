namespace IQIGame.Onigao.GamePlay;

public class BuddySimpleEntity : BaseBuddyEntity
{
	protected override void UpdateActionOnStandby()
	{
		if (!_moveComponent.isLookingAtOtherEntity)
		{
			_moveComponent.StartLookAtTarget(_master);
		}
	}

	protected override void OnStartNav()
	{
		_moveComponent.StopLookAtEntity();
	}
}
