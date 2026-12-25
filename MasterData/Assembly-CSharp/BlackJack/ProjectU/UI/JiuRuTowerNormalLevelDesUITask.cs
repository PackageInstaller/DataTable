using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerNormalLevelDesUITask(string p1) : JiuRuTowerLevelDescBaseUITask(p1)
{
	private JiuRuTowerNormalLevelDesUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuTowerNormalLevelDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaSideFightUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerNormalLevelDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuTowerNormalLevelDesUIController"),
			m_ctrlName = "JiuRuTowerNormalLevelDesUIController"
		}
	};

	public static string TaskName = "JiuRuTowerNormalLevelDesUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(JiuruTowerType p1, int p2)
	{
		if (!JiuRuTowerUtil.IsJiuRuTowerOpen())
		{
			Debug.LogError("JiuRuTowerNormalLevelDesUITask.StartUITask JiuRuTowerUITask is not running");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, TaskName);
		uIIntentReturnable.SetParam("LevelId", p2);
		uIIntentReturnable.SetParam("TowerType", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is JiuRuTowerNormalLevelDesUITask))
		{
			Debug.LogError("JiuRuTowerNormalLevelDesUITask.StartUITask start fail");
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
		_ = m_baseCtrl != null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuTowerNormalLevelDesUIController;
		}
		_ = m_mainCtrl != null;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_curLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
	}

	protected override void UpdateView()
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		m_mainCtrl.UpdatePanel(m_curLevelId, m_towerType);
		m_mainCtrl.UpdateAffixDescPanel(configDataJiuruTowerLevelInfo.AffixIdList, m_towerType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_baseCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuTowerLevelDescBaseUITask.OnBattleButtonClick");
		SendBattleStartNetTask(m_towerType, m_curLevelId, 0, m_curLevelInfo.BattleSceneId);
	}

	protected new virtual void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			base.InitPipeLineCtx(p1);
		}
	}
}
