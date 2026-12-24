namespace VGame.YIUI.BattleGM
{
	public abstract class BattleGMAttrItemBase : BaseComponent
	{
		public const string PkgName = "BattleGM";

		public const string ResName = "BattleGMAttrItem";

		public const string ResLoadPath = "VGameUI/BattleGM/Prefabs/BattleGMAttrItem.prefab";

		public TextMeshProUGUI u_ComAttrNameTMPTextMeshProUGUI { get; private set; }

		public UIButton u_ComZeroButtonUIButton { get; private set; }

		public UIButton u_ComMaxButtonUIButton { get; private set; }

		public UIButton u_ComSetButtonUIButton { get; private set; }

		public TMP_InputField u_ComValueInputFieldTMP_InputField { get; private set; }

		public TextMeshProUGUI u_ComCurrentValueTMPTextMeshProUGUI { get; private set; }

		public Toggle u_ComClearToggleToggle { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleGMAttrItemBase)(this)).u_ComAttrNameTMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAttrNameTMPTextMeshProUGUI")));
			((BattleGMAttrItemBase)(this)).u_ComZeroButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComZeroButtonUIButton")));
			((BattleGMAttrItemBase)(this)).u_ComMaxButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMaxButtonUIButton")));
			((BattleGMAttrItemBase)(this)).u_ComSetButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSetButtonUIButton")));
			((BattleGMAttrItemBase)(this)).u_ComValueInputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComValueInputFieldTMP_InputField")));
			((BattleGMAttrItemBase)(this)).u_ComCurrentValueTMPTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCurrentValueTMPTextMeshProUGUI")));
			((BattleGMAttrItemBase)(this)).u_ComClearToggleToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComClearToggleToggle")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
