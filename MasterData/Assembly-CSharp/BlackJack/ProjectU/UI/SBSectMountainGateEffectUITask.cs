using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectMountainGateEffectUITask(string _1) : UITask(typeof(SBSectMountainGateEffectUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[0];

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[0];

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectMountainGateEffectUITask StartUITask(UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectMountainGateEffectUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as SBSectMountainGateEffectUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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
