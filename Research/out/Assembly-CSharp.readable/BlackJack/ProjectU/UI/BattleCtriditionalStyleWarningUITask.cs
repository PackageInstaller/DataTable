using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleCtriditionalStyleWarningUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleCtriditionalStyleWarningUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SanGuoDiFangPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleCtriditionalStyleWarningUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCtriditionalStyleWarningUICtrl"),
			m_ctrlName = "BattleCtriditionalStyleWarningUICtrl"
		}
	};

	private BattleCtriditionalStyleWarningUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattleCtriditionalStyleWarningUITask StartTask(int p1, bool p2, Action p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("BattleCtriditionalStyleWarningUITask");
		uIIntentCustom.SetParam("p0", p1);
		uIIntentCustom.SetParam("p1", p2);
		uIIntentCustom.SetParam("p2", p3);
		return UIManager.Instance.StartUITask(uIIntentCustom) as BattleCtriditionalStyleWarningUITask;
	}

	public BattleCtriditionalStyleWarningUITask(string p1)
		: base("BattleCtriditionalStyleWarningUITask")
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleCtriditionalStyleWarningUICtrl;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		int p = 1;
		bool p2 = false;
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			p = uIIntentCustom.GetStructParam<int>("p0");
			p2 = uIIntentCustom.GetStructParam<bool>("p1");
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true, p2), p2: true, PlayEnd);
		m_mainCtrl.UpdateView(p);
	}

	private void PlayEnd(UIProcess p1, bool p2)
	{
		if (p2)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, Close);
		}
	}

	private void Close(UIProcess p1, bool p2)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.GetClassParam<Action>("p2")?.Invoke();
		}
		Pause();
	}
}
