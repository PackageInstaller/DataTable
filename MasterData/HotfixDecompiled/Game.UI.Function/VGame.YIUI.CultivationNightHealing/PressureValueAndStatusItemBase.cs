namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class PressureValueAndStatusItemBase : BaseComponent
	{
		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "PressureValueAndStatusItem";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/PressureValueAndStatusItem.prefab";

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComStatesLoopVerticalScrollRect { get; private set; }

		public RectTransform u_ComStatusScrollRectTransform { get; private set; }

		public RectTransform u_ComArrowBtnsRectTransform { get; private set; }

		public RectTransform u_ComLayoutParentRectTransform { get; private set; }

		public Animator u_ComPressureValueAndStatusItemAnimator { get; private set; }

		public UIButton u_ComOpenUIButton { get; private set; }

		public UIButton u_ComCloseUIButton { get; private set; }

		public CommonStatusTips u_UICommonStatusTips { get; private set; }

		public PressureValueItem u_UIPressureValueItem { get; private set; }

		public UIEventP0 u_EventOpenList { get; private set; }

		protected UIEventHandleP0 u_EventOpenListHandle { get; private set; }

		public UIEventP0 u_EventCloseList { get; private set; }

		protected UIEventHandleP0 u_EventCloseListHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((PressureValueAndStatusItemBase)(this)).u_ComStatesLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComStatesLoopVerticalScrollRect")));
			((PressureValueAndStatusItemBase)(this)).u_ComStatusScrollRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComStatusScrollRectTransform")));
			((PressureValueAndStatusItemBase)(this)).u_ComArrowBtnsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowBtnsRectTransform")));
			((PressureValueAndStatusItemBase)(this)).u_ComLayoutParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLayoutParentRectTransform")));
			((PressureValueAndStatusItemBase)(this)).u_ComPressureValueAndStatusItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPressureValueAndStatusItemAnimator")));
			((PressureValueAndStatusItemBase)(this)).u_ComOpenUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComOpenUIButton")));
			((PressureValueAndStatusItemBase)(this)).u_ComCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCloseUIButton")));
			((PressureValueAndStatusItemBase)(this)).u_EventOpenList = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenList")));
			((PressureValueAndStatusItemBase)(this)).u_EventOpenListHandle = (UIEventHandleP0)(((UIEventP0)(((PressureValueAndStatusItemBase)(this)).u_EventOpenList)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenListAction))));
			((PressureValueAndStatusItemBase)(this)).u_EventCloseList = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventCloseList")));
			((PressureValueAndStatusItemBase)(this)).u_EventCloseListHandle = (UIEventHandleP0)(((UIEventP0)(((PressureValueAndStatusItemBase)(this)).u_EventCloseList)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseListAction))));
			((PressureValueAndStatusItemBase)(this)).u_UICommonStatusTips = (CommonStatusTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonStatusTips>((string)("CommonStatusTips")));
			((PressureValueAndStatusItemBase)(this)).u_UIPressureValueItem = (PressureValueItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PressureValueItem>((string)("PressureValueItem")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((PressureValueAndStatusItemBase)(this)).u_EventOpenList)).Remove((UIEventHandleP0)(((PressureValueAndStatusItemBase)(this)).u_EventOpenListHandle));
			((UIEventP0)(((PressureValueAndStatusItemBase)(this)).u_EventCloseList)).Remove((UIEventHandleP0)(((PressureValueAndStatusItemBase)(this)).u_EventCloseListHandle));
		}

		protected virtual void OnEventOpenListAction()
		{
		}

		protected virtual void OnEventCloseListAction()
		{
		}
	}
}
