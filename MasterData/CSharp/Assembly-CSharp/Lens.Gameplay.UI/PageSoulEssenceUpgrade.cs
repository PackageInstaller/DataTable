using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageSoulEssenceUpgrade")]
public class PageSoulEssenceUpgrade : Page, IBlockJump, ITopBarRefreshable, IEscSystem, IUISystem
{
	protected const string DYNAMIC_RIGHT_INFO = "dynamic_rightInfo";

	protected const string DETAIL_TOGGLE_IS_ON = "detailToggleIsOn";

	protected const string STAR_TOGGLE_IS_ON = "starToggleIsOn";

	protected const string ON_CLICK_DETAIL = "onClick_detail";

	protected const string ON_CLICK_STAR = "onClick_Star";

	protected const string MODULE_SOUL_ESSENCE_CARD = "moduleSoulEssenceCard";

	protected const string LEVEL_TOOGLE_IS_ON = "levelToogleIsOn";

	protected const string ON_CLICK_LEVEL = "onClick_level";

	protected const string TXT_INFO_SEL = "txt_info_sel";

	protected const string TXT_INFO_UNSEL = "txt_info_unsel";

	protected const string TXT_LV_SEL = "txt_lv_sel";

	protected const string TXT_LV_UNSEL = "txt_lv_unsel";

	protected const string TXT_STAR_SEL = "txt_star_sel";

	protected const string TXT_STAR_UNSEL = "txt_star_unsel";

	protected const string IMG_BG = "img_bg";

	protected const string ACTIVE_BLOCK = "active_block";

	protected LDynamicModuleBinderWrap<string> m_dynamicRightInfo;

	protected LToggleBinderWrapBool m_detailToggleIsOn;

	protected LToggleBinderWrapBool m_starToggleIsOn;

	protected LToggleBinderWrap<UnityAction<bool>> m_onClickDetail;

	protected LToggleBinderWrap<UnityAction<bool>> m_onClickStar;

	protected UIBindingBinderWrap<ModuleSoulEssenceCard> m_moduleSoulEssenceCard;

	protected LToggleBinderWrapBool m_levelToogleIsOn;

	protected LToggleBinderWrap<UnityAction<bool>> m_onClickLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtInfoSel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtInfoUnsel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLvSel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLvUnsel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStarSel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStarUnsel;

	protected LImageBinderWrap<string> m_imgBg;

	protected GameObjectBinderWrapBool m_activeBlock;

	protected const string STAR_REDDOT_NORMAL = "starReddotNormal";

	protected const string DETAIL_REDDOT_NORMAL = "detailReddotNormal";

	protected const string DETAIL_TOGGLE_ANIM = "detailToggleAnim";

	protected const string LEVEL_TOGGLE_ANIM = "levelToggleAnim";

	protected const string STAR_TOGGLE_ANIM = "starToggleAnim";

	protected RectTransform m_starReddotNormal;

	protected RectTransform m_detailReddotNormal;

	protected Animation m_detailToggleAnim;

	protected Animation m_levelToggleAnim;

	protected Animation m_starToggleAnim;

	private const string ModuleKeyInfo = "ModuleSoulEssenceInfo";

	private const string ModuleKeyLevelUp = "ModuleSoulEssenceLevelUp";

	private const string ModuleKeyStarUp = "ModuleSoulEssenceStarUp";

	private const string StarUpSuccessPopTimerKey = "SoulEssenceStarUpSuccessPop";

	private const float StarUpSuccessPopDelay = 1.6f;

	private int m_soulEssenceConfigId;

	private int m_soulEssenceGuid;

	private string m_jumpMode = string.Empty;

	private LDynamicModule m_rightFuncToggleModule;

	private string m_currentModuleKey = "ModuleSoulEssenceInfo";

	private bool m_isWaitingLevelUpResult;

	private TimerComponent m_timer;

	private string m_starUpRedDotKey;

	private string m_detailStoryRedDotKey;

	private pageSoulEssenceUpgradeOptions Option => options as pageSoulEssenceUpgradeOptions;

