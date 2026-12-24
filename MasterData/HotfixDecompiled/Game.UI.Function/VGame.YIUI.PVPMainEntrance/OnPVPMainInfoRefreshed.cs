namespace VGame.YIUI.PVPMainEntrance
{
	[Event(SceneType.Client)]
	public class OnPVPMainInfoRefreshed : AEvent<PVPMainInfoRefreshedEvent>
	{
		protected override void Run(Scene scene, PVPMainInfoRefreshedEvent evt)
		{
			int num = 1;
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
				case 0:
				{
					YIUIComponent instance = YIUIComponent.Instance;
					TraceRt.ViewEnter((182614573));
					YIUI_PVPMainEntranceComponent yIUI_PVPMainEntranceComponent = ((Entity)(instance)).GetOrAddComponent<YIUI_PVPMainEntranceComponent>();
					TraceRt.ViewExit();
					((BindableProperty<int>)(yIUI_PVPMainEntranceComponent.MaxFreeCount)).Value = (((ZoneArenaMainInfo)(evt.zoneArenaMainInfo)).TotalCnt);
					((BindableProperty<int>)(yIUI_PVPMainEntranceComponent.RemainFreeCount)).Value = (((ZoneArenaMainInfo)(evt.zoneArenaMainInfo)).RemainCnt);
					((BindableProperty<bool>)(yIUI_PVPMainEntranceComponent.IsArenaOngoing)).Value = ((((uint)((ZoneArenaMainInfo)(evt.zoneArenaMainInfo)).Status > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
					((BindableProperty<int>)(yIUI_PVPMainEntranceComponent.ChestGrade)).Value = (PVPChestGrade.Resolve((((ZoneArenaMainInfo)(evt.zoneArenaMainInfo)).WinBattleCnt)));
					return;
				}
				}
				num = 0;
			}
		}
	}
}
