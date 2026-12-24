namespace VGame.YIUI.BattleAgainstOpening
{
	public abstract class Item_Against_CardBase : BaseComponent
	{
		public const string PkgName = "BattleAgainstOpening";

		public const string ResName = "Item_Against_Card";

		public const string ResLoadPath = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_Against_Card.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComPositionUIStateBinder { get; private set; }

		public UIStateBinder u_ComTypeUIStateBinder { get; private set; }

		public Animator u_ComItem_Against_CardAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Against_CardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Against_CardBase)(this)).u_ComPositionUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPositionUIStateBinder")));
			((Item_Against_CardBase)(this)).u_ComTypeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTypeUIStateBinder")));
			((Item_Against_CardBase)(this)).u_ComItem_Against_CardAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Against_CardAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
