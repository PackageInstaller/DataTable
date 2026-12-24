namespace VGame.YIUI.CharacterIPDetails
{
	public abstract class ItemTapBase : BaseComponent
	{
		public const string PkgName = "CharacterIPDetails";

		public const string ResName = "ItemTap";

		public const string ResLoadPath = "VGameUI/CharacterIPDetails/Prefabs/DependentRes/ItemTap.prefab";

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((ItemTapBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
