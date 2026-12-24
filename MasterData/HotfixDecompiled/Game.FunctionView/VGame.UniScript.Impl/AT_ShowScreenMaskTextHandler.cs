namespace VGame.UniScript.Impl
{
	public class AT_ShowScreenMaskTextHandler : ASimpleTaskHandler<AT_ShowScreenMaskText>
	{
		protected override PresentationTaskInputRequest GetPresentationInput(AT_ShowScreenMaskText task)
		{
			return BattlePresentationTaskInputs.Text(((task.bReplace ? ((byte)1) : ((byte)0))) != 0, (string)(task.bKeyName));
		}

		protected unsafe override void OnExecute(AT_ShowScreenMaskText task)
		{
			int num = 4;
			Scene scene4 = default;
			bool flag = default;
			ET.EventSystem eventSystem4 = default;
			Scene scene5 = default;
			ref Evt_ShowScreenMaskText reference2 = default;
			Evt_ShowScreenMaskText evt_ShowScreenMaskText = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowScreenMaskText reference = default;
			int textID = default;
			while (true)
			{
				ET.EventSystem eventSystem5;
				Scene scene6;
				ref Evt_ShowScreenMaskText reference3;
				int num2;
				switch (num)
				{
				default:
					if (!ASimpleTaskHandler.TryGetPresentationInput<bool>(out *(Scene*)((UIntPtr)(&scene4)), out *(bool*)((UIntPtr)(&flag))))
					{
						return;
					}
					num = 1;
					break;
				case 2:
					eventSystem5 = eventSystem4;
					scene6 = scene5;
					reference3 = ref reference2;
					num2 = task.TextID;
					goto IL_00a7;
				case 3:
					eventSystem5 = eventSystem4;
					scene6 = scene5;
					reference3 = ref reference2;
					num2 = task.rTextID;
					goto IL_00a7;
				case 1:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Entity)(scene4)).ClientScene();
					evt_ShowScreenMaskText = default;
					if (!flag)
					{
						reference2 = ref evt_ShowScreenMaskText;
						scene5 = scene3;
						eventSystem4 = eventSystem3;
						num = 2;
					}
					else
					{
						reference2 = ref evt_ShowScreenMaskText;
						scene5 = scene3;
						eventSystem4 = eventSystem3;
						num = 3;
					}
					break;
				}
				case 0:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.TextID = textID;
						evt_ShowScreenMaskText.Duration = task.duration;
						Evt_ShowScreenMaskText evt_ShowScreenMaskText2 = evt_ShowScreenMaskText;
						TraceRt.ViewEnter((252353495));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowScreenMaskText2));
						TraceRt.ViewExit();
						return;
					}
					IL_00a7:
					textID = num2;
					reference = ref reference3;
					scene2 = scene6;
					eventSystem2 = eventSystem5;
					num = 0;
					break;
				}
			}
		}
	}
}
