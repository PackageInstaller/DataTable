namespace VGame.YIUI.Common
{
	public abstract class Item_CheckBox_1Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CheckBox_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CheckBox_1.prefab";

		public Toggle u_ComNodeToggle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CheckBox_1Base)(this)).u_ComNodeToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComNodeToggle")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
