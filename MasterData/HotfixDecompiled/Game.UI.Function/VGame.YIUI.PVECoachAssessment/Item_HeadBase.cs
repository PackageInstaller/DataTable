namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Item_HeadBase : BaseComponent
	{
		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Item_Head";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_Head.prefab";

		public Image u_ComImage_1Image { get; private set; }

		public Image u_ComImg_TxtImage { get; private set; }

		public UIStateBinder u_ComNumUIStateBinder { get; private set; }

		public RectTransform u_ComNoneRectTransform { get; private set; }

		public RectTransform u_ComNomalRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_HeadBase)(this)).u_ComImage_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImage_1Image")));
			((Item_HeadBase)(this)).u_ComImg_TxtImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TxtImage")));
			((Item_HeadBase)(this)).u_ComNumUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNumUIStateBinder")));
			((Item_HeadBase)(this)).u_ComNoneRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNoneRectTransform")));
			((Item_HeadBase)(this)).u_ComNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNomalRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
