namespace VGame.YIUI.TimePower
{
	public abstract class TimePowerItemBase : BaseComponent
	{
		public const string PkgName = "TimePower";

		public const string ResName = "TimePowerItem";

		public const string ResLoadPath = "VGameUI/TimePower/Prefabs/DependentRes/Items/TimePowerItem.prefab";

		public TextRolling u_ComTimePowerItemTextRolling { get; private set; }

		protected sealed override void UIBind()
		{
			((TimePowerItemBase)(this)).u_ComTimePowerItemTextRolling = (TextRolling)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextRolling>((string)("u_ComTimePowerItemTextRolling")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
