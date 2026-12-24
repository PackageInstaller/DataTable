namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class PressureValueItemBase : BaseComponent
	{
		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "PressureValueItem";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/PressureValueItem.prefab";

		public TextMeshProUGUI u_ComTxt_valueTextMeshProUGUI { get; private set; }

		public UIDataValueInt u_DataPressureGradeType { get; private set; }

		protected sealed override void UIBind()
		{
			((PressureValueItemBase)(this)).u_ComTxt_valueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_valueTextMeshProUGUI")));
			((PressureValueItemBase)(this)).u_DataPressureGradeType = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataPressureGradeType")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
