namespace VGame.YIUI.LoadingAnimation
{
	[FriendOf(typeof(YIUI_LoadingAnimationComponent))]
	public static class YIUI_LoadingAnimationComponentSystem
	{
		[Event(SceneType.Client)]
		public class BattleLoadingStageEvent : AEvent<YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage>
		{
			protected override void Run(Scene scene, YIUI_LoadingAnimationComponent.Evt_BattleLoadingStage evt)
			{
								goto __obf_state_562_default;
				__obf_state_562_2:
					if (evt.Stage != 2)
					{
						goto __obf_state_562_0;
					}
					return;
				__obf_state_562_0:
					_ = evt.Stage;
					_ = 3;
					return;
				__obf_state_562_default:
					if (evt.Stage != (1))
					{
						goto __obf_state_562_2;
					}
					return;


			}
		}
	}
}
