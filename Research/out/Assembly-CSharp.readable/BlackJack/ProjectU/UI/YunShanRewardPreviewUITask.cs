using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class YunShanRewardPreviewUITask(string p1) : UITask(typeof(YunShanRewardPreviewUITask).Name)
{
	private List<ItemInfo> m_rewardList;

	private Action m_closeAction;

	private YunShanRewardPreviewUIController m_mainCtrl;

	private static string Paramkey_RewardList = "RewardList";

	private static string Paramkey_CloseAction = "CloseAction";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YunShanRewardPreviewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanRewardPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanRewardPreviewUIController"),
			m_ctrlName = "YunShanRewardPreviewUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static YunShanRewardPreviewUITask StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen())
		{
			return null;
		}
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(p2);
		if (configDataYunShanAreaInfo == null)
		{
			return null;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataYunShanAreaInfo.Reward, list);
		if (list.Count == 0)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(YunShanRewardPreviewUITask).Name);
		uIIntentReturnable.SetParam(Paramkey_RewardList, list);
		uIIntentReturnable.SetParam(Paramkey_CloseAction, p3);
		YunShanRewardPreviewUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as YunShanRewardPreviewUITask;
		if (obj == null)
		{
			Debug.LogError("start YunShanRewardPreviewUITask failed.");
		}
		return obj;
	}

	public static YunShanRewardPreviewUITask StartUITask(UIIntent p1, List<ItemInfo> p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(YunShanRewardPreviewUITask).Name);
		uIIntentReturnable.SetParam(Paramkey_RewardList, p2);
		YunShanRewardPreviewUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as YunShanRewardPreviewUITask;
		if (obj == null)
		{
			Debug.LogError("start YunShanRewardPreviewUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as YunShanRewardPreviewUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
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
		foreach (ItemInfo reward in m_rewardList)
		{
			list.Add(UIUtility.GetItemFrame(UIUtility.GetItemRarity(reward.ItemId, reward.ItemType)));
			list.Add(UIUtility.GetItemIcon(reward.ItemId, reward.ItemType));
		}
		return list;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_rewardList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("YunShanRewardPreviewUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				if (m_closeAction != null)
				{
					Action closeAction = m_closeAction;
					m_closeAction = null;
					closeAction();
				}
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		m_closeAction = null;
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_rewardList = uIIntentCustom.GetClassParam<List<ItemInfo>>(Paramkey_RewardList);
			m_closeAction = uIIntentCustom.GetClassParam<Action>(Paramkey_CloseAction);
			if (m_rewardList == null)
			{
				m_rewardList = new List<ItemInfo>();
			}
		}
	}
}
