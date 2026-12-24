namespace VGame.YIUI.Pad
{
	public abstract class PictureItemBase : BaseComponent
	{
		public const string PkgName = "Pad";

		public const string ResName = "PictureItem";

		public const string ResLoadPath = "VGameUI/Pad/Prefabs/DependentRes/Item/PictureItem.prefab";

		public Image u_ComIconImage { get; private set; }

		public Node_Bottom u_UINode_Bottom { get; private set; }

		protected sealed override void UIBind()
		{
			((PictureItemBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((PictureItemBase)(this)).u_UINode_Bottom = (Node_Bottom)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Node_Bottom>((string)("Node_Bottom")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
