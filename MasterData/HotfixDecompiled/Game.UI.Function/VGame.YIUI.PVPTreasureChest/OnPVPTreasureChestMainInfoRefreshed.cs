namespace VGame.YIUI.PVPTreasureChest
{
	[Event(SceneType.Client)]
	public class OnPVPTreasureChestMainInfoRefreshed : AEvent<PVPMainInfoRefreshedEvent>
	{
		protected override void Run(Scene scene, PVPMainInfoRefreshedEvent evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.zoneArenaMainInfo == null)
					{
						return;
					}
					break;
				case 1:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					TraceRt.ViewEnter((944700118 ^ 0x2EDE175B));
					YIUI_PVPTreasureChestComponent yIUI_PVPTreasureChestComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_PVPTreasureChestComponent>();
					TraceRt.ViewExit();
					((YIUI_PVPTreasureChestComponent)(yIUI_PVPTreasureChestComponent)).ApplyMainInfo((ZoneArenaMainInfo)(evt.zoneArenaMainInfo));
					return;
				}
				}
				num = 1;
			}
		}
	}
}
