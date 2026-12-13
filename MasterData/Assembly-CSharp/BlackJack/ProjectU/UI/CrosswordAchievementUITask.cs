using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CrosswordAchievementUITask(string _1) : UITask(typeof(CrosswordAchievementUITask).Name)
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

	public static CrosswordAchievementUITask StartUITask(ConfigDataBattleSceneInfo _1, bool _1 = true, BattleType _1 = BattleType.BattleType_None)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CrosswordAchievementUITask).Name);
		uIIntentCustom.SetParam("SceneInfo", _1);
		uIIntentCustom.SetParam("bShowNum", _1);
		uIIntentCustom.SetParam("BattleType", _1);
		CrosswordAchievementUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as CrosswordAchievementUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordAchievementUITask failed.");
		}
		return obj;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(CrosswordAchievementUITask).Name, _1: false) is CrosswordAchievementUITask crosswordAchievementUITask)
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
		m_mainCtrl.UpdateView(m_sceneInfo, null, m_bShowNum, _1: true, m_battleType);
		m_mainCtrl.StartProcess();
	}

	private void OnCloseEnd(IBattleResultProcess _1)
	{
		Pause();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
