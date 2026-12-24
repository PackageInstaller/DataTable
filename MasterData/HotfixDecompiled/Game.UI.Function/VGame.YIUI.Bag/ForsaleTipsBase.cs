namespace VGame.YIUI.Bag
{
	public abstract class ForsaleTipsBase : BaseComponent
	{
		public const string PkgName = "Bag";

		public const string ResName = "ForsaleTips";

		public const string ResLoadPath = "VGameUI/Bag/Prefabs/ForsaleTips.prefab";

		public RectTransform u_ComBackForsaleTips { get; private set; }

		public TextMeshProUGUI u_ComForsalename { get; private set; }

		public InputField u_ComInputforsale { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public Image u_ComForsaleiocnImage { get; private set; }

		public Image u_ComImageImage { get; private set; }

		public TextMeshProUGUI u_ComYIUITextTextMeshProUGUI { get; private set; }

		public Animator u_ComForsaleTipsAnimator { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public UIButton u_ComSubtractButtonUIButton { get; private set; }

		public UIButton u_ComAddButtonUIButton { get; private set; }

		public UIButton u_ComLargestBtnUIButton { get; private set; }

		public UIEventP0 u_EventBtn_Close { get; private set; }

		protected UIEventHandleP0 u_EventBtn_CloseHandle { get; private set; }

		public UIEventP0 u_EventBtn_Cancel { get; private set; }

		protected UIEventHandleP0 u_EventBtn_CancelHandle { get; private set; }

		public UIEventP0 u_EventSubtractButton { get; private set; }

		protected UIEventHandleP0 u_EventSubtractButtonHandle { get; private set; }

		public UIEventP0 u_EventAddButton { get; private set; }

		protected UIEventHandleP0 u_EventAddButtonHandle { get; private set; }

		public UIEventP0 u_EventLargestBtn { get; private set; }

		protected UIEventHandleP0 u_EventLargestBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ForsaleTipsBase)(this)).u_ComBackForsaleTips = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBackForsaleTips")));
			((ForsaleTipsBase)(this)).u_ComForsalename = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComForsalename")));
			((ForsaleTipsBase)(this)).u_ComInputforsale = (InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<InputField>((string)("u_ComInputforsale")));
			((ForsaleTipsBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((ForsaleTipsBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((ForsaleTipsBase)(this)).u_ComForsaleiocnImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComForsaleiocnImage")));
			((ForsaleTipsBase)(this)).u_ComImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageImage")));
			((ForsaleTipsBase)(this)).u_ComYIUITextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComYIUITextTextMeshProUGUI")));
			((ForsaleTipsBase)(this)).u_ComForsaleTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComForsaleTipsAnimator")));
			((ForsaleTipsBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((ForsaleTipsBase)(this)).u_ComSubtractButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSubtractButtonUIButton")));
			((ForsaleTipsBase)(this)).u_ComAddButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComAddButtonUIButton")));
			((ForsaleTipsBase)(this)).u_ComLargestBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComLargestBtnUIButton")));
			((ForsaleTipsBase)(this)).u_EventBtn_Close = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Close")));
			((ForsaleTipsBase)(this)).u_EventBtn_CloseHandle = (UIEventHandleP0)(((UIEventP0)(((ForsaleTipsBase)(this)).u_EventBtn_Close)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_CloseAction))));
			((ForsaleTipsBase)(this)).u_EventBtn_Cancel = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtn_Cancel")));
			((ForsaleTipsBase)(this)).u_EventBtn_CancelHandle = (UIEventHandleP0)(((UIEventP0)(((ForsaleTipsBase)(this)).u_EventBtn_Cancel)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtn_CancelAction))));
			((ForsaleTipsBase)(this)).u_EventSubtractButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSubtractButton")));
			((ForsaleTipsBase)(this)).u_EventSubtractButtonHandle = (UIEventHandleP0)(((UIEventP0)(((ForsaleTipsBase)(this)).u_EventSubtractButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSubtractButtonAction))));
			((ForsaleTipsBase)(this)).u_EventAddButton = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventAddButton")));
			((ForsaleTipsBase)(this)).u_EventAddButtonHandle = (UIEventHandleP0)(((UIEventP0)(((ForsaleTipsBase)(this)).u_EventAddButton)).Add((UIEventDelegate)(new UIEventDelegate(OnEventAddButtonAction))));
			((ForsaleTipsBase)(this)).u_EventLargestBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventLargestBtn")));
			((ForsaleTipsBase)(this)).u_EventLargestBtnHandle = (UIEventHandleP0)(((UIEventP0)(((ForsaleTipsBase)(this)).u_EventLargestBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventLargestBtnAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ForsaleTipsBase)(this)).u_EventBtn_Close)).Remove((UIEventHandleP0)(((ForsaleTipsBase)(this)).u_EventBtn_CloseHandle));
			((UIEventP0)(((ForsaleTipsBase)(this)).u_EventBtn_Cancel)).Remove((UIEventHandleP0)(((ForsaleTipsBase)(this)).u_EventBtn_CancelHandle));
			((UIEventP0)(((ForsaleTipsBase)(this)).u_EventSubtractButton)).Remove((UIEventHandleP0)(((ForsaleTipsBase)(this)).u_EventSubtractButtonHandle));
			((UIEventP0)(((ForsaleTipsBase)(this)).u_EventAddButton)).Remove((UIEventHandleP0)(((ForsaleTipsBase)(this)).u_EventAddButtonHandle));
			((UIEventP0)(((ForsaleTipsBase)(this)).u_EventLargestBtn)).Remove((UIEventHandleP0)(((ForsaleTipsBase)(this)).u_EventLargestBtnHandle));
		}

		protected virtual void OnEventBtn_CloseAction()
		{
		}

		protected virtual void OnEventBtn_CancelAction()
		{
		}

		protected virtual void OnEventSubtractButtonAction()
		{
		}

		protected virtual void OnEventAddButtonAction()
		{
		}

		protected virtual void OnEventLargestBtnAction()
		{
		}
	}
}
