using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ExchangeCodeUITask(string _1) : UITask(typeof(ExchangeCodeUITask).Name)
{
	private ExchangeCodeUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ExchangeCodeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/Worldmap/UI/RedemptionCodeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ExchangeCodeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ExchangeCodeUIController"),
			m_ctrlName = "ExchangeCodeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ExchangeCodeUITask StartUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ExchangeCodeUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ExchangeCodeUITask result))
		{
			Debug.LogError("start ExchangeCodeUITask error! ");
			return null;
		}
		return result;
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
		m_mainCtrl = m_uiCtrlArray[0] as ExchangeCodeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += ExchangeCodeCtrl_OnQuit;
			m_mainCtrl.EventOnCancel += ExchangeCodeCtrl_OnQuit;
			m_mainCtrl.EventOnConfirm += ExchangeCodeCtrl_OnConfirm;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= ExchangeCodeCtrl_OnQuit;
			m_mainCtrl.EventOnCancel -= ExchangeCodeCtrl_OnQuit;
			m_mainCtrl.EventOnConfirm -= ExchangeCodeCtrl_OnConfirm;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(), false);
		}
		Singleton<TimerManager>.Instance.Start(0.5f, m_mainCtrl.UpdateView);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void ExchangeCodeCtrl_OnQuit()
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void ExchangeCodeCtrl_OnConfirm(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GiftCDKey_Empty);
			return;
		}
		GiftCDKeyExchangeNetTask giftCDKeyExchangeNetTask = new GiftCDKeyExchangeNetTask(_1);
		giftCDKeyExchangeNetTask.EventOnStop += (Task task) =>
		{
			GiftCDKeyExchangeNetTask giftCDKeyExchangeNetTask2 = task as GiftCDKeyExchangeNetTask;
			if (giftCDKeyExchangeNetTask2.Result == 0)
			{
				ShowConfirmTip(giftCDKeyExchangeNetTask2.ResultDetail);
				Stop();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(giftCDKeyExchangeNetTask2.Result);
			}
		};
		giftCDKeyExchangeNetTask.Start();
	}

	private void ShowConfirmTip(int _1)
	{
		Debug.LogWarning("exchange code is ", _1);
		StringTableId stringTableId = StringTableId.StringTableId_GiftCDKey_Empty;
		switch (_1)
		{
		case 10:
			stringTableId = StringTableId.StringTableId_GiftCDKey_ParamError;
			break;
		case 11:
			stringTableId = StringTableId.StringTableId_GiftCDKey_Exception1;
			break;
		case 17:
			stringTableId = StringTableId.StringTableId_GiftCDKey_SignError;
			break;
		case 101:
			stringTableId = StringTableId.StringTableId_GiftCDKey_NotExist2;
			break;
		case 102:
			stringTableId = StringTableId.StringTableId_GiftCDKey_UnUsed1;
			break;
		case 103:
			stringTableId = StringTableId.StringTableId_GiftCDKey_Used;
			break;
		case 104:
			stringTableId = StringTableId.StringTableId_GiftCDKey_NotExist3;
			break;
		case 105:
			stringTableId = StringTableId.StringTableId_GiftCDKey_UnUsed2;
			break;
		case 106:
			stringTableId = StringTableId.StringTableId_GiftCDKey_NotOpen;
			break;
		case 107:
			stringTableId = StringTableId.StringTableId_GiftCDKey_Invalid;
			break;
		case 108:
			stringTableId = StringTableId.StringTableId_GiftCDKey_TypeError;
			break;
		case 109:
			stringTableId = StringTableId.StringTableId_GiftCDKey_TypeUnUsed;
			break;
		case 110:
			stringTableId = StringTableId.StringTableId_GiftCDKey_SubTypeLimmited1;
			break;
		case 111:
			stringTableId = StringTableId.StringTableId_GiftCDKey_SubTypeLimmited2;
			break;
		case 112:
			stringTableId = StringTableId.StringTableId_GiftCDKey_UnUsed3;
			break;
		case 113:
			stringTableId = StringTableId.StringTableId_GiftCDKey_UnUsed4;
			break;
		case 114:
			stringTableId = StringTableId.StringTableId_GiftCDKey_UseOver;
			break;
		case 115:
			stringTableId = StringTableId.StringTableId_GiftCDKey_OK;
			break;
		case 116:
			stringTableId = StringTableId.StringTableId_GiftCDKey_Exception2;
			break;
		case 120:
			stringTableId = StringTableId.StringTableId_GiftCDKey_Limit;
			break;
		case 121:
			stringTableId = StringTableId.StringTableId_GiftCDKey_LimitOver;
			break;
		}
		TipWindowUITask.ShowTipWindow(stringTableId);
	}
}
