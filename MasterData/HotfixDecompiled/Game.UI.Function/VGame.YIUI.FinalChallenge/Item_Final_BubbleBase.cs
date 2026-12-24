namespace VGame.YIUI.FinalChallenge
{
	public abstract class Item_Final_BubbleBase : BaseComponent
	{
		public const string PkgName = "FinalChallenge";

		public const string ResName = "Item_Final_Bubble";

		public const string ResLoadPath = "VGameUI/FinalChallenge/Prefabs/DependentRes/Item_Final_Bubble.prefab";

		public TextMeshProUGUI u_ComTxt_BubbleTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Final_BubbleBase)(this)).u_ComTxt_BubbleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BubbleTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
