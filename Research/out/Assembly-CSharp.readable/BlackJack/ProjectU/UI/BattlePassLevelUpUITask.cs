using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattlePassLevelUpUITask(string p1) : UITask(p1)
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

	public static void StartUITask(UIIntent p1, int p2, int p3, int p4, Action p5, Action<bool> p6 = null)
	{
		Debug.Log("BattlePassUITask.OnGetAllRewardButtonClick");
		int p7 = 0;
		BattlePassUtil.CanGetRewardButtonShow(out p7);
		switch (p7)
		{
		case 3001:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattlePassBagFullTip));
			return;
		default:
			CommonUtility.ShowErrorCodeStringInfo(p7);
			break;
		case 0:
			break;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("OriginalLevel", p3);
		uIIntentReturnable.SetParam("CurLevel", p4);
		uIIntentReturnable.SetParam("BattlePassId", p2);
		uIIntentReturnable.SetParam("EventOnGetRewardButtonClick", p5);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p6);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		UIIntentCustom customIntent = p1 as UIIntentCustom;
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
					p2(obj: false);
				}
				else if (battlePassGetRewardNetTask2.Result == 0)
				{
					List<BagItem> rewardList = battlePassGetRewardNetTask2.RewardList;
					customIntent.SetParam("RewardList", rewardList);
					p2(obj: true);
				}
				else
				{
					customIntent.SetParam("RewardList", null);
					p2(obj: false);
				}
			}
		};
		battlePassGetRewardNetTask.Start();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
			m_mainCtrl.SetShowEndButtonShowOrHide(p1: true);
			m_mainCtrl.UpdatePanel(m_originalLevel, m_curLevel, m_itemInfoList);
			m_mainCtrl.SetMainState(p1: true, () =>
			{
				m_mainCtrl.SetShowEndButtonShowOrHide(p1: false);
			});
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
		int p = 0;
		if (!BattlePassUtil.CanGetRewardButtonShow(out p))
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattlePassLevelUpUITask.OnBackButtonClick");
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShowEndButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattlePassLevelUpUITask.OnShowEndButtonClick");
		m_mainCtrl.SetShowEndState(() =>
		{
			m_mainCtrl.SetShowEndButtonShowOrHide(p1: false);
		});
	}

	private void OnGetRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("BattlePassLevelUpUITask.OnShowEndButtonClick");
		if (EventOnGetRewardButtonClick != null)
		{
			EventOnGetRewardButtonClick();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrHideUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
