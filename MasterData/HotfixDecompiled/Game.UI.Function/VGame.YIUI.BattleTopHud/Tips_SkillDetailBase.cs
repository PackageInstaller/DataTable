namespace VGame.YIUI.BattleTopHud
{
	public abstract class Tips_SkillDetailBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Tips_SkillDetail";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/Tips_SkillDetail.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComDescParagraphsRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_SkillDetailBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Tips_SkillDetailBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Tips_SkillDetailBase)(this)).u_ComDescParagraphsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDescParagraphsRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
