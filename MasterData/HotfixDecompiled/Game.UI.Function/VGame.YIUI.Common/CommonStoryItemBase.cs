namespace VGame.YIUI.Common
{
	public abstract class CommonStoryItemBase : BaseComponent
	{
		public enum Estatue
		{
			locked,
			unlock,
			normal
		}

		public enum Eheight
		{
			up,
			down
		}

		public enum EThestateoftheline
		{
			topLight,
			topGray,
			dowmLight,
			dowmGray,
			hideAll
		}

		public const string PkgName = "Common";

		public const string ResName = "CommonStoryItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/CommonStoryItem.prefab";

		public TextMeshProUGUI u_ComStoryNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComStoryItemUIButton { get; private set; }

		public UIStateBinder u_ComStatue { get; private set; }

		public UIStateBinder u_ComHeight { get; private set; }

		public UIStateBinder u_ComThestateoftheline { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CommonStoryItemBase)(this)).u_ComStoryNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryNameTextMeshProUGUI")));
			((CommonStoryItemBase)(this)).u_ComStoryItemUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComStoryItemUIButton")));
			((CommonStoryItemBase)(this)).u_ComStatue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStatue")));
			((CommonStoryItemBase)(this)).u_ComHeight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComHeight")));
			((CommonStoryItemBase)(this)).u_ComThestateoftheline = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComThestateoftheline")));
			((CommonStoryItemBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((CommonStoryItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((CommonStoryItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((CommonStoryItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((CommonStoryItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CommonStoryItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((CommonStoryItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStatestatue(Estatue stateEnum)
		{
			((UIStateBinder)(((CommonStoryItemBase)(this)).u_ComStatue)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateheight(Eheight stateEnum)
		{
			((UIStateBinder)(((CommonStoryItemBase)(this)).u_ComHeight)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateThestateoftheline(EThestateoftheline stateEnum)
		{
			((UIStateBinder)(((CommonStoryItemBase)(this)).u_ComThestateoftheline)).ApplyState(((int)stateEnum));
		}
	}
}
