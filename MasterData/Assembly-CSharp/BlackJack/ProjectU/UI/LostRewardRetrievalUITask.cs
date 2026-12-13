using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class LostRewardRetrievalUITask(string _1) : UITask(typeof(LostRewardRetrievalUITask).Name)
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

	public static void StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(LostRewardRetrievalUITask).Name);
		if (UIManager.Instance.StartUITask(uIIntentReturnable, true) is LostRewardRetrievalUITask lostRewardRetrievalUITask)
		{
			lostRewardRetrievalUITask.EventOnClose += _1;
		}
		else
		{
			_1?.Invoke();
		}
	}

	public static bool HaveRedPoint()
	{
		int ;
		return GameStaticVar.gamePlayer._0024bED(_1: false, out );
	}

	public static bool CanRetrieval(out int _1)
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = GameStaticVar.gamePlayer._0024BED();
		if (playerLostRewardRetrievalInfo == null || playerLostRewardRetrievalInfo.TriggerTime == DateTime.MinValue || (playerLostRewardRetrievalInfo.CommonRetrieval && playerLostRewardRetrievalInfo.PaidRetrieval))
		{
			_1 = 10563;
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(558).Value;
		if (playerLostRewardRetrievalInfo.TriggerTime.AddHours(value) < currServerTime)
		{
			_1 = 10563;
			return false;
		}
		_1 = 0;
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	private void InitFromIntent(UIIntent _1)
	{
		_ = _1 is UIIntentReturnable;
	}

	private void OnNeedClose()
	{
		OnClickClose(null);
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnClickFreeRetrieval(UIControllerBase _1)
	{
		LostRewardRetrieval(_1: false);
	}

	private void OnClickPayRetrieval(UIControllerBase _1)
	{
		LostRewardRetrieval(_1: true);
	}

	private void LostRewardRetrieval(bool _1)
	{
		PlayerLostRewardRetrievalInfo playerLostRewardRetrievalInfo = GameStaticVar.gamePlayer._0024BED();
		if (playerLostRewardRetrievalInfo == null || (_1 && playerLostRewardRetrievalInfo.PaidRetrieval) || (!_1 && playerLostRewardRetrievalInfo.CommonRetrieval))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024bED(_1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		LostRewardRetrievalNetTask lostRewardRetrievalNetTask = new LostRewardRetrievalNetTask(_1);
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
