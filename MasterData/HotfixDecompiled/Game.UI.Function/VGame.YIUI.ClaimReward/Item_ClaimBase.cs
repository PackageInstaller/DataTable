namespace VGame.YIUI.ClaimReward
{
	public abstract class Item_ClaimBase : BaseComponent
	{
		public const string PkgName = "ClaimReward";

		public const string ResName = "Item_Claim";

		public const string ResLoadPath = "VGameUI/ClaimReward/Prefabs/DependentRes/Item_Claim.prefab";

		public TextMeshProUGUI u_ComTxt_UnselectedTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SelectedTextMeshProUGUI { get; private set; }

		public VGameRedDotBindSingle u_ComVGameRedDotBindSingleVGameRedDotBindSingle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ClaimBase)(this)).u_ComTxt_UnselectedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_UnselectedTextMeshProUGUI")));
			((Item_ClaimBase)(this)).u_ComTxt_SelectedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SelectedTextMeshProUGUI")));
			((Item_ClaimBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComVGameRedDotBindSingleVGameRedDotBindSingle")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
