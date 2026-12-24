namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_SkillBuff_BigBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_SkillBuff_Big";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_SkillBuff_Big.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComBg_SPSkillImage { get; private set; }

		public UIStateBinder u_ComIsStyleToken { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SkillBuff_BigBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SkillBuff_BigBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SkillBuff_BigBase)(this)).u_ComBg_SPSkillImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_SPSkillImage")));
			((Item_SkillBuff_BigBase)(this)).u_ComIsStyleToken = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsStyleToken")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
