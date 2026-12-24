namespace VGame.YIUI.IntelReport
{
	public abstract class IntelReport_ChipInfoBase : BaseComponent
	{
		public const string PkgName = "IntelReport";

		public const string ResName = "IntelReport_ChipInfo";

		public const string ResLoadPath = "VGameUI/IntelReport/Prefabs/DependentRes/IntelReport_ChipInfo.prefab";

		public TextMeshProUGUI u_ComText_NameTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickableUIButton { get; private set; }

		public UIEventP0 u_EventOnDetails { get; private set; }

		protected UIEventHandleP0 u_EventOnDetailsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((IntelReport_ChipInfoBase)(this)).u_ComText_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_NameTextMeshProUGUI")));
			((IntelReport_ChipInfoBase)(this)).u_ComClickableUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickableUIButton")));
			((IntelReport_ChipInfoBase)(this)).u_EventOnDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnDetails")));
			((IntelReport_ChipInfoBase)(this)).u_EventOnDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((IntelReport_ChipInfoBase)(this)).u_EventOnDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnDetailsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((IntelReport_ChipInfoBase)(this)).u_EventOnDetails)).Remove((UIEventHandleP0)(((IntelReport_ChipInfoBase)(this)).u_EventOnDetailsHandle));
		}

		protected virtual void OnEventOnDetailsAction()
		{
		}
	}
}
