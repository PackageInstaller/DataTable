namespace VGame.YIUI.Dialogue
{
	public abstract class ScDialogueBase : BaseComponent
	{
		public const string PkgName = "Dialogue";

		public const string ResName = "ScDialogue";

		public const string ResLoadPath = "VGameUI/Dialogue/Source/ScDialogue.prefab";

		public Image u_ComBgImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_DialogueTextMeshProUGUI { get; private set; }

		public Animator u_ComScDialogueAnimator { get; private set; }

		public UIStateBinder u_ComColorlevelmodelswitch { get; private set; }

		public Item_CharaHead_2 u_UIItem_CharaHead_2 { get; private set; }

		protected sealed override void UIBind()
		{
			((ScDialogueBase)(this)).u_ComBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBgImage")));
			((ScDialogueBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((ScDialogueBase)(this)).u_ComTxt_DialogueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DialogueTextMeshProUGUI")));
			((ScDialogueBase)(this)).u_ComScDialogueAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComScDialogueAnimator")));
			((ScDialogueBase)(this)).u_ComColorlevelmodelswitch = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColorlevelmodelswitch")));
			((ScDialogueBase)(this)).u_UIItem_CharaHead_2 = (Item_CharaHead_2)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CharaHead_2>((string)("Item_CharaHead_2")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
