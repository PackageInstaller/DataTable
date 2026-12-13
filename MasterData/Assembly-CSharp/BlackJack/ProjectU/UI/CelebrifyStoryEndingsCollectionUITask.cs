using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryEndingsCollectionUITask(string _1) : UITask(typeof(CelebrifyStoryEndingsCollectionUITask).Name)
{
	private CelebrifyStoryEndingsCollectionUICtrl m_mainCtrl;

	private CelebrityStoryEntryInfo m_entryInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CelebrifyStoryEndingsCollectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/LiBai_ABS/LibaiEndingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CelebrifyStoryEndingsCollectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CelebrifyStoryEndingsCollectionUICtrl"),
			m_ctrlName = "CelebrifyStoryEndingsCollectionUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CelebrifyStoryEndingsCollectionUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CelebrifyStoryEndingsCollectionUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CelebrifyStoryEndingsCollectionUITask result))
		{
			Debug.LogError("start CelebrifyStoryEndingsCollectionUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(CelebrifyStoryEndingsCollectionUITask).Name, _1: false) is CelebrifyStoryEndingsCollectionUITask celebrifyStoryEndingsCollectionUITask)
		{
			celebrifyStoryEndingsCollectionUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_entryInfo = GameStaticVar.gamePlayer._0024MGD();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		base.OnTick();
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CelebrifyStoryEndingsCollectionUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("CelebrifyStoryEndingsCollectionUITask UpdateView m_mainCtrl = null");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView((m_entryInfo != null) ? m_entryInfo.EndingTimes : null);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}
}
