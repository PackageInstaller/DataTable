namespace VGame.YIUI.Common
{
	public abstract class Item_TextInputBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_TextInput";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_TextInput.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TMP_InputField u_ComInputFieldTMP_InputField { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TextInputBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_TextInputBase)(this)).u_ComInputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputFieldTMP_InputField")));
			((Item_TextInputBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
