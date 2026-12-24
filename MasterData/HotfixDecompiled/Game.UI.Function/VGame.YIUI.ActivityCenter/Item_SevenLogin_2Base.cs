namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_SevenLogin_2Base : BaseComponent
	{
		public enum ECardRarity
		{
			N,
			R,
			SR,
			SSR
		}

		public enum ERewardState
		{
			Normal,
			Get,
			Got
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_SevenLogin_2";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_SevenLogin_2.prefab";

		public UIStateBinder u_ComCardRarity { get; private set; }

		public UIStateBinder u_ComRewardState { get; private set; }

		public UIAnimationAdapter u_ComItem_SevenLogin_2UIAnimationAdapter { get; private set; }

		public Image u_ComImg_CardCoverImage { get; private set; }

		public Image u_ComImg_IllustrationImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectedRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGotRectTransform { get; private set; }

		public Image u_ComImg_IllustrationImage_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardName_1TextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SevenLogin_2Base)(this)).u_ComCardRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardRarity")));
			((Item_SevenLogin_2Base)(this)).u_ComRewardState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRewardState")));
			((Item_SevenLogin_2Base)(this)).u_ComItem_SevenLogin_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_SevenLogin_2UIAnimationAdapter")));
			((Item_SevenLogin_2Base)(this)).u_ComImg_CardCoverImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CardCoverImage")));
			((Item_SevenLogin_2Base)(this)).u_ComImg_IllustrationImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IllustrationImage")));
			((Item_SevenLogin_2Base)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_SevenLogin_2Base)(this)).u_ComTxt_CardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardNameTextMeshProUGUI")));
			((Item_SevenLogin_2Base)(this)).u_ComSelectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectedRectTransform")));
			((Item_SevenLogin_2Base)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((Item_SevenLogin_2Base)(this)).u_ComGotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGotRectTransform")));
			((Item_SevenLogin_2Base)(this)).u_ComImg_IllustrationImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IllustrationImage_1")));
			((Item_SevenLogin_2Base)(this)).u_ComTxt_Num_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_1TextMeshProUGUI")));
			((Item_SevenLogin_2Base)(this)).u_ComTxt_CardName_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardName_1TextMeshProUGUI")));
			((Item_SevenLogin_2Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_SevenLogin_2Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SevenLogin_2Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SevenLogin_2Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_SevenLogin_2Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateCardRarity(ECardRarity stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_2Base)(this)).u_ComCardRarity)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRewardState(ERewardState stateEnum)
		{
			((UIStateBinder)(((Item_SevenLogin_2Base)(this)).u_ComRewardState)).ApplyState(((int)stateEnum));
		}
	}
}
