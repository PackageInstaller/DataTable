namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_VtuberChallenge_PrivilegeBase : BaseComponent
	{
		public enum EIsSetQuestion
		{
			No,
			Yes
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_VtuberChallenge_Privilege";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Privilege.prefab";

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComDesign_VtuberChallenge_TipsUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI_1 { get; private set; }

		public UIEventP0 u_EventOpenUrl { get; private set; }

		protected UIEventHandleP0 u_EventOpenUrlHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComDesign_VtuberChallenge_TipsUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDesign_VtuberChallenge_TipsUIStateBinder")));
			((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComTxt_TipsTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI_1")));
			((Item_VtuberChallenge_PrivilegeBase)(this)).u_EventOpenUrl = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenUrl")));
			((Item_VtuberChallenge_PrivilegeBase)(this)).u_EventOpenUrlHandle = (UIEventHandleP0)(((UIEventP0)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_EventOpenUrl)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenUrlAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_EventOpenUrl)).Remove((UIEventHandleP0)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_EventOpenUrlHandle));
		}

		protected virtual void OnEventOpenUrlAction()
		{
		}

		public virtual void ApplyStateIsSetQuestion(EIsSetQuestion stateEnum)
		{
			((UIStateBinder)(((Item_VtuberChallenge_PrivilegeBase)(this)).u_ComDesign_VtuberChallenge_TipsUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
