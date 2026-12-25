using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class HallBossUITask(string p1) : UITask(typeof(HallBossUITask).Name)
{
	protected HallBossUIController m_mainCtrl;

	private List<SouShenBossChallengeInfo> m_bossChallengeInfoList = new List<SouShenBossChallengeInfo>();

	private int m_bossChallengeId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HallBossUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodChallengeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HallBossUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HallBossUIController"),
			m_ctrlName = "HallBossUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsHallBossOpen(bool p1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShenGuildHallBoss, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenGuildHallBoss);
			}
			return false;
		}
		foreach (SouShenBossChallengeInfo item in GameStaticVar.gamePlayer._0024CCD())
		{
			if (item.Unlocked)
			{
				return true;
			}
		}
		if (p1)
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenGuildHallBoss);
		}
		return false;
	}

	public static void StartUITask(UIIntent p1)
	{
		if (IsHallBossOpen(p1: true))
		{
			UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(HallBossUITask).Name);
			UIManager.Instance.StartUITask(p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_challengeButton", null);
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_talentButton", null);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", null);
			HallBossUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnTabItemClick = (Action<int>)Delegate.Remove(mainCtrl.EventOnTabItemClick, new Action<int>(OnBossTabItemClick));
			HallBossUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnSkillItemClick = (Action<CharacterSkillItemUIController>)Delegate.Remove(mainCtrl2.EventOnSkillItemClick, new Action<CharacterSkillItemUIController>(OnSkillItemClick));
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HallBossUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_challengeButton", OnChallengeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_talentButton", OnTalentItemClick);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
			HallBossUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnTabItemClick = (Action<int>)Delegate.Combine(mainCtrl.EventOnTabItemClick, new Action<int>(OnBossTabItemClick));
			HallBossUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnSkillItemClick = (Action<CharacterSkillItemUIController>)Delegate.Combine(mainCtrl2.EventOnSkillItemClick, new Action<CharacterSkillItemUIController>(OnSkillItemClick));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_bossChallengeInfoList.Clear();
		foreach (SouShenBossChallengeInfo item in GameStaticVar.gamePlayer._0024CCD())
		{
			if (item.CanDisplay)
			{
				m_bossChallengeInfoList.Add(item);
			}
		}
		m_bossChallengeId = ((m_bossChallengeInfoList.Count > 0) ? m_bossChallengeInfoList.get_Item(0).Id : 0);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_bossChallengeInfoList);
		}
		m_mainCtrl.UpdatePanel(m_bossChallengeInfoList, m_bossChallengeId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("HallBossUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnChallengeButtonClick(UIControllerBase p1)
	{
		Debug.Log("HallBossUITask.OnChallengeButtonClick");
		SouShenBossChallengeStartBattleNetTask souShenBossChallengeStartBattleNetTask = new SouShenBossChallengeStartBattleNetTask(m_bossChallengeId);
		souShenBossChallengeStartBattleNetTask.EventOnStop += (Task task) =>
		{
			if (task is SouShenBossChallengeStartBattleNetTask souShenBossChallengeStartBattleNetTask2)
			{
				if (souShenBossChallengeStartBattleNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(souShenBossChallengeStartBattleNetTask2.Result);
				}
				else
				{
					SouShenUIUtility.StartSouShenBattle(ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(m_bossChallengeId).BattleSceneId, SouShenUIUtility.CancelBattle);
				}
			}
		};
		souShenBossChallengeStartBattleNetTask.Start();
	}

	private void OnBossTabItemClick(int p1)
	{
		Debug.Log("HallBossUITask.OnBossTabItemClick");
		if (p1 != m_bossChallengeId)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = m_bossChallengeInfoList.Find((SouShenBossChallengeInfo souShenBossChallengeInfo2) => souShenBossChallengeInfo2.Id == p1);
			if (souShenBossChallengeInfo != null && souShenBossChallengeInfo.Unlocked)
			{
				m_bossChallengeId = p1;
				StartUpdatePipeLine();
			}
		}
	}

	private void OnSkillItemClick(CharacterSkillItemUIController p1)
	{
		Debug.Log("HallBossUITask.OnSkillItemClick");
		if (p1.SkillId > 0)
		{
			CommonSkillDescUITask.StartUITask(p1.SkillId, p1.SkillType);
		}
	}

	private void OnTalentItemClick(UIControllerBase p1)
	{
		Debug.Log("HallBossUITask.OnTalentItemClick");
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(m_bossChallengeId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenBossChallengeInfo.ShowBossId);
		if (configDataCharacterInfo.StarSkillIdList.Count > 0)
		{
			CommonSkillDescUITask.StartUITask(configDataCharacterInfo.StarSkillIdList.get_Item(0), SkillTypeEnum.PassiveSkill);
		}
	}

	private void OnAchievementButtonClick(UIControllerBase p1)
	{
		Debug.Log("HallBossUITask.OnAchievementButtonClick");
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(m_bossChallengeId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSouShenBossChallengeInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
