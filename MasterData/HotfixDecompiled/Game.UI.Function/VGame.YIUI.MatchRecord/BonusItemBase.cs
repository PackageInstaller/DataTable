namespace VGame.YIUI.MatchRecord
{
	public abstract class BonusItemBase : BaseComponent
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "BonusItem";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/DependentRes/BonusItem.prefab";

		public TextMeshProUGUI u_ComTxt_NonusNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NonusNumTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((BonusItemBase)(this)).u_ComTxt_NonusNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NonusNameTextMeshProUGUI")));
			((BonusItemBase)(this)).u_ComTxt_NonusNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NonusNumTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
