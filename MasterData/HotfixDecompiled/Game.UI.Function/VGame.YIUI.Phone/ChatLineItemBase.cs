namespace VGame.YIUI.Phone
{
	public abstract class ChatLineItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatLineItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatLineItem.prefab";

		public Image u_ComImageLineImage { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatLineItemBase)(this)).u_ComImageLineImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageLineImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
