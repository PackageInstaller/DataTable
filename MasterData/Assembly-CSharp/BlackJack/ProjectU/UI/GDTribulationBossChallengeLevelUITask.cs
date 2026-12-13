using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeLevelUITask(string _1) : UITask(typeof(GDTribulationBossChallengeLevelUITask).Name)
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

	public static GDTribulationBossChallengeLevelUITask StartUITask(UIIntent _1, int _1, int _1, List<int> _1, bool _1 = true)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationBossChallengeLevelUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam(ParamKey_LevelId, _1);
		uIIntentReturnable.SetParam(ParamKey_LevelIdList, _1);
		uIIntentReturnable.SetParam(ParamKey_ShowLevelChangeButton, _1);
		GDTribulationBossChallengeLevelUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as GDTribulationBossChallengeLevelUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationBossChallengeLevelUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			PlayUIProcess(m_mainCtrl.GetItemsShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnAchievementButtonClick(UIControllerBase _1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnAchievementButtonClick");
		ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(m_levelId);
		AchievementUITask.Show(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationBossBattleInfo.HardBattleID));
	}

	private void OnPreButtonClick(UIControllerBase _1)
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

	private void OnNextButtonClick(UIControllerBase _1)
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

	private void OnRecordItemResetButtonClick(int _1, int _1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnRecordItemResetButtonClick");
		Action action = () =>
		{
			GDBattleRecordResetNetTask gDBattleRecordResetNetTask = new GDBattleRecordResetNetTask(m_entryId, _1, _1);
			Action<GDBattleRecordResetNetTask> action2 = (GDBattleRecordResetNetTask gDBattleRecordResetNetTask2) =>
			{
				if (gDBattleRecordResetNetTask2 != null && gDBattleRecordResetNetTask2.Result == 0)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.RefreshLevelInfo);
					StartUpdatePipeLine();
				}
			};
			gDBattleRecordResetNetTask.Send(action2);
		};
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GDTBattleRecordResetTip), action, null);
	}

	private void OnNormalBattleButtonClick(int _1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnNormalBattleButtonClick");
		ConfigDataGDTribulationBossBattleInfo levelConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(_1);
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, _1);
		Action<GDBattleStartNetTask> action = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(levelConfig.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappeningWithOncePerformance(BattleType.BattleType_GDTribulation, levelConfig.NormalBattleID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBossBattleReturnIntent(m_entryId);
			}
		};
		gDBattleStartNetTask.Send(action);
	}

	private void OnChallengeBattleButtonClick(int _1)
	{
		Debug.Log("GDTribulationBossChallengeLevelUITask.OnChallengeBattleButtonClick");
		ConfigDataGDTribulationBossBattleInfo levelConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(_1);
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_entryId, _1, 2);
		Action<GDBattleStartNetTask> action = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(levelConfig.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappeningWithOncePerformance(BattleType.BattleType_GDTribulation, levelConfig.HardBattleID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBossBattleReturnIntent(m_entryId);
			}
		};
		gDBattleStartNetTask.Send(action);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
