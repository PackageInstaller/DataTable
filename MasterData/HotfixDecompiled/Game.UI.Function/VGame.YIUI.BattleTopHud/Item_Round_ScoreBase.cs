namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_Round_ScoreBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_Round_Score";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Round_Score.prefab";

		public TextMeshProUGUI u_ComTxt_Title_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Score_LeftTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Score_RightTextMeshProUGUI { get; private set; }

		public Animator u_ComItem_Round_ScoreAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Round_ScoreBase)(this)).u_ComTxt_Title_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Title_1TextMeshProUGUI")));
			((Item_Round_ScoreBase)(this)).u_ComTxt_Score_LeftTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Score_LeftTextMeshProUGUI")));
			((Item_Round_ScoreBase)(this)).u_ComTxt_Score_RightTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Score_RightTextMeshProUGUI")));
			((Item_Round_ScoreBase)(this)).u_ComItem_Round_ScoreAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Round_ScoreAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
