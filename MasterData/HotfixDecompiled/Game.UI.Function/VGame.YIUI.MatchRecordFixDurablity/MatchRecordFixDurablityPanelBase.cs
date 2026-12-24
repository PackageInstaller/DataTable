namespace VGame.YIUI.MatchRecordFixDurablity
{
	public abstract class MatchRecordFixDurablityPanelBase : BasePanel
	{
		public const string PkgName = "MatchRecordFixDurablity";

		public const string ResName = "MatchRecordFixDurablityPanel";

		public const string ResLoadPath = "VGameUI/MatchRecordFixDurablity/Prefabs/MatchRecordFixDurablityPanel.prefab";

		public static string Btn_Common_MidPath = "VGameUI/Common/Prefabs/Item/Btn_Common_Mid.prefab";

		public static string DropDetailItemPath = "VGameUI/MatchRecord/Prefabs/DependentRes/DropDetailItem.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public UIAnimationAdapter u_ComMatchRecordFixDurablityPanelUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_CloseUIButton { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Btn_2YIUIPrefabSlot { get; private set; }

		public CommonPopup_SmallContent u_UICommonPopup_SmallContent { get; private set; }

		public ConsumeTipsItem u_UIConsumeTipsItem { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_Common_MidPath);
			lstRes.Add(DropDetailItemPath);
		}

		protected sealed override void UIBind()
		{
			((MatchRecordFixDurablityPanelBase)(this)).u_ComMatchRecordFixDurablityPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchRecordFixDurablityPanelUIAnimationAdapter")));
			((MatchRecordFixDurablityPanelBase)(this)).u_ComBtn_CloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_CloseUIButton")));
			((MatchRecordFixDurablityPanelBase)(this)).u_ComSlot_Btn_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_1YIUIPrefabSlot")));
			((MatchRecordFixDurablityPanelBase)(this)).u_ComSlot_Btn_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Btn_2YIUIPrefabSlot")));
			((MatchRecordFixDurablityPanelBase)(this)).u_UICommonPopup_SmallContent = (CommonPopup_SmallContent)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonPopup_SmallContent>((string)("CommonPopup_SmallContent")));
			((MatchRecordFixDurablityPanelBase)(this)).u_UIConsumeTipsItem = (ConsumeTipsItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ConsumeTipsItem>((string)("ConsumeTipsItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
