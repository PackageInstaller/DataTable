namespace VGame.YIUI.Bag
{
	public abstract class UestipsBase : BaseComponent
	{
		public const string PkgName = "Bag";

		public const string ResName = "Uestips";

		public const string ResLoadPath = "VGameUI/Bag/Prefabs/Uestips.prefab";

		public RectTransform u_ComUesTips { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComItemNameTextMeshProUGUI { get; private set; }

		public TMP_InputField u_ComInputFieldTMP_InputField { get; private set; }

		public Image u_ComTipsiconImage { get; private set; }

		public Animator u_ComUestipsAnimator { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UIButton u_ComSubtractButtonUIButton { get; private set; }

		public UIButton u_ComAddButtonUIButton { get; private set; }

		public UIButton u_ComLargestBtnUIButton { get; private set; }

		public UIEventP0 u_EventBtn_Cancel { get; private set; }

		protected UIEventHandleP0 u_EventBtn_CancelHandle { get; private set; }

		public UIEventP0 u_EventAddBtn { get; private set; }

		protected UIEventHandleP0 u_EventAddBtnHandle { get; private set; }

		public UIEventP0 u_EventMinusBtn { get; private set; }

		protected UIEventHandleP0 u_EventMinusBtnHandle { get; private set; }

		public UIEventP0 u_EventMaxBtn { get; private set; }

		protected UIEventHandleP0 u_EventMaxBtnHandle { get; private set; }

		public UIEventP0 u_EventBtn_Close { get; private set; }

		protected UIEventHandleP0 u_EventBtn_CloseHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((UestipsBase)(this)).u_ComUesTips = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUesTips")));
			((UestipsBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((UestipsBase)(this)).u_ComItemNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComItemNameTextMeshProUGUI")));
			((UestipsBase)(this)).u_ComInputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComInputFieldTMP_InputField")));
			((UestipsBase)(this)).u_ComTipsiconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTipsiconImage")));
			((UestipsBase)(this)).u_ComUestipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComUestipsAnimator")));
			((UestipsBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((UestipsBase)(this)).u_ComSubtractButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSubtractButtonUIButton")));
			((UestipsBase)(this)).u_ComAddButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComAddButtonUIButton")));
			((UestipsBase)(this)).u_ComLargestBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComLargestBtnUIButton")));
			((UestipsBase)(this)).u_EventBtn_Cancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Cancel")));
			((UestipsBase)(this)).u_EventBtn_CancelHandle = (UIEventHandleP0)(((UIEventP0)(((UestipsBase)(this)).u_EventBtn_Cancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_CancelAction))));
			((UestipsBase)(this)).u_EventAddBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAddBtn")));
			((UestipsBase)(this)).u_EventAddBtnHandle = (UIEventHandleP0)(((UIEventP0)(((UestipsBase)(this)).u_EventAddBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAddBtnAction))));
			((UestipsBase)(this)).u_EventMinusBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventMinusBtn")));
			((UestipsBase)(this)).u_EventMinusBtnHandle = (UIEventHandleP0)(((UIEventP0)(((UestipsBase)(this)).u_EventMinusBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventMinusBtnAction))));
			((UestipsBase)(this)).u_EventMaxBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventMaxBtn")));
			((UestipsBase)(this)).u_EventMaxBtnHandle = (UIEventHandleP0)(((UIEventP0)(((UestipsBase)(this)).u_EventMaxBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventMaxBtnAction))));
			((UestipsBase)(this)).u_EventBtn_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Close")));
			((UestipsBase)(this)).u_EventBtn_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((UestipsBase)(this)).u_EventBtn_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_CloseAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((UestipsBase)(this)).u_EventBtn_Cancel)).Remove((UIEventHandleP0)(((UestipsBase)(this)).u_EventBtn_CancelHandle));
			((UIEventP0)(((UestipsBase)(this)).u_EventAddBtn)).Remove((UIEventHandleP0)(((UestipsBase)(this)).u_EventAddBtnHandle));
			((UIEventP0)(((UestipsBase)(this)).u_EventMinusBtn)).Remove((UIEventHandleP0)(((UestipsBase)(this)).u_EventMinusBtnHandle));
			((UIEventP0)(((UestipsBase)(this)).u_EventMaxBtn)).Remove((UIEventHandleP0)(((UestipsBase)(this)).u_EventMaxBtnHandle));
			((UIEventP0)(((UestipsBase)(this)).u_EventBtn_Close)).Remove((UIEventHandleP0)(((UestipsBase)(this)).u_EventBtn_CloseHandle));
		}

		protected virtual void OnEventBtn_CancelAction()
		{
		}

		protected virtual void OnEventAddBtnAction()
		{
		}

		protected virtual void OnEventMinusBtnAction()
		{
		}

		protected virtual void OnEventMaxBtnAction()
		{
		}

		protected virtual void OnEventBtn_CloseAction()
		{
		}
	}
}
