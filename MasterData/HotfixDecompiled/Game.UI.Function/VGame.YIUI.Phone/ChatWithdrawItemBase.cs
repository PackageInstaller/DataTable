namespace VGame.YIUI.Phone
{
	public abstract class ChatWithdrawItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "ChatWithdrawItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/ChatWithdrawItem.prefab";

		public TextMeshProUGUI u_ComSystemTextTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((ChatWithdrawItemBase)(this)).u_ComSystemTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSystemTextTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
