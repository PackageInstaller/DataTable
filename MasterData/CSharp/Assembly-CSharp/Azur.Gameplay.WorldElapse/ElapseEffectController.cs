namespace Azur.Gameplay.WorldElapse;

public class ElapseEffectController : ElapseControllerBase
{
	public override void OnCreate()
	{
	}

	public override void OnTranslate(EElapseTranslateEvent translate)
	{
		if (EElapseTranslateEvent.ChangeTargetState == translate)
		{
			TranslateEffect();
		}
	}

	public override void OnUpdate()
	{
	}

	public override void OnDestroy()
	{
	}

	public void TranslateEffect()
	{
	}
}
