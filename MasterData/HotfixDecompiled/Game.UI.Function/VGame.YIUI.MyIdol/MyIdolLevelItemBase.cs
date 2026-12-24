namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolLevelItemBase : BaseComponent
	{
		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolLevelItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolLevelItem.prefab";

		public UIAnimationAdapter u_ComMyIdolLevelItemUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_2TextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolLevelItemBase)(this)).u_ComMyIdolLevelItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMyIdolLevelItemUIAnimationAdapter")));
			((MyIdolLevelItemBase)(this)).u_ComTxt_Num_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_1TextMeshProUGUI")));
			((MyIdolLevelItemBase)(this)).u_ComTxt_Num_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_2TextMeshProUGUI")));
			((MyIdolLevelItemBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((MyIdolLevelItemBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolLevelItemBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolLevelItemBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((MyIdolLevelItemBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
