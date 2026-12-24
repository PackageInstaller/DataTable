namespace VGame.YIUI.Common
{
	public abstract class Item_DetailTextBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_DetailText";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_DetailText.prefab";

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComTextStates { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_DetailTextBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((Item_DetailTextBase)(this)).u_ComTextStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTextStates")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
