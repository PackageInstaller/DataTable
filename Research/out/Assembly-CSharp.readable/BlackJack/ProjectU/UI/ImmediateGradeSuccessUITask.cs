using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public sealed class ImmediateGradeSuccessUITask(string p1) : UITask(typeof(ImmediateGradeSuccessUITask).Name)
{
	private ImmediateGradeSuccessUIController m_mainCtrl;

	private StaticActor m_actor;

	public List<FuncItemInfo> m_funcLst = new List<FuncItemInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ImmediateGradeSuccessUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/SpeedUpPowerLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ImmediateGradeSuccessUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ImmediateGradeSuccessUIController"),
			m_ctrlName = "ImmediateGradeSuccessUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ImmediateGradeSuccessUITask StartTask(StaticActor p1, List<FuncItemInfo> p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ImmediateGradeSuccessUITask).Name);
		uIIntentCustom.SetParam("Actor", p1);
		uIIntentCustom.SetParam("FuncItemInfos", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ImmediateGradeSuccessUITask result))
		{
			Debug.LogError("start ImmediateGradeSuccessUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ImmediateGradeSuccessUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", ImmediateGradeSuccessUITask_OnBack);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIState(), p2: true, (UIProcess p1, bool p2) =>
			{
			});
		}
		m_mainCtrl.ShowItem(m_actor, m_funcLst);
	}

	protected override void PostUpdateView()
	{
	}

	private void ImmediateGradeSuccessUITask_OnBack(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("Actor");
			m_funcLst = uIIntentCustom.GetClassParam<List<FuncItemInfo>>("FuncItemInfos");
		}
	}
}
