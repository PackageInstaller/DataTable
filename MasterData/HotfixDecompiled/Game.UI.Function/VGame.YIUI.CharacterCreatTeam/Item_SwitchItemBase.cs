namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class Item_SwitchItemBase : BaseComponent
	{
		public enum ETeamStatus
		{
			Noraml,
			Gray,
			Select
		}

		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "Item_SwitchItem";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_SwitchItem.prefab";

		public UIStateBinder u_ComTeamStatus { get; private set; }

		public UIButton u_ComBtn_TeamUIButton { get; private set; }

		public Image u_ComImg_TeamImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SwitchItemBase)(this)).u_ComTeamStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTeamStatus")));
			((Item_SwitchItemBase)(this)).u_ComBtn_TeamUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TeamUIButton")));
			((Item_SwitchItemBase)(this)).u_ComImg_TeamImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TeamImage")));
			((Item_SwitchItemBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTeamStatus(ETeamStatus stateEnum)
		{
			((UIStateBinder)(((Item_SwitchItemBase)(this)).u_ComTeamStatus)).ApplyState(((int)stateEnum));
		}
	}
}
