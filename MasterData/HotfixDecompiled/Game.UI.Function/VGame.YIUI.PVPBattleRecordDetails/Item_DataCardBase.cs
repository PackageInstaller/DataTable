namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_DataCardBase : BaseComponent
	{
		public enum ECardType
		{
			Normal,
			MVP,
			SVP
		}

		public enum ECardStates
		{
			Normal,
			Empty
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_DataCard";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_DataCard.prefab";

		public UIStateBinder u_ComItem_DataCardUIStateBinder { get; private set; }

		public UIStateBinder u_ComCardStates { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_HeadYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubNameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_Data_CellYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Item_PVPPeak_Head u_UIItem_PVPPeak_Head { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_DataCardBase)(this)).u_ComItem_DataCardUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_DataCardUIStateBinder")));
			((Item_DataCardBase)(this)).u_ComCardStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardStates")));
			((Item_DataCardBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_DataCardBase)(this)).u_ComSlot_HeadYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_HeadYIUIPrefabSlot")));
			((Item_DataCardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_DataCardBase)(this)).u_ComTxt_SubNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubNameTextMeshProUGUI")));
			((Item_DataCardBase)(this)).u_ComSlot_Data_CellYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_Data_CellYIUIMatchUIElementSlot")));
			((Item_DataCardBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_DataCardBase)(this)).u_UIItem_PVPPeak_Head = (Item_PVPPeak_Head)(YIUIFactory.InstantiateResetToFullScreen<Item_PVPPeak_Head>((RectTransform)(((Item_DataCardBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_PVPPeak_Head"), (UIBase)(((Item_DataCardBase)(this)).u_UIItem_PVPPeak_Head));
			((Item_DataCardBase)(this)).u_ComSlot_HeadYIUIPrefabSlot.rumTimeChildUIBase = ((Item_DataCardBase)(this)).u_UIItem_PVPPeak_Head;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCardType(ECardType stateEnum)
		{
			((UIStateBinder)(((Item_DataCardBase)(this)).u_ComItem_DataCardUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCardStates(ECardStates stateEnum)
		{
			((UIStateBinder)(((Item_DataCardBase)(this)).u_ComCardStates)).ApplyState(((int)stateEnum));
		}
	}
}
