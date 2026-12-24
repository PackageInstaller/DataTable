namespace VGame.YIUI.Phone
{
	public abstract class ChatOptionGroupBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatOptionGroup";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/ChatOptionGroup.prefab";

		public ToggleGroup u_ComChatOptionGroupToggleGroup { get; private set; }

		public LayoutElement u_ComChatOptionGroupLayoutElement { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatOptionGroupBase)(this)).u_ComChatOptionGroupToggleGroup = (ToggleGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ToggleGroup>((string)("u_ComChatOptionGroupToggleGroup")));
			((ChatOptionGroupBase)(this)).u_ComChatOptionGroupLayoutElement = (LayoutElement)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<LayoutElement>((string)("u_ComChatOptionGroupLayoutElement")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
