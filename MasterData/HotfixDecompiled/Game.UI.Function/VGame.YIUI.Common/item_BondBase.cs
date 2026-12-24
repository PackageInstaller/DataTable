namespace VGame.YIUI.Common
{
	public abstract class item_BondBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "item_Bond";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/item_Bond.prefab";

		public Image u_ComBg_BondImage { get; private set; }

		public Image u_ComPic_BondImage { get; private set; }

		public Animator u_ComItem_BondAnimator { get; private set; }

		public Image u_ComBg_MaskImage { get; private set; }

		public UIStateBinder u_ComBondColor { get; private set; }

		protected sealed override void UIBind()
		{
			((item_BondBase)(this)).u_ComBg_BondImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_BondImage")));
			((item_BondBase)(this)).u_ComPic_BondImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_BondImage")));
			((item_BondBase)(this)).u_ComItem_BondAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_BondAnimator")));
			((item_BondBase)(this)).u_ComBg_MaskImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_MaskImage")));
			((item_BondBase)(this)).u_ComBondColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBondColor")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
