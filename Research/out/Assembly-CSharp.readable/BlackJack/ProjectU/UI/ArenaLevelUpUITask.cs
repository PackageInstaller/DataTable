using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArenaLevelUpUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArenaLevelUpUILayer",
			m_layerResPath = ConstDefine.m_arenaLevelUpResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaLevelUpUIController"),
			m_ctrlName = "ArenaLevelUpUIController"
		}
	};

	private ArenaLevelUpUIController m_mainCtrl;

	private int m_seasonId;

	private int m_preLevel;

	private int m_postLevel;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArenaLevelUpUITask StartTask(int p1, int p2, int p3, Action p4)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArenaLevelUpUITask).Name);
		uIIntentCustom.SetParam("seasonId", p1);
		uIIntentCustom.SetParam("preLevel", p2);
		uIIntentCustom.SetParam("postLevel", p3);
		uIIntentCustom.SetParam("actionOnEnd", p4);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ArenaLevelUpUITask result))
		{
			Debug.LogError("start ArenaLevelUpUITask error! ");
			return null;
		}
		return result;
	}

	public ArenaLevelUpUITask(string p1)
		: base(p1)
	{
		RegisterListener();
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
		m_seasonId = p1.GetStructParam<int>("seasonId");
		m_preLevel = p1.GetStructParam<int>("preLevel");
		m_postLevel = p1.GetStructParam<int>("postLevel");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ArenaLevelUpUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		m_mainCtrl.UpdateView(m_seasonId, m_preLevel, m_postLevel);
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(OnCloseEnd);
	}

	private void OnCloseEnd()
	{
		Pause();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}
}
