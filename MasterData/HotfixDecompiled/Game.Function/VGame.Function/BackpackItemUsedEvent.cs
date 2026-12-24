namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class BackpackItemUsedEvent : AEvent<Evt_BackpackItemUsed>
	{
		protected override void Run(Scene scene, Evt_BackpackItemUsed evt)
		{
			long num2 = default;
						goto __obf_state_13_default;
			__obf_state_13_0:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Evt_ShowAwardNotifyUI evt_ShowAwardNotifyUI = new Evt_ShowAwardNotifyUI
					{
						AwardItems = ((AwardNotify)(evt.AwardNotify)).AwardItem
					};
					TraceRt.ViewEnter((46841320));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowAwardNotifyUI));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_13_default:
				if (evt.AwardNotify != null)
				{
					goto __obf_state_13_4;
				}
				return;
			__obf_state_13_2:
				{
					EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
					Evt_ShowUIPanel<long, long> evt_ShowUIPanel = new Evt_ShowUIPanel<long, long>
					{
						PanelName = "TimePowerPanel",
						p1 = evt.PrevEnergyCount,
						p2 = num2
					};
					TraceRt.ViewEnter((332877556));
					((EventSystem)(eventSystem2)).Publish((Scene)(scene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_13_1:
				if (num2 > evt.PrevEnergyCount)
				{
					goto __obf_state_13_2;
				}
				goto IL_007b;
			__obf_state_13_4:
				{
					num2 = ((AwardNotify)(evt.AwardNotify)).GetItemTotalCount((1002000001));
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_13_1;
					}
					goto IL_007b;
				}
			IL_007b:
				goto __obf_state_13_0;


		}
	}
}
