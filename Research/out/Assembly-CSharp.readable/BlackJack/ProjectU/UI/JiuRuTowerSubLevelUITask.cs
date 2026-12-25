using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSubLevelUITask(string p1) : JiuRuTowerLevelDescBaseUITask(p1)
{
	private JiuRuTowerSubLevelUIController m_mainCtrl;

	private int m_subLevelId;

	private List<int> m_subLevelIdList;

	private List<int> m_characterIdList = new List<int>();

	private const string ParamKey_SubLevelId = "SubLevelId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuTowerSubLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaMainFightUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerSubLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuTowerSubLevelUIController"),
			m_ctrlName = "JiuRuTowerSubLevelUIController"
		}
	};

	public static string TaskName = "JiuRuTowerSubLevelUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(JiuruTowerType p1, int p2, int p3)
	{
		if (!JiuRuTowerUtil.IsJiuRuTowerOpen())
		{
			Debug.LogError("JiuRuTowerSubLevelUITask.StartUITask JiuRuTowerUITask is not running");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, TaskName);
		uIIntentReturnable.SetParam("LevelId", p2);
		uIIntentReturnable.SetParam("TowerType", p1);
		uIIntentReturnable.SetParam("SubLevelId", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is JiuRuTowerSubLevelUITask))
		{
			Debug.LogError("JiuRuTowerSubLevelUITask.StartUITask start fail");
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
		if (m_baseCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_nextLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_preLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_resetButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuTowerSubLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_nextLevelButton", OnNextLevelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_preLevelButton", OnPreLevelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetButtonClick);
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
			base.UpdateDataCache();
			m_subLevelIdList = m_curLevelInfo.SubLevelList;
		}
		m_characterIdList.Clear();
		Dictionary<int, JiuruTowerFormationInfo> dictionary = m_playerContext.GamePlayer._0024jBe();
		JiuruTowerFormationInfo value = null;
		dictionary.TryGetValue(m_subLevelId, out value);
		if (value != null)
		{
			m_characterIdList.AddRange(value.Formations);
		}
	}

	protected override void UpdateView()
	{
		ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(m_subLevelId);
		m_mainCtrl.UpdatePanel(m_curLevelId, m_subLevelId, m_towerType, m_characterIdList);
		m_mainCtrl.UpdateButtonGroup(m_subLevelId, m_subLevelIdList);
		m_mainCtrl.UpdateAffixDescPanel(configDataJiuruSubLevelInfo.AffixIdList, m_towerType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnNextLevelButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerSubLevelUITask.OnNextLevelButtonClick");
		int num = m_subLevelIdList.IndexOf(m_subLevelId);
		if (num < m_subLevelIdList.Count - 1 && num >= 0)
		{
			m_subLevelId = m_subLevelIdList.get_Item(num + 1);
			StartUpdatePipeLine();
		}
	}

	private void OnPreLevelButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerSubLevelUITask.OnPreLevelButtonClick");
		int num = m_subLevelIdList.IndexOf(m_subLevelId);
		if (num > 0 && num < m_subLevelIdList.Count)
		{
			m_subLevelId = m_subLevelIdList.get_Item(num - 1);
			StartUpdatePipeLine();
		}
	}

	private void OnResetButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerSubLevelUITask.OnResetButtonClick");
		if (JiuRuTowerUtil.IsLevelClear(m_curLevelId))
		{
			Debug.LogErrorFormat("JiuRuTowerSubLevelUITask.OnResetButtonClick level Clear LevelId : {0}", m_curLevelId);
			return;
		}
		List<int> lockedCharacterIdListBySubLevelId = JiuRuTowerUtil.GetLockedCharacterIdListBySubLevelId(m_subLevelId);
		if (lockedCharacterIdListBySubLevelId == null || lockedCharacterIdListBySubLevelId.Count <= 0)
		{
			return;
		}
		JiuRuTowerResetSubLevelFormationNetTask jiuRuTowerResetSubLevelFormationNetTask = new JiuRuTowerResetSubLevelFormationNetTask(m_subLevelId);
		jiuRuTowerResetSubLevelFormationNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is JiuRuTowerResetSubLevelFormationNetTask jiuRuTowerResetSubLevelFormationNetTask2))
			{
				Debug.LogError($"JiuRuTowerResetSubLevelFormationNetTask networkError {task.GetType().Name}");
			}
			else if (jiuRuTowerResetSubLevelFormationNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(jiuRuTowerResetSubLevelFormationNetTask2.Result);
			}
			else
			{
				StartUpdatePipeLine();
			}
		};
		jiuRuTowerResetSubLevelFormationNetTask.Start();
	}

	protected override void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnBattleButtonClick");
		ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(m_subLevelId);
		SendBattleStartNetTask(m_towerType, m_curLevelId, m_subLevelId, configDataJiuruSubLevelInfo.BattleSceneId);
	}

	protected new virtual void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			base.InitPipeLineCtx(p1);
			m_subLevelId = uIIntentCustom.GetStructParam<int>("SubLevelId");
		}
	}
}
