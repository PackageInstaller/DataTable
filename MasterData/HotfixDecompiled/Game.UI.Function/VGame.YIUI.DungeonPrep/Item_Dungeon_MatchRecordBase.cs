namespace VGame.YIUI.DungeonPrep
{
	public abstract class Item_Dungeon_MatchRecordBase : BaseComponent
	{
		public enum ERecordStates
		{
			Normal,
			Empty
		}

		public enum EEmptyStates
		{
			Add,
			None,
			Lock
		}

		public const string PkgName = "DungeonPrep";

		public const string ResName = "Item_Dungeon_MatchRecord";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_MatchRecord.prefab";

		public UIStateBinder u_ComRecordStates { get; private set; }

		public UIStateBinder u_ComEmptyStates { get; private set; }

		public UIAnimationAdapter u_ComItem_Dungeon_MatchRecordUIAnimationAdapter { get; private set; }

		public RectTransform u_ComBg_Item_UpRectTransform { get; private set; }

		public RectTransform u_ComBg_Item_DownRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ConditionTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtnUIButton { get; private set; }

		public ProceduralImage u_ComImg_MaskProceduralImage { get; private set; }

		public MatchRecordInfoItem u_UIMatchRecordInfoItem { get; private set; }

		public UIEventP0 u_EventBtnAdd { get; private set; }

		protected UIEventHandleP0 u_EventBtnAddHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dungeon_MatchRecordBase)(this)).u_ComRecordStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRecordStates")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComEmptyStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComEmptyStates")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComItem_Dungeon_MatchRecordUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Dungeon_MatchRecordUIAnimationAdapter")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComBg_Item_UpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_Item_UpRectTransform")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComBg_Item_DownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_Item_DownRectTransform")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComTxt_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ConditionTextMeshProUGUI")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnUIButton")));
			((Item_Dungeon_MatchRecordBase)(this)).u_ComImg_MaskProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_MaskProceduralImage")));
			((Item_Dungeon_MatchRecordBase)(this)).u_EventBtnAdd = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnAdd")));
			((Item_Dungeon_MatchRecordBase)(this)).u_EventBtnAddHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Dungeon_MatchRecordBase)(this)).u_EventBtnAdd)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnAddAction))));
			((Item_Dungeon_MatchRecordBase)(this)).u_UIMatchRecordInfoItem = (MatchRecordInfoItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MatchRecordInfoItem>((string)("MatchRecordInfoItem")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Dungeon_MatchRecordBase)(this)).u_EventBtnAdd)).Remove((UIEventHandleP0)(((Item_Dungeon_MatchRecordBase)(this)).u_EventBtnAddHandle));
		}

		protected virtual void OnEventBtnAddAction()
		{
		}

		public virtual void ApplyStateRecordStates(ERecordStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_MatchRecordBase)(this)).u_ComRecordStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateEmptyStates(EEmptyStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_MatchRecordBase)(this)).u_ComEmptyStates)).ApplyState(((int)stateEnum));
		}
	}
}
