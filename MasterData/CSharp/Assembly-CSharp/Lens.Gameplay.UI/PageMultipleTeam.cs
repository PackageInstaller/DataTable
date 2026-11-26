using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageMultipleTeam")]
public class PageMultipleTeam : Page, ITopBarRefreshable, ICheckable, IEscSystem, IUISystem
{
	protected const string IMG_BG = "img_bg";

	protected const string TEAM_MATCH_MODULE = "team_match_module";

	protected const string IMG_PIC = "img_pic";

	protected const string BLOCK_BOARD = "block_board";

	protected const string ACTIVE_BG_BOARD = "active_bgBoard";

	protected const string MODULE_DETAIL = "module_detail";

	protected const string ACTIVE_RING = "active_ring";

	protected const string ACTIVE_RING1 = "active_ring1";

	protected const string ACTIVE_ROOT = "active_root";

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgPic;

	protected CanvasGroupBinderWrapBool m_blockBoard;

	protected GameObjectBinderWrapBool m_activeBgBoard;

	protected UIBindingBinderWrap<ModuleDungeonMaterialEntrustInfo> m_moduleDetail;

	protected GameObjectBinderWrapBool m_activeRing;

	protected GameObjectBinderWrapBool m_activeRing1;

	protected GameObjectBinderWrapBool m_activeRoot;

	protected const string IMG_COM_PIC = "img_com_pic";

	protected LImage m_imgComPic;

	private PageMultipleTeamParams m_param;

	private ModuleTeamMatchMaterial m_teamMatchModule;

	private ModuleDungeonMaterialEntrustInfo m_detailInfo;

	private bool m_waitOpenSwitch;

	private bool m_optionsDirty;

