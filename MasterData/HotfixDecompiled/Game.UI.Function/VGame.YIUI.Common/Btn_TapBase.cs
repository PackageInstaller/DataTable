namespace VGame.YIUI.Common
{
	public abstract class Btn_TapBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Btn_Tap";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Btn_Tap.prefab";

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public RectTransform u_ComSlectedRectTransform { get; private set; }

		public Animator u_ComBtn_DataAnimator { get; private set; }

		public VGameRedDotBind u_ComItem_RedPointVGameRedDotBind { get; private set; }

		public UIDataValueString u_DataName { get; private set; }

		public UIEventP0 u_EventPress { get; private set; }

		protected UIEventHandleP0 u_EventPressHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_TapBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((Btn_TapBase)(this)).u_ComSlectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlectedRectTransform")));
			((Btn_TapBase)(this)).u_ComBtn_DataAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBtn_DataAnimator")));
			((Btn_TapBase)(this)).u_ComItem_RedPointVGameRedDotBind = (VGameRedDotBind)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBind>((string)("u_ComItem_RedPointVGameRedDotBind")));
			((Btn_TapBase)(this)).u_DataName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataName")));
			((Btn_TapBase)(this)).u_EventPress = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventPress")));
			((Btn_TapBase)(this)).u_EventPressHandle = (UIEventHandleP0)(((UIEventP0)(((Btn_TapBase)(this)).u_EventPress)).Add((UIEventDelegate)(new UIEventDelegate(OnEventPressAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Btn_TapBase)(this)).u_EventPress)).Remove((UIEventHandleP0)(((Btn_TapBase)(this)).u_EventPressHandle));
		}

		protected virtual void OnEventPressAction()
		{
		}
	}
}
