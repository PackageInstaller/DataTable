namespace VGame.YIUI.CommonSkip
{
	public abstract class DialogueItemBase : BaseComponent
	{
		public enum Emikediffferentcolors
		{
			yellow,
			white
		}

		public const string PkgName = "CommonSkip";

		public const string ResName = "DialogueItem";

		public const string ResLoadPath = "VGameUI/CommonSkip/Prefabs/Items/DialogueItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComMikediffferentcolors { get; private set; }

		public TextMeshProUGUI u_ComTxt_nameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_loudRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventOnVoiceBtnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnVoiceBtnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((DialogueItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((DialogueItemBase)(this)).u_ComMikediffferentcolors = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMikediffferentcolors")));
			((DialogueItemBase)(this)).u_ComTxt_nameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_nameTextMeshProUGUI")));
			((DialogueItemBase)(this)).u_ComBtn_loudRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_loudRectTransform")));
			((DialogueItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((DialogueItemBase)(this)).u_EventOnVoiceBtnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnVoiceBtnClick")));
			((DialogueItemBase)(this)).u_EventOnVoiceBtnClickHandle = (UIEventHandleP0)(((UIEventP0)(((DialogueItemBase)(this)).u_EventOnVoiceBtnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnVoiceBtnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((DialogueItemBase)(this)).u_EventOnVoiceBtnClick)).Remove((UIEventHandleP0)(((DialogueItemBase)(this)).u_EventOnVoiceBtnClickHandle));
		}

		protected virtual void OnEventOnVoiceBtnClickAction()
		{
		}

		public virtual void ApplyStatemikediffferentcolors(Emikediffferentcolors stateEnum)
		{
			((UIStateBinder)(((DialogueItemBase)(this)).u_ComMikediffferentcolors)).ApplyState(((int)stateEnum));
		}
	}
}
