namespace VGame.YIUI.Common
{
	public abstract class Item_StyleCardSmall_2Base : BaseComponent
	{
		public enum EIsLock
		{
			Nomal,
			Lock,
			Unknown,
			InUse
		}

		public enum EColor
		{
			green,
			blue,
			purple,
			Unkown,
			BlackUnkown
		}

		public enum EBaseplate
		{
			Board,
			Battle
		}

		public enum EIsBattle
		{
			RightAngle,
			RoundedCorner
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_StyleCardSmall_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_StyleCardSmall_2.prefab";

		public UIStateBinder u_ComIsLock { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public Toggle u_ComToggle { get; private set; }

		public UIStateBinder u_ComBaseplate { get; private set; }

		public UIAnimationAdapter u_ComItem_StyleCardSmall_2UIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComIsBattle { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconShadowImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComSelectRectTransform { get; private set; }

		public UIButton u_ComTipButtonButton { get; private set; }

		public RectTransform u_ComActiveCheckRectTransform { get; private set; }

		public RectTransform u_ComStyleLinkRectTransform { get; private set; }

		public Image u_ComIcon_1Image { get; private set; }

		public Image u_ComIcon_2Image { get; private set; }

		public Image u_ComIcon_3Image { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StyleCardSmall_2Base)(this)).u_ComIsLock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLock")));
			((Item_StyleCardSmall_2Base)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_StyleCardSmall_2Base)(this)).u_ComToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComToggle")));
			((Item_StyleCardSmall_2Base)(this)).u_ComBaseplate = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBaseplate")));
			((Item_StyleCardSmall_2Base)(this)).u_ComItem_StyleCardSmall_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_StyleCardSmall_2UIAnimationAdapter")));
			((Item_StyleCardSmall_2Base)(this)).u_ComIsBattle = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsBattle")));
			((Item_StyleCardSmall_2Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconShadowImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconShadowImage")));
			((Item_StyleCardSmall_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_StyleCardSmall_2Base)(this)).u_ComSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectRectTransform")));
			((Item_StyleCardSmall_2Base)(this)).u_ComTipButtonButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTipButtonButton")));
			((Item_StyleCardSmall_2Base)(this)).u_ComActiveCheckRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComActiveCheckRectTransform")));
			((Item_StyleCardSmall_2Base)(this)).u_ComStyleLinkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStyleLinkRectTransform")));
			((Item_StyleCardSmall_2Base)(this)).u_ComIcon_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_1Image")));
			((Item_StyleCardSmall_2Base)(this)).u_ComIcon_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_2Image")));
			((Item_StyleCardSmall_2Base)(this)).u_ComIcon_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_3Image")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsLock(EIsLock stateEnum)
		{
			((UIStateBinder)(((Item_StyleCardSmall_2Base)(this)).u_ComIsLock)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_StyleCardSmall_2Base)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBaseplate(EBaseplate stateEnum)
		{
			((UIStateBinder)(((Item_StyleCardSmall_2Base)(this)).u_ComBaseplate)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsBattle(EIsBattle stateEnum)
		{
			((UIStateBinder)(((Item_StyleCardSmall_2Base)(this)).u_ComIsBattle)).ApplyState(((int)stateEnum));
		}
	}
}
