namespace VGame.YIUI.ClaimReward
{
	public abstract class Item_ClaimRewardBase : BaseComponent
	{
		public enum EIsClaim
		{
			ToClaim,
			GoTo,
			Claimed
		}

		public const string PkgName = "ClaimReward";

		public const string ResName = "Item_ClaimReward";

		public const string ResLoadPath = "VGameUI/ClaimReward/Prefabs/DependentRes/Item_ClaimReward.prefab";

		public UIStateBinder u_ComIsClaim { get; private set; }

		public TextMeshProUGUI u_ComTxt_DescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_ProgressRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ProgressTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComGameObjectYIUIMatchUIElementSlot { get; private set; }

		public UIButton u_ComBtn_ToClaimUIButton { get; private set; }

		public UIButton u_ComBtn_GoToUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ClaimRewardBase)(this)).u_ComIsClaim = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsClaim")));
			((Item_ClaimRewardBase)(this)).u_ComTxt_DescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DescTextMeshProUGUI")));
			((Item_ClaimRewardBase)(this)).u_ComNode_ProgressRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_ProgressRectTransform")));
			((Item_ClaimRewardBase)(this)).u_ComTxt_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ProgressTextMeshProUGUI")));
			((Item_ClaimRewardBase)(this)).u_ComGameObjectYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComGameObjectYIUIMatchUIElementSlot")));
			((Item_ClaimRewardBase)(this)).u_ComBtn_ToClaimUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ToClaimUIButton")));
			((Item_ClaimRewardBase)(this)).u_ComBtn_GoToUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_GoToUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsClaim(EIsClaim stateEnum)
		{
			((UIStateBinder)(((Item_ClaimRewardBase)(this)).u_ComIsClaim)).ApplyState(((int)stateEnum));
		}
	}
}
