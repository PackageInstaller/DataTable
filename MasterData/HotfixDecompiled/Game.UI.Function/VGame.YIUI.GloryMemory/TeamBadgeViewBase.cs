namespace VGame.YIUI.GloryMemory
{
	public abstract class TeamBadgeViewBase : BaseView
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "TeamBadgeView";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/TeamBadgeView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Badge_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Badge_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Badge_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Badge_4YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Badge_5YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Badge_6YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Equip_BtnYIUIPrefabSlot { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComPanel_ContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_LockRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_DescTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_ConditionsYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_EmptyTextMeshProUGUI { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_Dragging { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_1 { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_2 { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_3 { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_4 { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_5 { get; private set; }

		public Item_TeamBadge u_UIItem_TeamBadge_6 { get; private set; }

		public List<Item_TeamBadge> Item_TeamBadgeList { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamBadgeViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((TeamBadgeViewBase)(this)).u_ComUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter_1")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((TeamBadgeViewBase)(this)).u_ComUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Badge_1YIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Badge_2YIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Badge_3YIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Badge_4YIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_5YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Badge_5YIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_6YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Badge_6YIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComSlot_Equip_BtnYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Equip_BtnYIUIPrefabSlot")));
			((TeamBadgeViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((TeamBadgeViewBase)(this)).u_ComPanel_ContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_ContentRectTransform")));
			((TeamBadgeViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((TeamBadgeViewBase)(this)).u_ComImg_LockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LockRectTransform")));
			((TeamBadgeViewBase)(this)).u_ComTxt_DescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DescTextMeshProUGUI")));
			((TeamBadgeViewBase)(this)).u_ComSlot_ConditionsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_ConditionsYIUIMatchUIElementSlot")));
			((TeamBadgeViewBase)(this)).u_ComTxt_EmptyTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_EmptyTextMeshProUGUI")));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_Dragging = (Item_TeamBadge)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamBadge>((string)("Item_TeamBadge_Dragging")));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_1 = (Item_TeamBadge)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamBadge>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamBadge_1"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_1));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_1YIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_1;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_1)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_1YIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_2 = (Item_TeamBadge)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamBadge>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamBadge_2"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_2));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_2YIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_2;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_2)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_2YIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_3 = (Item_TeamBadge)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamBadge>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamBadge_3"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_3));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_3YIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_3;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_3)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_3YIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_4 = (Item_TeamBadge)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamBadge>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamBadge_4"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_4));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_4YIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_4;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_4)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_4YIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_5 = (Item_TeamBadge)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamBadge>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_5YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamBadge_5"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_5));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_5YIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_5;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_5)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_5YIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_6 = (Item_TeamBadge)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamBadge>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_6YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamBadge_6"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_6));
			((TeamBadgeViewBase)(this)).u_ComSlot_Badge_6YIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_6;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_6)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Badge_6YIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Big>((RectTransform)(((TeamBadgeViewBase)(this)).u_ComSlot_Equip_BtnYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Big"), (UIBase)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big));
			((TeamBadgeViewBase)(this)).u_ComSlot_Equip_BtnYIUIPrefabSlot.rumTimeChildUIBase = ((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big;
			((UIBase)(((TeamBadgeViewBase)(this)).u_UIBtn_Common_Big)).SetState((StateBindTreeNode)(((TeamBadgeViewBase)(this)).u_ComSlot_Equip_BtnYIUIPrefabSlot.StateBindTreeNode));
			((TeamBadgeViewBase)(this)).Item_TeamBadgeList = (List<Item_TeamBadge>)(new List<Item_TeamBadge>(6)
			{
				((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_1,
				((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_2,
				((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_3,
				((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_4,
				((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_5,
				((TeamBadgeViewBase)(this)).u_UIItem_TeamBadge_6
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
