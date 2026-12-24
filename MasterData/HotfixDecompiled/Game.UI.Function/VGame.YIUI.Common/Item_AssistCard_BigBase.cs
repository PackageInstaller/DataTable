namespace VGame.YIUI.Common
{
	public abstract class Item_AssistCard_BigBase : BaseComponent
	{
		public enum ECardRarity
		{
			N,
			R,
			SR,
			SSR
		}

		public enum EStarsNum
		{
			Stars_1,
			Stars_2,
			Stars_3,
			Stars_4,
			Stars_5
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_AssistCard_Big";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_AssistCard_Big.prefab";

		public UIStateBinder u_ComCardRarity { get; private set; }

		public UIStateBinder u_ComStarsNum { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistCard_BigUIAnimationAdapter { get; private set; }

		public Image u_ComImg_IllustrationImage { get; private set; }

		public RectTransform u_ComLevelRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvValueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvValue_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CardNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCardStarLevelRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistStarUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistStar_2UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistStar_3UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistStar_4UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_AssistStar_5UIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_ZoomOutButton { get; private set; }

		public UIEventP0 u_EventU_ComBtn_ZoomOutButton { get; private set; }

		protected UIEventHandleP0 u_EventU_ComBtn_ZoomOutButtonHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AssistCard_BigBase)(this)).u_ComCardRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardRarity")));
			((Item_AssistCard_BigBase)(this)).u_ComStarsNum = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStarsNum")));
			((Item_AssistCard_BigBase)(this)).u_ComItem_AssistCard_BigUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistCard_BigUIAnimationAdapter")));
			((Item_AssistCard_BigBase)(this)).u_ComImg_IllustrationImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IllustrationImage")));
			((Item_AssistCard_BigBase)(this)).u_ComLevelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLevelRectTransform")));
			((Item_AssistCard_BigBase)(this)).u_ComTxt_LvTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvTitleTextMeshProUGUI")));
			((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvValueTextMeshProUGUI")));
			((Item_AssistCard_BigBase)(this)).u_ComTxt_LvValue_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvValue_1TextMeshProUGUI")));
			((Item_AssistCard_BigBase)(this)).u_ComTxt_CardNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CardNameTextMeshProUGUI")));
			((Item_AssistCard_BigBase)(this)).u_ComCardStarLevelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCardStarLevelRectTransform")));
			((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStarUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistStarUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStarUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistStar_2UIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[1];
			array2[ExprUtility.Multiply((-1691519837), (0))] = ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_2UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_3UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistStar_3UIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[0] = ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_3UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_4UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistStar_4UIAnimationAdapter")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array4[0] = ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_4UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_5UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_AssistStar_5UIAnimationAdapter")));
			UIAnimationAdapter[] array5 = new UIAnimationAdapter[1];
			array5[0] = ((Item_AssistCard_BigBase)(this)).u_ComItem_AssistStar_5UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array5));
			((Item_AssistCard_BigBase)(this)).u_ComBtn_ZoomOutButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ZoomOutButton")));
			((Item_AssistCard_BigBase)(this)).u_EventU_ComBtn_ZoomOutButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventU_ComBtn_ZoomOutButton")));
			((Item_AssistCard_BigBase)(this)).u_EventU_ComBtn_ZoomOutButtonHandle = (UIEventHandleP0)(((UIEventP0)(((Item_AssistCard_BigBase)(this)).u_EventU_ComBtn_ZoomOutButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventU_ComBtn_ZoomOutButtonAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_AssistCard_BigBase)(this)).u_EventU_ComBtn_ZoomOutButton)).Remove((UIEventHandleP0)(((Item_AssistCard_BigBase)(this)).u_EventU_ComBtn_ZoomOutButtonHandle));
		}

		protected virtual void OnEventU_ComBtn_ZoomOutButtonAction()
		{
		}

		public virtual void ApplyStateCardRarity(ECardRarity stateEnum)
		{
			((UIStateBinder)(((Item_AssistCard_BigBase)(this)).u_ComCardRarity)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateStarsNum(EStarsNum stateEnum)
		{
			((UIStateBinder)(((Item_AssistCard_BigBase)(this)).u_ComStarsNum)).ApplyState(((int)stateEnum));
		}
	}
}
