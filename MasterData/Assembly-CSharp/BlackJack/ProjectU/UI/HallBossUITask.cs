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

public class HallBossUITask(string _1) : UITask(typeof(HallBossUITask).Name)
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

	public static bool IsHallBossOpen(bool _1 = false)
	{
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_SouShenGuildHallBoss, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenGuildHallBoss);
			}
			return false;
		}
		foreach (SouShenBossChallengeInfo item in GameStaticVar.gamePlayer._0024ABD())
		{
			if (item.Unlocked)
			{
				return true;
			}
		}
		if (_1)
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenGuildHallBoss);
		}
		return false;
	}

	public static void StartUITask(UIIntent _1)
	{
		if (IsHallBossOpen(_1: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HallBossUITask).Name);
			UIManager.Instance.StartUITask(uIIntentReturnable);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		foreach (SouShenBossChallengeInfo item in GameStaticVar.gamePlayer._0024ABD())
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("HallBossUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnChallengeButtonClick(UIControllerBase _1)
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

	private void OnBossTabItemClick(int _1)
	{
		Debug.Log("HallBossUITask.OnBossTabItemClick");
		if (_1 != m_bossChallengeId)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = m_bossChallengeInfoList.Find((SouShenBossChallengeInfo souShenBossChallengeInfo2) => souShenBossChallengeInfo2.Id == _1);
			if (souShenBossChallengeInfo != null && souShenBossChallengeInfo.Unlocked)
			{
				m_bossChallengeId = _1;
				StartUpdatePipeLine();
			}
		}
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1)
	{
		Debug.Log("HallBossUITask.OnSkillItemClick");
		if (_1.SkillId > 0)
		{
			CommonSkillDescUITask.StartUITask(_1.SkillId, _1.SkillType);
		}
	}

	private void OnTalentItemClick(UIControllerBase _1)
	{
		Debug.Log("HallBossUITask.OnTalentItemClick");
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(m_bossChallengeId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenBossChallengeInfo.ShowBossId);
		if (configDataCharacterInfo.StarSkillIdList.Count > 0)
		{
			CommonSkillDescUITask.StartUITask(configDataCharacterInfo.StarSkillIdList.get_Item(0), SkillTypeEnum.PassiveSkill);
		}
	}

	private void OnAchievementButtonClick(UIControllerBase _1)
	{
		Debug.Log("HallBossUITask.OnAchievementButtonClick");
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(m_bossChallengeId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSouShenBossChallengeInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
