using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EntrustReadyUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EntrustReadyUILayer",
			m_layerResPath = ConstDefine.m_entrustResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EntrustReadyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EntrustReadyUIController"),
			m_ctrlName = "EntrustReadyUIController"
		}
	};

	private EntrustReadyUIController m_mainCtrl;

	private EntrustInfo m_info;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EntrustReadyUITask StartTask(EntrustInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EntrustReadyUITask).Name);
		uIIntentCustom.SetParam("info", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is EntrustReadyUITask result))
		{
			Debug.LogError("start EntrustReadyUITask error! ");
			return null;
		}
		return result;
	}

	public EntrustReadyUITask(string _1)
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
		m_info = _1.GetClassParam<EntrustInfo>("info");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as EntrustReadyUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnStartBtnClicked = OnStartBtnClicked;
			m_mainCtrl.actionOnCloseEnd = OnCloseEnd;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnStartBtnClicked = null;
			m_mainCtrl.actionOnCloseEnd = null;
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
		m_mainCtrl.UpdateView(m_info);
	}

	private void OnStartBtnClicked()
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, m_info.battleSceneId))
		{
			if (!((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer)._0024gSD(m_info.groupItemInfo.secretsType, m_info.groupItemInfo.id, out var ))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial();
			}
			else
			{
				UnchartedUIUtility.SendStartSecretsDailyCopyNetTask(m_info.groupItemInfo.secretsType, m_info.groupItemInfo.id, m_info.id, OnStartNetTaskEnd);
			}
		}
	}

	private void OnStartNetTaskEnd(Task _1)
	{
		if (_1 is StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask)
		{
			if (startSecretsDailyCopyNetTask.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(startSecretsDailyCopyNetTask.Result);
			}
			else if (m_info.battleSceneId > 0)
			{
				Singleton<BattleManager>.Instance.StartBattle(m_info.battleSceneId);
			}
		}
	}

	private void OnCloseEnd()
	{
		Pause();
	}
}
