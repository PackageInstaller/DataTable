using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectMountainGateEffectUITask(string p1) : UITask(typeof(SBSectMountainGateEffectUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[0];

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[0];

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMountainGateEffectUITask StartUITask(UIIntent p1 = null, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(SBSectMountainGateEffectUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as SBSectMountainGateEffectUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
	}

	protected override void UpdateView()
	{
	}

	protected override void PostUpdateView()
	{
	}
}
