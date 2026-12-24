namespace VGame.YIUI.Common
{
	public abstract class Item_InBattle_TopTabBase : BaseComponent
	{
		public enum ENumber
		{
			One,
			Two,
			Three
		}

		public enum EIsSelect
		{
			Selected,
			Unselected
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_InBattle_TopTab";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_InBattle_TopTab.prefab";

		public UIStateBinder u_ComNumber { get; private set; }

		public UIStateBinder u_ComIsSelect { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_InBattle_TopTabBase)(this)).u_ComNumber = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNumber")));
			((Item_InBattle_TopTabBase)(this)).u_ComIsSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelect")));
			((Item_InBattle_TopTabBase)(this)).u_ComTxt_Name_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_1TextMeshProUGUI")));
			((Item_InBattle_TopTabBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateNumber(ENumber stateEnum)
		{
			((UIStateBinder)(((Item_InBattle_TopTabBase)(this)).u_ComNumber)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsSelect(EIsSelect stateEnum)
		{
			((UIStateBinder)(((Item_InBattle_TopTabBase)(this)).u_ComIsSelect)).ApplyState(((int)stateEnum));
		}
	}
}
