using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulSuPutQuickUITask(string _1) : UITask(typeof(SoulSuPutQuickUITask).Name)
{
	private const string ParamCachedPropIds = "QuickInputCachedPropIds";

	private List<int> m_cachedPropIds;

	private int m_soulId;

	private bool m_isSlimMode;

	private SoulSuPutQuickUIController m_mainCtrl;

	private Action<List<SoulItemInfo>, List<PropertiesId>> eventOnConfirmButtonClickConfirm;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulSuPutQuickUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/PutInSoulSuHunUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulSuPutQuickUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulSuPutQuickUIController"),
			m_ctrlName = "SoulSuPutQuickUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, int _1, bool _1, UIIntent _1, Action<List<SoulItemInfo>, List<PropertiesId>> _1 = null, List<int> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulSuPutQuickUITask).Name);
		uIIntentReturnable.SetParam("SoulId", _1);
		uIIntentReturnable.SetParam("count", _1);
		uIIntentReturnable.SetParam("smode", _1);
		uIIntentReturnable.SetParam("QuickInputCachedPropIds", _1);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) is SoulSuPutQuickUITask soulSuPutQuickUITask)
		{
			soulSuPutQuickUITask.eventOnConfirmButtonClickConfirm = _1;
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		m_mainCtrl.CleanCache();
		base.OnPause();
	}

	protected override void OnStop()
	{
		_ = m_mainCtrl != null;
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulSuPutQuickUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGBlackImage", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		int structParam = (m_currIntent as UIIntentCustom).GetStructParam<int>("count");
		m_mainCtrl.UpdatePanel(m_soulId, structParam, m_isSlimMode, m_cachedPropIds);
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		SaveQuickInputSelection();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnConfirmClick(UIControllerBase _1)
	{
		if (m_mainCtrl.m_chooseIds.Count < 1 || !m_mainCtrl.CanConfirmSelection())
		{
			return;
		}
		SaveQuickInputSelection();
		List<PropertiesId> propList = m_mainCtrl.m_chooseIds.Select((int result) => (PropertiesId)result).ToList();
		List<SoulItemInfo> allInfos = m_playerContext.GamePlayer._0024odD(m_soulId, propList, m_mainCtrl.m_isLock, m_isSlimMode);
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			if (eventOnConfirmButtonClickConfirm != null)
			{
				eventOnConfirmButtonClickConfirm(allInfos, propList);
			}
			Pause();
		});
	}

	private void SaveQuickInputSelection()
	{
		if (m_cachedPropIds != null)
		{
			m_cachedPropIds.Clear();
			m_cachedPropIds.AddRange(m_mainCtrl.m_chooseIds);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_cachedPropIds = uIIntentCustom.GetClassParam<List<int>>("QuickInputCachedPropIds");
			m_soulId = uIIntentCustom.GetStructParam<int>("SoulId");
			m_isSlimMode = uIIntentCustom.GetStructParam<bool>("smode");
		}
	}
}
