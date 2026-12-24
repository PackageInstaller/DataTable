namespace VGame.YIUI.CultivationBubble
{
	public abstract class CultivationRPStoryBubbleItemBase : BaseComponent
	{
		public enum EBubbleRank
		{
			State0_yellow,
			State1_purple
		}

		public const string PkgName = "CultivationBubble";

		public const string ResName = "CultivationRPStoryBubbleItem";

		public const string ResLoadPath = "VGameUI/CultivationBubble/Prefabs/DependentRes/Items/CultivationRPStoryBubbleItem.prefab";

		public TextMeshProUGUI u_ComText_ContentTextMeshProUGUI { get; private set; }

		public UIButton u_ComImg_BGUIButton { get; private set; }

		public RectTransform u_ComContainer_ContentRectTransform { get; private set; }

		public Animator u_ComCultivationStoryBubbleItemAnimator { get; private set; }

		public UIStateBinder u_ComBubbleRank { get; private set; }

		public RectTransform u_ComContainer_RPRectTransform { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationRPStoryBubbleItemBase)(this)).u_ComText_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ContentTextMeshProUGUI")));
			((CultivationRPStoryBubbleItemBase)(this)).u_ComImg_BGUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImg_BGUIButton")));
			((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_ContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_ContentRectTransform")));
			((CultivationRPStoryBubbleItemBase)(this)).u_ComCultivationStoryBubbleItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationStoryBubbleItemAnimator")));
			((CultivationRPStoryBubbleItemBase)(this)).u_ComBubbleRank = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBubbleRank")));
			((CultivationRPStoryBubbleItemBase)(this)).u_ComContainer_RPRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_RPRectTransform")));
			((CultivationRPStoryBubbleItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((CultivationRPStoryBubbleItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationRPStoryBubbleItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationRPStoryBubbleItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((CultivationRPStoryBubbleItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		protected virtual void ApplyStateBubbleRank(EBubbleRank stateEnum)
		{
			((UIStateBinder)(((CultivationRPStoryBubbleItemBase)(this)).u_ComBubbleRank)).ApplyState(((int)stateEnum));
		}
	}
}
