namespace VGame.YIUI.Phone
{
	public abstract class Node_PhoneInfoBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "Node_PhoneInfo";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/Node_PhoneInfo.prefab";

		public TextMeshProUGUI u_ComText_DuringContentTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Node_PhoneInfoBase)(this)).u_ComText_DuringContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DuringContentTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
