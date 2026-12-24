namespace VGame.YIUI.Phone
{
	public abstract class ChatSystemItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatSystemItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatSystemItem.prefab";

		public TextMeshProUGUI u_ComSystemTextTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatSystemItemBase)(this)).u_ComSystemTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSystemTextTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
