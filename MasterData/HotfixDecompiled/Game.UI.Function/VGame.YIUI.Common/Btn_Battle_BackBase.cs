namespace VGame.YIUI.Common
{
	public abstract class Btn_Battle_BackBase : BaseComponent
	{
		public enum Etype
		{
			White,
			Black
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Battle_Back";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_Back.prefab";

		public UIButton u_ComBtn_Battle_BackUIButton { get; private set; }

		public UIStateBinder u_ComBtn_Battle_BackUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Battle_BackBase)(this)).u_ComBtn_Battle_BackUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_Battle_BackUIButton")));
			((Btn_Battle_BackBase)(this)).u_ComBtn_Battle_BackUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_Battle_BackUIStateBinder")));
			((Btn_Battle_BackBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Btn_Battle_BackBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Btn_Battle_BackBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_Battle_BackBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_Battle_BackBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Btn_Battle_BackBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Btn_Battle_BackBase)(this)).u_ComBtn_Battle_BackUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
