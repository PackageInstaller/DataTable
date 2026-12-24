namespace VGame.YIUI.Achievement
{
	public abstract class OverViewViewBase : BaseView
	{
		public enum ESliderType
		{
			TopWhiteType,
			TopYellowType,
			BottomYellowType
		}

		public const string PkgName = "Achievement";

		public const string ResName = "OverViewView";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/OverViewView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)(1);

		public override EUICategory Category => (EUICategory)(0);

		public UIAnimationAdapter u_ComOverViewViewUIAnimationAdapter { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderItemSlider { get; private set; }

		public UIStateBinder u_ComSliderType { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderItem2Slider { get; private set; }

		public UIStateBinder u_ComProgressbarcolorswitching { get; private set; }

		public YIUIPrefabSlot u_ComImageYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComNode_LayoutRectTransform { get; private set; }

		public RectTransform u_ComBtn_MidRectTransform { get; private set; }

		public UIDataValueInt u_DataNeedNum { get; private set; }

		public UIDataValueInt u_DataCurrentNum { get; private set; }

		public UIDataValueBool u_DataShowRewardBtn { get; private set; }

		public UIDataValueInt u_DataRewardNeed { get; private set; }

		public UIDataValueInt u_DataRewardCurrent { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public Item_GoodsNew u_UIItem_GoodsNew { get; private set; }

		public UIEventP0 u_EventOnReward { get; private set; }

		protected UIEventHandleP0 u_EventOnRewardHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((OverViewViewBase)(this)).u_ComOverViewViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComOverViewViewUIAnimationAdapter")));
			((OverViewViewBase)(this)).u_ComSliderItemSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderItemSlider")));
			((OverViewViewBase)(this)).u_ComSliderType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSliderType")));
			((OverViewViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((OverViewViewBase)(this)).u_ComSliderItem2Slider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderItem2Slider")));
			((OverViewViewBase)(this)).u_ComProgressbarcolorswitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComProgressbarcolorswitching")));
			((OverViewViewBase)(this)).u_ComImageYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComImageYIUIPrefabSlot")));
			((OverViewViewBase)(this)).u_ComNode_LayoutRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_LayoutRectTransform")));
			((OverViewViewBase)(this)).u_ComBtn_MidRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_MidRectTransform")));
			((OverViewViewBase)(this)).u_DataNeedNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataNeedNum")));
			((OverViewViewBase)(this)).u_DataCurrentNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataCurrentNum")));
			((OverViewViewBase)(this)).u_DataShowRewardBtn = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataShowRewardBtn")));
			((OverViewViewBase)(this)).u_DataRewardNeed = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataRewardNeed")));
			((OverViewViewBase)(this)).u_DataRewardCurrent = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataRewardCurrent")));
			((OverViewViewBase)(this)).u_EventOnReward = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnReward")));
			((OverViewViewBase)(this)).u_EventOnRewardHandle = (UIEventHandleP0)(((UIEventP0)(((OverViewViewBase)(this)).u_EventOnReward)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnRewardAction))));
			((OverViewViewBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((OverViewViewBase)(this)).u_UIItem_GoodsNew = (Item_GoodsNew)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_GoodsNew>((string)("Item_GoodsNew")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((OverViewViewBase)(this)).u_EventOnReward)).Remove((UIEventHandleP0)(((OverViewViewBase)(this)).u_EventOnRewardHandle));
		}

		protected virtual void OnEventOnRewardAction()
		{
		}

		public virtual void ApplyStateSliderType(ESliderType stateEnum)
		{
			((UIStateBinder)(((OverViewViewBase)(this)).u_ComProgressbarcolorswitching)).ApplyState(((int)stateEnum));
		}
	}
}
