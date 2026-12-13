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

	public static ArenaLevelUpUITask StartTask(int _1, int _1, int _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArenaLevelUpUITask).Name);
		uIIntentCustom.SetParam("seasonId", _1);
		uIIntentCustom.SetParam("preLevel", _1);
		uIIntentCustom.SetParam("postLevel", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ArenaLevelUpUITask result))
		{
			Debug.LogError("start ArenaLevelUpUITask error! ");
			return null;
		}
		return result;
	}

	public ArenaLevelUpUITask(string _1)
		: base(_1)
	{
		RegisterListener();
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

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_seasonId = _1.GetStructParam<int>("seasonId");
		m_preLevel = _1.GetStructParam<int>("preLevel");
		m_postLevel = _1.GetStructParam<int>("postLevel");
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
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
