namespace VGame.YIUI.Dorm
{
	public abstract class btnItemBase : BaseComponent
	{
		public const string PkgName = "Dorm";

		public const string ResName = "btnItem";

		public const string ResLoadPath = "VGameUI/Dorm/Prefabs/btnItem.prefab";

		public UIButton u_ComBtnItemButton { get; private set; }

		public TextMeshProUGUI u_ComCommentTextMeshProUGUI { get; private set; }

		public Animator u_ComBtnItemAnimator { get; private set; }

		public UIEventP0 u_EventClickSelect { get; private set; }

		protected UIEventHandleP0 u_EventClickSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((btnItemBase)(this)).u_ComBtnItemButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnItemButton")));
			((btnItemBase)(this)).u_ComCommentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCommentTextMeshProUGUI")));
			((btnItemBase)(this)).u_ComBtnItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtnItemAnimator")));
			((btnItemBase)(this)).u_EventClickSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSelect")));
			((btnItemBase)(this)).u_EventClickSelectHandle = (UIEventHandleP0)(((UIEventP0)(((btnItemBase)(this)).u_EventClickSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSelectAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((btnItemBase)(this)).u_EventClickSelect)).Remove((UIEventHandleP0)(((btnItemBase)(this)).u_EventClickSelectHandle));
		}

		protected virtual void OnEventClickSelectAction()
		{
		}
	}
}
