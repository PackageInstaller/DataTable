namespace VGame.UniScript.Impl
{
	public class AT_ShowUIHandler : ASimpleTaskHandler<AT_ShowUI>
	{
		protected override void OnExecute(AT_ShowUI task)
		{
			int num = 1;
			ET.EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ShowUIPanel reference3 = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel reference = default;
			object panelName = default;
			Evt_ShowUIPanel evt_ShowUIPanel2 = default;
			while (true)
			{
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel reference2;
				string text;
				switch (num)
				{
				case 3:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					text = task.panelType;
					goto IL_0083;
				case 2:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					text = "ScreenMaskPanel";
					goto IL_0083;
				case 0:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.PanelName = (string)panelName;
						Evt_ShowUIPanel evt_ShowUIPanel = evt_ShowUIPanel2;
						TraceRt.ViewEnter((ExprUtility.Add((647683446), (-379158345))));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0083:
					panelName = text;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 0;
					continue;
				}
				ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
				Scene scene5 = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene();
				evt_ShowUIPanel2 = default;
				if (!string.IsNullOrEmpty(task.panelType))
				{
					reference3 = ref evt_ShowUIPanel2;
					scene4 = scene5;
					eventSystem4 = eventSystem5;
					num = 3;
				}
				else
				{
					reference3 = ref evt_ShowUIPanel2;
					scene4 = scene5;
					eventSystem4 = eventSystem5;
					num = 2;
				}
			}
		}
	}
}
