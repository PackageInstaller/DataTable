namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_Strategy_Details_CellBase : BaseComponent
	{
		public enum EWinSide
		{
			Win,
			Lose
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_Strategy_Details_Cell";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_Strategy_Details_Cell.prefab";

		public UIStateBinder u_ComItem_Strategy_Details_CellUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoundTextMeshProUGUI { get; private set; }

		public Image u_ComImg_StrategyImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_BuffListYIUIMatchUIElementSlot_1 { get; private set; }

		public Image u_ComImg_StrategyImage_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_1 { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_BuffListYIUIMatchUIElementSlot { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Strategy_Details_CellBase)(this)).u_ComItem_Strategy_Details_CellUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Strategy_Details_CellUIStateBinder")));
			((Item_Strategy_Details_CellBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_Strategy_Details_CellBase)(this)).u_ComTxt_RoundTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoundTextMeshProUGUI")));
			((Item_Strategy_Details_CellBase)(this)).u_ComImg_StrategyImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_StrategyImage")));
			((Item_Strategy_Details_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Strategy_Details_CellBase)(this)).u_ComSlot_BuffListYIUIMatchUIElementSlot_1 = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_BuffListYIUIMatchUIElementSlot_1")));
			((Item_Strategy_Details_CellBase)(this)).u_ComImg_StrategyImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_StrategyImage_1")));
			((Item_Strategy_Details_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_1")));
			((Item_Strategy_Details_CellBase)(this)).u_ComSlot_BuffListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_BuffListYIUIMatchUIElementSlot")));
			((Item_Strategy_Details_CellBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Strategy_Details_CellBase)(this)).u_ComTxt_NameTextMeshProUGUI_2 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_2")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateWinSide(EWinSide stateEnum)
		{
			((UIStateBinder)(((Item_Strategy_Details_CellBase)(this)).u_ComItem_Strategy_Details_CellUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
