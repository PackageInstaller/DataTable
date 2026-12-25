using System;
using System.Collections.Generic;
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

	private List<ConfigDataBattleAchievementInfo> m_achievementInfos;

	private bool m_bShowNum;

	private BattleType m_battleType;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void ShowAchievements(List<ConfigDataBattleAchievementInfo> p1, bool p2 = true)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(AchievementUITask).Name);
		uIIntentCustom.SetParam("AchievementInfos", p1);
		uIIntentCustom.SetParam("bShowNum", p2);
		uIIntentCustom.SetParam("BattleType", BattleType.BattleType_None);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void Show(ConfigDataBattleSceneInfo p1, bool p2 = true, BattleType p3 = BattleType.BattleType_None)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(AchievementUITask).Name);
		uIIntentCustom.SetParam("SceneInfo", p1);
		uIIntentCustom.SetParam("bShowNum", p2);
		uIIntentCustom.SetParam("BattleType", p3);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(AchievementUITask).Name, p2: false) is AchievementUITask achievementUITask)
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

	public AchievementUITask(string p1)
		: base(p1)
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

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_achievementInfos = p1.GetClassParam<List<ConfigDataBattleAchievementInfo>>("AchievementInfos");
		m_sceneInfo = p1.GetClassParam<ConfigDataBattleSceneInfo>("SceneInfo");
		m_bShowNum = p1.GetStructParam<bool>("bShowNum");
		m_battleType = p1.GetStructParam<BattleType>("BattleType");
	}

	private void OnCloseEnd(IBattleResultProcess p1)
	{
		Pause();
	}

	protected override void UpdateView()
	{
		if (m_achievementInfos != null)
		{
			m_ctrl.UpdateAchievements(m_achievementInfos, m_bShowNum);
		}
		else
		{
			m_ctrl.UpdateView(m_sceneInfo, null, m_bShowNum, p4: true, m_battleType);
		}
		m_ctrl.StartProcess();
	}
}
