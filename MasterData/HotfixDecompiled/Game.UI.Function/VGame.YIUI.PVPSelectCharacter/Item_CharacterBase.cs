namespace VGame.YIUI.PVPSelectCharacter
{
	public abstract class Item_CharacterBase : BaseComponent
	{
		public enum EStatus
		{
			Select,
			Normal,
			Lock
		}

		public const string PkgName = "PVPSelectCharacter";

		public const string ResName = "Item_Character";

		public const string ResLoadPath = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/Item_Character.prefab";

		public UIStateBinder u_ComItem_CharacterUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_CharacterUIAnimationAdapter { get; private set; }

		public Image u_ComImg_HeadIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_RoleNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharacterBase)(this)).u_ComItem_CharacterUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CharacterUIStateBinder")));
			((Item_CharacterBase)(this)).u_ComItem_CharacterUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CharacterUIAnimationAdapter")));
			((Item_CharacterBase)(this)).u_ComImg_HeadIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadIconImage")));
			((Item_CharacterBase)(this)).u_ComTxt_RoleNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoleNameTextMeshProUGUI")));
			((Item_CharacterBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateStatus(EStatus stateEnum)
		{
			((UIStateBinder)(((Item_CharacterBase)(this)).u_ComItem_CharacterUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
