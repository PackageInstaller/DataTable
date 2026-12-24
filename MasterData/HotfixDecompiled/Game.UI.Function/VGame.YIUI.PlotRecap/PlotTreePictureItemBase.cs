namespace VGame.YIUI.PlotRecap
{
	public abstract class PlotTreePictureItemBase : BaseComponent
	{
		public enum EStatue
		{
			Unlcok,
			Lcoked
		}

		public const string PkgName = "PlotRecap";

		public const string ResName = "PlotTreePictureItem";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/DependentRes/PlotTreePictureItem.prefab";

		public UIStateBinder u_ComLockerState { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComStoryName { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public UIEventP0 u_EventOnclickStory { get; private set; }

		protected UIEventHandleP0 u_EventOnclickStoryHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PlotTreePictureItemBase)(this)).u_ComLockerState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLockerState")));
			((PlotTreePictureItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((PlotTreePictureItemBase)(this)).u_ComStoryName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryName")));
			((PlotTreePictureItemBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((PlotTreePictureItemBase)(this)).u_EventOnclickStory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnclickStory")));
			((PlotTreePictureItemBase)(this)).u_EventOnclickStoryHandle = (UIEventHandleP0)(((UIEventP0)(((PlotTreePictureItemBase)(this)).u_EventOnclickStory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnclickStoryAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PlotTreePictureItemBase)(this)).u_EventOnclickStory)).Remove((UIEventHandleP0)(((PlotTreePictureItemBase)(this)).u_EventOnclickStoryHandle));
		}

		protected virtual void OnEventOnclickStoryAction()
		{
		}

		public virtual void ApplyStateStatue(EStatue stateEnum)
		{
			((UIStateBinder)(((PlotTreePictureItemBase)(this)).u_ComLockerState)).ApplyState(((int)stateEnum));
		}
	}
}
