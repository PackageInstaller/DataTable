using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinUIController : UIControllerBase
{
	private HuanShouJieJinUITask.E_JieJinUIType m_uiType;

	private HuanShouListUITask.E_HuanShouType m_huanShouType;

	public HuanShouPropUIController m_propCtrl;

	public HuanShouJieJinLeftListCtrl m_leftCtrl;

	public HuanShouJieJinCenterUICtrl m_jieJinCenterCtrl;

	[AutoBind("./Root/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_centerGroup;

	[AutoBind("./Root/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftGroup;

	[AutoBind("./Root/LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Root/RightGroup/TurnButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_turnButton;

	public SBSectHuanShouCrystalInstance CurPrefabInstance => m_leftCtrl.CurPrefabInstance;

	public SBSectHuanShouCrystalPlanInfo CurHuanShouPlanInfo => m_leftCtrl.CurHuanShouPlanInfo;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(HuanShouJieJinUITask.E_JieJinUIType p1, int p2 = 0, HuanShouListUITask.E_HuanShouType p3 = HuanShouListUITask.E_HuanShouType.List, int p4 = -1)
	{
		m_uiType = p1;
		m_huanShouType = p3;
		m_leftCtrl.UpdatePanel(p1, p2);
		m_propCtrl.UpdateRightInfo(CurHuanShouPlanInfo);
		m_jieJinCenterCtrl.UpdatePanel(CurHuanShouPlanInfo, m_huanShouType);
		m_turnButton.SetActiveSafely(p2: false);
		if (p4 >= 0)
		{
			SBSectHuanShouPrefabInstance valueSafely = GameStaticVar.gamePlayer._0024dEe().GetValueSafely(p4);
			if (valueSafely != null && valueSafely._0024FNe() != CurHuanShouPlanInfo.PlanIdx)
			{
				m_turnButton.SetActiveSafely(p2: true);
			}
		}
	}

	public void CleanCache()
	{
		m_leftCtrl.CleanCache();
		m_propCtrl.CleanCache();
		m_jieJinCenterCtrl.CleanCache();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouPropUIController>(m_rightGroup);
		m_leftCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouJieJinLeftListCtrl>(m_leftGroup.gameObject);
		m_jieJinCenterCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouJieJinCenterUICtrl>(m_centerGroup.gameObject);
	}
}
