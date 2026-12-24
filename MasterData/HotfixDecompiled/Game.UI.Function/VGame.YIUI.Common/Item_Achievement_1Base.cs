namespace VGame.YIUI.Common
{
	public abstract class Item_Achievement_1Base : BaseComponent
	{
		public enum EAchieveLevel
		{
			Gold,
			Siliver,
			Copper,
			Lock
		}

		public enum EItemStates
		{
			Normal,
			Lock
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Achievement_1";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Achievement_1.prefab";

		public UIStateBinder u_ComAchieveLevel { get; private set; }

		public UIStateBinder u_ComItemStates { get; private set; }

		public UIAnimationAdapter u_ComItem_Achievement_1UIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public Image u_ComImg_LockIconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LockTextMeshProUGUI { get; private set; }

		public Image u_ComBg_IconImage { get; private set; }

		public Image u_ComImg_AchieveIconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Achievement_1Base)(this)).u_ComAchieveLevel = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComAchieveLevel")));
			((Item_Achievement_1Base)(this)).u_ComItemStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemStates")));
			((Item_Achievement_1Base)(this)).u_ComItem_Achievement_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Achievement_1UIAnimationAdapter")));
			((Item_Achievement_1Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_Achievement_1Base)(this)).u_ComImg_LockIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LockIconImage")));
			((Item_Achievement_1Base)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_Achievement_1Base)(this)).u_ComTxt_LockTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LockTextMeshProUGUI")));
			((Item_Achievement_1Base)(this)).u_ComBg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_IconImage")));
			((Item_Achievement_1Base)(this)).u_ComImg_AchieveIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_AchieveIconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateAchieveLevel(EAchieveLevel stateEnum)
		{
			((UIStateBinder)(((Item_Achievement_1Base)(this)).u_ComAchieveLevel)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateItemStates(EItemStates stateEnum)
		{
			((UIStateBinder)(((Item_Achievement_1Base)(this)).u_ComItemStates)).ApplyState(((int)stateEnum));
		}
	}
}
