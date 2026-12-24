namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Tips_CharacterBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Tips_Character";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Tips_Character.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComCAttr1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCAttr2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCAttr3TextMeshProUGUI { get; private set; }

		public RectTransform u_ComAttrRectTransform { get; private set; }

		public TextMeshProUGUI u_ComAganist1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAganist2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAganist3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAganist4TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DecoTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_CharacterBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Tips_CharacterBase)(this)).u_ComCAttr1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCAttr1TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComCAttr2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCAttr2TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComCAttr3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCAttr3TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComAttrRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAttrRectTransform")));
			((Tips_CharacterBase)(this)).u_ComAganist1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAganist1TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComAganist2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAganist2TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComAganist3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAganist3TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComAganist4TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAganist4TextMeshProUGUI")));
			((Tips_CharacterBase)(this)).u_ComTxt_DecoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DecoTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
