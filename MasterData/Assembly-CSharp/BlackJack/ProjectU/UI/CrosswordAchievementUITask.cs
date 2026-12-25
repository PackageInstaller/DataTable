using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CrosswordAchievementUITask(string p1) : UITask(typeof(CrosswordAchievementUITask).Name)
{
	private CrosswordAchievementUIController m_mainCtrl;

	private ConfigDataBattleSceneInfo m_sceneInfo;

	private bool m_bShowNum;

	private BattleType m_battleType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CrosswordAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/XunZiAchievenmentUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CrosswordAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordAchievementUIController"),
			m_ctrlName = "CrosswordAchievementUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CrosswordAchievementUITask StartUITask(ConfigDataBattleSceneInfo p1, bool p2 = true, BattleType p3 = BattleType.BattleType_None)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CrosswordAchievementUITask).Name);
		uIIntentCustom.SetParam("SceneInfo", p1);
		uIIntentCustom.SetParam("bShowNum", p2);
		uIIntentCustom.SetParam("BattleType", p3);
		CrosswordAchievementUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CrosswordAchievementUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordAchievementUITask failed.");
		}
		return obj;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(CrosswordAchievementUITask).Name, p2: false) is CrosswordAchievementUITask crosswordAchievementUITask)
		{
			if (!crosswordAchievementUITask.m_isOpeningUI)
			{
				crosswordAchievementUITask.Pause();
			}
			else
			{
				crosswordAchievementUITask.m_isNeedCloseOnPostUpdateViewEnd = true;
			}
		}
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
			CrosswordAchievementUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnEnd = (Action<IBattleResultProcess>)Delegate.Remove(mainCtrl.actionOnEnd, new Action<IBattleResultProcess>(OnCloseEnd));
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CrosswordAchievementUIController;
		}
		if (m_mainCtrl != null)
		{
			CrosswordAchievementUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnEnd = (Action<IBattleResultProcess>)Delegate.Combine(mainCtrl.actionOnEnd, new Action<IBattleResultProcess>(OnCloseEnd));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_sceneInfo, null, m_bShowNum, p4: true, m_battleType);
		m_mainCtrl.StartProcess();
	}

	private void OnCloseEnd(IBattleResultProcess p1)
	{
		Pause();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_sceneInfo = uIIntentCustom.GetClassParam<ConfigDataBattleSceneInfo>("SceneInfo");
			m_bShowNum = uIIntentCustom.GetStructParam<bool>("bShowNum");
			m_battleType = uIIntentCustom.GetStructParam<BattleType>("BattleType");
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
