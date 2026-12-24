namespace VGame.YIUI.DormStory
{
	public abstract class StageItemBase : BaseComponent
	{
		public enum Estatue
		{
			unlock,
			locked
		}

		public const string PkgName = "DormStory";

		public const string ResName = "StageItem";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/DependentRes/Items/StageItem.prefab";

		public TextMeshProUGUI u_ComStoryNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComStoryItemUIButton { get; private set; }

		public UIStateBinder u_ComStatue { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((StageItemBase)(this)).u_ComStoryNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryNameTextMeshProUGUI")));
			((StageItemBase)(this)).u_ComStoryItemUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComStoryItemUIButton")));
			((StageItemBase)(this)).u_ComStatue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStatue")));
			((StageItemBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((StageItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((StageItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((StageItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((StageItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((StageItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((StageItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStatestatue(Estatue stateEnum)
		{
			((UIStateBinder)(((StageItemBase)(this)).u_ComStatue)).ApplyState(((int)stateEnum));
		}
	}
}
