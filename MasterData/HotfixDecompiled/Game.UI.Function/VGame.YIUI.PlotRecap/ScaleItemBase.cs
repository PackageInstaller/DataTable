namespace VGame.YIUI.PlotRecap
{
	public abstract class ScaleItemBase : BaseComponent
	{
		public enum ELeftButoon
		{
			normal,
			click,
			disabled
		}

		public enum EAddBtn
		{
			normal,
			cllcik,
			disabled
		}

		public const string PkgName = "PlotRecap";

		public const string ResName = "ScaleItem";

		public const string ResLoadPath = "VGameUI/PlotRecap/Prefabs/DependentRes/ScaleItem.prefab";

		public UIStateBinder u_ComLeftButton { get; private set; }

		public UIStateBinder u_ComRightButton { get; private set; }

		public TextMeshProUGUI u_ComScalePercent { get; private set; }

		public UIEventP0 u_EventOnclickMinus { get; private set; }

		protected UIEventHandleP0 u_EventOnclickMinusHandle { get; private set; }

		public UIEventP0 u_EventOnclickPlus { get; private set; }

		protected UIEventHandleP0 u_EventOnclickPlusHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((ScaleItemBase)(this)).u_ComLeftButton = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLeftButton")));
			((ScaleItemBase)(this)).u_ComRightButton = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRightButton")));
			((ScaleItemBase)(this)).u_ComScalePercent = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComScalePercent")));
			((ScaleItemBase)(this)).u_EventOnclickMinus = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnclickMinus")));
			((ScaleItemBase)(this)).u_EventOnclickMinusHandle = (UIEventHandleP0)(((UIEventP0)(((ScaleItemBase)(this)).u_EventOnclickMinus)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnclickMinusAction))));
			((ScaleItemBase)(this)).u_EventOnclickPlus = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnclickPlus")));
			((ScaleItemBase)(this)).u_EventOnclickPlusHandle = (UIEventHandleP0)(((UIEventP0)(((ScaleItemBase)(this)).u_EventOnclickPlus)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnclickPlusAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((ScaleItemBase)(this)).u_EventOnclickMinus)).Remove((UIEventHandleP0)(((ScaleItemBase)(this)).u_EventOnclickMinusHandle));
			((UIEventP0)(((ScaleItemBase)(this)).u_EventOnclickPlus)).Remove((UIEventHandleP0)(((ScaleItemBase)(this)).u_EventOnclickPlusHandle));
		}

		protected virtual void OnEventOnclickMinusAction()
		{
		}

		protected virtual void OnEventOnclickPlusAction()
		{
		}

		public virtual void ApplyStateLeftButoon(ELeftButoon stateEnum)
		{
			((UIStateBinder)(((ScaleItemBase)(this)).u_ComLeftButton)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAddBtn(EAddBtn stateEnum)
		{
			((UIStateBinder)(((ScaleItemBase)(this)).u_ComRightButton)).ApplyState(((int)stateEnum));
		}
	}
}
