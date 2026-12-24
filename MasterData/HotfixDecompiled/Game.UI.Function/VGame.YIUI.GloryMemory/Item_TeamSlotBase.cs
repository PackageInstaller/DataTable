namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamSlotBase : BaseComponent
	{
		public enum ETeamColor
		{
			FourLeafClover,
			Pygmalion,
			XuShi,
			Anthem,
			Choir,
			NaturalForces,
			NorthWind,
			ThePast,
			Rhythm,
			Riddle,
			Purity,
			LaiCai
		}

		public enum EIsLocked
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

		public const string ResName = "Item_TeamSlot";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamSlot.prefab";

		public UIStateBinder u_ComTeamColor { get; private set; }

		public UIStateBinder u_ComIsLocked { get; private set; }

		public UIStateBinder u_ComDropState { get; private set; }

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TeamRatingYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComBtn_DeailsRectTransform { get; private set; }

		public RectTransform u_ComSlot_TeamTagRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_TeamTagYIUIMatchUIElementSlot { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_1 { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_2 { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_3 { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_4 { get; private set; }

		public List<Item_TeamCharacter> Item_TeamCharacterList { get; private set; }

		public Item_TeamRating_1 u_UIItem_TeamRating_1 { get; private set; }

		public UIEventP0 u_EventClickDetail { get; private set; }

		protected UIEventHandleP0 u_EventClickDetailHandle { get; private set; }

		public UIEventP0 u_EventClickLocked { get; private set; }

		protected UIEventHandleP0 u_EventClickLockedHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamSlotBase)(this)).u_ComTeamColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTeamColor")));
			((Item_TeamSlotBase)(this)).u_ComIsLocked = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLocked")));
			((Item_TeamSlotBase)(this)).u_ComDropState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDropState")));
			((Item_TeamSlotBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((Item_TeamSlotBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamSlotBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_TeamSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TeamRatingYIUIPrefabSlot")));
			((Item_TeamSlotBase)(this)).u_ComBtn_DeailsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_DeailsRectTransform")));
			((Item_TeamSlotBase)(this)).u_ComSlot_TeamTagRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_TeamTagRectTransform")));
			((Item_TeamSlotBase)(this)).u_ComSlot_TeamTagYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_TeamTagYIUIMatchUIElementSlot")));
			((Item_TeamSlotBase)(this)).u_EventClickDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickDetail")));
			((Item_TeamSlotBase)(this)).u_EventClickDetailHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamSlotBase)(this)).u_EventClickDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickDetailAction))));
			((Item_TeamSlotBase)(this)).u_EventClickLocked = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickLocked")));
			((Item_TeamSlotBase)(this)).u_EventClickLockedHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamSlotBase)(this)).u_EventClickLocked)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickLockedAction))));
			((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_1 = (Item_TeamCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamCharacter>((string)("Item_TeamCharacter_1")));
			((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_2 = (Item_TeamCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamCharacter>((string)("Item_TeamCharacter_2")));
			((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_3 = (Item_TeamCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamCharacter>((string)("Item_TeamCharacter_3")));
			((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_4 = (Item_TeamCharacter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_TeamCharacter>((string)("Item_TeamCharacter_4")));
			((Item_TeamSlotBase)(this)).Item_TeamCharacterList = (List<Item_TeamCharacter>)(new List<Item_TeamCharacter>(4)
			{
				((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_1,
				((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_2,
				((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_3,
				((Item_TeamSlotBase)(this)).u_UIItem_TeamCharacter_4
			});
			((Item_TeamSlotBase)(this)).u_UIItem_TeamRating_1 = (Item_TeamRating_1)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamRating_1>((RectTransform)(((Item_TeamSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamRating_1"), (UIBase)(((Item_TeamSlotBase)(this)).u_UIItem_TeamRating_1));
			((Item_TeamSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot.rumTimeChildUIBase = ((Item_TeamSlotBase)(this)).u_UIItem_TeamRating_1;
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TeamSlotBase)(this)).u_EventClickDetail)).Remove((UIEventHandleP0)(((Item_TeamSlotBase)(this)).u_EventClickDetailHandle));
			((UIEventP0)(((Item_TeamSlotBase)(this)).u_EventClickLocked)).Remove((UIEventHandleP0)(((Item_TeamSlotBase)(this)).u_EventClickLockedHandle));
		}

		protected virtual void OnEventClickDetailAction()
		{
		}

		protected virtual void OnEventClickLockedAction()
		{
		}

		public virtual void ApplyStateTeamColor(ETeamColor stateEnum)
		{
			((UIStateBinder)(((Item_TeamSlotBase)(this)).u_ComTeamColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsLocked(EIsLocked stateEnum)
		{
			((UIStateBinder)(((Item_TeamSlotBase)(this)).u_ComIsLocked)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateDropState(EDropState stateEnum)
		{
			((UIStateBinder)(((Item_TeamSlotBase)(this)).u_ComDropState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_TeamSlotBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}
	}
}
