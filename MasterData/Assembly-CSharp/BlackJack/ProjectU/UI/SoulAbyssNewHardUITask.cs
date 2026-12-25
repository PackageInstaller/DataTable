using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardUITask(string p1) : UITask(typeof(SoulAbyssNewHardUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshPanel
	}

	private static string ParamKey_HalfPartId = "HalfPartId";

	private SoulAbyssNewHardUIController m_mainCtrl;

	private AbyssChallengeRoundInfo m_roundInfo;

	private SkillDescUIController m_skillDescCtrl;

	private SoulAbyssNewHardSceneController m_sceneCtrl;

	private int m_halfPartId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "SoulAbyssNewHardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/HuanHaiMoShenMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SoulAbyssNewHardSkillDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/HuanhaiSkillDescUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SoulAbyssNewHardSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/ShenyuanWarScene/Maps/HuanhaiHunYuan_ABS/HuanhaiHunYuan.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssNewHardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssNewHardUIController"),
			m_ctrlName = "SoulAbyssNewHardUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssNewHardSkillDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SkillDescUIController"),
			m_ctrlName = "SkillDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulAbyssNewHardUITask StartUITask(UIIntent p1, int p2 = 0)
	{
		if (!SoulAbyssNewHardUtil.IsFuncOpen(p1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SoulAbyssNewHardUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_HalfPartId, p2);
		SoulAbyssNewHardUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SoulAbyssNewHardUITask;
		if (obj == null)
		{
			Debug.LogError("start SoulAbyssNewHardUITask failed.");
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard);
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		WorldMapUtil.ShowScene();
		Stop();
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_quickButton", null);
			m_mainCtrl.SetButtonClickListener("m_rankButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_firstHalfButton", null);
			m_mainCtrl.SetButtonClickListener("m_lastHalfButton", null);
			m_mainCtrl.SetButtonClickListener("m_bossDetailButton", null);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
			m_mainCtrl.SetButtonClickListener("m_buffDescPanelCloseButton", null);
			m_mainCtrl.LastHalfCtrl.EventOnHeroIconClick -= OnLastHalfFormationHeroItemClick;
			m_mainCtrl.LastHalfCtrl.EventOnBuffItemClick -= OnBuffItemClick;
			m_mainCtrl.LastHalfCtrl.EventOnFormationDescButtonClick -= OnFormationDescButtonClick;
			m_mainCtrl.FirstHalfCtrl.EventOnBuffItemClick -= OnBuffItemClick;
			m_mainCtrl.FirstHalfCtrl.EventOnFormationDescButtonClick -= OnFormationDescButtonClick;
		}
		if (m_skillDescCtrl != null)
		{
			m_skillDescCtrl.EventOnSkillDescCloseBtnClick -= OnBossDetailSkillPanelClose;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulAbyssNewHardUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_quickButton", OnQuickCb);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_firstHalfButton", OnFirstHalfButtonClick);
			m_mainCtrl.SetButtonClickListener("m_lastHalfButton", OnLastHalfButtonClick);
			m_mainCtrl.SetButtonClickListener("m_bossDetailButton", OnBossDetailButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepButtonClick);
			m_mainCtrl.SetButtonClickListener("m_buffDescPanelCloseButton", OnBuffDescCloseButtonClick);
			m_mainCtrl.LastHalfCtrl.EventOnHeroIconClick += OnLastHalfFormationHeroItemClick;
			m_mainCtrl.LastHalfCtrl.EventOnBuffItemClick += OnBuffItemClick;
			m_mainCtrl.LastHalfCtrl.EventOnFormationDescButtonClick += OnFormationDescButtonClick;
			m_mainCtrl.FirstHalfCtrl.EventOnBuffItemClick += OnBuffItemClick;
			m_mainCtrl.FirstHalfCtrl.EventOnFormationDescButtonClick += OnFormationDescButtonClick;
		}
		if (m_uiCtrlArray.Length != 0)
		{
			m_skillDescCtrl = m_uiCtrlArray[1] as SkillDescUIController;
		}
		if (m_skillDescCtrl != null)
		{
			m_skillDescCtrl.EventOnSkillDescCloseBtnClick += OnBossDetailSkillPanelClose;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[2] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject p1) => p1.name == "Root");
			if (!(gameObject == null))
			{
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardSceneController>(gameObject);
			}
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshPanel))
		{
			return;
		}
		m_roundInfo = GameStaticVar.gamePlayer._0024EhD();
		if (m_halfPartId == m_roundInfo.FirstHalfConfId || m_halfPartId == m_roundInfo.SecondHalfConfId)
		{
			return;
		}
		bool flag = true;
		foreach (int battleAchId in ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(m_roundInfo.FirstBattlePoolId).BattleAchIds)
		{
			if (!m_roundInfo.FirstHalfAchievementIds.Contains(battleAchId))
			{
				flag = false;
				break;
			}
		}
		m_halfPartId = ((m_roundInfo.FirstHalfPass & flag) ? m_roundInfo.SecondHalfConfId : m_roundInfo._0024geb().ID);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			WorldMapUtil.HideScene();
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.SetActor(m_roundInfo, m_halfPartId);
			m_sceneCtrl.UpdateSceneOverlay();
		}
		m_mainCtrl.UpdatePanel(m_roundInfo, m_halfPartId, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnBackButtonClick");
		WorldMapUtil.ShowScene();
		ReturnPrevUITask();
		Stop();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AbysslChallengeNewHard);
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnQuickCb");
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnBattleButtonClick");
		SoulAbyssNewHardUtil.StartBattle(m_roundInfo, m_halfPartId);
	}

	private void OnSweepButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnSweepButtonClick");
		int p2 = GameStaticVar.gamePlayer._0024ghD();
		if (!GameStaticVar.gamePlayer._0024IhD(p2, out var p3) && p3 != 2005 && p3 != 15106)
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
		}
		else
		{
			SoulAbyssNewHardSweepUITask.StartUITask(ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepGroupId);
		}
	}

	private void OnBuffDescCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnBuffDescCloseButtonClick");
		m_mainCtrl.ShowOrHideBuffDescPanel(p1: false, p2: false);
	}

	private void OnBuffItemClick(int p1, GameObject p2)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnBuffItemClick");
		m_mainCtrl.UpdateBuffDescPanel(p1, p2);
	}

	private void OnBossDetailButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnBossDetailButtonClick");
		ConfigDataAbysslChallengeHalfPartInfo configDataAbysslChallengeHalfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(m_halfPartId);
		ConfigDataAbysslChallengeBattleSceneInfo configDataAbysslChallengeBattleSceneInfo = null;
		if (configDataAbysslChallengeHalfPartInfo.IsFirstHalf)
		{
			ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(m_roundInfo.FirstBattlePoolId);
			configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(configDataAbysslChallengeBattlePoolInfo.BattleSceneId);
		}
		else
		{
			configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(m_roundInfo.SecondBattleSceneId);
		}
		if (configDataAbysslChallengeBattleSceneInfo != null)
		{
			SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 1) ? m_layerArray[1] : null);
			if (sceneLayerBase != null && sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
			m_skillDescCtrl.SkillDescUpdateAndShow(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataAbysslChallengeBattleSceneInfo.CharId), p2: true, p3: false);
		}
	}

	private void OnBossDetailSkillPanelClose()
	{
		SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 1) ? m_layerArray[1] : null);
		if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(sceneLayerBase);
		}
	}

	private void OnRankButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnRankButtonClick");
		SoulAbyssRankNewHardUITask.StartNewHardUITask(m_currIntent);
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnEquipSeparatorBtnClick");
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard);
		if (m_halfPartId == m_roundInfo.SecondHalfConfId)
		{
			equipSeparatorData.OrderFirstCharIds = m_roundInfo.SecondFormationCharIds.FindAll((int num) => num != 0);
		}
		EquipSeparatorMainUITask.StartUITask(m_currIntent, equipSeparatorData, null);
	}

	private void OnFirstHalfButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnFirstHalfButtonClick");
		if (m_roundInfo._0024geb().ID != m_halfPartId)
		{
			m_halfPartId = m_roundInfo._0024geb().ID;
			StartUpdatePipeLine();
		}
	}

	private void OnLastHalfButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnLastHalfButtonClick");
		if (m_roundInfo._0024Geb().ID != m_halfPartId)
		{
			m_halfPartId = m_roundInfo._0024Geb().ID;
			StartUpdatePipeLine();
		}
	}

	private void OnLastHalfFormationHeroItemClick(int p1)
	{
		Debug.Log("SoulAbyssNewHardUITask.OnLastHalfFormationHeroItemClick");
		SoulAbyssNewHardCharacterSelectPanelUITask.StartUITask(p1, () =>
		{
			m_mainCtrl.LastHalfCtrl.RefreshFormationInfo(m_roundInfo);
		});
	}

	private void OnFormationDescButtonClick()
	{
		Debug.Log("SoulAbyssNewHardUITask.OnAssistItemClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AbysslChallengeNewHardFormationDesc);
	}

	private void OnAbysslChallengeNewGlobalInfoUpdateNtf(int p1)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshPanel);
		m_halfPartId = 0;
		StartUpdatePipeLine();
		EquipSeparatorWrapper.SendEnterEquipSeparator(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard);
	}

	private void OnAbysslChallengeNewHardSweepAck(int p1, List<BagItem> p2, List<BagItem> p3)
	{
		m_mainCtrl.LastHalfCtrl.RefreshChallengeInfo(m_roundInfo);
	}

	private void OnAbyssChallengeNewHardSetCharOfPosAck(int p1)
	{
		if (!ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(m_halfPartId).IsFirstHalf)
		{
			m_mainCtrl.LastHalfCtrl.RefreshFormationInfo(m_roundInfo);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_halfPartId = uIIntentCustom.GetStructParam<int>(ParamKey_HalfPartId);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnAbysslChallengeNewHardRoundSync += OnAbysslChallengeNewGlobalInfoUpdateNtf;
		m_playerContext.EventOnAbysslChallengeNewHardSweepAck += OnAbysslChallengeNewHardSweepAck;
		m_playerContext.EventOnAbysslChallengeNewHardSetCharOfPosAck += OnAbyssChallengeNewHardSetCharOfPosAck;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnAbysslChallengeNewHardRoundSync -= OnAbysslChallengeNewGlobalInfoUpdateNtf;
		m_playerContext.EventOnAbysslChallengeNewHardSweepAck -= OnAbysslChallengeNewHardSweepAck;
		m_playerContext.EventOnAbysslChallengeNewHardSetCharOfPosAck -= OnAbyssChallengeNewHardSetCharOfPosAck;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuRuTa");
	}
}
