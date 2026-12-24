namespace VGame.YIUI.GloryMemory
{
	public abstract class SlotReplaceViewBase : BaseView
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "SlotReplaceView";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/SlotReplaceView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Xor((-2097817526), (-2097817525));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_1YIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_2YIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_3YIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_4YIUIPrefabSlot_1 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TeamRatingYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_1YIUIPrefabSlot_2 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_2YIUIPrefabSlot_2 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_3YIUIPrefabSlot_2 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_character_4YIUIPrefabSlot_2 { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TeamRatingYIUIPrefabSlot_2 { get; private set; }

		public Popup_CommonContent_1 u_UIPopup_CommonContent_1 { get; private set; }

		public Item_ReplaceViewSlot u_UITempSlot { get; private set; }

		public Item_ReplaceViewSlot u_UIReplaceSlot { get; private set; }

		public List<Item_ReplaceViewSlot> Item_ReplaceViewSlotList { get; private set; }

		protected sealed override void UIBind()
		{
			((SlotReplaceViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_1YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_1YIUIPrefabSlot_1")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_2YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_2YIUIPrefabSlot_1")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_3YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_3YIUIPrefabSlot_1")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_4YIUIPrefabSlot_1 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_4YIUIPrefabSlot_1")));
			((SlotReplaceViewBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TeamRatingYIUIPrefabSlot")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_1YIUIPrefabSlot_2 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_1YIUIPrefabSlot_2")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_2YIUIPrefabSlot_2 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_2YIUIPrefabSlot_2")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_3YIUIPrefabSlot_2 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_3YIUIPrefabSlot_2")));
			((SlotReplaceViewBase)(this)).u_ComSlot_character_4YIUIPrefabSlot_2 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_character_4YIUIPrefabSlot_2")));
			((SlotReplaceViewBase)(this)).u_ComSlot_TeamRatingYIUIPrefabSlot_2 = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TeamRatingYIUIPrefabSlot_2")));
			((SlotReplaceViewBase)(this)).u_UIPopup_CommonContent_1 = (Popup_CommonContent_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_CommonContent_1>((string)("Popup_CommonContent_1")));
			((SlotReplaceViewBase)(this)).u_UITempSlot = (Item_ReplaceViewSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ReplaceViewSlot>((string)("TempSlot")));
			((SlotReplaceViewBase)(this)).u_UIReplaceSlot = (Item_ReplaceViewSlot)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_ReplaceViewSlot>((string)("ReplaceSlot")));
			((SlotReplaceViewBase)(this)).Item_ReplaceViewSlotList = (List<Item_ReplaceViewSlot>)(new List<Item_ReplaceViewSlot>(2)
			{
				((SlotReplaceViewBase)(this)).u_UITempSlot,
				((SlotReplaceViewBase)(this)).u_UIReplaceSlot
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
