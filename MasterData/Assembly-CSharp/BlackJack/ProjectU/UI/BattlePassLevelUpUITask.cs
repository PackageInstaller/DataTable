using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattlePassLevelUpUITask(string _1) : UITask(_1)
{
	private int m_battlePassId;

	private int m_originalLevel;

	private int m_curLevel;

	private List<BagItem> m_itemInfoList = new List<BagItem>();

	private BattlePassLevelUpUIController m_mainCtrl;

	private const string ParamKey_OriginalLevel = "OriginalLevel";

	private const string ParamKey_CurLevel = "CurLevel";

	private const string ParamKey_BattlePassId = "BattlePassId";

	private const string ParamKey_EventOnGetRewardButtonClick = "EventOnGetRewardButtonClick";

	private const string ParamKey_RewardList = "RewardList";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattlePassLevelUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePassPrefab_ABS/BattlePassLevelUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePassLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePassLevelUpUIController"),
			m_ctrlName = "BattlePassLevelUpUIController"
		}
	};

	public static string TaskName = "BattlePassLevelUpUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnGetRewardButtonClick;

	public static void StartUITask(UIIntent _1, int _1, int _1, int _1, Action _1, Action<bool> _1 = null)
	{
		Debug.Log("BattlePassUITask.OnGetAllRewardButtonClick");
		int _2 = 0;
		BattlePassUtil.CanGetRewardButtonShow(out _2);
		switch (_2)
		{
		case 3001:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BattlePassBagFullTip));
			return;
		default:
			CommonUtility.ShowErrorCodeStringInfo(_2);
			break;
		case 0:
			break;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("OriginalLevel", _1);
		uIIntentReturnable.SetParam("CurLevel", _1);
		uIIntentReturnable.SetParam("BattlePassId", _1);
		uIIntentReturnable.SetParam("EventOnGetRewardButtonClick", _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		UIIntentCustom customIntent = _1 as UIIntentCustom;
		if (customIntent == null)
		{
			return;
		}
		BattlePassGetRewardNetTask battlePassGetRewardNetTask = new BattlePassGetRewardNetTask();
		battlePassGetRewardNetTask.EventOnStop += (Task task) =>
		{
			if (task is BattlePassGetRewardNetTask battlePassGetRewardNetTask2)
			{
				if (battlePassGetRewardNetTask2.IsNetworkError)
				{
					Debug.LogError("BattlePassGetRewardNetTask.IsNetworkError");
					customIntent.SetParam("RewardList", null);
					_1(obj: false);
				}
				else if (battlePassGetRewardNetTask2.Result == 0)
				{
					List<BagItem> rewardList = battlePassGetRewardNetTask2.RewardList;
					customIntent.SetParam("RewardList", rewardList);
					_1(obj: true);
				}
				else
				{
					customIntent.SetParam("RewardList", null);
					_1(obj: false);
				}
			}
		};
		battlePassGetRewardNetTask.Start();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_returnButton", null);
			m_mainCtrl.SetButtonClickListener("m_getRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_showEndButton", null);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattlePassLevelUpUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_returnButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_getRewardButton", OnGetRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_showEndButton", OnShowEndButtonClick);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (BagItem itemInfo in m_itemInfoList)
		{
			list.Add(UIUtility.GetItemIcon(itemInfo.m_itemId, itemInfo.m_type));
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(_1: true);
			m_mainCtrl.UpdatePanel(m_originalLevel, m_curLevel, m_itemInfoList);
			m_mainCtrl.SetMainState(_1: true, () =>
			{
				m_mainCtrl.SetShowEndButtonShowOrHide(_1: false);
			});
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_battlePassId = uIIntentCustom.GetStructParam<int>("BattlePassId");
			m_originalLevel = uIIntentCustom.GetStructParam<int>("OriginalLevel");
			m_curLevel = uIIntentCustom.GetStructParam<int>("CurLevel");
			EventOnGetRewardButtonClick = uIIntentCustom.GetClassParam<Action>("EventOnGetRewardButtonClick");
			m_itemInfoList = uIIntentCustom.GetClassParam<List<BagItem>>("RewardList");
		}
	}

	private void OnceTakeAllReward()
	{
		int  = 0;
		if (!BattlePassUtil.CanGetRewardButtonShow(out ))
		{
			CommonUtility.ShowErrorCodeStringInfo();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassLevelUpUITask.OnBackButtonClick");
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShowEndButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassLevelUpUITask.OnShowEndButtonClick");
		m_mainCtrl.SetShowEndState(() =>
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(_1: false);
		});
	}

	private void OnGetRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassLevelUpUITask.OnShowEndButtonClick");
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}
}
