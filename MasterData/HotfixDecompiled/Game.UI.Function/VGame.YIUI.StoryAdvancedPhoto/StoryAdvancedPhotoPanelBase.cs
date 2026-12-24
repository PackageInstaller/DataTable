namespace VGame.YIUI.StoryAdvancedPhoto
{
	public abstract class StoryAdvancedPhotoPanelBase : BasePanel
	{
		public const string PkgName = "StoryAdvancedPhoto";

		public const string ResName = "StoryAdvancedPhotoPanel";

		public const string ResLoadPath = "VGameUI/StoryAdvancedPhoto/Prefabs/StoryAdvancedPhotoPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public Animator u_ComCultivationPhotosPanleAnimator { get; private set; }

		public UI_AdvancedPhotoSystem u_ComPhotoViewUI_AdvancedPhotoSystem { get; private set; }

		public UIEventP0 u_EventTakePhoto { get; private set; }

		protected UIEventHandleP0 u_EventTakePhotoHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
		}

		protected sealed override void UIBind()
		{
			((StoryAdvancedPhotoPanelBase)(this)).u_ComCultivationPhotosPanleAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComCultivationPhotosPanleAnimator")));
			((StoryAdvancedPhotoPanelBase)(this)).u_ComPhotoViewUI_AdvancedPhotoSystem = (UI_AdvancedPhotoSystem)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UI_AdvancedPhotoSystem>((string)("u_ComPhotoViewUI_AdvancedPhotoSystem")));
			((StoryAdvancedPhotoPanelBase)(this)).u_EventTakePhoto = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventTakePhoto")));
			((StoryAdvancedPhotoPanelBase)(this)).u_EventTakePhotoHandle = (UIEventHandleP0)(((UIEventP0)(((StoryAdvancedPhotoPanelBase)(this)).u_EventTakePhoto)).Add((UIEventDelegate)(new UIEventDelegate(OnEventTakePhotoAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((StoryAdvancedPhotoPanelBase)(this)).u_EventTakePhoto)).Remove((UIEventHandleP0)(((StoryAdvancedPhotoPanelBase)(this)).u_EventTakePhotoHandle));
		}

		protected virtual void OnEventTakePhotoAction()
		{
		}
	}
}
