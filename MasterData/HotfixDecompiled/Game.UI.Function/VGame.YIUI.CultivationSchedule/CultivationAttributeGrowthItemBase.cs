namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationAttributeGrowthItemBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationAttributeGrowthItem";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationAttributeGrowthItem.prefab";

		public Image u_ComImg_Arrow_0Image { get; private set; }

		public Image u_ComImg_Arrow_1Image { get; private set; }

		public Image u_ComImg_Arrow_2Image { get; private set; }

		public RectTransform u_ComContainer_ArrowRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationAttributeGrowthItemBase)(this)).u_ComImg_Arrow_0Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Arrow_0Image")));
			((CultivationAttributeGrowthItemBase)(this)).u_ComImg_Arrow_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Arrow_1Image")));
			((CultivationAttributeGrowthItemBase)(this)).u_ComImg_Arrow_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Arrow_2Image")));
			((CultivationAttributeGrowthItemBase)(this)).u_ComContainer_ArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_ArrowRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
