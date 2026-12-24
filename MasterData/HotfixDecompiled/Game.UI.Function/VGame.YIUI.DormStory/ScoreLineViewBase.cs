namespace VGame.YIUI.DormStory
{
	public abstract class ScoreLineViewBase : BaseView
	{
		public enum ELocked
		{
			Normal,
			Locked
		}

		public const string PkgName = "DormStory";

		public const string ResName = "ScoreLineView";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/ScoreLineView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComLocked { get; private set; }

		public Image u_ComImg_PictureImage { get; private set; }

		public TextMeshProUGUI u_ComStoryNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComGameObjectYIUIPrefabSlot { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		protected sealed override void UIBind()
		{
			((ScoreLineViewBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((ScoreLineViewBase)(this)).u_ComLocked = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLocked")));
			((ScoreLineViewBase)(this)).u_ComImg_PictureImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_PictureImage")));
			((ScoreLineViewBase)(this)).u_ComStoryNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryNameTextMeshProUGUI")));
			((ScoreLineViewBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((ScoreLineViewBase)(this)).u_ComGameObjectYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComGameObjectYIUIPrefabSlot")));
			((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(YIUIFactory.InstantiateResetToFullScreen<Btn_Common_Mid>((RectTransform)(((ScoreLineViewBase)(this)).u_ComGameObjectYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIBtn_Common_Mid"), (UIBase)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid));
			((ScoreLineViewBase)(this)).u_ComGameObjectYIUIPrefabSlot.rumTimeChildUIBase = ((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid;
			((UIBase)(((ScoreLineViewBase)(this)).u_UIBtn_Common_Mid)).SetState((StateBindTreeNode)(((ScoreLineViewBase)(this)).u_ComGameObjectYIUIPrefabSlot.StateBindTreeNode));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateLocked(ELocked stateEnum)
		{
			((UIStateBinder)(((ScoreLineViewBase)(this)).u_ComLocked)).ApplyState(((int)stateEnum));
		}
	}
}
