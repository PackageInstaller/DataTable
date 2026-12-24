namespace VGame.YIUI.GalgameDialogue
{
	public abstract class Item_GalgameDialogueBase : BaseComponent
	{
		public const string PkgName = "GalgameDialogue";

		public const string ResName = "Item_GalgameDialogue";

		public const string ResLoadPath = "VGameUI/GalgameDialogue/Prefabs/DependentRes/Item_GalgameDialogue.prefab";

		public UIButton u_ComItem_GalgameDialogueUIButton { get; private set; }

		public UIAnimationAdapter u_ComItem_GalgameDialogueUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_GalgameDialogueBase)(this)).u_ComItem_GalgameDialogueUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_GalgameDialogueUIButton")));
			((Item_GalgameDialogueBase)(this)).u_ComItem_GalgameDialogueUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_GalgameDialogueUIAnimationAdapter")));
			((Item_GalgameDialogueBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_GalgameDialogueBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_GalgameDialogueBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
