namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_SpecialityValue_2Base : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_SpecialityValue_2";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_SpecialityValue_2.prefab";

		public YIUIPrefabSlot u_ComSlot_SpecialityIconYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Item_Cultivation_SpecialityIcon u_UISlot_SpecialityIcon { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SpecialityValue_2Base)(this)).u_ComSlot_SpecialityIconYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_SpecialityIconYIUIPrefabSlot")));
			((Item_SpecialityValue_2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SpecialityValue_2Base)(this)).u_UISlot_SpecialityIcon = (Item_Cultivation_SpecialityIcon)(YIUIFactory.InstantiateResetToFullScreen<Item_Cultivation_SpecialityIcon>((RectTransform)(((Item_SpecialityValue_2Base)(this)).u_ComSlot_SpecialityIconYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UISlot_SpecialityIcon"), (UIBase)(((Item_SpecialityValue_2Base)(this)).u_UISlot_SpecialityIcon));
			((Item_SpecialityValue_2Base)(this)).u_ComSlot_SpecialityIconYIUIPrefabSlot.rumTimeChildUIBase = ((Item_SpecialityValue_2Base)(this)).u_UISlot_SpecialityIcon;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
