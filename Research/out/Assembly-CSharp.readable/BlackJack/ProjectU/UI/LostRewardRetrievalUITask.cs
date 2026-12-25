using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class LostRewardRetrievalUITask(string p1) : UITask(typeof(LostRewardRetrievalUITask).Name)
{
	private LostRewardRetrievalUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LostRewardRetrievalUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RewardRecoveryPrefab_ABS/RewardRecoveryPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LostRewardRetrievalUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LostRewardRetrievalUIController"),
			m_ctrlName = "LostRewardRetrievalUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public event Action EventOnClose;

	public static void StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(LostRewardRetrievalUITask).Name);
		if (UIManager.Instance.StartUITask(p3, p2: true) is LostRewardRetrievalUITask lostRewardRetrievalUITask)
		{
			lostRewardRetrievalUITask.EventOnClose += p2;
		}
		else
		{
			p2?.Invoke();
		}
	}

	public static bool HaveRedPoint()
	{
		int p;
		return GameStaticVar.gamePlayer._0024BKD(p1: false, out p);
	}

	public static bool CanRetrieval(out int p1)
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = GameStaticVar.gamePlayer._0024cKD();
		if (playerLostRewardRetrievalInfo == null || playerLostRewardRetrievalInfo.TriggerTime == DateTime.MinValue || (playerLostRewardRetrievalInfo.CommonRetrieval && playerLostRewardRetrievalInfo.PaidRetrieval))
		{
			p1 = 10563;
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(558).Value;
		if (playerLostRewardRetrievalInfo.TriggerTime.AddHours(value) < currServerTime)
		{
			p1 = 10563;
			return false;
		}
		p1 = 0;
		return true;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as LostRewardRetrievalUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.SetButtonClickListener("m_freeRetrievalButton", OnClickFreeRetrieval);
		m_mainCtrl.SetButtonClickListener("m_payRetrievalButton", OnClickPayRetrieval);
		m_mainCtrl.EventOnNeedClose += OnNeedClose;
		PlayerCurrencyUIController playerCurrencyUIController = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_mainCtrl.m_playerCurrencyPanel);
		playerCurrencyUIController.m_belongTask = this;
		playerCurrencyUIController.InitCurrencyInfo(ShowCurrencyType.Crystal);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		_ = p1 is UIIntentReturnable;
	}

	private void OnNeedClose()
	{
		OnClickClose(null);
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnClickFreeRetrieval(UIControllerBase p1)
	{
		LostRewardRetrieval(p1: false);
	}

	private void OnClickPayRetrieval(UIControllerBase p1)
	{
		LostRewardRetrieval(p1: true);
	}

	private void LostRewardRetrieval(bool p1)
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = GameStaticVar.gamePlayer._0024cKD();
		if (playerLostRewardRetrievalInfo == null || (p1 && playerLostRewardRetrievalInfo.PaidRetrieval) || (!p1 && playerLostRewardRetrievalInfo.CommonRetrieval))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024BKD(p1, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		LostRewardRetrievalNetTask lostRewardRetrievalNetTask = new LostRewardRetrievalNetTask(p1);
		lostRewardRetrievalNetTask.EventOnStop += (Task task) =>
		{
			if (task is LostRewardRetrievalNetTask { IsNetworkError: false } lostRewardRetrievalNetTask2)
			{
				if (lostRewardRetrievalNetTask2.Result == 0)
				{
					if (lostRewardRetrievalNetTask2.RewardItems.Count > 0)
					{
						ShowRewardUITask.StartUITask(lostRewardRetrievalNetTask2.RewardItems);
					}
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(lostRewardRetrievalNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("LostRewardRetrievalNetTask is null or error !");
			}
		};
		lostRewardRetrievalNetTask.Start();
	}
}
