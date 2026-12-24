namespace VGame.YIUI.NormalChallenge
{
	public abstract class Item_NormalChallenge_Bub_SquareBase : BaseComponent
	{
		public const string PkgName = "NormalChallenge";

		public const string ResName = "Item_NormalChallenge_Bub_Square";

		public const string ResLoadPath = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_Bub_Square.prefab";

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NormalChallenge_Bub_SquareBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
