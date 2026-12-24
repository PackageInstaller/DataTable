namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Item_SlotBuffIconBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Item_SlotBuffIcon";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Item_SlotBuffIcon.prefab";

		public Image u_ComBuffIconImage { get; private set; }

		public UIStateBinder u_ComBuffIconState { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SlotBuffIconBase)(this)).u_ComBuffIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBuffIconImage")));
			((Item_SlotBuffIconBase)(this)).u_ComBuffIconState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBuffIconState")));
		}
	}
}
