namespace VGame.YIUI.Common
{
	public abstract class Item_OptionCardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_OptionCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_OptionCard.prefab";

		public UIAnimationAdapter u_ComItem_OptionCardUIAnimationAdapter { get; private set; }

		public Image u_ComIcon_DanceImage { get; private set; }

		public Image u_ComIcon_SingImage { get; private set; }

		public Image u_ComIcon_GameImage { get; private set; }

		public Image u_ComIcon_TalkImage { get; private set; }

		public TextMeshProUGUI u_ComText_LevelTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_OptionCardBase)(this)).u_ComItem_OptionCardUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_OptionCardUIAnimationAdapter")));
			((Item_OptionCardBase)(this)).u_ComIcon_DanceImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_DanceImage")));
			((Item_OptionCardBase)(this)).u_ComIcon_SingImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_SingImage")));
			((Item_OptionCardBase)(this)).u_ComIcon_GameImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_GameImage")));
			((Item_OptionCardBase)(this)).u_ComIcon_TalkImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_TalkImage")));
			((Item_OptionCardBase)(this)).u_ComText_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LevelTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
