namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_APBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_AP";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_AP.prefab";

		public Image u_ComImg_APImage { get; private set; }

		public Animator u_ComItem_APAnimator { get; private set; }

		public RectTransform u_ComBg_APRectTransform { get; private set; }

		public UIStateBinder u_ComAPColor { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_APBase)(this)).u_ComImg_APImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_APImage")));
			((Item_APBase)(this)).u_ComItem_APAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_APAnimator")));
			((Item_APBase)(this)).u_ComBg_APRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_APRectTransform")));
			((Item_APBase)(this)).u_ComAPColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAPColor")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
