namespace VGame.UniScript.Impl
{
	public class AT_ShowFacePopupHandler : ASimpleTaskHandler<AT_ShowFacePopup>
	{
		protected override void OnExecute(AT_ShowFacePopup task)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (task.TipsID == 0)
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).ClientScene();
					Evt_UI_NewbieGuideOpenFacePop evt_UI_NewbieGuideOpenFacePop = new Evt_UI_NewbieGuideOpenFacePop
					{
						ParamId = task.TipsID
					};
					TraceRt.ViewEnter((ExprUtility.Xor((1733166218), (1620116939))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UI_NewbieGuideOpenFacePop));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
