namespace VGame.YIUI.IntelReport
{
	public abstract class IntelReport_LeftBottomInfoBase : BaseComponent
	{
		public const string PkgName = "IntelReport";

		public const string ResName = "IntelReport_LeftBottomInfo";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/DependentRes/IntelReport_LeftBottomInfo.prefab";

		public UIEventP0 u_EventOnDetails { get; private set; }

		protected UIEventHandleP0 u_EventOnDetailsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((IntelReport_LeftBottomInfoBase)(this)).u_EventOnDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnDetails")));
			((IntelReport_LeftBottomInfoBase)(this)).u_EventOnDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReport_LeftBottomInfoBase)(this)).u_EventOnDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnDetailsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((IntelReport_LeftBottomInfoBase)(this)).u_EventOnDetails)).Remove((UIEventHandleP0)(((IntelReport_LeftBottomInfoBase)(this)).u_EventOnDetailsHandle));
		}

		protected virtual void OnEventOnDetailsAction()
		{
		}
	}
}
