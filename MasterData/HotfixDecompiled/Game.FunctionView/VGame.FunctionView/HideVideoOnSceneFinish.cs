namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HideVideoOnSceneFinish : AEvent<Evt_SceneChangeFinish>
	{
		protected override void Run(Scene scene, Evt_SceneChangeFinish evt)
		{
			if (YIUIComponent.Instance == null)
			{
				return;
			}
			PlayerComponent playerComponent = default;
						goto __obf_state_348_default;
			__obf_state_348_2:
				{
					int num2 = 0;
					TraceRt.ViewEnter((223742672));
					UIHelper.ShowVideoBg((((byte)num2)) != 0);
					TraceRt.ViewExit();
					return;
				}
			__obf_state_348_1:
				if (((PlayerComponent)(playerComponent)).bFromLogin)
				{
					goto __obf_state_348_0;
				}
				return;
			__obf_state_348_0:
				if (((PlayerComponent)(playerComponent)).IsNewPlayer())
				{
					return;
				}
				goto IL_007b;
			__obf_state_348_3:
				if (evt.gameSceneType != 2)
				{
					goto __obf_state_348_2;
				}
				return;
			__obf_state_348_default:
				{
					playerComponent = ((Entity)(YIUIComponent.Instance)).PlayerComp();
					if (evt.gameSceneType == 3)
					{
						if (playerComponent != null)
						{
							goto __obf_state_348_1;
						}
						return;
					}
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_348_3;


		}
	}
}
