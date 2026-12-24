namespace VGame.YIUI.Settings
{
	public abstract class SettingsPanelBase : BasePanel
	{
		public enum Eswitchtabstate
		{
			normal,
			select
		}

		public const string PkgName = "Settings";

		public const string ResName = "SettingsPanel";

		public const string ResLoadPath = "VGameUI/Settings/Prefabs/SettingsPanel.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Add((2018297415), (-2018297411));

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Animator u_ComSettingTabItem_PIictureAnimator { get; private set; }

		public UIStateBinder u_ComSettingTabItem_PIictureUIStateBinder { get; private set; }

		public Animator u_ComSettingTabItem_SoundAnimator { get; private set; }

		public UIStateBinder u_ComSettingTabItem_SoundUIStateBinder { get; private set; }

		public Animator u_ComSettingTabItem_PlayingAnimator { get; private set; }

		public UIStateBinder u_ComSettingTabItem_PlayingUIStateBinder { get; private set; }

		public Animator u_ComSettingTabItem_OtherAnimator { get; private set; }

		public UIStateBinder u_ComSettingTabItem_OtherUIStateBinder { get; private set; }

		public UIDataValueString u_DataPanelNameText { get; private set; }

		public UIDataValueInt u_DataTabIndex { get; private set; }

		public UIDataValueString u_DataGraphicsText { get; private set; }

		public UIDataValueString u_DataSoundText { get; private set; }

		public UIDataValueString u_DataGameplayText { get; private set; }

		public UIDataValueString u_DataOtherText { get; private set; }

		public UIDataValueInt u_DataChangeplatformtype { get; private set; }

		public Item_WarningTips u_UIWarningTips { get; private set; }

		public Panel_Back u_UIPanel_BtnGroup { get; private set; }

		public UIEventP0 u_EventClickBackBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickBackBtnHandle { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((SettingsPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_PIictureAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSettingTabItem_PIictureAnimator")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_PIictureUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSettingTabItem_PIictureUIStateBinder")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_SoundAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSettingTabItem_SoundAnimator")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_SoundUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSettingTabItem_SoundUIStateBinder")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_PlayingAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSettingTabItem_PlayingAnimator")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_PlayingUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSettingTabItem_PlayingUIStateBinder")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_OtherAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComSettingTabItem_OtherAnimator")));
			((SettingsPanelBase)(this)).u_ComSettingTabItem_OtherUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSettingTabItem_OtherUIStateBinder")));
			((SettingsPanelBase)(this)).u_DataPanelNameText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataPanelNameText")));
			((SettingsPanelBase)(this)).u_DataTabIndex = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataTabIndex")));
			((SettingsPanelBase)(this)).u_DataGraphicsText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataGraphicsText")));
			((SettingsPanelBase)(this)).u_DataSoundText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataSoundText")));
			((SettingsPanelBase)(this)).u_DataGameplayText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataGameplayText")));
			((SettingsPanelBase)(this)).u_DataOtherText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataOtherText")));
			((SettingsPanelBase)(this)).u_DataChangeplatformtype = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataChangeplatformtype")));
			((SettingsPanelBase)(this)).u_EventClickBackBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickBackBtn")));
			((SettingsPanelBase)(this)).u_EventClickBackBtnHandle = (UIEventHandleP0)(((UIEventP0)(((SettingsPanelBase)(this)).u_EventClickBackBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickBackBtnAction))));
			((SettingsPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((SettingsPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((SettingsPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((SettingsPanelBase)(this)).u_UIWarningTips = (Item_WarningTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_WarningTips>((string)("WarningTips")));
			((SettingsPanelBase)(this)).u_UIPanel_BtnGroup = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_BtnGroup")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((SettingsPanelBase)(this)).u_EventClickBackBtn)).Remove((UIEventHandleP0)(((SettingsPanelBase)(this)).u_EventClickBackBtnHandle));
			((UIEventP0)(((SettingsPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((SettingsPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventClickBackBtnAction()
		{
		}

		protected virtual void OnEventCloseAction()
		{
		}

		public virtual void ApplyStateswitchtabstate(Eswitchtabstate stateEnum)
		{
			((UIStateBinder)(((SettingsPanelBase)(this)).u_ComSettingTabItem_OtherUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
