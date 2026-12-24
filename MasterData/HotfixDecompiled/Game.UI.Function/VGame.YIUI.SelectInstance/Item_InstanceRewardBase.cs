namespace VGame.YIUI.SelectInstance
{
	public abstract class Item_InstanceRewardBase : BaseComponent
	{
		public const string PkgName = "SelectInstance";

		public const string ResName = "Item_InstanceReward";

		public const string ResLoadPath = "VGameUI/SelectInstance/Prefabs/DependentRes/Item_InstanceReward.prefab";

		public YIUIClickEffect u_ComBtn_RewardYIUIClickEffect { get; private set; }

		public UIButton u_ComBtn_RewardUIButton { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventBtnRewardClick { get; private set; }

		protected UIEventHandleP0 u_EventBtnRewardClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_InstanceRewardBase)(this)).u_ComBtn_RewardYIUIClickEffect = (YIUIClickEffect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIClickEffect>((string)("u_ComBtn_RewardYIUIClickEffect")));
			((Item_InstanceRewardBase)(this)).u_ComBtn_RewardUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_RewardUIButton")));
			((Item_InstanceRewardBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_InstanceRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_InstanceRewardBase)(this)).u_EventBtnRewardClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnRewardClick")));
			((Item_InstanceRewardBase)(this)).u_EventBtnRewardClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_InstanceRewardBase)(this)).u_EventBtnRewardClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnRewardClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_InstanceRewardBase)(this)).u_EventBtnRewardClick)).Remove((UIEventHandleP0)(((Item_InstanceRewardBase)(this)).u_EventBtnRewardClickHandle));
		}

		protected virtual void OnEventBtnRewardClickAction()
		{
		}
	}
}
