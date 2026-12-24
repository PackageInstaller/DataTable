namespace VGame.YIUI.Common
{
	public abstract class TacticSlotViewBase : BaseView
	{
		public const string PkgName = "Common";

		public const string ResName = "TacticSlotView";

		public const string ResLoadPath = "VGameUI/Common/Tactic/Prefabs/TacticSlotView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public DragItemSlot u_ComTacticSlotViewDragItemSlot { get; private set; }

		public UIDOTweenEx u_ComTacticSlotViewUIDOTweenEx { get; private set; }

		public RectTransform u_ComRT_SizeRectTransform { get; private set; }

		public RectTransform u_ComRT_RootRectTransform { get; private set; }

		public CanvasGroup u_ComRT_RootCanvasGroup { get; private set; }

		protected sealed override void UIBind()
		{
			((TacticSlotViewBase)(this)).u_ComTacticSlotViewDragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComTacticSlotViewDragItemSlot")));
			((TacticSlotViewBase)(this)).u_ComTacticSlotViewUIDOTweenEx = (UIDOTweenEx)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIDOTweenEx>((string)("u_ComTacticSlotViewUIDOTweenEx")));
			((TacticSlotViewBase)(this)).u_ComRT_SizeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_SizeRectTransform")));
			((TacticSlotViewBase)(this)).u_ComRT_RootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_RootRectTransform")));
			((TacticSlotViewBase)(this)).u_ComRT_RootCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComRT_RootCanvasGroup")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
