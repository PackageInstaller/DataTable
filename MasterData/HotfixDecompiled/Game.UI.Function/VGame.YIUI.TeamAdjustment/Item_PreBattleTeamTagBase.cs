namespace VGame.YIUI.TeamAdjustment
{
	public abstract class Item_PreBattleTeamTagBase : BaseComponent
	{
		public enum ETagStates
		{
			Empty,
			Normal
		}

		public const string PkgName = "TeamAdjustment";

		public const string ResName = "Item_PreBattleTeamTag";

		public const string ResLoadPath = "VGameUI/TeamAdjustment/Prefabs/Item/Item_PreBattleTeamTag.prefab";

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_TagTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickAddBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickAddBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PreBattleTeamTagBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_PreBattleTeamTagBase)(this)).u_ComTxt_TagTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TagTextMeshProUGUI")));
			((Item_PreBattleTeamTagBase)(this)).u_EventClickAddBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickAddBtn")));
			((Item_PreBattleTeamTagBase)(this)).u_EventClickAddBtnHandle = (UIEventHandleP0)(((UIEventP0)(((Item_PreBattleTeamTagBase)(this)).u_EventClickAddBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAddBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_PreBattleTeamTagBase)(this)).u_EventClickAddBtn)).Remove((UIEventHandleP0)(((Item_PreBattleTeamTagBase)(this)).u_EventClickAddBtnHandle));
		}

		protected virtual void OnEventClickAddBtnAction()
		{
		}

		public virtual void ApplyStateTagStates(ETagStates stateEnum)
		{
			((UIStateBinder)(((Item_PreBattleTeamTagBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
