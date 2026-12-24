namespace VGame.YIUI.PlotRecap
{
	public abstract class PlotTreeTextItemBase : BaseComponent
	{
		public enum EStatue
		{
			unlock,
			locked
		}

		public const string PkgName = "PlotRecap";

		public const string ResName = "PlotTreeTextItem";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/DependentRes/PlotTreeTextItem.prefab";

		public UIStateBinder u_ComLockerState { get; private set; }

		public TextMeshProUGUI u_ComStoryName { get; private set; }

		public TextMeshProUGUI u_ComSubTitle { get; private set; }

		public RectTransform u_ComSubTitleRect { get; private set; }

		public UIEventP0 u_EventOnclickStory { get; private set; }

		protected UIEventHandleP0 u_EventOnclickStoryHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PlotTreeTextItemBase)(this)).u_ComLockerState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLockerState")));
			((PlotTreeTextItemBase)(this)).u_ComStoryName = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryName")));
			((PlotTreeTextItemBase)(this)).u_ComSubTitle = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSubTitle")));
			((PlotTreeTextItemBase)(this)).u_ComSubTitleRect = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSubTitleRect")));
			((PlotTreeTextItemBase)(this)).u_EventOnclickStory = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnclickStory")));
			((PlotTreeTextItemBase)(this)).u_EventOnclickStoryHandle = (UIEventHandleP0)(((UIEventP0)(((PlotTreeTextItemBase)(this)).u_EventOnclickStory)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnclickStoryAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PlotTreeTextItemBase)(this)).u_EventOnclickStory)).Remove((UIEventHandleP0)(((PlotTreeTextItemBase)(this)).u_EventOnclickStoryHandle));
		}

		protected virtual void OnEventOnclickStoryAction()
		{
		}

		public virtual void ApplyStateStatue(EStatue stateEnum)
		{
			((UIStateBinder)(((PlotTreeTextItemBase)(this)).u_ComLockerState)).ApplyState(((int)stateEnum));
		}
	}
}
