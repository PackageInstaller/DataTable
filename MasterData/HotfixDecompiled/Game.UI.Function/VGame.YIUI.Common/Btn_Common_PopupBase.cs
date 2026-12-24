namespace VGame.YIUI.Common
{
	public abstract class Btn_Common_PopupBase : BaseComponent
	{
		public enum EColor
		{
			State0_Nomal,
			State1_NotEnough
		}

		public enum EPT
		{
			State0_PT,
			State1_NoPT
		}

		public enum EType
		{
			State0_Yellow,
			State1_White,
			State2_Gray,
			State3_Black
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Common_Popup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Popup.prefab";

		public TextMeshProUGUI u_ComTxt_MainTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComPT { get; private set; }

		public TextMeshProUGUI u_ComTxt_PTTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComType { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public RectTransform u_ComText_TimeRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Common_PopupBase)(this)).u_ComTxt_MainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MainTextMeshProUGUI")));
			((Btn_Common_PopupBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Btn_Common_PopupBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Btn_Common_PopupBase)(this)).u_ComPT = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPT")));
			((Btn_Common_PopupBase)(this)).u_ComTxt_PTTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PTTextMeshProUGUI")));
			((Btn_Common_PopupBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((Btn_Common_PopupBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((Btn_Common_PopupBase)(this)).u_ComText_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComText_TimeRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Btn_Common_PopupBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStatePT(EPT stateEnum)
		{
			((UIStateBinder)(((Btn_Common_PopupBase)(this)).u_ComPT)).ApplyState(((int)stateEnum));
		}

		protected virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((Btn_Common_PopupBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
