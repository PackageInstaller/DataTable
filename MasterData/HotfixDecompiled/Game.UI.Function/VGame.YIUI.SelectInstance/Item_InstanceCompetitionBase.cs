namespace VGame.YIUI.SelectInstance
{
	public abstract class Item_InstanceCompetitionBase : BaseComponent
	{
		public const string PkgName = "SelectInstance";

		public const string ResName = "Item_InstanceCompetition";

		public const string ResLoadPath = "VGameUI/SelectInstance/Prefabs/DependentRes/Item_InstanceCompetition.prefab";

		public UIAnimationAdapter u_ComItem_InstanceCompetitionUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtnUIButton { get; private set; }

		public Animator u_ComBtnAnimator { get; private set; }

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLockRectTransform { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_InstanceCompetitionBase)(this)).u_ComItem_InstanceCompetitionUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_InstanceCompetitionUIAnimationAdapter")));
			((Item_InstanceCompetitionBase)(this)).u_ComBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnUIButton")));
			((Item_InstanceCompetitionBase)(this)).u_ComBtnAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtnAnimator")));
			((Item_InstanceCompetitionBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((Item_InstanceCompetitionBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_InstanceCompetitionBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((Item_InstanceCompetitionBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((Item_InstanceCompetitionBase)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_InstanceCompetitionBase)(this)).u_ComTxt_NumTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI_1")));
			((Item_InstanceCompetitionBase)(this)).u_ComTxt_LabelTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI_1")));
			((Item_InstanceCompetitionBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((Item_InstanceCompetitionBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((Item_InstanceCompetitionBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_InstanceCompetitionBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_InstanceCompetitionBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_InstanceCompetitionBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_InstanceCompetitionBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_InstanceCompetitionBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
