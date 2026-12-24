namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_VtuberChallenge_RewardBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_VtuberChallenge_Reward";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Reward.prefab";

		public UIEventP0 u_EventClickReward { get; private set; }

		protected UIEventHandleP0 u_EventClickRewardHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_VtuberChallenge_RewardBase)(this)).u_EventClickReward = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickReward")));
			((Item_VtuberChallenge_RewardBase)(this)).u_EventClickRewardHandle = (UIEventHandleP0)(((UIEventP0)(((Item_VtuberChallenge_RewardBase)(this)).u_EventClickReward)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickRewardAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_VtuberChallenge_RewardBase)(this)).u_EventClickReward)).Remove((UIEventHandleP0)(((Item_VtuberChallenge_RewardBase)(this)).u_EventClickRewardHandle));
		}

		protected virtual void OnEventClickRewardAction()
		{
		}
	}
}
