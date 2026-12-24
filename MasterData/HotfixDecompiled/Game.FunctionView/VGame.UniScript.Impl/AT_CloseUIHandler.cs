namespace VGame.UniScript.Impl
{
	public class AT_CloseUIHandler : ASimpleTaskHandler<AT_CloseUI>
	{
		protected override void OnExecute(AT_CloseUI task)
		{
						goto __obf_state_18_default;
			__obf_state_18_default:
				if (string.IsNullOrWhiteSpace(task.panelType))
				{
					goto __obf_state_18_1;
				}
				goto IL_0036;
			__obf_state_18_1:
				task.panelType = "ScreenMaskPanel";
				goto IL_0036;
			__obf_state_18_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene();
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = task.panelType
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((1144839315), (323193200))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					return;
				}
			IL_0036:
				goto __obf_state_18_0;


		}
	}
}
