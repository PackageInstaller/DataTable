namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_SmallVisualTeamSlotBase : BaseComponent
	{
		public enum EIsDragging
		{
			Yes,
			No
		}

		public enum EDropState
		{
			Normal,
			Ban,
			Droppable
		}

		public enum EIsEmpty
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_SmallVisualTeamSlot";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SmallVisualTeamSlot.prefab";

		public UIStateBinder u_ComIsDragging { get; private set; }

		public UIStateBinder u_ComDropState { get; private set; }

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Character_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Character_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Character_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Character_4YIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_DetailsRectTransform { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public Item_SmallVisualTeamCharacter u_UIItem_SmallVisualTeamCharacter_1 { get; private set; }

		public Item_SmallVisualTeamCharacter u_UIItem_SmallVisualTeamCharacter_2 { get; private set; }

		public Item_SmallVisualTeamCharacter u_UIItem_SmallVisualTeamCharacter_3 { get; private set; }

		public Item_SmallVisualTeamCharacter u_UIItem_SmallVisualTeamCharacter_4 { get; private set; }

		public List<Item_SmallVisualTeamCharacter> Item_SmallVisualTeamCharacterList { get; private set; }

		public Item_TeamRating_2 u_UIItem_TeamRating_2 { get; private set; }

		public UIEventP0 u_EventClickDetail { get; private set; }

		protected UIEventHandleP0 u_EventClickDetailHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SmallVisualTeamSlotBase)(this)).u_ComIsDragging = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsDragging")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComDropState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDropState")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Character_1YIUIPrefabSlot")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Character_2YIUIPrefabSlot")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Character_3YIUIPrefabSlot")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Character_4YIUIPrefabSlot")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComBtn_DetailsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_DetailsRectTransform")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((Item_SmallVisualTeamSlotBase)(this)).u_EventClickDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickDetail")));
			((Item_SmallVisualTeamSlotBase)(this)).u_EventClickDetailHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SmallVisualTeamSlotBase)(this)).u_EventClickDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickDetailAction))));
			((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_1 = (Item_SmallVisualTeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_SmallVisualTeamCharacter>((RectTransform)(((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SmallVisualTeamCharacter_1"), (UIBase)(((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_1));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_1;
			((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_2 = (Item_SmallVisualTeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_SmallVisualTeamCharacter>((RectTransform)(((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SmallVisualTeamCharacter_2"), (UIBase)(((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_2));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_2;
			((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_3 = (Item_SmallVisualTeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_SmallVisualTeamCharacter>((RectTransform)(((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SmallVisualTeamCharacter_3"), (UIBase)(((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_3));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_3;
			((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_4 = (Item_SmallVisualTeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_SmallVisualTeamCharacter>((RectTransform)(((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_SmallVisualTeamCharacter_4"), (UIBase)(((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_4));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComSlot_Character_4YIUIPrefabSlot.rumTimeChildUIBase = ((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_4;
			((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_TeamRating_2 = (Item_TeamRating_2)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamRating_2>((RectTransform)(((Item_SmallVisualTeamSlotBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamRating_2"), (UIBase)(((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_TeamRating_2));
			((Item_SmallVisualTeamSlotBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_TeamRating_2;
			((Item_SmallVisualTeamSlotBase)(this)).Item_SmallVisualTeamCharacterList = (List<Item_SmallVisualTeamCharacter>)(new List<Item_SmallVisualTeamCharacter>(4)
			{
				((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_1,
				((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_2,
				((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_3,
				((Item_SmallVisualTeamSlotBase)(this)).u_UIItem_SmallVisualTeamCharacter_4
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SmallVisualTeamSlotBase)(this)).u_EventClickDetail)).Remove((UIEventHandleP0)(((Item_SmallVisualTeamSlotBase)(this)).u_EventClickDetailHandle));
		}

		protected virtual void OnEventClickDetailAction()
		{
		}

		public virtual void ApplyStateIsDragging(EIsDragging stateEnum)
		{
			((UIStateBinder)(((Item_SmallVisualTeamSlotBase)(this)).u_ComIsDragging)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateDropState(EDropState stateEnum)
		{
			((UIStateBinder)(((Item_SmallVisualTeamSlotBase)(this)).u_ComDropState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_SmallVisualTeamSlotBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}
	}
}
