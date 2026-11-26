using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueChallenge")]
public class PageRogueChallenge : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string TXT_TITLE = "txt_title";

	private const string GO_DESCRTPTION = "go_descrtption";

	private const string TXT_DETAILS = "txt_details";

	private const string GO_BUFF_DETAILS = "go_buffDetails";

	private const string BTN_BUFF_DETAILS = "btn_buffDetails";

	private const string LIST_BUFF_DETAILS = "list_buffDetails";

	private const string GO_FIRST_PASS_REWARD = "go_firstPassReward";

	private const string IMG_FIRST_PASS_REWARD = "img_firstPassReward";

	private const string TXT_FIRST_PASS = "txt_firstPass";

	private const string GO_SKILL_POINT_REWARD = "go_skillPointReward";

	private const string IMG_SKILL_ICON = "img_skillIcon";

	private const string TXT_SKILL_COUNT = "txt_skillCount";

	private const string LIST_REWARD_PREVIEW = "list_rewardPreview";

	private const string GO_PROGRESS = "go_progress";

	private const string TXT_PROGRESS = "txt_progress";

	private const string GO_START_THE_CHALLENGE = "go_startTheChallenge";

	private const string BTN_START_THE_CHALLENGE = "btn_startTheChallenge";

	private const string GO_END_THE_CHALLENGE = "go_endTheChallenge";

	private const string BTN_END_THE_CHALLENGE = "btn_endTheChallenge";

	private const string GO_CONTINUE_THE_CHALLENGE = "go_continueTheChallenge";

	private const string BTN_CONTINUE_THE_CHALLENGE = "btn_continueTheChallenge";

	private const string LIST_TITLE = "listTitle";

	private const string IMG_MAP_BG = "img_mapBg";

	private const string GO_MAP_COMMON_MODE = "go_mapCommonMode";

	private const string GO_MAP_ROTATE_MODE = "go_mapRotateMode";

	private const string BTN_NEXT = "btn_next";

	private const string BTN_PREVIOUS = "btn_previous";

	private const string MODULE_ROGUE_DOUBLE_BOSS = "moduleRogueDoubleBoss";

	private const string MODULE_ROGUE_SINGLE_BOSS = "moduleRogueSingleBoss";

	private const string POS_CONTENT = "pos_content";

	private const string COLOR_FIRST_PASS = "color_firstPass";

	private const string POS_REWARD_PREVIEW = "pos_rewardPreview";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_goDescrtption;

	private LTextMeshProUGUIBinderWrap<string> m_txtDetails;

	private GameObjectBinderWrapBool m_goBuffDetails;

	private LButtonBinderWrap<UnityAction> m_btnBuffDetails;

	private LListBinderModuleWrap<CellRogueBuffDetail> m_listBuffDetails;

	private GameObjectBinderWrapBool m_goFirstPassReward;

	private LImageBinderWrap<string> m_imgFirstPassReward;

	private LTextMeshProUGUIBinderWrap<string> m_txtFirstPass;

	private GameObjectBinderWrapBool m_goSkillPointReward;

	private LImageBinderWrap<string> m_imgSkillIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCount;

	private LListBinderModuleWrap<CellRogueRewardPreview> m_listRewardPreview;

	private GameObjectBinderWrapBool m_goProgress;

	private LTextMeshProUGUIBinderWrap<string> m_txtProgress;

	private GameObjectBinderWrapBool m_goStartTheChallenge;

	private LButtonBinderWrap<UnityAction> m_btnStartTheChallenge;

	private GameObjectBinderWrapBool m_goEndTheChallenge;

	private LButtonBinderWrap<UnityAction> m_btnEndTheChallenge;

	private GameObjectBinderWrapBool m_goContinueTheChallenge;

	private LButtonBinderWrap<UnityAction> m_btnContinueTheChallenge;

	private LListBinderModuleWrap<CellRogueActivityTab> m_listTitle;

	private LImageBinderWrap<string> m_imgMapBg;

	private GameObjectBinderWrapBool m_goMapCommonMode;

	private GameObjectBinderWrapBool m_goMapRotateMode;

	private LButtonBinderWrap<UnityAction> m_btnNext;

	private LButtonBinderWrap<UnityAction> m_btnPrevious;

	private UIBindingBinderWrap<ModuleRogueDoubleBoss> m_moduleRogueDoubleBoss;

	private UIBindingBinderWrap<ModuleRogueSingleBoss> m_moduleRogueSingleBoss;

	private RectTransformBinderWrapVector2 m_posContent;

	private LTextMeshProUGUIBinderWrapColor m_colorFirstPass;

	private RectTransformBinderWrapVector2 m_posRewardPreview;

	private const string TSF_PATHS = "tsf_paths";

	private const string DARK_BTN_NEXT = "dark_btn_next";

	private const string DARK_BTN_PREVIOUS = "dark_btn_previous";

	private RectTransform m_tsfPaths;

	private UIDarkenSafeHelper m_darkBtnNext;

	private UIDarkenSafeHelper m_darkBtnPrevious;

	private ERogueModeType m_mode;

	private RogueChallengeLevelData m_levelData;

	private RogueChallengeTurnData m_turnSelected;

	private List<CellRogueBuffDetailOptions> m_buffDetailOptions;

	private List<RogueReviewRewardData> m_rogueReviewRewardData;

	private bool isSavePoint;

	private int curDifficulty = -1;

	private RogueChallengeData m_challengeData => AzurWorld.rogueMgr.rogueGlobalData.rogueChallengeData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tsfPaths = bind.GetComponent<RectTransform>("tsf_paths");
		m_darkBtnNext = bind.GetComponent<UIDarkenSafeHelper>("dark_btn_next");
		m_darkBtnPrevious = bind.GetComponent<UIDarkenSafeHelper>("dark_btn_previous");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goDescrtption = new GameObjectBinderWrapBool("go_descrtption", bind);
		m_txtDetails = new LTextMeshProUGUIBinderWrap<string>("txt_details", bind);
		m_goBuffDetails = new GameObjectBinderWrapBool("go_buffDetails", bind);
		m_btnBuffDetails = new LButtonBinderWrap<UnityAction>("btn_buffDetails", bind);
		m_listBuffDetails = new LListBinderModuleWrap<CellRogueBuffDetail>("list_buffDetails", bind, this);
		m_goFirstPassReward = new GameObjectBinderWrapBool("go_firstPassReward", bind);
		m_imgFirstPassReward = new LImageBinderWrap<string>("img_firstPassReward", bind);
		m_txtFirstPass = new LTextMeshProUGUIBinderWrap<string>("txt_firstPass", bind);
		m_goSkillPointReward = new GameObjectBinderWrapBool("go_skillPointReward", bind);
		m_imgSkillIcon = new LImageBinderWrap<string>("img_skillIcon", bind);
		m_txtSkillCount = new LTextMeshProUGUIBinderWrap<string>("txt_skillCount", bind);
		m_listRewardPreview = new LListBinderModuleWrap<CellRogueRewardPreview>("list_rewardPreview", bind, this);
		m_goProgress = new GameObjectBinderWrapBool("go_progress", bind);
		m_txtProgress = new LTextMeshProUGUIBinderWrap<string>("txt_progress", bind);
		m_goStartTheChallenge = new GameObjectBinderWrapBool("go_startTheChallenge", bind);
		m_btnStartTheChallenge = new LButtonBinderWrap<UnityAction>("btn_startTheChallenge", bind);
		m_goEndTheChallenge = new GameObjectBinderWrapBool("go_endTheChallenge", bind);
		m_btnEndTheChallenge = new LButtonBinderWrap<UnityAction>("btn_endTheChallenge", bind);
		m_goContinueTheChallenge = new GameObjectBinderWrapBool("go_continueTheChallenge", bind);
		m_btnContinueTheChallenge = new LButtonBinderWrap<UnityAction>("btn_continueTheChallenge", bind);
		m_listTitle = new LListBinderModuleWrap<CellRogueActivityTab>("listTitle", bind, this);
		m_imgMapBg = new LImageBinderWrap<string>("img_mapBg", bind);
		m_goMapCommonMode = new GameObjectBinderWrapBool("go_mapCommonMode", bind);
		m_goMapRotateMode = new GameObjectBinderWrapBool("go_mapRotateMode", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_btnPrevious = new LButtonBinderWrap<UnityAction>("btn_previous", bind);
		m_moduleRogueDoubleBoss = new UIBindingBinderWrap<ModuleRogueDoubleBoss>("moduleRogueDoubleBoss", bind, this);
		m_moduleRogueSingleBoss = new UIBindingBinderWrap<ModuleRogueSingleBoss>("moduleRogueSingleBoss", bind, this);
		m_posContent = new RectTransformBinderWrapVector2("pos_content", bind);
		m_colorFirstPass = new LTextMeshProUGUIBinderWrapColor("color_firstPass", bind);
		m_posRewardPreview = new RectTransformBinderWrapVector2("pos_rewardPreview", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBuffDetails.Dispose();
		m_listRewardPreview.Dispose();
		m_listTitle.Dispose();
		m_moduleRogueDoubleBoss.Dispose();
		m_moduleRogueSingleBoss.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Created()
	{
		InitUIEvents();
	}

	private void InitFields()
	{
		if (options != null)
		{
			PageRogueChallengeOptions pageRogueChallengeOptions = options as PageRogueChallengeOptions;
			m_mode = pageRogueChallengeOptions.type;
			m_levelData = m_challengeData.GetDataByType(m_mode);
		}
	}

	private void CheckSavePoint()
	{
		curDifficulty = m_challengeData.GetByModeSavePoint((int)m_mode);
	}

	private void InitUIEvents()
	{
		m_listTitle.SetOnAddAction(OnUseTitleCell);
		m_listBuffDetails.SetOnAddAction(OnUseBuffItemCell);
		m_listRewardPreview.SetOnAddAction(OnUseRewardItemCell);
		m_btnStartTheChallenge.Add = OnClickEnterTeamEdit;
		m_btnNext.Add = OnClickNext;
		m_btnPrevious.Add = OnClickPrevious;
		m_btnBuffDetails.Add = OpenBuffDetailWnd;
		m_btnContinueTheChallenge.Add = OnClickContinueBattle;
		m_btnEndTheChallenge.Add = OnClickEndBattle;
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void RefreshUI()
	{
		InitFields();
		CheckSavePoint();
		SwitchUIStateByType();
		RefreshTabs();
		RefreshLevelContent();
		RefreshPassCoinShow();
		RefreshRewardPreview();
		RefreshSwitchTabBtnShow();
		RefreshMapViewShow();
	}

	private void SwitchUIStateByType()
	{
		m_goDescrtption.Value = m_mode == ERogueModeType.Common;
		m_goBuffDetails.Value = m_mode == ERogueModeType.Rotate;
		m_goProgress.Value = isSavePoint;
		m_goMapCommonMode.Value = m_mode == ERogueModeType.Common;
		m_goMapRotateMode.Value = m_mode == ERogueModeType.Rotate;
		m_goStartTheChallenge.Value = !isSavePoint;
		m_goEndTheChallenge.Value = isSavePoint;
		m_goContinueTheChallenge.Value = isSavePoint;
	}

	private void RefreshTabs()
	{
		if (m_levelData == null)
		{
			return;
		}
		m_turnSelected = m_levelData.turns.get_Item(0);
		for (int i = 0; i < m_levelData.turns.Count; i++)
		{
			RogueChallengeTurnData rogueChallengeTurnData = m_levelData.turns.get_Item(i);
			if (isSavePoint)
			{
				if (rogueChallengeTurnData.difficulty == curDifficulty)
				{
					m_turnSelected = rogueChallengeTurnData;
				}
			}
			else if (rogueChallengeTurnData.passed)
			{
				m_turnSelected = rogueChallengeTurnData;
			}
		}
		m_listTitle.Count = m_levelData.turns.Count;
	}

	private void OnUseTitleCell(GameObject go, int index, bool isAnim, CellRogueActivityTab cell)
	{
		if (m_levelData != null && m_levelData.turns.Count > index)
		{
			RogueChallengeTurnData data = m_levelData.turns.get_Item(index);
			CellRogueActivityTabOptions cellRogueActivityTabOptions = new CellRogueActivityTabOptions();
			cellRogueActivityTabOptions.data = data;
			cellRogueActivityTabOptions.onClickTab = OnClickTab;
			cell.SetOptions(cellRogueActivityTabOptions);
			cell.RefreshUI();
			cell.SetDotsShow(index < m_levelData.turns.Count - 1);
			cell.RefreshSelected(m_turnSelected);
			if (isSavePoint)
			{
				cell.SetSavePoint(m_turnSelected);
			}
		}
	}

	private void OnUseBuffItemCell(GameObject go, int index, bool isAnim, CellRogueBuffDetail cell)
	{
		if (m_buffDetailOptions != null && m_buffDetailOptions.Count > index)
		{
			CellRogueBuffDetailOptions cellRogueBuffDetailOptions = m_buffDetailOptions.get_Item(index);
			cell.SetOptions(cellRogueBuffDetailOptions);
			cell.RefreshUI();
		}
	}

	private void OnUseRewardItemCell(GameObject go, int index, bool isAnim, CellRogueRewardPreview cell)
	{
		if (m_rogueReviewRewardData != null && m_rogueReviewRewardData.Count > index)
		{
			RogueReviewRewardData rewardData = m_rogueReviewRewardData.get_Item(index);
			CellRogueRewardPreviewOptions cellRogueRewardPreviewOptions = new CellRogueRewardPreviewOptions();
			cellRogueRewardPreviewOptions.rewardData = rewardData;
			cell.SetOptions(cellRogueRewardPreviewOptions);
			cell.RefreshUI();
		}
	}

	private void OnClickTab(RogueChallengeTurnData data)
	{
		if (data != null && m_turnSelected.cfg.id != data.cfg.id)
		{
			if (isSavePoint && data.difficulty != m_turnSelected.difficulty)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_rogue_already_start"));
				return;
			}
			if (!data.unlocked)
			{
				m_challengeData.CheckRogueTurnUnlocked(data.cfg.id, showTips: true);
				return;
			}
			m_turnSelected = data;
			RefreshLevelContent();
			RefreshTabSelected();
			RefreshSwitchTabBtnShow();
			RefreshMapViewShow();
		}
	}

	private void RefreshTabSelected()
	{
		Dictionary<GameObject, CellRogueActivityTab>.ValueCollection values = m_listTitle.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellRogueActivityTab item in values)
		{
			item.RefreshSelected(m_turnSelected);
		}
	}

	private void RefreshLevelContent()
	{
		if (m_turnSelected == null)
		{
			return;
		}
		TDRogueActivity cfg = m_turnSelected.cfg;
		m_posContent.Value = Vector2.zero;
		m_txtTitle.Value = cfg.name.value;
		if (m_buffDetailOptions == null)
		{
			m_buffDetailOptions = new List<CellRogueBuffDetailOptions>();
		}
		else
		{
			m_buffDetailOptions.Clear();
		}
		if (m_mode == ERogueModeType.Common)
		{
			m_txtDetails.Value = cfg.difficultDec.value;
		}
		else
		{
			if (m_mode != ERogueModeType.Rotate)
			{
				return;
			}
			int num = 0;
			if (cfg.buffDec.Count > 0)
			{
				for (int i = 0; i < cfg.buffDec.Count; i++)
				{
					CellRogueBuffDetailOptions cellRogueBuffDetailOptions = new CellRogueBuffDetailOptions();
					cellRogueBuffDetailOptions.type = ERogueBuffItemType.Buff;
					cellRogueBuffDetailOptions.cfg = cfg;
					cellRogueBuffDetailOptions.description = cfg.buffDec.get_Item(i).value;
					m_buffDetailOptions.Add(cellRogueBuffDetailOptions);
					num++;
				}
			}
			List<int> initialEffectDetails = cfg.initialEffectDetails;
			if (initialEffectDetails != null && initialEffectDetails.Count > 0)
			{
				CellRogueBuffDetailOptions cellRogueBuffDetailOptions2 = new CellRogueBuffDetailOptions();
				cellRogueBuffDetailOptions2.type = ERogueBuffItemType.Dragon;
				cellRogueBuffDetailOptions2.cfg = cfg;
				m_buffDetailOptions.Add(cellRogueBuffDetailOptions2);
				num++;
			}
			if (num > 0)
			{
				m_listBuffDetails.Count = num;
			}
		}
	}

	private void RefreshPassCoinShow()
	{
		if (m_turnSelected == null)
		{
			return;
		}
		TDRogueActivityDifficulty maxDiffcultCfg = m_turnSelected.GetMaxDiffcultCfg();
		if (maxDiffcultCfg == default(TDRogueActivityDifficulty))
		{
			return;
		}
		int integral = maxDiffcultCfg.integral;
		bool flag = m_challengeData.GetPassTurnNum(ERogueModeType.Rotate) > 0;
		if (m_mode == ERogueModeType.Common || ((m_mode == ERogueModeType.Rotate) & flag))
		{
			m_txtFirstPass.Value = integral.ToString();
		}
		else
		{
			int weeklyPoint = m_levelData.cfg.weeklyPoint;
			m_txtSkillCount.Value = string.Format(TDWordsTable.GetData("ui_rogue_weekly_point").words.value, integral.ToString(), weeklyPoint);
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(maxDiffcultCfg.levelDrop);
		if (list == null || list.Count == 0)
		{
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(list.get_Item(0).itemId);
			if (data != default(TDCurrency))
			{
				m_imgFirstPassReward.Value = data.iconSmall[0];
			}
		}
		int skillPoint = maxDiffcultCfg.skillPoint;
		bool flag2 = AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.HasSkillAllUnlocked();
		if ((skillPoint == 0) | flag2)
		{
			m_goSkillPointReward.Value = false;
			return;
		}
		m_goSkillPointReward.Value = true;
		m_txtSkillCount.Value = skillPoint.ToString();
		int skillCurrencyId = AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData.SkillCurrencyId;
		if (skillCurrencyId != 0)
		{
			TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(skillCurrencyId);
			if (data2 != default(TDCurrency))
			{
				m_imgSkillIcon.Value = data2.iconSmall[0];
			}
		}
	}

	private void RefreshRewardPreview()
	{
		m_posRewardPreview.Value = Vector2.zero;
		if (m_turnSelected == null)
		{
			return;
		}
		TDRogueReward rewardCfg = m_turnSelected.RewardCfg;
		if (!(rewardCfg == default(TDRogueReward)))
		{
			if (m_rogueReviewRewardData == null)
			{
				m_rogueReviewRewardData = new List<RogueReviewRewardData>();
			}
			else
			{
				m_rogueReviewRewardData.Clear();
			}
			List<RewardData> list = DataUtil.ParseRewardConfig(rewardCfg.firstPassReward);
			List<RewardData> second = DataUtil.ParseRewardConfig(rewardCfg.rewardDisplayShow);
			List<RewardData> list2 = list.Concat(second).ToList();
			for (int i = 0; i < list2.Count; i++)
			{
				RogueReviewRewardData rogueReviewRewardData = new RogueReviewRewardData();
				rogueReviewRewardData.reward = list2.get_Item(i);
				rogueReviewRewardData.isFirstPass = i < list.Count;
				m_rogueReviewRewardData.Add(rogueReviewRewardData);
			}
			m_listRewardPreview.Count = m_rogueReviewRewardData.Count;
		}
	}

	private void RefreshMapViewShow()
	{
		if (m_turnSelected == null)
		{
			return;
		}
		if (m_mode == ERogueModeType.Rotate)
		{
			List<int> enemy = m_turnSelected.cfg.enemy;
			if (enemy.Count > 0)
			{
				List<TDRogueActivityDifficulty> difficultyCfgGroup = m_levelData.turns.get_Item(m_levelData.turns.Count - 1).DifficultyCfgGroup;
				int enemylevel = difficultyCfgGroup.get_Item(difficultyCfgGroup.Count - 1).enemylevel;
				if (enemy.Count == 1)
				{
					m_moduleRogueSingleBoss.Value.SetActive(isActive: true);
					m_moduleRogueDoubleBoss.Value.SetActive(isActive: false);
					ModuleRogueSingleBossParams moduleRogueSingleBossParams = new ModuleRogueSingleBossParams();
					moduleRogueSingleBossParams.bossId = enemy.get_Item(0);
					moduleRogueSingleBossParams.maxLevel = enemylevel;
					m_moduleRogueSingleBoss.Value.SetOptions(moduleRogueSingleBossParams);
					m_moduleRogueSingleBoss.Value.RefreshUI();
				}
				else if (enemy.Count == 2)
				{
					m_moduleRogueSingleBoss.Value.SetActive(isActive: false);
					m_moduleRogueDoubleBoss.Value.SetActive(isActive: true);
					ModuleRogueDoubleBossParams moduleRogueDoubleBossParams = new ModuleRogueDoubleBossParams();
					moduleRogueDoubleBossParams.bossId1 = enemy.get_Item(0);
					moduleRogueDoubleBossParams.bossId2 = enemy.get_Item(1);
					m_moduleRogueDoubleBoss.Value.SetOptions(moduleRogueDoubleBossParams);
					m_moduleRogueDoubleBoss.Value.RefreshUI();
				}
			}
		}
		_ = m_turnSelected.cfg.linerender;
	}

	private void RefreshSwitchTabBtnShow()
	{
		int curTurnIndex = GetCurTurnIndex();
		if (curTurnIndex != -1)
		{
			bool flag = false;
			bool flag2 = false;
			if (curTurnIndex == 0)
			{
				flag = true;
			}
			if (curTurnIndex + 1 == m_levelData.turns.Count)
			{
				flag2 = true;
			}
			else if (!m_levelData.turns.get_Item(curTurnIndex + 1).unlocked)
			{
				flag2 = true;
			}
			if (flag)
			{
				m_darkBtnPrevious.SetGray();
			}
			else
			{
				m_darkBtnPrevious.ResetColors();
			}
			if (flag2)
			{
				m_darkBtnNext.SetGray();
			}
			else
			{
				m_darkBtnNext.ResetColors();
			}
		}
	}

	private void OnClickEnterTeamEdit()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_NormalAdventurer_Enter");
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("levelID", 101);
		UIManager.Open("pageRogueQuickFormation", luaOptions);
	}

	private void OnClickNext()
	{
		if (m_levelData == null || m_turnSelected == null)
		{
			return;
		}
		int curTurnIndex = GetCurTurnIndex();
		if (curTurnIndex != -1 && m_levelData.turns.Count > curTurnIndex + 1)
		{
			RogueChallengeTurnData rogueChallengeTurnData = m_levelData.turns.get_Item(curTurnIndex + 1);
			if (rogueChallengeTurnData.unlocked)
			{
				m_turnSelected = rogueChallengeTurnData;
			}
			RefreshTabSelected();
			RefreshLevelContent();
			RefreshSwitchTabBtnShow();
			RefreshMapViewShow();
		}
	}

	private void OnClickPrevious()
	{
		if (m_levelData == null || m_turnSelected == null)
		{
			return;
		}
		int curTurnIndex = GetCurTurnIndex();
		if (curTurnIndex != -1 && curTurnIndex - 1 >= 0)
		{
			RogueChallengeTurnData rogueChallengeTurnData = m_levelData.turns.get_Item(curTurnIndex - 1);
			if (rogueChallengeTurnData.unlocked)
			{
				m_turnSelected = rogueChallengeTurnData;
			}
			RefreshTabSelected();
			RefreshLevelContent();
			RefreshSwitchTabBtnShow();
			RefreshMapViewShow();
		}
	}

	private int GetCurTurnIndex()
	{
		if (m_levelData == null || m_turnSelected == null)
		{
			return -1;
		}
		for (int i = 0; i < m_levelData.turns.Count; i++)
		{
			if (m_levelData.turns.get_Item(i).cfg.id == m_turnSelected.cfg.id)
			{
				return i;
			}
		}
		return -1;
	}

	private void OpenBuffDetailWnd()
	{
		UIManager.Open<PageRogueBuffDetail>(new PageRogueBuffDetailOptions
		{
			cfg = m_turnSelected.cfg
		});
	}

	private void OnClickContinueBattle()
	{
		AzurWorld.rogueMgr.netReq.ReqResetRogueDungeonResume((uint)m_mode, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				UIManager.Close(name);
			}
		});
	}

	private void OnClickEndBattle()
	{
	}
}
