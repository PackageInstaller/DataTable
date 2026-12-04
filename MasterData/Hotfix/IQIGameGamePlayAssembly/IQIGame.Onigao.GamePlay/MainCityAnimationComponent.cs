namespace IQIGame.Onigao.GamePlay;

public class MainCityAnimationComponent : EntityAnimationComponent
{
	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		base.OnComponentEvent(eventType, arg);
		if (eventType == TComponentEvent.OnEntityObjectLoaded && !isBubbleAnimationActive && _entity.defaultAnimActionCid != 0)
		{
			RestoreDefaultAnimation();
		}
	}

	public void PlayAttack()
	{
		if (animator != null)
		{
			animator.CrossFade(AnimationConst.Name_Attact, 0f);
		}
	}
}
