namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_BuffBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_Buff";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Buff.prefab";

		public Image u_ComBg_SPSkillImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComTeamColor { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComBg_SPSkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_SPSkillImage")));
			((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((VGame.YIUI.BattleTopHud.Item_BuffBase)(this)).u_ComTeamColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTeamColor")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
