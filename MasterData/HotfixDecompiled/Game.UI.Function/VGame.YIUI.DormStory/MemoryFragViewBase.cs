namespace VGame.YIUI.DormStory
{
	public abstract class MemoryFragViewBase : BaseView
	{
		public const string PkgName = "DormStory";

		public const string ResName = "MemoryFragView";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/MemoryFragView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalGroupLoopHorizontalScrollRect { get; private set; }

		public RectTransform u_ComNode_SelectRectTransform { get; private set; }

		public RectTransform u_ComImg_CheckRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DropMenuYIUIPrefabSlot { get; private set; }

		public VGame.YIUI.Common.Item_DropdownMenu u_UIItem_DropdownMenu { get; private set; }

		public UIEventP0 u_EventShowUnLock { get; private set; }

		protected UIEventHandleP0 u_EventShowUnLockHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MemoryFragViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MemoryFragViewBase)(this)).u_ComLoopScrollHorizontalGroupLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalGroupLoopHorizontalScrollRect")));
			((MemoryFragViewBase)(this)).u_ComNode_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_SelectRectTransform")));
			((MemoryFragViewBase)(this)).u_ComImg_CheckRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_CheckRectTransform")));
			((MemoryFragViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropMenuYIUIPrefabSlot")));
			((MemoryFragViewBase)(this)).u_EventShowUnLock = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShowUnLock")));
			((MemoryFragViewBase)(this)).u_EventShowUnLockHandle = (UIEventHandleP0)(((UIEventP0)(((MemoryFragViewBase)(this)).u_EventShowUnLock)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShowUnLockAction))));
			((MemoryFragViewBase)(this)).u_UIItem_DropdownMenu = (VGame.YIUI.Common.Item_DropdownMenu)(YIUIFactory.InstantiateResetToFullScreen<VGame.YIUI.Common.Item_DropdownMenu>((RectTransform)(((MemoryFragViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DropdownMenu"), (UIBase)(((MemoryFragViewBase)(this)).u_UIItem_DropdownMenu));
			((MemoryFragViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.rumTimeChildUIBase = ((MemoryFragViewBase)(this)).u_UIItem_DropdownMenu;
			((UIBase)(((MemoryFragViewBase)(this)).u_UIItem_DropdownMenu)).SetState((StateBindTreeNode)(((MemoryFragViewBase)(this)).u_ComSlot_DropMenuYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MemoryFragViewBase)(this)).u_EventShowUnLock)).Remove((UIEventHandleP0)(((MemoryFragViewBase)(this)).u_EventShowUnLockHandle));
		}

		protected virtual void OnEventShowUnLockAction()
		{
		}
	}
}
