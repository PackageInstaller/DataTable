namespace VGame.YIUI.PVPBattleRecord
{
	public abstract class Item_RecordList_CellBase : BaseComponent
	{
		public enum ERecordResult
		{
			Win,
			Lose
		}

		public const string PkgName = "PVPBattleRecord";

		public const string ResName = "Item_RecordList_Cell";

		public const string ResLoadPath = "VGameUI/PVPBattleRecord/Prefabs/DependentRes/Item_RecordList_Cell.prefab";

		public YIUIPrefabSlot u_ComSlot_Head_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_DetailsYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_4YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_5YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_6YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Head_3YIUIPrefabSlot { get; private set; }

		public UIStateBinder u_ComRecordResult { get; private set; }

		public TextMeshProUGUI u_ComTxt_DateTextMeshProUGUI { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head_1 { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head_2 { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head_3 { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head_4 { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head_5 { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head_6 { get; private set; }

		public List<Item_PVPPeak_Head> Item_PVPPeak_HeadList { get; private set; }

		public Btn_Common_Small u_UIBtn_Common_Small { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_2YIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Btn_DetailsYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_DetailsYIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_4YIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_1YIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_5YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_5YIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_6YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_6YIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Head_3YIUIPrefabSlot")));
			((Item_RecordList_CellBase)(this)).u_ComRecordResult = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRecordResult")));
			((Item_RecordList_CellBase)(this)).u_ComTxt_DateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DateTextMeshProUGUI")));
			((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_1 = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Head_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head_1"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_1));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_1;
			((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_2 = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Head_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head_2"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_2));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_4YIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_2;
			((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_3 = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Head_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head_3"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_3));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_3;
			((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_4 = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Head_5YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head_4"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_4));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_5YIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_4;
			((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_5 = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Head_6YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head_5"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_5));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_6YIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_5;
			((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_6 = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Head_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head_6"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_6));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Head_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_6;
			((Item_RecordList_CellBase)(this)).u_UIBtn_Common_Small = (Btn_Common_Small)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Small>((RectTransform)(((Item_RecordList_CellBase)(this)).u_ComSlot_Btn_DetailsYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Small"), (UIBase)(((Item_RecordList_CellBase)(this)).u_UIBtn_Common_Small));
			((Item_RecordList_CellBase)(this)).u_ComSlot_Btn_DetailsYIUIPrefabSlot.rumTimeChildUIBase = ((Item_RecordList_CellBase)(this)).u_UIBtn_Common_Small;
			((Item_RecordList_CellBase)(this)).Item_PVPPeak_HeadList = (List<Item_PVPPeak_Head>)(new List<Item_PVPPeak_Head>(6)
			{
				((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_1,
				((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_2,
				((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_3,
				((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_4,
				((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_5,
				((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_6
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRecordResult(ERecordResult stateEnum)
		{
			((UIStateBinder)(((Item_RecordList_CellBase)(this)).u_ComRecordResult)).ApplyState(((int)stateEnum));
		}
	}
}
