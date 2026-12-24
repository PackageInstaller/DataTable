namespace VGame.YIUI.BattleGM
{
	public abstract class BattleGMBuffItemBase : BaseComponent
	{
		public const string PkgName = "BattleGM";

		public const string ResName = "BattleGMBuffItem";

		public const string ResLoadPath = "VGameUI/BattleGM/Prefabs/BattleGMBuffItem.prefab";

		public TextMeshProUGUI u_ComBuffNameTMPTextMeshProUGUI { get; private set; }

		public UIButton u_ComCloseButtonUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleGMBuffItemBase)(this)).u_ComBuffNameTMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComBuffNameTMPTextMeshProUGUI")));
			((BattleGMBuffItemBase)(this)).u_ComCloseButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseButtonUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
