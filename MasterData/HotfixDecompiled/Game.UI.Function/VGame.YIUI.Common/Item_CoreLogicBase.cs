namespace VGame.YIUI.Common
{
	public abstract class Item_CoreLogicBase : BaseComponent
	{
		public enum EColor
		{
			S,
			A,
			B,
			C,
			D
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CoreLogic";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CoreLogic.prefab";

		public UIStateBinder u_ComColor { get; private set; }

		public UIButton u_ComItem_CoreLogicUIButton { get; private set; }

		public Image u_ComPic_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CoreLogicBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_CoreLogicBase)(this)).u_ComItem_CoreLogicUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_CoreLogicUIButton")));
			((Item_CoreLogicBase)(this)).u_ComPic_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_IconImage")));
			((Item_CoreLogicBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_CoreLogicBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}
	}
}
