namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_ActionPointBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_ActionPoint";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_ActionPoint.prefab";

		public TextMeshProUGUI u_ComTxt_Num_NorTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_ActionPointUIStateBinder { get; private set; }

		public Image u_ComImg_PrgImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_BlueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_RedTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ActionPointBase)(this)).u_ComTxt_Num_NorTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_NorTextMeshProUGUI")));
			((Item_ActionPointBase)(this)).u_ComItem_ActionPointUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_ActionPointUIStateBinder")));
			((Item_ActionPointBase)(this)).u_ComImg_PrgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PrgImage")));
			((Item_ActionPointBase)(this)).u_ComTxt_Num_BlueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_BlueTextMeshProUGUI")));
			((Item_ActionPointBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_RedTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
