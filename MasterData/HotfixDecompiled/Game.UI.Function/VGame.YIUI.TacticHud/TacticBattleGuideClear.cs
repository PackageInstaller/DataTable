namespace VGame.YIUI.TacticHud
{
	[Event(SceneType.Client)]
	public class TacticBattleGuideClear : AEvent<Evt_BattleGuideClear>
	{
		protected override void Run(Scene scene, Evt_BattleGuideClear evt)
		{
			int num = 1;
			YIUI_TacticHudComponent yIUI_TacticHudComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					yIUI_TacticHudComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>();
					if (yIUI_TacticHudComponent != null)
					{
						break;
					}
					return;
				case 0:
					yIUI_TacticHudComponent.ForceShow = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}
	}
}
