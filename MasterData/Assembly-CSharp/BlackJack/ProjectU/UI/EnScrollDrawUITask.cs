using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EnScrollDrawUITask : UITask
{
	private EnScrollDrawUIController m_mainCtrl;

	private int m_iActivityID;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EnScrollDrawUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/Lottery_12106Prefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EnScrollDrawUILayer",
			m_attachPath = "./",
			m_ctrlName = "EnScrollDrawUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EnScrollDrawUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EnScrollDrawUITask StartTask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(EnScrollDrawUITask).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		EnScrollDrawUITask enScrollDrawUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as EnScrollDrawUITask;
		if (enScrollDrawUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(EnScrollDrawUITask).Name);
		}
		return enScrollDrawUITask;
	}

	public EnScrollDrawUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("ActivityID", out var _2))
		{
			m_iActivityID = (int)_2;
			uIIntentCustom.RemoveParam("ActivityID");
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as EnScrollDrawUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_btnDraw", OnDrawOnce);
			m_mainCtrl.SetButtonClickListener("m_btnDrawFree", OnDrawOnce);
			m_mainCtrl.SetButtonClickListener("m_btnClose", OnCloseBtnClick);
			m_mainCtrl.EventItemApproachClick = OnItemApproachClick;
		}
	}

	private void OnDrawOnce(UIControllerBase _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024KTD(out _2))
		{
			if (_2 == 3002)
			{
				ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = GameStaticVar.gamePlayer._0024fTD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect)._0024Vce();
				OnItemApproachClick(configDataEnchantmentScrollSelectInfo.NeedItems.get_Item(0).ItemType, configDataEnchantmentScrollSelectInfo.NeedItems.get_Item(0).ItemId);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateDrawUIProcess(), _1: true, delegate
		{
			if (State == TaskState.Running)
			{
				EnScrollDrawOnceNetTask enScrollDrawOnceNetTask = new EnScrollDrawOnceNetTask();
				enScrollDrawOnceNetTask.EventOnStop += (Task task) =>
				{
					if (State == TaskState.Running)
					{
						EnScrollDrawOnceNetTask enScrollDrawOnceNetTask2 = task as EnScrollDrawOnceNetTask;
						if (enScrollDrawOnceNetTask2.Result == 0)
						{
							m_mainCtrl.HideTrail(_1: true);
							ShowRewardUITask.StartUITask(enScrollDrawOnceNetTask2.rewardItems, _1: false, () =>
							{
								m_mainCtrl.HideTrail(_1: false);
							});
							UpdateView();
						}
						else
						{
							CommonUtility.ShowErrorCodeStringInfo(enScrollDrawOnceNetTask2.Result);
						}
						m_mainCtrl.m_uiStateCtrl.SetToUIStateExtra("Normal");
					}
				};
				enScrollDrawOnceNetTask.Start();
			}
		});
	}

	private void RemoveUIEventListener()
	{
	}

	private void AddLogicEventListener()
	{
		Singleton<EventManager>.Instance._0024nNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	private void RemoveLogicEventListener()
	{
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateInfo(m_iActivityID);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnUITaskStopOrPause(string _1)
	{
		if (_1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnItemApproachClick(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent);
	}

	private void UpdatePlayerCurrency()
	{
	}

	private void HandleUIAudio()
	{
	}
}
