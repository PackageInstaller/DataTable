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

	public static EnScrollDrawUITask StartTask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(EnScrollDrawUITask).Name);
		uIIntentReturnable.SetParam("ActivityID", p2);
		EnScrollDrawUITask enScrollDrawUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as EnScrollDrawUITask;
		if (enScrollDrawUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(EnScrollDrawUITask).Name);
		}
		return enScrollDrawUITask;
	}

	public EnScrollDrawUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("ActivityID", out var p2))
		{
			m_iActivityID = (int)p2;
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

	private void OnDrawOnce(UIControllerBase p1)
	{
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024eae(out p2))
		{
			if (p2 == 3002)
			{
				ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = GameStaticVar.gamePlayer._0024YZD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect)._0024WJe();
				OnItemApproachClick(configDataEnchantmentScrollSelectInfo.NeedItems.get_Item(0).ItemType, configDataEnchantmentScrollSelectInfo.NeedItems.get_Item(0).ItemId);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			}
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateDrawUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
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
							m_mainCtrl.HideTrail(p1: true);
							ShowRewardUITask.StartUITask(enScrollDrawOnceNetTask2.rewardItems, p2: false, () =>
							{
								m_mainCtrl.HideTrail(p1: false);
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
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	private void RemoveLogicEventListener()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateInfo(m_iActivityID);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnUITaskStopOrPause(string p1)
	{
		if (p1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnItemApproachClick(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent);
	}

	private void UpdatePlayerCurrency()
	{
	}

	private void HandleUIAudio()
	{
	}
}
