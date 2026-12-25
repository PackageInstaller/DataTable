using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TeamModifyUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TeamModifyUILayer",
			m_layerResPath = ConstDefine.m_teamModifyUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TeamModifyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TeamModifyUIController"),
			m_ctrlName = "TeamModifyUIController"
		}
	};

	private TeamModifyUIController m_mainCtrl;

	private UnchartedGroupInfo m_selectedGroupInfo;

	private UnchartedGroupItemInfo m_selectedGroupItemInfo;

	private Action<TeamModifyContext> m_actionOnConfirm;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TeamModifyUITask StartTask(UnchartedGroupInfo p1, UnchartedGroupItemInfo p2, Action<TeamModifyContext> p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TeamModifyUITask).Name);
		uIIntentCustom.SetParam("groupInfo", p1);
		uIIntentCustom.SetParam("groupItemInfo", p2);
		uIIntentCustom.SetParam("actionOnConfirm", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is TeamModifyUITask result))
		{
			Debug.LogError("start TeamModifyUITask error! ");
			return null;
		}
		return result;
	}

	public TeamModifyUITask(string p1)
		: base(p1)
	{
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

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_selectedGroupInfo = p1.GetClassParam<UnchartedGroupInfo>("groupInfo");
		m_selectedGroupItemInfo = p1.GetClassParam<UnchartedGroupItemInfo>("groupItemInfo");
		m_actionOnConfirm = p1.GetClassParam<Action<TeamModifyContext>>("actionOnConfirm");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TeamModifyUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseEnd = OnCloseEnd;
			m_mainCtrl.actionOnConfirm = OnConfirm;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseEnd = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_selectedGroupInfo, m_selectedGroupItemInfo);
	}

	private void OnCloseEnd()
	{
		Pause();
	}

	private void OnConfirm(TeamModifyContext p1)
	{
		if (m_actionOnConfirm != null)
		{
			m_actionOnConfirm(p1);
		}
	}
}
