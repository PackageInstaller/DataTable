namespace VGame.YIUI.TacticHud
{
	[Event(SceneType.Client)]
	public class UIForceShowTactic_Event : AEvent<Evt_UIForceShowTactic>
	{
		protected override void Run(Scene scene, Evt_UIForceShowTactic evt)
		{
			int num = 0;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					yIUI_TacticHudComponent.ForceShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
				if (yIUI_TacticHudComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
