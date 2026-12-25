using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PeakArenaGradeUpUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaGradeUpUILayer",
			m_layerResPath = ConstDefine.m_peakArenaGradeUpResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaGradeUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaGradeUpUIController"),
			m_ctrlName = "PeakArenaGradeUpUIController"
		}
	};

	private PeakArenaGradeUpUIController m_mainCtrl;

	private Action m_actionOnEnd;

	private int m_grade;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaGradeUpUITask StartTask(int p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PeakArenaGradeUpUITask).Name);
		uIIntentCustom.SetParam("grade", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is PeakArenaGradeUpUITask result))
		{
			Debug.LogError("start PeakArenaGradeUpUITask error! ");
			return null;
		}
		return result;
	}

	public PeakArenaGradeUpUITask(string p1)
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
		m_grade = p1.GetStructParam<int>("grade");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaGradeUpUIController;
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
		UIUtility.SetLayerProperty(MainLayer, 150);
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
		m_mainCtrl.UpdateView(m_grade);
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(() =>
		{
			Pause();
			if (m_actionOnEnd != null)
			{
				Action actionOnEnd = m_actionOnEnd;
				m_actionOnEnd = null;
				actionOnEnd();
			}
		});
	}
}