	public bool IsBlockJump
	{
		get
		{
			if (!Option.isBlockJump)
			{
				return m_isWaitingLevelUpResult;
			}
			return true;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_starReddotNormal = bind.GetComponent<RectTransform>("starReddotNormal");
		m_detailReddotNormal = bind.GetComponent<RectTransform>("detailReddotNormal");
		m_detailToggleAnim = bind.GetComponent<Animation>("detailToggleAnim");
		m_levelToggleAnim = bind.GetComponent<Animation>("levelToggleAnim");
		m_starToggleAnim = bind.GetComponent<Animation>("starToggleAnim");
		m_dynamicRightInfo = new LDynamicModuleBinderWrap<string>("dynamic_rightInfo", bind);
		m_detailToggleIsOn = new LToggleBinderWrapBool("detailToggleIsOn", bind);
		m_starToggleIsOn = new LToggleBinderWrapBool("starToggleIsOn", bind);
		m_onClickDetail = new LToggleBinderWrap<UnityAction<bool>>("onClick_detail", bind);
		m_onClickStar = new LToggleBinderWrap<UnityAction<bool>>("onClick_Star", bind);
		m_moduleSoulEssenceCard = new UIBindingBinderWrap<ModuleSoulEssenceCard>("moduleSoulEssenceCard", bind, this);
		m_levelToogleIsOn = new LToggleBinderWrapBool("levelToogleIsOn", bind);
		m_onClickLevel = new LToggleBinderWrap<UnityAction<bool>>("onClick_level", bind);
		m_txtInfoSel = new LTextMeshProUGUIBinderWrap<string>("txt_info_sel", bind);
		m_txtInfoUnsel = new LTextMeshProUGUIBinderWrap<string>("txt_info_unsel", bind);
		m_txtLvSel = new LTextMeshProUGUIBinderWrap<string>("txt_lv_sel", bind);
		m_txtLvUnsel = new LTextMeshProUGUIBinderWrap<string>("txt_lv_unsel", bind);
		m_txtStarSel = new LTextMeshProUGUIBinderWrap<string>("txt_star_sel", bind);
		m_txtStarUnsel = new LTextMeshProUGUIBinderWrap<string>("txt_star_unsel", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_activeBlock = new GameObjectBinderWrapBool("active_block", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleSoulEssenceCard.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickDetail.Add = OnClickDetail;
		m_onClickLevel.Add = OnClickLevel;
		m_onClickStar.Add = OnClickStar;
		m_rightFuncToggleModule = bind.Get<LDynamicModule>("dynamic_rightInfo");
		m_rightFuncToggleModule.AddToggleModuleDef("ModuleSoulEssenceInfo", "UI/Pages/SoulEssence/moduleSoulEssenceBasicInfo");
		m_rightFuncToggleModule.AddToggleModuleDef("ModuleSoulEssenceLevelUp", "UI/Pages/SoulEssence/moduleSoulEssenceLevelUp");
		m_rightFuncToggleModule.AddToggleModuleDef("ModuleSoulEssenceStarUp", "UI/Pages/SoulEssence/moduleSoulEssenceStarUp");
		pageSoulEssenceUpgradeOptions option = Option;
		if (option != null)
		{
			m_soulEssenceGuid = option.soulEssenceGuid;
			m_jumpMode = option.jumpMode;
		}
		else if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			if (luaUIOptions.table.ContainsKey("soulEssenceGuid"))
			{
				m_soulEssenceGuid = luaUIOptions.Get<int>("soulEssenceGuid");
			}
			if (luaUIOptions.table.ContainsKey("jumpMode"))
			{
				m_jumpMode = luaUIOptions.Get<string>("jumpMode");
			}
		}
		m_soulEssenceConfigId = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid).soulEssenceId;
		m_currentModuleKey = ParseJumpModeToModuleKey(m_jumpMode);
		SyncToggleByModuleKey(m_currentModuleKey);
		RefreshCard();
		if (m_currentModuleKey != "ModuleSoulEssenceStarUp")
		{
			BindStarUpRedDot();
		}
		else if (m_starReddotNormal != null)
		{
			m_starReddotNormal.gameObject.SetActive(value: false);
		}
		if (m_currentModuleKey != "ModuleSoulEssenceInfo")
		{
			BindDetailStoryRedDot();
		}
		else if (m_detailReddotNormal != null)
		{
			m_detailReddotNormal.gameObject.SetActive(value: false);
		}
		OnToggleFunctionSwicth(m_currentModuleKey);
		m_txtInfoSel.Value = TDWordsTable.GetData("ui_talent_btn_detail").words.value;
		m_txtInfoUnsel.Value = TDWordsTable.GetData("ui_talent_btn_detail").words.value;
		m_txtLvSel.Value = TDWordsTable.GetData("ui_pageManagerUpgrade_02").words.value;
		m_txtLvUnsel.Value = TDWordsTable.GetData("ui_pageManagerUpgrade_02").words.value;
		m_txtStarSel.Value = TDWordsTable.GetData("ui_up_star").words.value;
		m_txtStarUnsel.Value = TDWordsTable.GetData("ui_up_star").words.value;
		m_imgBg.Value = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(m_soulEssenceConfigId).textureBg[0];
	}

	public override void OnClose()
	{
		base.OnClose();
		UnbindStarUpRedDot();
		UnbindDetailStoryRedDot();
		m_timer.RemoveTimer("SoulEssenceStarUpSuccessPop");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_activeBlock.Value = m_isWaitingLevelUpResult;
		AudioManager.Play("Play_SFX_System_UI_SoulEssence_Open");
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(dealClose);
	}

	public void OnEsc()
	{
		dealClose();
	}

	private void dealClose()
	{
		if (!m_isWaitingLevelUpResult)
		{
			UIManager.Close(name);
		}
	}

	private void OnToggleFunctionSwicth(string moduleName)
	{
		PopAreaUntilDefault();
		if (!string.IsNullOrEmpty(moduleName))
		{
			m_currentModuleKey = moduleName;
		}
		RefreshCurrentModule();
	}

	private void PopAreaUntilDefault()
	{
		UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
		if (instance.CurrentState is PageAreaState pageAreaState && string.Equals(pageAreaState.pageName, name, StringComparison.OrdinalIgnoreCase) && !string.Equals(pageAreaState.areaName, "Default", StringComparison.Ordinal))
		{
			instance.PopArea(name, pageAreaState.areaName);
		}
	}

	private void BindStarUpRedDot()
	{
		if (!(m_starReddotNormal == null) && m_soulEssenceGuid > 0)
		{
			m_starUpRedDotKey = AzurWorld.SoulEssenceMgr.GetSoulEssenceStarUpRedDotKey(m_soulEssenceGuid);
			AzurWorld.SoulEssenceMgr.EnsureSoulEssenceStarUpRedDot(m_soulEssenceGuid);
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_starUpRedDotKey, m_starReddotNormal.gameObject);
		}
	}

