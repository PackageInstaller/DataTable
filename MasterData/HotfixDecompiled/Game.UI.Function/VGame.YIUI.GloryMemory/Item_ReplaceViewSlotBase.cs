namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_ReplaceViewSlotBase : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_ReplaceViewSlot";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_ReplaceViewSlot.prefab";

		public YIUIPrefabSlot u_ComSlot_character_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_4YIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TeamRatingYIUIPrefabSlot { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_1 { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_2 { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_3 { get; private set; }

		public Item_TeamCharacter u_UIItem_TeamCharacter_4 { get; private set; }

		public List<Item_TeamCharacter> Item_TeamCharacterList { get; private set; }

		public Item_TeamRating_1 u_UIItem_TeamRating_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_1YIUIPrefabSlot")));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_2YIUIPrefabSlot")));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_3YIUIPrefabSlot")));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_4YIUIPrefabSlot")));
			((Item_ReplaceViewSlotBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TeamRatingYIUIPrefabSlot")));
			((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_1 = (Item_TeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamCharacter>((RectTransform)(((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamCharacter_1"), (UIBase)(((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_1));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_1YIUIPrefabSlot.rumTimeChildUIBase = ((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_1;
			((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_2 = (Item_TeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamCharacter>((RectTransform)(((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamCharacter_2"), (UIBase)(((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_2));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_2YIUIPrefabSlot.rumTimeChildUIBase = ((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_2;
			((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_3 = (Item_TeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamCharacter>((RectTransform)(((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamCharacter_3"), (UIBase)(((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_3));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_3YIUIPrefabSlot.rumTimeChildUIBase = ((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_3;
			((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_4 = (Item_TeamCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamCharacter>((RectTransform)(((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamCharacter_4"), (UIBase)(((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_4));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_character_4YIUIPrefabSlot.rumTimeChildUIBase = ((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_4;
			((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamRating_1 = (Item_TeamRating_1)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamRating_1>((RectTransform)(((Item_ReplaceViewSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamRating_1"), (UIBase)(((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamRating_1));
			((Item_ReplaceViewSlotBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot.rumTimeChildUIBase = ((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamRating_1;
			((Item_ReplaceViewSlotBase)(this)).Item_TeamCharacterList = (List<Item_TeamCharacter>)(new List<Item_TeamCharacter>(4)
			{
				((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_1,
				((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_2,
				((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_3,
				((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamCharacter_4
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
