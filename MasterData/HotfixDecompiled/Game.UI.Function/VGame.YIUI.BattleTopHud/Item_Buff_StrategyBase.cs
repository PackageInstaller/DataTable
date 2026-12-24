namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_Buff_StrategyBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_Buff_Strategy";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Buff_Strategy.prefab";

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public UIStateBinder u_ComItem_Buff_StrategyUIStateBinder { get; private set; }

		public ProceduralImage u_ComImg_RarityProceduralImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Buff_StrategyBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Buff_StrategyBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Buff_StrategyBase)(this)).u_ComItem_Buff_StrategyUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Buff_StrategyUIStateBinder")));
			((Item_Buff_StrategyBase)(this)).u_ComImg_RarityProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_RarityProceduralImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
