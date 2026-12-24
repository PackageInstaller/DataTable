namespace VGame.YIUI.Common
{
	public abstract class MatchRecordDetailContentBase : BaseComponent
	{
		public enum EShowConfirm
		{
			ShowConfimm,
			NoshowConfimm,
			None
		}

		public enum ECollect
		{
			Collected,
			NoCollect
		}

		public const string PkgName = "Common";

		public const string ResName = "MatchRecordDetailContent";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/MatchRecordDetailContent.prefab";

		public UIStateBinder u_ComShowConfirm { get; private set; }

		public UIStateBinder u_ComCollect { get; private set; }

		public UIAnimationAdapter u_ComFindDetailsViewUIAnimationAdapter { get; private set; }

		public UIButton u_ComCloseUIButton { get; private set; }

		public RectTransform u_ComBtn_RecycleRectTransform { get; private set; }

		public RectTransform u_ComBtn_FixRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TiemTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_PlaceInfoTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMask_PicRectTransform { get; private set; }

		public RawImage u_ComImg_PictureRawImage { get; private set; }

		public YIUIPrefabSlot u_ComImageYIUIPrefabSlot_1 { get; private set; }

		public RectTransform u_ComNode_CollectRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_ModifyRectTransform { get; private set; }

		public RectTransform u_ComNode_StaminaRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSlot_IconlistRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComNode_IconlistYIUIMatchUIElementSlot { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopVerticalScrollRect { get; private set; }

		public YIUIPrefabSlot u_ComImageYIUIPrefabSlot { get; private set; }

		public Item_CultivationScore u_UIItem_CultivationScore { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public UIEventP0 u_EventClickRecycle { get; private set; }

		protected UIEventHandleP0 u_EventClickRecycleHandle { get; private set; }

		public UIEventP0 u_EventClickFix { get; private set; }

		protected UIEventHandleP0 u_EventClickFixHandle { get; private set; }

		public UIEventP0 u_EventClickModifyName { get; private set; }

		protected UIEventHandleP0 u_EventClickModifyNameHandle { get; private set; }

		public UIEventP0 u_EventClickExpandScreen { get; private set; }

		protected UIEventHandleP0 u_EventClickExpandScreenHandle { get; private set; }

		public UIEventP0 u_EventClickCollect { get; private set; }

		protected UIEventHandleP0 u_EventClickCollectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MatchRecordDetailContentBase)(this)).u_ComShowConfirm = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShowConfirm")));
			((MatchRecordDetailContentBase)(this)).u_ComCollect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCollect")));
			((MatchRecordDetailContentBase)(this)).u_ComFindDetailsViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComFindDetailsViewUIAnimationAdapter")));
			((MatchRecordDetailContentBase)(this)).u_ComCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseUIButton")));
			((MatchRecordDetailContentBase)(this)).u_ComBtn_RecycleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_RecycleRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComBtn_FixRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_FixRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComTxt_TiemTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TiemTextMeshProUGUI")));
			((MatchRecordDetailContentBase)(this)).u_ComTxt_PlaceInfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PlaceInfoTextMeshProUGUI")));
			((MatchRecordDetailContentBase)(this)).u_ComMask_PicRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMask_PicRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComImg_PictureRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_PictureRawImage")));
			((MatchRecordDetailContentBase)(this)).u_ComImageYIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComImageYIUIPrefabSlot_1")));
			((MatchRecordDetailContentBase)(this)).u_ComNode_CollectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CollectRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((MatchRecordDetailContentBase)(this)).u_ComBtn_ModifyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ModifyRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComNode_StaminaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_StaminaRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComTxt_NumTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_1")));
			((MatchRecordDetailContentBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((MatchRecordDetailContentBase)(this)).u_ComSlot_IconlistRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_IconlistRectTransform")));
			((MatchRecordDetailContentBase)(this)).u_ComNode_IconlistYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComNode_IconlistYIUIMatchUIElementSlot")));
			((MatchRecordDetailContentBase)(this)).u_ComLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopVerticalScrollRect")));
			((MatchRecordDetailContentBase)(this)).u_ComImageYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComImageYIUIPrefabSlot")));
			((MatchRecordDetailContentBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((MatchRecordDetailContentBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((MatchRecordDetailContentBase)(this)).u_EventClickRecycle = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickRecycle")));
			((MatchRecordDetailContentBase)(this)).u_EventClickRecycleHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickRecycle)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickRecycleAction))));
			((MatchRecordDetailContentBase)(this)).u_EventClickFix = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickFix")));
			((MatchRecordDetailContentBase)(this)).u_EventClickFixHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickFix)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickFixAction))));
			((MatchRecordDetailContentBase)(this)).u_EventClickModifyName = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickModifyName")));
			((MatchRecordDetailContentBase)(this)).u_EventClickModifyNameHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickModifyName)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickModifyNameAction))));
			((MatchRecordDetailContentBase)(this)).u_EventClickExpandScreen = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickExpandScreen")));
			((MatchRecordDetailContentBase)(this)).u_EventClickExpandScreenHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickExpandScreen)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickExpandScreenAction))));
			((MatchRecordDetailContentBase)(this)).u_EventClickCollect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCollect")));
			((MatchRecordDetailContentBase)(this)).u_EventClickCollectHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickCollect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCollectAction))));
			((MatchRecordDetailContentBase)(this)).u_UIItem_CultivationScore = (Item_CultivationScore)(YIUIFactory.Instantiate<Item_CultivationScore>((RectTransform)(((MatchRecordDetailContentBase)(this)).u_ComImageYIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_CultivationScore"), (UIBase)(((MatchRecordDetailContentBase)(this)).u_UIItem_CultivationScore));
			((MatchRecordDetailContentBase)(this)).u_ComImageYIUIPrefabSlot_1.rumTimeChildUIBase = ((MatchRecordDetailContentBase)(this)).u_UIItem_CultivationScore;
			((MatchRecordDetailContentBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Big>((RectTransform)(((MatchRecordDetailContentBase)(this)).u_ComImageYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Big"), (UIBase)(((MatchRecordDetailContentBase)(this)).u_UIBtn_Common_Big));
			((MatchRecordDetailContentBase)(this)).u_ComImageYIUIPrefabSlot.rumTimeChildUIBase = ((MatchRecordDetailContentBase)(this)).u_UIBtn_Common_Big;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((MatchRecordDetailContentBase)(this)).u_EventClickCloseHandle));
			((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickRecycle)).Remove((UIEventHandleP0)(((MatchRecordDetailContentBase)(this)).u_EventClickRecycleHandle));
			((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickFix)).Remove((UIEventHandleP0)(((MatchRecordDetailContentBase)(this)).u_EventClickFixHandle));
			((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickModifyName)).Remove((UIEventHandleP0)(((MatchRecordDetailContentBase)(this)).u_EventClickModifyNameHandle));
			((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickExpandScreen)).Remove((UIEventHandleP0)(((MatchRecordDetailContentBase)(this)).u_EventClickExpandScreenHandle));
			((UIEventP0)(((MatchRecordDetailContentBase)(this)).u_EventClickCollect)).Remove((UIEventHandleP0)(((MatchRecordDetailContentBase)(this)).u_EventClickCollectHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}

		protected virtual void OnEventClickRecycleAction()
		{
		}

		protected virtual void OnEventClickFixAction()
		{
		}

		protected virtual void OnEventClickModifyNameAction()
		{
		}

		protected virtual void OnEventClickExpandScreenAction()
		{
		}

		protected virtual void OnEventClickCollectAction()
		{
		}

		public virtual void ApplyStateShowConfirm(EShowConfirm stateEnum)
		{
			((UIStateBinder)(((MatchRecordDetailContentBase)(this)).u_ComShowConfirm)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCollect(ECollect stateEnum)
		{
			((UIStateBinder)(((MatchRecordDetailContentBase)(this)).u_ComCollect)).ApplyState(((int)stateEnum));
		}
	}
}