	private void UnbindStarUpRedDot()
	{
		if (!string.IsNullOrEmpty(m_starUpRedDotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_starUpRedDotKey);
			m_starUpRedDotKey = null;
			if (m_starReddotNormal != null)
			{
				m_starReddotNormal.gameObject.SetActive(value: false);
			}
		}
	}

	private void BindDetailStoryRedDot()
	{
		if (!(m_detailReddotNormal == null) && m_soulEssenceConfigId > 0)
		{
			m_detailStoryRedDotKey = $"SoulEssenceUpgrateDeatilStory_{m_soulEssenceConfigId}";
			AzurWorld.RedDotMgr.BindRedDotRenderer(m_detailStoryRedDotKey, m_detailReddotNormal.gameObject);
		}
	}

	private void UnbindDetailStoryRedDot()
	{
		if (!string.IsNullOrEmpty(m_detailStoryRedDotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_detailStoryRedDotKey);
			m_detailStoryRedDotKey = null;
			if (m_detailReddotNormal != null)
			{
				m_detailReddotNormal.gameObject.SetActive(value: false);
			}
		}
	}

	private void RefreshCurrentModule()
	{
		SyncToggleByModuleKey(m_currentModuleKey);
		switch (m_currentModuleKey)
		{
		case "ModuleSoulEssenceInfo":
			m_rightFuncToggleModule.SetCurrentModuleByKey(this, "ModuleSoulEssenceInfo", ELPrefabLoadType.ForceSync, (ModuleSoulEssenceInfo module) =>
			{
				if (module != null)
				{
					ModuleSoulEssenceBasicInfoOptions moduleSoulEssenceBasicInfoOptions = ClassManager.Get<ModuleSoulEssenceBasicInfoOptions>();
					moduleSoulEssenceBasicInfoOptions.soulEssenceConfigId = m_soulEssenceConfigId;
					moduleSoulEssenceBasicInfoOptions.soulEssenceGuid = m_soulEssenceGuid;
					moduleSoulEssenceBasicInfoOptions.isPreview = false;
					moduleSoulEssenceBasicInfoOptions.isMaxPreview = false;
					module.InitModule(moduleSoulEssenceBasicInfoOptions);
				}
			});
			break;
		case "ModuleSoulEssenceLevelUp":
			m_rightFuncToggleModule.SetCurrentModuleByKey(this, "ModuleSoulEssenceLevelUp", ELPrefabLoadType.ForceSync, (ModuleSoulEssenceLevelUp module) =>
			{
				module.InitModule(m_soulEssenceGuid);
			});
			break;
		case "ModuleSoulEssenceStarUp":
			m_rightFuncToggleModule.SetCurrentModuleByKey(this, "ModuleSoulEssenceStarUp", ELPrefabLoadType.ForceSync, (ModuleSoulEssenceStarUp module) =>
			{
				module?.InitModule(m_soulEssenceGuid, playInitAnimation: false);
			}, autoHideOthers: true, (ModuleSoulEssenceStarUp module) =>
			{
				module.PlayAnimation(EAnimType.Init);
			});
			break;
		}
	}

