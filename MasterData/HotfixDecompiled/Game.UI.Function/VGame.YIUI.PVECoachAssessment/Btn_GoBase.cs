namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Btn_GoBase : BaseComponent
	{
		public enum Etype
		{
			State0_黄色,
			State1_白色,
			State2_灰色,
			State3_黑色
		}

		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Btn_Go";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Btn_Go.prefab";

		public TextMeshProUGUI u_ComTxt_Btn_1TextMeshProUGUI { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		public UIStateBinder u_ComBtn_GoUIStateBinder { get; private set; }

		public RectTransform u_ComTapRectTransform { get; private set; }

		public UIEventP0 u_EventClickBtnCo { get; private set; }

		protected UIEventHandleP0 u_EventClickBtnCoHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_GoBase)(this)).u_ComTxt_Btn_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Btn_1TextMeshProUGUI")));
			((Btn_GoBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
			((Btn_GoBase)(this)).u_ComBtn_GoUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_GoUIStateBinder")));
			((Btn_GoBase)(this)).u_ComTapRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTapRectTransform")));
			((Btn_GoBase)(this)).u_EventClickBtnCo = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickBtnCo")));
			((Btn_GoBase)(this)).u_EventClickBtnCoHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_GoBase)(this)).u_EventClickBtnCo)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickBtnCoAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_GoBase)(this)).u_EventClickBtnCo)).Remove((UIEventHandleP0)(((Btn_GoBase)(this)).u_EventClickBtnCoHandle));
		}

		protected virtual void OnEventClickBtnCoAction()
		{
		}

		protected virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Btn_GoBase)(this)).u_ComBtn_GoUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
