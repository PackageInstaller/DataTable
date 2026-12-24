namespace VGame.UniScript.Impl
{
	public class AT_ShowScreenSubtitlesHandler : ASimpleTaskHandler<AT_ShowScreenSubtitles>
	{
		protected override PresentationTaskInputRequest GetPresentationInput(AT_ShowScreenSubtitles task)
		{
			return BattlePresentationTaskInputs.Text(((task.bReplace ? ((byte)1) : ((byte)0))) != 0, (string)(task.bKeyName));
		}

		protected unsafe override void OnExecute(AT_ShowScreenSubtitles task)
		{
			int num = 0;
			ET.EventSystem eventSystem4 = default;
			Scene scene5 = default;
			ref Evt_ShowScreenSubtitlesText reference2 = default;
			Scene scene4 = default;
			bool flag = default;
			Evt_ShowScreenSubtitlesText evt_ShowScreenSubtitlesText = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowScreenSubtitlesText reference = default;
			int textID = default;
			while (true)
			{
				ET.EventSystem eventSystem5;
				Scene scene6;
				ref Evt_ShowScreenSubtitlesText reference3;
				int num2;
				switch (num)
				{
				case 3:
					eventSystem5 = eventSystem4;
					scene6 = scene5;
					reference3 = ref reference2;
					num2 = task.rTextID;
					goto IL_00a7;
				default:
					if (!ASimpleTaskHandler.TryGetPresentationInput<bool>(out *(Scene*)((UIntPtr)(&scene4)), out *(bool*)((UIntPtr)(&flag))))
					{
						return;
					}
					num = 2;
					break;
				case 4:
					eventSystem5 = eventSystem4;
					scene6 = scene5;
					reference3 = ref reference2;
					num2 = task.TextID;
					goto IL_00a7;
				case 2:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Entity)(scene4)).ClientScene();
					evt_ShowScreenSubtitlesText = default;
					if (!flag)
					{
						reference2 = ref evt_ShowScreenSubtitlesText;
						scene5 = scene3;
						eventSystem4 = eventSystem3;
						num = 4;
					}
					else
					{
						reference2 = ref evt_ShowScreenSubtitlesText;
						scene5 = scene3;
						eventSystem4 = eventSystem3;
						num = 3;
					}
					break;
				}
				case 1:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.TextID = textID;
						evt_ShowScreenSubtitlesText.Duration = task.duration;
						evt_ShowScreenSubtitlesText.Pos = task.pos;
						evt_ShowScreenSubtitlesText.Delay = task.delay;
						evt_ShowScreenSubtitlesText.BQueue = task.bQueue;
						Evt_ShowScreenSubtitlesText evt_ShowScreenSubtitlesText2 = evt_ShowScreenSubtitlesText;
						TraceRt.ViewEnter((ExprUtility.Xor((755559150), (976670187))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowScreenSubtitlesText2));
						TraceRt.ViewExit();
						return;
					}
					IL_00a7:
					textID = num2;
					reference = ref reference3;
					scene2 = scene6;
					eventSystem2 = eventSystem5;
					num = 1;
					break;
				}
			}
		}
	}
}
