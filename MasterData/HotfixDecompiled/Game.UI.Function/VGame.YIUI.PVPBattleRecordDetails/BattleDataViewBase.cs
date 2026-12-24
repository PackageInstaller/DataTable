namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class BattleDataViewBase : BaseView
	{
		public enum EBattelResult
		{
			Win,
			Lose
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "BattleDataView";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/BattleDataView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIStateBinder u_ComBattelResult { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DataCard_1YIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DataCard_2YIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DataCard_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DataCard_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DataCard_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_DataCard_3YIUIPrefabSlot_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot { get; private set; }

		public Item_DataCard u_UIItem_DataCard_1 { get; private set; }

		public Item_DataCard u_UIItem_DataCard_2 { get; private set; }

		public Item_DataCard u_UIItem_DataCard_3 { get; private set; }

		public Item_DataCard u_UIItem_DataCard_4 { get; private set; }

		public Item_DataCard u_UIItem_DataCard_5 { get; private set; }

		public Item_DataCard u_UIItem_DataCard_6 { get; private set; }

		public List<Item_DataCard> Item_DataCardList { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDataViewBase)(this)).u_ComBattelResult = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBattelResult")));
			((BattleDataViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DataCard_1YIUIPrefabSlot_1")));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DataCard_2YIUIPrefabSlot_1")));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DataCard_3YIUIPrefabSlot")));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DataCard_1YIUIPrefabSlot")));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DataCard_2YIUIPrefabSlot")));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DataCard_3YIUIPrefabSlot_1")));
			((BattleDataViewBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((BattleDataViewBase)(this)).u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Strategy_Details_CellYIUIMatchUIElementSlot")));
			((BattleDataViewBase)(this)).u_UIItem_DataCard_1 = (Item_DataCard)(YIUIFactory.InstantiateResetToFullScreen<Item_DataCard>((RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DataCard_1"), (UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_1));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot_1.rumTimeChildUIBase = ((BattleDataViewBase)(this)).u_UIItem_DataCard_1;
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_1)).SetState((StateBindTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot_1.StateBindTreeNode));
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_1)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot_1.OverridUIAnimDelayFrameTreeNode));
			((BattleDataViewBase)(this)).u_UIItem_DataCard_2 = (Item_DataCard)(YIUIFactory.InstantiateResetToFullScreen<Item_DataCard>((RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DataCard_2"), (UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_2));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot_1.rumTimeChildUIBase = ((BattleDataViewBase)(this)).u_UIItem_DataCard_2;
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_2)).SetState((StateBindTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot_1.StateBindTreeNode));
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_2)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot_1.OverridUIAnimDelayFrameTreeNode));
			((BattleDataViewBase)(this)).u_UIItem_DataCard_3 = (Item_DataCard)(YIUIFactory.InstantiateResetToFullScreen<Item_DataCard>((RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DataCard_3"), (UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_3));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDataViewBase)(this)).u_UIItem_DataCard_3;
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_3)).SetState((StateBindTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot.StateBindTreeNode));
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_3)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot.OverridUIAnimDelayFrameTreeNode));
			((BattleDataViewBase)(this)).u_UIItem_DataCard_4 = (Item_DataCard)(YIUIFactory.InstantiateResetToFullScreen<Item_DataCard>((RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DataCard_4"), (UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_4));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDataViewBase)(this)).u_UIItem_DataCard_4;
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_4)).SetState((StateBindTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot.StateBindTreeNode));
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_4)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_1YIUIPrefabSlot.OverridUIAnimDelayFrameTreeNode));
			((BattleDataViewBase)(this)).u_UIItem_DataCard_5 = (Item_DataCard)(YIUIFactory.InstantiateResetToFullScreen<Item_DataCard>((RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DataCard_5"), (UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_5));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot.rumTimeChildUIBase = ((BattleDataViewBase)(this)).u_UIItem_DataCard_5;
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_5)).SetState((StateBindTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot.StateBindTreeNode));
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_5)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_2YIUIPrefabSlot.OverridUIAnimDelayFrameTreeNode));
			((BattleDataViewBase)(this)).u_UIItem_DataCard_6 = (Item_DataCard)(YIUIFactory.InstantiateResetToFullScreen<Item_DataCard>((RectTransform)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot_1.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_DataCard_6"), (UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_6));
			((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot_1.rumTimeChildUIBase = ((BattleDataViewBase)(this)).u_UIItem_DataCard_6;
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_6)).SetState((StateBindTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot_1.StateBindTreeNode));
			((UIBase)(((BattleDataViewBase)(this)).u_UIItem_DataCard_6)).SetAnimEventDelayFrame((OverrideUIAnimDelayFrameTreeNode)(((BattleDataViewBase)(this)).u_ComSlot_DataCard_3YIUIPrefabSlot_1.OverridUIAnimDelayFrameTreeNode));
			((BattleDataViewBase)(this)).Item_DataCardList = (List<Item_DataCard>)(new List<Item_DataCard>(6)
			{
				((BattleDataViewBase)(this)).u_UIItem_DataCard_1,
				((BattleDataViewBase)(this)).u_UIItem_DataCard_2,
				((BattleDataViewBase)(this)).u_UIItem_DataCard_3,
				((BattleDataViewBase)(this)).u_UIItem_DataCard_4,
				((BattleDataViewBase)(this)).u_UIItem_DataCard_5,
				((BattleDataViewBase)(this)).u_UIItem_DataCard_6
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateBattelResult(EBattelResult stateEnum)
		{
			((UIStateBinder)(((BattleDataViewBase)(this)).u_ComBattelResult)).ApplyState(((int)stateEnum));
		}
	}
}
