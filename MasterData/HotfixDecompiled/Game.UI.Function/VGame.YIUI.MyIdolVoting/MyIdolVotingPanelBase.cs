namespace VGame.YIUI.MyIdolVoting
{
	public abstract class MyIdolVotingPanelBase : BasePanel
	{
		public const string PkgName = "MyIdolVoting";

		public const string ResName = "MyIdolVotingPanel";

		public const string ResLoadPath = "VGameUI/MyIdolVoting/Prefabs/MyIdolVotingPanel.prefab";

		public static string Item_CountdownTimePath = "VGameUI/Common/Prefabs/Item_CountdownTime.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComVotingTitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComSelectVotingConttentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderSlider { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LevelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExperienceTextMeshProUGUI { get; private set; }

		public SnapLoopVerticalScrollRect u_ComSloganListSnapLoopVerticalScrollRect { get; private set; }

		public Item_Currency u_UIItem_Currency { get; private set; }

		public MyIdolVotingItem u_UIMyIdolVotingItem { get; private set; }

		public MyIdolVotingItem u_UIMyIdolVotingItem_1 { get; private set; }

		public MyIdolVotingItem u_UIMyIdolVotingItem_2 { get; private set; }

		public List<MyIdolVotingItem> MyIdolVotingItemList { get; private set; }

		public UIEventP0 u_EventClickClose { get; private set; }

		protected UIEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_CountdownTimePath);
		}

		protected sealed override void UIBind()
		{
			((MyIdolVotingPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolVotingPanelBase)(this)).u_ComVotingTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComVotingTitleTextMeshProUGUI")));
			((MyIdolVotingPanelBase)(this)).u_ComSelectVotingConttentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectVotingConttentRectTransform")));
			((MyIdolVotingPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((MyIdolVotingPanelBase)(this)).u_ComSliderSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderSlider")));
			((MyIdolVotingPanelBase)(this)).u_ComTxt_TipsTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTitleTextMeshProUGUI")));
			((MyIdolVotingPanelBase)(this)).u_ComTxt_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LevelTextMeshProUGUI")));
			((MyIdolVotingPanelBase)(this)).u_ComTxt_ExperienceTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExperienceTextMeshProUGUI")));
			((MyIdolVotingPanelBase)(this)).u_ComSloganListSnapLoopVerticalScrollRect = (SnapLoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<SnapLoopVerticalScrollRect>((string)("u_ComSloganListSnapLoopVerticalScrollRect")));
			((MyIdolVotingPanelBase)(this)).u_EventClickClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickClose")));
			((MyIdolVotingPanelBase)(this)).u_EventClickCloseHandle = (UIEventHandleP0)(((UIEventP0)(((MyIdolVotingPanelBase)(this)).u_EventClickClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCloseAction))));
			((MyIdolVotingPanelBase)(this)).u_UIItem_Currency = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("Item_Currency")));
			((MyIdolVotingPanelBase)(this)).u_UIMyIdolVotingItem = (MyIdolVotingItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolVotingItem>((string)("MyIdolVotingItem")));
			((MyIdolVotingPanelBase)(this)).u_UIMyIdolVotingItem_1 = (MyIdolVotingItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolVotingItem>((string)("MyIdolVotingItem_1")));
			((MyIdolVotingPanelBase)(this)).u_UIMyIdolVotingItem_2 = (MyIdolVotingItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<MyIdolVotingItem>((string)("MyIdolVotingItem_2")));
			((MyIdolVotingPanelBase)(this)).MyIdolVotingItemList = (List<MyIdolVotingItem>)(new List<MyIdolVotingItem>(3)
			{
				((MyIdolVotingPanelBase)(this)).u_UIMyIdolVotingItem,
				((MyIdolVotingPanelBase)(this)).u_UIMyIdolVotingItem_1,
				((MyIdolVotingPanelBase)(this)).u_UIMyIdolVotingItem_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MyIdolVotingPanelBase)(this)).u_EventClickClose)).Remove((UIEventHandleP0)(((MyIdolVotingPanelBase)(this)).u_EventClickCloseHandle));
		}

		protected virtual void OnEventClickCloseAction()
		{
		}
	}
}
