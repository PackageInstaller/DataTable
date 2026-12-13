using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AchievementUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AchievementUILayer",
			m_layerResPath = ConstDefine.m_achievementResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AchievementUIController"),
			m_ctrlName = "AchievementUIController"
		}
	};

	private AchievementUIController m_ctrl;

	private ConfigDataBattleSceneInfo m_sceneInfo;

	private bool m_bShowNum;

	private BattleType m_battleType;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void Show(ConfigDataBattleSceneInfo _1, bool _1 = true, BattleType _1 = BattleType.BattleType_None)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(AchievementUITask).Name);
		uIIntentCustom.SetParam("SceneInfo", _1);
		uIIntentCustom.SetParam("bShowNum", _1);
		uIIntentCustom.SetParam("BattleType", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(AchievementUITask).Name, _1: false) is AchievementUITask achievementUITask)
		{
			if (!achievementUITask.m_isOpeningUI)
			{
				achievementUITask.Pause();
			}
			else
			{
				achievementUITask.m_isNeedCloseOnPostUpdateViewEnd = true;
			}
		}
	}

	public AchievementUITask(string _1)
		: base(_1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as AchievementUIController;
		if (m_ctrl != null)
		{
			AchievementUIController ctrl = m_ctrl;
			ctrl.actionOnEnd = (Action<IBattleResultProcess>)Delegate.Combine(ctrl.actionOnEnd, new Action<IBattleResultProcess>(OnCloseEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_ctrl != null)
		{
			AchievementUIController ctrl = m_ctrl;
			ctrl.actionOnEnd = (Action<IBattleResultProcess>)Delegate.Remove(ctrl.actionOnEnd, new Action<IBattleResultProcess>(OnCloseEnd));
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_sceneInfo = _1.GetClassParam<ConfigDataBattleSceneInfo>("SceneInfo");
		m_bShowNum = _1.GetStructParam<bool>("bShowNum");
		m_battleType = _1.GetStructParam<BattleType>("BattleType");
	}

	private void OnCloseEnd(IBattleResultProcess _1)
	{
		Pause();
	}

	protected override void UpdateView()
	{
		m_ctrl.UpdateView(m_sceneInfo, null, m_bShowNum, _1: true, m_battleType);
		m_ctrl.StartProcess();
	}
}
