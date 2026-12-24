namespace VGame.YIUI.Common
{
	public abstract class MemoryCardDetailContentBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "MemoryCardDetailContent";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/MemoryCardDetailContent.prefab";

		public UIAnimationAdapter u_ComMemoryCardDetailViewUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_titleTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_MemotyCardYIUIPrefabSlot { get; private set; }

		public MemoryCoverComp u_UIMemoryCoverComp { get; private set; }

		public UIEventP0 u_EventClosePanel { get; private set; }

		protected UIEventHandleP0 u_EventClosePanelHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MemoryCardDetailContentBase)(this)).u_ComMemoryCardDetailViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMemoryCardDetailViewUIAnimationAdapter")));
			((MemoryCardDetailContentBase)(this)).u_ComTxt_titleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_titleTextMeshProUGUI")));
			((MemoryCardDetailContentBase)(this)).u_ComSlot_MemotyCardYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_MemotyCardYIUIPrefabSlot")));
			((MemoryCardDetailContentBase)(this)).u_EventClosePanel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClosePanel")));
			((MemoryCardDetailContentBase)(this)).u_EventClosePanelHandle = (UIEventHandleP0)(((UIEventP0)(((MemoryCardDetailContentBase)(this)).u_EventClosePanel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClosePanelAction))));
			((MemoryCardDetailContentBase)(this)).u_UIMemoryCoverComp = (MemoryCoverComp)(YIUIFactory.InstantiateResetToFullScreen<MemoryCoverComp>((RectTransform)(((MemoryCardDetailContentBase)(this)).u_ComSlot_MemotyCardYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIMemoryCoverComp"), (UIBase)(((MemoryCardDetailContentBase)(this)).u_UIMemoryCoverComp));
			((MemoryCardDetailContentBase)(this)).u_ComSlot_MemotyCardYIUIPrefabSlot.rumTimeChildUIBase = ((MemoryCardDetailContentBase)(this)).u_UIMemoryCoverComp;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MemoryCardDetailContentBase)(this)).u_EventClosePanel)).Remove((UIEventHandleP0)(((MemoryCardDetailContentBase)(this)).u_EventClosePanelHandle));
		}

		protected virtual void OnEventClosePanelAction()
		{
		}
	}
}
