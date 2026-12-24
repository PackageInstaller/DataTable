namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class Item_ChatererSeqCardBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "Item_ChatererSeqCard";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/Item_ChatererSeqCard.prefab";

		public TextMeshProUGUI u_ComTxt_NumberPlateTextMeshProUGUI { get; private set; }

		public Image u_ComImg_CharaterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NickTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Attr1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AttrValue1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Attr2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AttrValue2TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Attr3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AttrValue3TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Attr4TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AttrValue4TextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_NumberPlateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumberPlateTextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComImg_CharaterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharaterImage")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_NickTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NickTextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Attr1TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AttrValue1TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Attr2TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AttrValue2TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Attr3TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AttrValue3TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_Attr4TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Attr4TextMeshProUGUI")));
			((Item_ChatererSeqCardBase)(this)).u_ComTxt_AttrValue4TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AttrValue4TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
