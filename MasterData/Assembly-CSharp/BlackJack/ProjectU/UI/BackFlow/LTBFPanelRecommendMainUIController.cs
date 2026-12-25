using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelRecommendMainUIController : LTBFPanelBaseUIController
{
	public Action<BackFlowType> ActionOnToggleOn;

	private LTBFPanelRecActivityUIController m_activityRecPanel;

	private LTBFPanelBlessUIController m_blessPanel;

	private ConfigDataBackFlowActivity m_backFlowActivityCfg;

	private ConfigDataBackFlowActivity m_backFlowBlessCfg;

	private BackFlowType m_recSelectType = BackFlowType.BackFlowType_RecommendActivity;

	[AutoBind("./RightTab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightTab;

	[AutoBind("./RightTab/ActivityButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityRecBtn;

	[AutoBind("./RightTab/ActivityButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activityRecBtnState;

	[AutoBind("./RightTab/ActivityButton/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_activityRedComp;

	[AutoBind("./ActivityRecommend", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activityRecRoot;

	[AutoBind("./RightTab/PlayingMethodButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blessBtn;

	[AutoBind("./RightTab/PlayingMethodButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_blessBtnState;

	[AutoBind("./Wish", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_blessPanelRoot;

	public override BackFlowType AttachedBackFlowType => m_recSelectType;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_activityRecPanel = GameObjectUtility.AddControllerToGameObject<LTBFPanelRecActivityUIController>(m_activityRecRoot);
		m_blessPanel = GameObjectUtility.AddControllerToGameObject<LTBFPanelBlessUIController>(m_blessPanelRoot);
		m_activityRecBtn.AddClickListener(() =>
		{
			OnRecBtnClick(m_backFlowActivityCfg);
		});
		m_blessBtn.AddClickListener(() =>
		{
			OnRecBtnClick(m_backFlowBlessCfg);
		});
	}

	public static void UpdateRedPoint(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		foreach (int item in GameStaticVar.gamePlayer._0024Nud())
		{
			if (GameStaticVar.gamePlayer._0024kiD(item, out var _))
			{
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY_ITEM, 1, p1.ID, item);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY_ITEM, 0, p1.ID, item);
			}
		}
	}

	public void InitRecInfos(ConfigDataBackFlowActivity p1, ConfigDataBackFlowActivity p2, int[] p3, RecActivityPreviewUIController p4)
	{
		m_backFlowActivityCfg = p1;
		m_backFlowBlessCfg = p2;
		m_activityRedComp._0024oPb(0, p1.ID.ToString());
		m_activityRedComp._0024nPb();
		m_activityRecPanel.InitRecInfo(p3, p4);
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		UpdateRedPoint(p1);
		m_rightTab.SetActiveSafely(p2: true);
		SetAllToggleOff();
		switch (p1.ActivityType)
		{
		case BackFlowType.BackFlowType_RecommendActivity:
			m_activityRecPanel.UpdatePanel(p1, p2);
			m_activityRecBtnState.SetToUIStateExtra("Select");
			break;
		case BackFlowType.BackFlowType_Bless:
			m_blessPanel.UpdatePanel(p1, p2);
			m_blessBtnState.SetToUIStateExtra("Select");
			break;
		}
		m_recSelectType = p1.ActivityType;
	}

	private void OnRecBtnClick(ConfigDataBackFlowActivity p1)
	{
		if (p1 == null)
		{
			Debug.LogError("backFlowCfg is null!");
		}
		else if (ActionOnToggleOn != null)
		{
			ActionOnToggleOn(p1.ActivityType);
		}
	}

	private void SetAllToggleOff()
	{
		m_activityRecBtnState.SetToUIStateExtra("Unselect");
		m_blessBtnState.SetToUIStateExtra("Unselect");
	}
}
