namespace VGame.YIUI.Bag
{
	public abstract class BatchUIViewBase : BaseView
	{
		public enum EClickSubtract
		{
			Dis,
			Click
		}

		public enum EClickAdd
		{
			Dis,
			Click
		}

		public const string PkgName = "Bag";

		public const string ResName = "BatchUIView";

		public const string ResLoadPath = "VGameUI/Bag/Prefabs/BatchUIView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(1);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComBatchUIViewUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComContentTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Image u_ComImg_ItemIconImage { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public UIButton u_ComBtn_SubtractUIButton { get; private set; }

		public UIStateBinder u_ComClickSubtract { get; private set; }

		public TextMeshProUGUI u_ComTxt_NewTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_AddUIButton { get; private set; }

		public UIStateBinder u_ComClickAdd { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComCount_Text_3TextMeshProUGUI { get; private set; }

		public Popup_CommonContent_1 u_UIPopup_CommonContent_1 { get; private set; }

		public commonCircleDecoBg u_UICommonCircleDecoBg { get; private set; }

		protected sealed override void UIBind()
		{
			((BatchUIViewBase)(this)).u_ComBatchUIViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBatchUIViewUIAnimationAdapter")));
			((BatchUIViewBase)(this)).u_ComContentTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComContentTextTextMeshProUGUI")));
			((BatchUIViewBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((BatchUIViewBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((BatchUIViewBase)(this)).u_ComImg_ItemIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemIconImage")));
			((BatchUIViewBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((BatchUIViewBase)(this)).u_ComBtn_SubtractUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SubtractUIButton")));
			((BatchUIViewBase)(this)).u_ComClickSubtract = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComClickSubtract")));
			((BatchUIViewBase)(this)).u_ComTxt_NewTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NewTextMeshProUGUI")));
			((BatchUIViewBase)(this)).u_ComBtn_AddUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddUIButton")));
			((BatchUIViewBase)(this)).u_ComClickAdd = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComClickAdd")));
			((BatchUIViewBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((BatchUIViewBase)(this)).u_ComCount_Text_3TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComCount_Text_3TextMeshProUGUI")));
			((BatchUIViewBase)(this)).u_UIPopup_CommonContent_1 = (Popup_CommonContent_1)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Popup_CommonContent_1>((string)("Popup_CommonContent_1")));
			((BatchUIViewBase)(this)).u_UICommonCircleDecoBg = (commonCircleDecoBg)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<commonCircleDecoBg>((string)("commonCircleDecoBg")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateClickSubtract(EClickSubtract stateEnum)
		{
			((UIStateBinder)(((BatchUIViewBase)(this)).u_ComClickSubtract)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateClickAdd(EClickAdd stateEnum)
		{
			((UIStateBinder)(((BatchUIViewBase)(this)).u_ComClickAdd)).ApplyState(((int)stateEnum));
		}
	}
}
