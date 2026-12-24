namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_CharacterAttributeBase : BaseComponent
	{
		public enum EColors
		{
			Block,
			Crush,
			Focus,
			Dodge,
			Normal
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_CharacterAttribute";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterAttribute.prefab";

		public UIStateBinder u_ComItem_CharacterAttributeUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharacterAttributeBase)(this)).u_ComItem_CharacterAttributeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CharacterAttributeUIStateBinder")));
			((Item_CharacterAttributeBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_CharacterAttributeBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateColors(EColors stateEnum)
		{
			((UIStateBinder)(((Item_CharacterAttributeBase)(this)).u_ComItem_CharacterAttributeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