	private void SyncToggleByModuleKey(string moduleKey)
	{
		m_detailToggleIsOn.Value = moduleKey == "ModuleSoulEssenceInfo";
		m_levelToogleIsOn.Value = moduleKey == "ModuleSoulEssenceLevelUp";
		m_starToggleIsOn.Value = moduleKey == "ModuleSoulEssenceStarUp";
	}

	private void RefreshCard()
	{
		SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(m_soulEssenceGuid);
		if (soulessenceItem != null)
		{
			m_moduleSoulEssenceCard.Value.InitModule(soulessenceItem.soulEssenceId, isCanRotate: true, ModuleSoulEssenceCardType.SoulEssenceUpgrate);
		}
	}

	private static string ParseJumpModeToModuleKey(string jumpMode)
	{
		if (string.IsNullOrEmpty(jumpMode))
		{
			return "ModuleSoulEssenceInfo";
		}
		if (!(jumpMode == "moduleSoulEssenceLevelUp"))
		{
			if (jumpMode == "moduleSoulEssenceStarUp")
			{
				return "ModuleSoulEssenceStarUp";
			}
			return "ModuleSoulEssenceInfo";
		}
		return "ModuleSoulEssenceLevelUp";
	}

	private void OnClickDetail(bool isOn)
	{
		if (isOn)
		{
			UnbindDetailStoryRedDot();
			m_detailToggleAnim.Play("anim_AStrength_cell_btn_selected");
			OnToggleFunctionSwicth("ModuleSoulEssenceInfo");
		}
	}

	private void OnClickLevel(bool isOn)
	{
		if (isOn)
		{
			m_levelToggleAnim.Play("anim_AStrength_cell_btn_selected");
			OnToggleFunctionSwicth("ModuleSoulEssenceLevelUp");
		}
	}

	private void OnClickStar(bool isOn)
	{
		if (isOn)
		{
			UnbindStarUpRedDot();
			m_starToggleAnim.Play("anim_AStrength_cell_btn_selected");
			OnToggleFunctionSwicth("ModuleSoulEssenceStarUp");
		}
	}

	public void SetWaitingLevelUpResult(bool isWaiting)
	{
		m_isWaitingLevelUpResult = isWaiting;
		m_activeBlock.Value = m_isWaitingLevelUpResult;
	}

	public void ShowSoulEssenceStarUpSuccess(PageSoulEssenceStarUpSuccessPopOptions options)
	{
		SetWaitingLevelUpResult(isWaiting: true);
		options.callback = () =>
		{
			SetWaitingLevelUpResult(isWaiting: false);
		};
		m_timer.AddTimerOnce("SoulEssenceStarUpSuccessPop", (float _) =>
		{
			UIManager.Open<PageUiStarGiftPop>(options);
		}, 1.6f);
	}
}
