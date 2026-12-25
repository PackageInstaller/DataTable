using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeLevelUITask(string p1) : UITask(typeof(GDTribulationBossChallengeLevelUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshLevelInfo
	}

	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_LevelId = "LevelId";

	private static string ParamKey_LevelIdList = "LevelIdList";

	private static string ParamKey_ShowLevelChangeButton = "ShowLevelChangeButton";

	private int m_entryId;

	private int m_levelId;

	private List<int> m_levelIdList;

	private GDTribulationBossChallengeLevelUIController m_mainCtrl;

	private bool m_showLevelChangeButton;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationBossChallengeLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiBossDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationBossChallengeLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationBossChallengeLevelUIController"),
			m_ctrlName = "GDTribulationBossChallengeLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationBossChallengeLevelUITask StartUITask(UIIntent p1, int p2, int p3, List<int> p4, bool p5 = true)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationBossChallengeLevelUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelId, p3);
		uIIntentReturnable.SetParam(ParamKey_LevelIdList, p4);
		uIIntentReturnable.SetParam(ParamKey_ShowLevelChangeButton, p5);
		GDTribulationBossChallengeLevelUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as GDTribulationBossChallengeLevelUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationBossChallengeLevelUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_preLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_nextLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", null);
			m_mainCtrl.EventOnLevelItemResetButtonClick -= OnRecordItemResetButtonClick;
			m_mainCtrl.EventOnLevelItemNormalBattleButtonClick -= OnNormalBattleButtonClick;
			m_mainCtrl.EventOnLevelItemChallengeBattleButtonClick -= OnChallengeBattleButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationBossChallengeLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_preLevelButton", OnPreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_nextLevelButton", OnNextButtonClick);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", OnAchievementButtonClick);
			m_mainCtrl.EventOnLevelItemResetButtonClick += OnRecordItemResetButtonClick;
			m_mainCtrl.EventOnLevelItemNormalBattleButtonClick += OnNormalBattleButtonClick;
			m_mainCtrl.EventOnLevelItemChallengeBattleButtonClick += OnChallengeBattleButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshLevelInfo);
		}
	}

	protected override void UpdateView()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshLevelInfo))
		{
			m_mainCtrl.UpdatePanel(m_entryId, m_levelId);
			m_mainCtrl.UpdateLevelChangeButton(m_showLevelChangeButton);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			PlayUIProcess(m_mainCtrl.GetItemsShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnAchievementButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnAchievementButtonClick");
		ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(m_levelId);
		AchievementUITask.Show(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationBossBattleInfo.HardBattleID));
	}

	private void OnPreButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnPreButtonClick");
		if (m_showLevelChangeButton)
		{
			int num = m_levelIdList.IndexOf(m_levelId);
			num = (num - 1 + m_levelIdList.Count) % m_levelIdList.Count;
			m_levelId = m_levelIdList.get_Item(num);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshLevelInfo);
			StartUpdatePipeLine();
		}
	}

	private void OnNextButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnNextButtonClick");
		if (m_showLevelChangeButton)
		{
			int num = m_levelIdList.IndexOf(m_levelId);
			num = (num + 1) % m_levelIdList.Count;
			m_levelId = m_levelIdList.get_Item(num);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshLevelInfo);
			StartUpdatePipeLine();
		}
	}

	private void OnRecordItemResetButtonClick(int p1, int p2)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnRecordItemResetButtonClick");
		Action p3 = () =>
		{
			GDBattleRecordResetNetTask gDBattleRecordResetNetTask = new GDBattleRecordResetNetTask(m_entryId, p1, p2);
			Action<GDBattleRecordResetNetTask> p4 = (GDBattleRecordResetNetTask gDBattleRecordResetNetTask2) =>
			{
				if (gDBattleRecordResetNetTask2 != null && gDBattleRecordResetNetTask2.Result == 0)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.RefreshLevelInfo);
					StartUpdatePipeLine();
				}
			};
			gDBattleRecordResetNetTask.Send(p4);
		};
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTBattleRecordResetTip), p3, null);
	}

	private void OnNormalBattleButtonClick(int p1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnNormalBattleButtonClick");
		ConfigDataGDTribulationBossBattleInfo levelConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(p1);
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, p1);
		Action<GDBattleStartNetTask> p2 = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(levelConfig.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappeningWithOncePerformance(BattleType.BattleType_GDTribulation, levelConfig.NormalBattleID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBossBattleReturnIntent(m_entryId);
			}
		};
		gDBattleStartNetTask.Send(p2);
	}

	private void OnChallengeBattleButtonClick(int p1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnChallengeBattleButtonClick");
		ConfigDataGDTribulationBossBattleInfo levelConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(p1);
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, p1, 2);
		Action<GDBattleStartNetTask> p2 = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(levelConfig.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappeningWithOncePerformance(BattleType.BattleType_GDTribulation, levelConfig.HardBattleID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBossBattleReturnIntent(m_entryId);
			}
		};
		gDBattleStartNetTask.Send(p2);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_levelId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelId);
			m_levelIdList = uIIntentCustom.GetClassParam<List<int>>(ParamKey_LevelIdList);
			m_showLevelChangeButton = uIIntentCustom.GetStructParam<bool>(ParamKey_ShowLevelChangeButton);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
