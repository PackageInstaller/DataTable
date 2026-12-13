using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class ShenMoBookEntryUITask(string _1) : UITask("ShenMoBookEntryUITask")
{
	private ShenMoBookEntryUIController m_shenMoBookEntryUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ShenMoBookEnterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianDiJiPrefab_ABS/TianDiJiMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ShenMoBookEnterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ShenMoBookEntryUIController"),
			m_ctrlName = "ShenMoBookEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ShenMoBookEntryUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "ShenMoBookEntryUITask");
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as ShenMoBookEntryUITask;
	}

	public static bool IsOpen(bool _1)
	{
		return true;
	}

	public static float GetProcess()
	{
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataTianDiCollectGodDemonStoryInfo item in ConfigDataLoader.Instance.GetAllConfigDataTianDiCollectGodDemonStoryInfo().Values.ToList())
		{
			int  = 0;
			int _2 = 0;
			GameStaticVar.gamePlayer._0024kYd(item.ID, out _2, out );
			num += ;
			num2 += _2;
		}
		if (num == 0)
		{
			return 1f;
		}
		return (float)num2 / (float)num;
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
		m_shenMoBookEntryUICtrl = m_uiCtrlArray[0] as ShenMoBookEntryUIController;
		if (m_shenMoBookEntryUICtrl != null)
		{
			m_shenMoBookEntryUICtrl.ActionOnBackBtnClick = OnBackBtnClick;
			m_shenMoBookEntryUICtrl.ActionOnItemClick = OnItemClick;
		}
	}

	protected override void UpdateView()
	{
		m_shenMoBookEntryUICtrl.ShowUI();
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackBtnClick()
	{
		m_shenMoBookEntryUICtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnItemClick(int _1)
	{
		Debug.Log("ShenMoBookEntryUITask.OnItemClick");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting != null)
		{
			UnRealSeaUtil.JumpUnrealSeaWithPermanentActivity(configDataUnrealSeaSetting.ActivityID, m_currIntent);
			GameStaticVar.gamePlayer._0024NUd(GameFunctionType.GameFunctionType_TianDiCollect, _1);
			Stop();
		}
	}
}
