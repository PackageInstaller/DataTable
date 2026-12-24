namespace VGame.YIUI.ReceiveRewardTips
{
	[FriendOf(typeof(YIUI_ReceiveRewardTipsComponent))]
	public static class YIUI_ReceiveRewardTipsComponentSystem
	{
		[Event(SceneType.Client)]
		public class Evt_ShowAwardNotifyUIHandler : AEvent<Evt_ShowAwardNotifyUI>
		{
			protected override void Run(Scene scene, Evt_ShowAwardNotifyUI evt)
			{
				ItemRewardHelper.ShowAwardNotifyUI((IEnumerable<ItemMsg>)(evt.AwardItems), (string)(evt.Title));
			}
		}
	}
}
