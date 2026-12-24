namespace VGame.YIUI.BattleAgainstEnding
{
	public abstract class Item_Settle_CardBase : BaseComponent
	{
		public const string PkgName = "BattleAgainstEnding";

		public const string ResName = "Item_Settle_Card";

		public const string ResLoadPath = "VGameUI/BattleAgainstEnding/Prefabs/DependentRes/Item_Settle_Card.prefab";

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_Settle_CardAnimator { get; private set; }

		public UIStateBinder u_ComItem_Settle_CardUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Settle_CardBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Settle_CardBase)(this)).u_ComItem_Settle_CardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Settle_CardAnimator")));
			((Item_Settle_CardBase)(this)).u_ComItem_Settle_CardUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Settle_CardUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
