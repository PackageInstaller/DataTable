namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_VtuberChallenge_TitleBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_VtuberChallenge_Title";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Title.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventHelp { get; private set; }

		protected UIEventHandleP0 u_EventHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_VtuberChallenge_TitleBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((Item_VtuberChallenge_TitleBase)(this)).u_EventHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventHelp")));
			((Item_VtuberChallenge_TitleBase)(this)).u_EventHelpHandle = (UIEventHandleP0)(((UIEventP0)(((Item_VtuberChallenge_TitleBase)(this)).u_EventHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventHelpAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_VtuberChallenge_TitleBase)(this)).u_EventHelp)).Remove((UIEventHandleP0)(((Item_VtuberChallenge_TitleBase)(this)).u_EventHelpHandle));
		}

		protected virtual void OnEventHelpAction()
		{
		}
	}
}
