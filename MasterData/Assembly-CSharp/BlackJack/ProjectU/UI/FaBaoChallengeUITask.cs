using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeUITask(string p1) : UITask(p1)
{
	private FaBaoChallengeUIController m_mainCtrl;

	private int m_levelDifficulty;

	private int m_levelNumber;

	private List<int> m_difficultyLevels = new List<int>();

	private Dictionary<int, List<int>> m_difficultyId2LevelIds = new Dictionary<int, List<int>>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoChallengeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaoJianZhengFengPrefab_ABS/BaoJianMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoChallengeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoChallengeUIController"),
			m_ctrlName = "FaBaoChallengeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		if (FaBaoChallengeUtil.CanOpen())
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FaBaoChallengeUITask).Name);
			UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2);
		}
	}

	public static UITask StartUITask(UIIntent p1, int p2, int p3, Action<bool> p4 = null)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FaBaoChallengeUITask).Name);
		uIIntentReturnable.SetParam("ld", p2);
		uIIntentReturnable.SetParam("ln", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as FaBaoChallengeUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FaBaoChallengeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplianButtonClick);
			m_mainCtrl.SetButtonClickListener("m_skillBtn", OnSkillButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipBtn", OnEquipButtonClick);
			m_mainCtrl.SetButtonClickListener("m_achieveBtn", OnAchieveButtonClick);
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
		m_difficultyLevels.Clear();
		m_difficultyId2LevelIds.Clear();
		foreach (int curActivityLevelId in FaBaoChallengeUtil.GetCurActivityLevelIds())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(curActivityLevelId);
			if (configDataFaBaoChallengeLevelInfo != null)
			{
				if (!m_difficultyLevels.Contains(configDataFaBaoChallengeLevelInfo.LevelDifficulty))
				{
					m_difficultyLevels.Add(configDataFaBaoChallengeLevelInfo.LevelDifficulty);
				}
				if (!m_difficultyId2LevelIds.ContainsKey(configDataFaBaoChallengeLevelInfo.LevelDifficulty))
				{
					m_difficultyId2LevelIds.set_Item(configDataFaBaoChallengeLevelInfo.LevelDifficulty, new List<int>());
				}
				if (!m_difficultyId2LevelIds.get_Item(configDataFaBaoChallengeLevelInfo.LevelDifficulty).Contains(configDataFaBaoChallengeLevelInfo.ID))
				{
					m_difficultyId2LevelIds.get_Item(configDataFaBaoChallengeLevelInfo.LevelDifficulty).Add(configDataFaBaoChallengeLevelInfo.ID);
				}
			}
		}
		m_difficultyLevels.Sort();
		foreach (KeyValuePair<int, List<int>> difficultyId2LevelId in m_difficultyId2LevelIds)
		{
			difficultyId2LevelId.Value.Sort(LevelInfoSortFun);
		}
		if (m_levelDifficulty <= 0 && m_difficultyLevels.Count > 0)
		{
			int num = GameStaticVar.gamePlayer._0024wjD();
			m_levelDifficulty = ((num <= m_difficultyLevels.get_Item(0)) ? m_difficultyLevels.get_Item(0) : m_difficultyLevels.get_Item(m_difficultyLevels.Count - 1));
			for (int i = 0; i < m_difficultyLevels.Count - 1; i++)
			{
				if (m_difficultyLevels.get_Item(i) <= num && m_difficultyLevels.get_Item(i + 1) > num)
				{
					m_levelDifficulty = m_difficultyLevels.get_Item(i);
				}
			}
		}
		FaBaoChallengeUtil.UpdateLocalOpenRedMark();
	}

	private int LevelInfoSortFun(int p1, int p2)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(p1);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(p2);
		if (configDataFaBaoChallengeLevelInfo == null || configDataFaBaoChallengeLevelInfo2 == null)
		{
			return 0;
		}
		return configDataFaBaoChallengeLevelInfo.LevelNumber - configDataFaBaoChallengeLevelInfo2.LevelNumber;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_levelDifficulty, m_difficultyLevels, m_difficultyId2LevelIds);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(OperationalActivityType.OperationalActivityType_FaBaoChallenge);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnExplianButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_FaBaoChallenge);
	}

	private void OnAchieveButtonClick(UIControllerBase p1)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(FaBaoChallengeUtil.GetCurrActivityId());
		if (configDataFaBaoChallengeActivityInfo != null)
		{
			CommonActivityAchievementUITask.StartUITask(m_currIntent, configDataFaBaoChallengeActivityInfo.MissionIds, () =>
			{
				m_mainCtrl.UpdateRedMark();
			}, null, null, p6: true);
		}
	}

	private void OnEquipButtonClick(UIControllerBase p1)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(OperationalActivityType.OperationalActivityType_FaBaoChallenge, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnSkillButtonClick(UIControllerBase p1)
	{
		if (FaBaoChallengeUtil.CanOpen())
		{
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(FaBaoChallengeUtil.GetCurrActivityId());
			if (configDataFaBaoChallengeActivityInfo != null)
			{
				SkillTypeEnum skillType = SBSectMechanismUIUtil.GetSkillType(configDataFaBaoChallengeActivityInfo.MonsterSkill);
				CommonSkillDescUITask.StartUITask(configDataFaBaoChallengeActivityInfo.MonsterSkill, skillType);
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_levelDifficulty = uIIntentCustom.GetStructParam<int>("ld");
			m_levelNumber = uIIntentCustom.GetStructParam<int>("ln");
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_MoZhiDao");
	}
}