	public int SystemType { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgComPic = bind.GetComponent<LImage>("img_com_pic");
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgPic = new LImageBinderWrap<string>("img_pic", bind);
		m_blockBoard = new CanvasGroupBinderWrapBool("block_board", bind);
		m_activeBgBoard = new GameObjectBinderWrapBool("active_bgBoard", bind);
		m_moduleDetail = new UIBindingBinderWrap<ModuleDungeonMaterialEntrustInfo>("module_detail", bind, this);
		m_activeRing = new GameObjectBinderWrapBool("active_ring", bind);
		m_activeRing1 = new GameObjectBinderWrapBool("active_ring1", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleDetail.Dispose();
	}

	public bool Check(UIOptions options)
	{
		if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70002 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond.ShowMsg(), isChangeSceneClear: true);
			}
			AzurWorld.ConditionMgr.Free(condId);
			return false;
		}
		AzurWorld.ConditionMgr.Free(condId);
		if (options is PageMultipleTeamParams pageMultipleTeamParams)
		{
			if (!AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Dungeon, isRefuseReq: true))
			{
				return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(pageMultipleTeamParams.systemId);
			}
			return false;
		}
		return true;
	}

	public override void SetOptions(UIOptions options)
	{
		if (options == null && m_param != null)
		{
			options = m_param;
		}
		_ReplaceParams(options as PageMultipleTeamParams);
		base.SetOptions(options);
		m_optionsDirty = true;
	}

	public override void Created()
	{
		GameObject go = bind.Get<RectTransform>("team_match_module").gameObject;
		m_teamMatchModule = AddComponent<TableComponent<ModuleTeamMatchMaterial>>().Spawn(go);
		_ApplyOptions();
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.TeamPageUpdate, OnChangeLevelState);
		AzurWorld.MultiTeamMgr.RegisterEvent(EPlayerEvent.MultipleTeamChangeLevel, _OnChangeLevel);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.ChangeDungeonLevelSucess, OnChangeDungeonLevelSuccess);
		OnChangeLevelState(TeamMatchEvents.TeamPageUpdate, null);
	}

	private void _ApplyOptions()
	{
		if (m_optionsDirty && m_param != null && m_teamMatchModule != null)
		{
			m_optionsDirty = false;
			switch (SystemType)
			{
			case 1734:
				AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiMaterial, m_param.configId);
				m_teamMatchModule.Init(TDDungeonMaterialTable.GetDataByDungeonId(m_param.dungeonId).id, CampaignType.CtDungeonMaterial);
				break;
			case 1735:
				AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiWeeklyBoss, m_param.configId);
				m_teamMatchModule.Init(m_param.configId, CampaignType.CtDungeonWeekly);
				break;
			case 1733:
				AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiCrisiscrusade, m_param.configId);
				m_teamMatchModule.Init(m_param.configId, CampaignType.CtScene);
				break;
			default:
				m_teamMatchModule.Init(m_param.configId, CampaignType.CtDungeonMaterial);
				break;
			}
			OnChangeLevelState(TeamMatchEvents.TeamPageUpdate, null);
		}
	}

	private void _ReplaceParams(PageMultipleTeamParams param)
	{
		if (m_param != param)
		{
			_ReleaseParams();
			m_param = param;
		}
		options = m_param;
		SystemType = m_param?.systemId ?? 0;
	}

	private void _ReleaseParams()
	{
		if (m_param == null)
		{
			return;
		}
		List<CellMultipleTeamStarItemParam> starConditions = m_param.starConditions;
		if (starConditions != null && starConditions.Count > 0)
		{
			for (int i = 0; i < m_param.starConditions.Count; i++)
			{
				CellMultipleTeamStarItemParam cellMultipleTeamStarItemParam = m_param.starConditions.get_Item(i);
				if (cellMultipleTeamStarItemParam != null && cellMultipleTeamStarItemParam.objIndex != 0)
				{
					ClassManager.Free(cellMultipleTeamStarItemParam);
				}
			}
		}
		if (m_param.objIndex != 0)
		{
			ClassManager.Free(m_param);
		}
		m_param = null;
		options = null;
	}

	public override void OnClose()
	{
		SetTopBarInteractable(isInteractable: true);
		_ReleaseParams();
		m_optionsDirty = false;
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.TeamPageUpdate, OnChangeLevelState);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.ChangeDungeonLevelSucess, OnChangeDungeonLevelSuccess);
		AzurWorld.MultiTeamMgr.UnregisterEvent(EPlayerEvent.MultipleTeamChangeLevel, _OnChangeLevel);
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		_ApplyOptions();
		_RefreshAll();
	}

	public override void RefreshPagePanel()
	{
		base.RefreshPagePanel();
		bool num = bOpen && m_optionsDirty;
		_ApplyOptions();
		_RefreshAll();
		if (num)
		{
			_InvalidateStaticBlurBackground();
		}
		if (bShow)
		{
			OnRefreshTopBar();
		}
	}

	private void _InvalidateStaticBlurBackground()
	{
		if (!blurBackground || !blurBackground.useStaticBackground)
		{
			return;
		}
		LBlendDefinition lBlendDefinition = transition?.blendDefinition;
		bool flag = lBlendDefinition != null && lBlendDefinition.useBlurBackground && lBlendDefinition.blurBackground == blurBackground;
		if (flag || isBlurBackgroundEnabled)
		{
			if (flag)
			{
				blurBackground.enabled = false;
			}
			else if (BlurBackgroundFeatureStack.GetTop() == blurBackground)
			{
				BlurBackgroundFeatureStack.UpdateStaticBlur();
			}
			BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(blurBackground.gameObject.GetInstanceID());
		}
	}

	private void InitCurrencyList()
	{
		List<List<int>> list = null;
		if (m_param != null)
		{
			switch (m_param.systemId)
			{
			case 1733:
			{
				TDDungeonEntrustType data = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(10);
				if (data != null)
				{
					list = data.resourceBar;
				}
				break;
			}
			case 1735:
			{
				TDDungeonEntrustType data = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(6);
				if (data != null)
				{
					list = data.resourceBar;
				}
				break;
			}
			case 1734:
			{
				TDDungeonEntrustType data = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(7);
				if (data != null)
				{
					list = data.resourceBar;
				}
				break;
			}
			}
		}
		if (list != null && list.Count > 0)
		{
			List<int> resourcesByResList = list.get_Item(0);
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(resourcesByResList);
		}
	}

	private void OnChangeLevelState(TeamMatchEvents eventEnum, VarList args)
	{
		m_detailInfo?.SetActiveSelectBtn(m_teamMatchModule.CanShowChangeLevel());
		bool flag = StoreManager.GetStore<TeamMatchStore>().Beh.IsLocking();
		m_blockBoard.Value = !flag;
		SetTopBarInteractable(!flag);
		if (flag)
		{
			if (UIManager.IsPageShowed("PageMultipleTeamChangeLevel"))
			{
				UIManager.Close("PageMultipleTeamChangeLevel");
			}
			if (UIManager.IsPageShowed("pageMultipleTeamInviteFriend"))
			{
				UIManager.Close("pageMultipleTeamInviteFriend");
			}
			if (UIManager.IsPageShowed("PageMultipleTeamRewardPreview"))
			{
				UIManager.Close("PageMultipleTeamRewardPreview");
			}
			if (UIManager.IsPageShowed("pageMultipleTeamSetting"))
			{
				UIManager.Close("pageMultipleTeamSetting");
			}
			if (UIManager.IsPageShowed("pageEntrustEnemyDetail"))
			{
				UIManager.Close("pageEntrustEnemyDetail");
			}
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
		bool flag = StoreManager.GetStore<TeamMatchStore>().Beh.IsLocking();
		SetTopBarInteractable(!flag);
		InitCurrencyList();
	}

	private void SetTopBarInteractable(bool isInteractable)
	{
		IntegrateModule_TopBar topBarModule = AzurWorld.IntegrateMgr.TopBarModule;
		if (topBarModule.GetParentPage() == this)
		{
			topBarModule.SetInteractable(isInteractable);
		}
	}

	private void ClosePage()
	{
		ClosePage(isCheck: false);
	}

	private void ClosePage(bool isCheck)
	{
		if (!StoreManager.GetStore<TeamMatchStore>().Beh.IsLocking())
		{
			Action value = () =>
			{
				UIManager.Close(name);
			};
			EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RequestExitTeam, VarList.Get().AddObject(value).AddBool(isCheck));
		}
	}

	private void _RefreshAll()
	{
		if (m_param != null)
		{
			_RefreshBasicInfo();
			_RefreshDungeonDetail();
			_RefreshRewardPreview();
		}
	}

	private void _RefreshBasicInfo()
	{
		if (m_param == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(m_param.imgBg))
		{
			m_imgBg.Value = m_param.imgBg;
			if (!string.IsNullOrEmpty(m_param.imgPic))
			{
				m_imgPic.Value = m_param.imgPic;
				m_imgComPic.gameObject.SetActive(value: true);
				m_imgComPic.SetNativeSize();
			}
			else
			{
				m_imgComPic.gameObject.SetActive(value: false);
			}
			m_activeRing.Value = false;
			m_activeRing1.Value = false;
			m_activeRoot.Value = false;
			m_imgComPic.gameObject.SetActive(value: false);
		}
		else
		{
			m_activeBgBoard.Value = false;
		}
	}

	private void _RefreshRewardPreview()
	{
		if (m_param != null)
		{
			_ = (m_param.rangeRewardDataList?.Count ?? 0) + (m_param.rewardDataList?.Count ?? 0);
			_ = 0;
		}
	}

	private void _RefreshDungeonDetail()
	{
		if (m_param == null)
		{
			return;
		}
		m_detailInfo = m_moduleDetail.Value;
		if (m_detailInfo == null)
		{
			return;
		}
		m_detailInfo.SetOnClickSelect(_OnClickChangeLevel);
		m_detailInfo.SetActiveSelectBtn(m_teamMatchModule.CanShowChangeLevel());
		switch (m_param.systemId)
		{
		case 1734:
		{
			TDDungeonMaterial dataByDungeonId = TDDungeonMaterialTable.GetDataByDungeonId(m_param.dungeonId);
			if (!(dataByDungeonId == null))
			{
				m_detailInfo.SetData(dataByDungeonId);
			}
			break;
		}
		case 1735:
		{
			TDDungeonWeekly data2 = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_param.configId);
			if (!(data2 == null))
			{
				m_detailInfo.SetData(data2);
			}
			break;
		}
		case 1733:
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(m_param.configId);
			if (!(data == null))
			{
				m_detailInfo.SetData(data);
			}
			break;
		}
		}
	}

	private bool CheckHasEquip(PageMultipleTeamParams param)
	{
		DungeonEntrustConfig dungeonEntrustConfig = null;
		switch (param.systemId)
		{
		case 1734:
		{
			TDDungeonMaterial dataByDungeonId = TDDungeonMaterialTable.GetDataByDungeonId(param.dungeonId);
			if (dataByDungeonId != null)
			{
				dungeonEntrustConfig = new DungeonEntrustConfig(dataByDungeonId);
			}
			break;
		}
		case 1735:
		{
			TDDungeonWeekly data2 = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(param.configId);
			if (data2 != null)
			{
				dungeonEntrustConfig = new DungeonEntrustConfig(data2);
			}
			break;
		}
		case 1733:
		{
			TDDungeonCrisiscrusade data = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(param.configId);
			if (data != null)
			{
				dungeonEntrustConfig = new DungeonEntrustConfig(data);
			}
			break;
		}
		}
		if (dungeonEntrustConfig == null || dungeonEntrustConfig.ConfigEmpty())
		{
			return false;
		}
		foreach (RangeRewardData item in DataUtil.ParseRangeRewardConfig(dungeonEntrustConfig.RewardShow))
		{
			if (item.itemType == 15 || item.itemType == 33)
			{
				return true;
			}
		}
		return false;
	}

	private void _OnClickChangeLevel()
	{
		if (!m_teamMatchModule.CanShowChangeLevel())
		{
			return;
		}
		TeamMatchStore store = StoreManager.GetStore<TeamMatchStore>();
		if (store != null && (!store.Beh.IsCreateSTeamed() || StoreManager.GetStore<TeamMatchStore>().Beh.MyIsLeader()))
		{
			switch (m_param.systemId)
			{
			case 1734:
				AzurWorld.MultiTeamMgr.OpenDungeonMaterialChangeLevelPage();
				break;
			case 1735:
				AzurWorld.MultiTeamMgr.OpenDungeonWeeklyChangeLevelPage();
				break;
			case 1733:
				AzurWorld.MultiTeamMgr.OpenDungeonCrisiscrusadeChangeLevelPage();
				break;
			}
		}
	}

	private void _OnClickRewardPreview()
	{
		PageMultipleTeamRewardPreviewParam pageMultipleTeamRewardPreviewParam = ClassManager.Get<PageMultipleTeamRewardPreviewParam>();
		pageMultipleTeamRewardPreviewParam.OnReset();
		pageMultipleTeamRewardPreviewParam.starConditions = m_param.starConditions;
		pageMultipleTeamRewardPreviewParam.staminaCost = m_param.staminaCost;
		pageMultipleTeamRewardPreviewParam.rewardDataList = m_param.rewardDataList;
		pageMultipleTeamRewardPreviewParam.rangeRewardDataList = m_param.rangeRewardDataList;
		UIManager.Open<PageMultipleTeamRewardPreview>(pageMultipleTeamRewardPreviewParam);
	}

	private void _OnChangeLevel(EPlayerEvent events, VarList args)
	{
		int levelId = args.GetInt(0);
		if (AzurWorld.MultiTeamMgr.CheckCanChangeLevel(SystemType, levelId))
		{
			OnChangeDungeonLevelSuccess(TeamMatchEvents.ChangeDungeonLevelSucess, args);
		}
	}

	private void OnChangeDungeonLevelSuccess(TeamMatchEvents events, VarList args)
	{
		int num = args.GetInt(0);
		UIManager.Close<PageMultipleTeamChangeLevel>();
		switch (SystemType)
		{
		case 1734:
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiMaterial, num);
			_ReplaceParams(AzurWorld.MultiTeamMgr.ParseDungeonMaterialConfig(num));
			_RefreshAll();
			break;
		case 1735:
		{
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiWeeklyBoss, num);
			TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(num);
			AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyBossId(data.dungeongroup);
			AzurWorld.DungeonEntrustManager.SetLastVisitWeeklyDifficultyId(data.dungeongroup, AzurWorld.DungeonEntrustManager.GetWeeklyBossDifficulty(data.dungeongroup, data.difficulty));
			_ReplaceParams(AzurWorld.MultiTeamMgr.ParseDungeonWeeklyConfig(num));
			_RefreshAll();
			break;
		}
		case 1733:
			AzurWorld.DungeonEntrustManager.store.SetCurChallenge(EDungeonEntrustChallengeType.MultiCrisiscrusade, num);
			_ReplaceParams(AzurWorld.MultiTeamMgr.ParseDungeonCrisiscrusadeConfig(num));
			_RefreshAll();
			break;
		}
	}

	public void OnEsc()
	{
		ClosePage(isCheck: true);
	}

	public override void OnShow()
	{
		base.OnShow();
		EventAdapter<TeamMatchEvents>.instance.DispatchEvent(TeamMatchEvents.TeamMatchViewOpen, VarList.Get().AddBool(value: true));
	}

	public override void OnHide()
	{
		base.OnHide();
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PageCloseed);
		EventAdapter<TeamMatchEvents>.instance.DispatchEvent(TeamMatchEvents.TeamMatchViewOpen, VarList.Get().AddBool(value: false));
	}
}
