namespace VGame.YIUI.PVPSelectCharacter
{
	public abstract class PVPCharacterItemBase : BaseComponent
	{
		public enum ESelect
		{
			Selected,
			Normal
		}

		public const string PkgName = "PVPSelectCharacter";

		public const string ResName = "PVPCharacterItem";

		public const string ResLoadPath = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/PVPCharacterItem.prefab";

		public UIAnimationAdapter u_ComPVPCharacterItem_NewUIAnimationAdapter { get; private set; }

		public VGameToggle u_ComRootVGameToggle { get; private set; }

		public UIStateBinder u_ComRootUIStateBinder { get; private set; }

		public Image u_ComImg_RoleIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_IndexTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComPanel_AttributesYIUIMatchUIElementSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name1TextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((PVPCharacterItemBase)(this)).u_ComPVPCharacterItem_NewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPVPCharacterItem_NewUIAnimationAdapter")));
			((PVPCharacterItemBase)(this)).u_ComRootVGameToggle = (VGameToggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameToggle>((string)("u_ComRootVGameToggle")));
			((PVPCharacterItemBase)(this)).u_ComRootUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRootUIStateBinder")));
			((PVPCharacterItemBase)(this)).u_ComImg_RoleIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_RoleIconImage")));
			((PVPCharacterItemBase)(this)).u_ComTxt_IndexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_IndexTextMeshProUGUI")));
			((PVPCharacterItemBase)(this)).u_ComPanel_AttributesYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComPanel_AttributesYIUIMatchUIElementSlot")));
			((PVPCharacterItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((PVPCharacterItemBase)(this)).u_ComTxt_Name1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name1TextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSelect(ESelect stateEnum)
		{
			((UIStateBinder)(((PVPCharacterItemBase)(this)).u_ComRootUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
