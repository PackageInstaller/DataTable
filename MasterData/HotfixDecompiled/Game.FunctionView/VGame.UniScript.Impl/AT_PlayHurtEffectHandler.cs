namespace VGame.UniScript.Impl
{
	public sealed class AT_PlayHurtEffectHandler : ASimpleTaskHandler<AT_PlayHurtEffect>
	{
		protected override PresentationTaskInputRequest GetPresentationInput(AT_PlayHurtEffect task)
		{
			return BattlePresentationTaskInputs.HurtEffect((string)(task.res));
		}

		protected unsafe override void OnExecute(AT_PlayHurtEffect task)
		{
			int num = 0;
			Scene scene2 = default;
			Evt_HurtHitEffect evt_HurtHitEffect = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!ASimpleTaskHandler.TryGetPresentationInput<Evt_HurtHitEffect>(out *(Scene*)((UIntPtr)(&scene2)), out *(Evt_HurtHitEffect*)((UIntPtr)(&evt_HurtHitEffect))))
					{
						return;
					}
					break;
				case 1:
				{
					evt_HurtHitEffect.EffectSoundId = task.soundId;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					Evt_HurtHitEffect evt_HurtHitEffect2 = evt_HurtHitEffect;
					TraceRt.ViewEnter((61791107));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HurtHitEffect2));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
