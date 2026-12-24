namespace Slate.ActionClips
{
	[Name("展示日程结算")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class OpenScheduleWatchItemsClip : ActionClip
	{
		public bool IsShowItems = (byte)(1) != 0;

		protected override void OnEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationWatchHideItems
					{
						cleanData = ((byte)(0) != 0)
					}));
					return;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					num = ((!IsShowItems) ? 0 : 2);
					break;
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
			}
		}
	}
}
