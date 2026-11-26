using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Jump;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellGuideDetail : UIModule
{
	protected const string IMG_ICON = "imgIcon";

	protected const string TXT_NAME = "txtName";

	protected const string TXT_DESC = "txtDesc";

	protected const string BTN_TEACH = "btnTeach";

	protected const string BTN_GUIDE = "btnGuide";

	protected const string BTN_GO_TO = "btnGoTo";

	protected const string TEACH_STATE = "teachState";

	protected const string GUIDE_STATE = "guideState";

	protected const string GO_TO_STATE = "goToState";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_btnTeach;

	protected LButtonBinderWrap<UnityAction> m_btnGuide;

	protected LButtonBinderWrap<UnityAction> m_btnGoTo;

	protected GameObjectBinderWrapBool m_teachState;

	protected GameObjectBinderWrapBool m_guideState;

	protected GameObjectBinderWrapBool m_goToState;

	private CellGuideDetailParam m_param;

	private LuaTable m_GuideStore = LuaShitManager.GetTable("L_GuideStore");

	private LButton m_btnGamepad;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_btnTeach = new LButtonBinderWrap<UnityAction>("btnTeach", bind);
		m_btnGuide = new LButtonBinderWrap<UnityAction>("btnGuide", bind);
		m_btnGoTo = new LButtonBinderWrap<UnityAction>("btnGoTo", bind);
		m_teachState = new GameObjectBinderWrapBool("teachState", bind);
		m_guideState = new GameObjectBinderWrapBool("guideState", bind);
		m_goToState = new GameObjectBinderWrapBool("goToState", bind);
	}

	public override void Created()
	{
		m_btnGamepad = gameObject.GetComponent<LButton>();
		m_btnGamepad.onSelected.AddListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.AddListener(OnDeselectGamepad);
		m_btnGamepad.onClick.AddListener(OnClick_GoTo);
	}

	public override void Destroy()
	{
		m_btnGamepad.onSelected.RemoveListener(OnSelectGamepad);
		m_btnGamepad.onDeselected.RemoveListener(OnDeselectGamepad);
		m_btnGamepad.onClick.RemoveListener(OnClick_GoTo);
		base.Destroy();
	}

	public override void OnOpen()
	{
		m_btnTeach.Add = OnClick_Teach;
		m_btnGuide.Add = OnClick_Guide;
		m_btnGoTo.Add = OnClick_GoTo;
		base.OnOpen();
	}

	public override void OnClose()
	{
		m_btnTeach.Remove = OnClick_Teach;
		m_btnGuide.Remove = OnClick_Guide;
		m_btnGoTo.Remove = OnClick_GoTo;
		base.OnClose();
	}

	public void OnRefresh(CellGuideDetailParam param, int index)
	{
		m_param = param;
		m_param.index = index;
		m_goToState.Value = param.subCategory.jumpid > 0;
		m_teachState.Value = param.subCategory.tutorialid > 0 && m_GuideStore.DoFunc<int, bool>("isGuidePicUnlocked", param.subCategory.tutorialid);
		m_guideState.Value = false;
		m_txtName.Value = param.subCategory.name.value;
		m_txtDesc.Value = param.subCategory.desc.value;
		if (param.subCategory.image.Length != 0)
		{
			m_imgIcon.Value = param.subCategory.image[0];
		}
	}

	private void OnSelectGamepad()
	{
		inputActionBinding.enabled = true;
		ShowGamepadTips();
	}

	private void OnDeselectGamepad()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			HideGamepadTips();
			inputActionBinding.enabled = false;
		}
	}

	private void ShowGamepadTips()
	{
		List<UIInputActionBinding.BindAreaConfig> list = inputActionBinding?.m_BindingAreaConfigs;
		if (list != null && list.Count > 0)
		{
			list.get_Item(0).InitIconBindConfigs();
		}
	}

	private void HideGamepadTips()
	{
		List<UIInputActionBinding.BindAreaConfig> list = inputActionBinding?.m_BindingAreaConfigs;
		if (list != null && list.Count > 0)
		{
			list.get_Item(0).ClearIconBindConfigs();
		}
	}

	private void OnClick_Teach()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("guide_picId", m_param.subCategory.tutorialid);
		UIManager.Open("pageTutorial", luaOptions);
	}

	private void OnClick_Guide()
	{
	}

	private void OnClick_GoTo()
	{
		if (pageCommonCutIn.IsCutin())
		{
			return;
		}
		int jumpId = m_param.subCategory.jumpid;
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		int? cutoutTypeOverride = null;
		if (data.id != 0 && data.type == 1 && !string.IsNullOrEmpty(data.page))
		{
			PageConfig pageConfig = UIManager.GetPageConfig(data.page);
			if (pageConfig.isValid && data.page == "pageStarJourney" && data.main == 0)
			{
				Page sourcePage = UIManager.GetPage("PageBeginnerGuide");
				PageStarJourney page = UIManager.GetPage<PageStarJourney>(data.page);
				if (page != null)
				{
					if (UIManager.GetGroup(EUIGroup.Stack).FindPage((Page page2) => page2.options is LuaUIOptions luaUIOptions && luaUIOptions.Get<bool>("failure_jump")) != null)
					{
						AzurWorld.FlymsgManager.ShowNormalMsgByKey("common_jump_failure_tips");
						return;
					}
					if (!AzurWorld.JumpMgr.CheckCanJump(jumpId) || !page.Check(null))
					{
						return;
					}
					UIManager.CloseAllAbovePage(data.page);
				}
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set<string, Action>("onBeginnerGuideJumpOpened", () =>
				{
					if (sourcePage != null && UIManager.GetPage("PageBeginnerGuide") == sourcePage)
					{
						UIManager.Close<PageBeginnerGuide>(null, null, 0);
					}
				});
				if (!AzurWorld.JumpMgr.JumpToCs(jumpId, new JumpParamLuaShit(luaTable)))
				{
					luaTable.Dispose();
				}
				return;
			}
			if (pageConfig.isValid && data.main == 0 && (data.page == "PageHomeShop" || data.page == "pageHomeRanchNew" || data.page == PageHomeScienceEnter.Name || data.page == "pagePet"))
			{
				UIManager.GetPage<PageBeginnerGuide>("PageBeginnerGuide")?.JumpWithHandoff(jumpId, data.page);
				return;
			}
			TDUiView uiView;
			if (pageConfig.isValid && pageConfig.blackMaskClosedCallBack)
			{
				cutoutTypeOverride = 0;
			}
			else if (pageConfig.isValid && pageConfig.cutinType > 0 && data.main == 0 && data.page != PageHomeScienceEnter.Name && !TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(data.page, out uiView))
			{
				Page sourcePage2 = UIManager.GetPage("PageBeginnerGuide");
				UIManager.OpenCutin(pageConfig.cutinType, () =>
				{
					try
					{
						if (sourcePage2 != null && sourcePage2.isShowed && UIManager.GetPage("PageBeginnerGuide") == sourcePage2 && AzurWorld.JumpMgr.JumpToCs(jumpId))
						{
							UIManager.Close<PageBeginnerGuide>(null, null, 0);
						}
					}
					finally
					{
						UIManager.CloseCutin();
					}
				});
				return;
			}
		}
		if (AzurWorld.JumpMgr.JumpToCs(jumpId))
		{
			UIManager.Close<PageBeginnerGuide>(null, null, cutoutTypeOverride);
		}
	}
}
