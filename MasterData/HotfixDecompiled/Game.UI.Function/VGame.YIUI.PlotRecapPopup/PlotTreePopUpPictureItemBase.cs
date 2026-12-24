namespace VGame.YIUI.PlotRecapPopup
{
	public abstract class PlotTreePopUpPictureItemBase : BaseComponent
	{
		public enum EStatue
		{
			Normal,
			Locked,
			Selected
		}

		public const string PkgName = "PlotRecapPopup";

		public const string ResName = "PlotTreePopUpPictureItem";

		public const string ResLoadPath = "VGameUI/PlotRecapPopup/Prefabs/DependentRes/PlotTreePopUpPictureItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComStatue { get; private set; }

		public Image u_ComIcon { get; private set; }

		public RectTransform u_ComImg_OutLineRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTitle { get; private set; }

		public TextMeshProUGUI u_ComSubTitle { get; private set; }

		public UIEventP0 u_EventOnclickBranch { get; private set; }

		protected UIEventHandleP0 u_EventOnclickBranchHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PlotTreePopUpPictureItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PlotTreePopUpPictureItemBase)(this)).u_ComStatue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStatue")));
			((PlotTreePopUpPictureItemBase)(this)).u_ComIcon = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon")));
			((PlotTreePopUpPictureItemBase)(this)).u_ComImg_OutLineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_OutLineRectTransform")));
			((PlotTreePopUpPictureItemBase)(this)).u_ComTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitle")));
			((PlotTreePopUpPictureItemBase)(this)).u_ComSubTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSubTitle")));
			((PlotTreePopUpPictureItemBase)(this)).u_EventOnclickBranch = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnclickBranch")));
			((PlotTreePopUpPictureItemBase)(this)).u_EventOnclickBranchHandle = (UIEventHandleP0)(((UIEventP0)(((PlotTreePopUpPictureItemBase)(this)).u_EventOnclickBranch)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnclickBranchAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PlotTreePopUpPictureItemBase)(this)).u_EventOnclickBranch)).Remove((UIEventHandleP0)(((PlotTreePopUpPictureItemBase)(this)).u_EventOnclickBranchHandle));
		}

		protected virtual void OnEventOnclickBranchAction()
		{
		}

		public virtual void ApplyStateStatue(EStatue stateEnum)
		{
			((UIStateBinder)(((PlotTreePopUpPictureItemBase)(this)).u_ComStatue)).ApplyState(((int)stateEnum));
		}
	}
}
