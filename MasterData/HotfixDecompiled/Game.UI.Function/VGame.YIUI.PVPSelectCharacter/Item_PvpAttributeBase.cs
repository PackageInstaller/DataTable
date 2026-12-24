namespace VGame.YIUI.PVPSelectCharacter
{
	public abstract class Item_PvpAttributeBase : BaseComponent
	{
		public enum ESelect
		{
			Select,
			Normal
		}

		public enum ERatingColor
		{
			Grey,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public enum EAdd
		{
			Plus,
			NoPlus
		}

		public const string PkgName = "PVPSelectCharacter";

		public const string ResName = "Item_PvpAttribute";

		public const string ResLoadPath = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/Item_PvpAttribute.prefab";

		public UIStateBinder u_ComSelect { get; private set; }

		public UIStateBinder u_ComRatingColor { get; private set; }

		public UIStateBinder u_ComAdd { get; private set; }

		public UIAnimationAdapter u_ComItem_PvpAttributeUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComText_GradeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_NormalNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_SelectNameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PvpAttributeBase)(this)).u_ComSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelect")));
			((Item_PvpAttributeBase)(this)).u_ComRatingColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRatingColor")));
			((Item_PvpAttributeBase)(this)).u_ComAdd = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAdd")));
			((Item_PvpAttributeBase)(this)).u_ComItem_PvpAttributeUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_PvpAttributeUIAnimationAdapter")));
			((Item_PvpAttributeBase)(this)).u_ComText_GradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_GradeTextMeshProUGUI")));
			((Item_PvpAttributeBase)(this)).u_ComText_NormalNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_NormalNameTextMeshProUGUI")));
			((Item_PvpAttributeBase)(this)).u_ComText_SelectNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_SelectNameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSelect(ESelect stateEnum)
		{
			((UIStateBinder)(((Item_PvpAttributeBase)(this)).u_ComSelect)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRatingColor(ERatingColor stateEnum)
		{
			((UIStateBinder)(((Item_PvpAttributeBase)(this)).u_ComRatingColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAdd(EAdd stateEnum)
		{
			((UIStateBinder)(((Item_PvpAttributeBase)(this)).u_ComAdd)).ApplyState(((int)stateEnum));
		}
	}
}
