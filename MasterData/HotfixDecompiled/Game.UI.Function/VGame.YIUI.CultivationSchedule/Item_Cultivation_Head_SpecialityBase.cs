namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_Cultivation_Head_SpecialityBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_Cultivation_Head_Speciality";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_Cultivation_Head_Speciality.prefab";

		public List<Item_SpecialityValue_1> u_UIMatchUIElementItem_SpecialityValue_1List = new List<Item_SpecialityValue_1>();

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityValueYIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Cultivation_Head_SpecialityBase)(this)).u_ComSlot_SpecialityValueYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityValueYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual Item_SpecialityValue_1 CreateItem_SpecialityValue_1(int idx)
		{
			return YIUIFactory.Instantiate<Item_SpecialityValue_1>((RectTransform)(((Item_Cultivation_Head_SpecialityBase)(this)).u_ComSlot_SpecialityValueYIUIMatchUIElementSlot.rectTransform));
		}
	}
}
