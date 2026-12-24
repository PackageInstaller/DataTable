namespace VGame.YIUI.MatchRecord
{
	public abstract class MatchRecordViewBase : BaseView
	{
		public enum EContentshow
		{
			ShowInfo,
			None
		}

		public const string PkgName = "MatchRecord";

		public const string ResName = "MatchRecordView";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/MatchRecordView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIStateBinder u_ComContentshow { get; private set; }

		public UIAnimationAdapter u_ComMatchRecordViewUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public UIButton u_ComTopBarUIButton { get; private set; }

		public RectTransform u_ComBgRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_DataTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoecordDataTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollHorizontalGroupLoopVerticalScrollRect { get; private set; }

		public GridLayoutGroup u_ComContentGridLayoutGroup { get; private set; }

		public YIUIPrefabSlot u_ComSlot_FilterYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComNode_EmptyRectTransform { get; private set; }

		public RectTransform u_ComNode_BottomRectTransform { get; private set; }

		public UIAnimationAdapter u_ComNode_BottomUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCommissionTipsRectTransform { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public Panel_Filter u_UIPanel_Filter { get; private set; }

		protected sealed override void UIBind()
		{
			((MatchRecordViewBase)(this)).u_ComContentshow = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComContentshow")));
			((MatchRecordViewBase)(this)).u_ComMatchRecordViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchRecordViewUIAnimationAdapter")));
			((MatchRecordViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((MatchRecordViewBase)(this)).u_ComTopBarUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTopBarUIButton")));
			((MatchRecordViewBase)(this)).u_ComBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgRectTransform")));
			((MatchRecordViewBase)(this)).u_ComTxt_DataTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DataTextMeshProUGUI")));
			((MatchRecordViewBase)(this)).u_ComTxt_RoecordDataTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoecordDataTextMeshProUGUI")));
			((MatchRecordViewBase)(this)).u_ComLoopScrollHorizontalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollHorizontalGroupLoopVerticalScrollRect")));
			((MatchRecordViewBase)(this)).u_ComContentGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComContentGridLayoutGroup")));
			((MatchRecordViewBase)(this)).u_ComSlot_FilterYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_FilterYIUIPrefabSlot")));
			((MatchRecordViewBase)(this)).u_ComNode_EmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_EmptyRectTransform")));
			((MatchRecordViewBase)(this)).u_ComNode_BottomRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_BottomRectTransform")));
			((MatchRecordViewBase)(this)).u_ComNode_BottomUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNode_BottomUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((MatchRecordViewBase)(this)).u_ComNode_BottomUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((MatchRecordViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((MatchRecordViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((MatchRecordViewBase)(this)).u_ComCommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCommissionTipsRectTransform")));
			((MatchRecordViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((MatchRecordViewBase)(this)).u_UIPanel_Filter = (Panel_Filter)(YIUIFactory.InstantiateResetToFullScreen<Panel_Filter>((RectTransform)(((MatchRecordViewBase)(this)).u_ComSlot_FilterYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIPanel_Filter"), (UIBase)(((MatchRecordViewBase)(this)).u_UIPanel_Filter));
			((MatchRecordViewBase)(this)).u_ComSlot_FilterYIUIPrefabSlot.rumTimeChildUIBase = ((MatchRecordViewBase)(this)).u_UIPanel_Filter;
			((UIBase)(((MatchRecordViewBase)(this)).u_UIPanel_Filter)).SetState((StateBindTreeNode)(((MatchRecordViewBase)(this)).u_ComSlot_FilterYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateContentshow(EContentshow stateEnum)
		{
			((UIStateBinder)(((MatchRecordViewBase)(this)).u_ComContentshow)).ApplyState(((int)stateEnum));
		}
	}
}
