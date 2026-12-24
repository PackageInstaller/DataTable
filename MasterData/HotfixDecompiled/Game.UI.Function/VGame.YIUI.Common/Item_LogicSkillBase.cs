namespace VGame.YIUI.Common
{
	public abstract class Item_LogicSkillBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_LogicSkill";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_LogicSkill.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public UIStateBinder u_ComItem_LogicSkillUIStateBinder { get; private set; }

		public Toggle u_ComItem_LogicSkillToggle { get; private set; }

		public TextMeshProUGUI u_ComTxtLevelTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickAreaUIButton { get; private set; }

		public RectTransform u_ComPlus_IconRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_LogicSkillBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_LogicSkillUIStateBinder")));
			((Item_LogicSkillBase)(this)).u_ComItem_LogicSkillToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComItem_LogicSkillToggle")));
			((Item_LogicSkillBase)(this)).u_ComTxtLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtLevelTextMeshProUGUI")));
			((Item_LogicSkillBase)(this)).u_ComClickAreaUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickAreaUIButton")));
			((Item_LogicSkillBase)(this)).u_ComPlus_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlus_IconRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
