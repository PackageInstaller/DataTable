namespace VGame.YIUI.AssistCard
{
	public abstract class Item_AssistCardSelectBase : BaseComponent
	{
		public enum EAssistCardStatus
		{
			Noraml,
			Select,
			Gray
		}

		public enum EGrayStatus
		{
			Delegate,
			Locked
		}

		public const string PkgName = "AssistCard";

		public const string ResName = "Item_AssistCardSelect";

		public const string ResLoadPath = "VGameUI/AssistCard/Prefabs/DependentRes/Item_AssistCardSelect.prefab";

		public UIStateBinder u_ComAssistCardStatus { get; private set; }

		public UIStateBinder u_ComItem_AssistCardSelectUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistCardSelectUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SkillsYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComNode_NewBadge { get; private set; }

		public RectTransform u_ComNode_CommissionTipsRectTransform { get; private set; }

		public RectTransform u_ComNode_StarUpRed { get; private set; }

		public Item_AssistCard_Big u_UIItem_AssistCard_Big { get; private set; }

		public UIEventP0 u_EventBtnDetail { get; private set; }

		protected UIEventHandleP0 u_EventBtnDetailHandle { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AssistCardSelectBase)(this)).u_ComAssistCardStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAssistCardStatus")));
			((Item_AssistCardSelectBase)(this)).u_ComItem_AssistCardSelectUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_AssistCardSelectUIStateBinder")));
			((Item_AssistCardSelectBase)(this)).u_ComItem_AssistCardSelectUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistCardSelectUIAnimationAdapter")));
			((Item_AssistCardSelectBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_AssistCardSelectBase)(this)).u_ComSlot_SkillsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SkillsYIUIMatchUIElementSlot")));
			((Item_AssistCardSelectBase)(this)).u_ComNode_NewBadge = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_NewBadge")));
			((Item_AssistCardSelectBase)(this)).u_ComNode_CommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CommissionTipsRectTransform")));
			((Item_AssistCardSelectBase)(this)).u_ComNode_StarUpRed = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_StarUpRed")));
			((Item_AssistCardSelectBase)(this)).u_EventBtnDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnDetail")));
			((Item_AssistCardSelectBase)(this)).u_EventBtnDetailHandle = (UIEventHandleP0)(((UIEventP0)(((Item_AssistCardSelectBase)(this)).u_EventBtnDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnDetailAction))));
			((Item_AssistCardSelectBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Item_AssistCardSelectBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Item_AssistCardSelectBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((Item_AssistCardSelectBase)(this)).u_UIItem_AssistCard_Big = (Item_AssistCard_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AssistCard_Big>((string)("Item_AssistCard_Big")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_AssistCardSelectBase)(this)).u_EventBtnDetail)).Remove((UIEventHandleP0)(((Item_AssistCardSelectBase)(this)).u_EventBtnDetailHandle));
			((UIEventP0)(((Item_AssistCardSelectBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Item_AssistCardSelectBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventBtnDetailAction()
		{
		}

		protected virtual void OnEventSelectAction()
		{
		}

		public virtual void ApplyStateAssistCardStatus(EAssistCardStatus stateEnum)
		{
			((UIStateBinder)(((Item_AssistCardSelectBase)(this)).u_ComAssistCardStatus)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateGrayStatus(EGrayStatus stateEnum)
		{
			((UIStateBinder)(((Item_AssistCardSelectBase)(this)).u_ComItem_AssistCardSelectUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
