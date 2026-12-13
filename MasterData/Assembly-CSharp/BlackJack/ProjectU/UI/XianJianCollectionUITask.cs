using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XianJianCollectionUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		ShowDetailPanel
	}

	private int m_curCollectionId;

	private bool m_isDetailPanelShow;

	private List<ConfigDataCollectionInfo> m_collectionItemList = new List<ConfigDataCollectionInfo>();

	private HashSet<int> m_unlockItemIdSet = new HashSet<int>();

	private OperationalActivityType m_activityType;

	private int m_activityId;

	private XianJianCollectionUIController m_mainCtrl;

	private static string ParamKey_ActivityType = "ActivityType";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XianJianCollectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/XianJianCollectionItemUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XianJianCollectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XianJianCollectionUIController"),
			m_ctrlName = "XianJianCollectionUIController"
		}
	};

	public static string TaskName = "XianJianCollectionUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool CanOpenFunc(OperationalActivityType _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataCollectionUnlockInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCollectionUnlockInfo())
		{
			if (item.Value.ActivityId == activityInfo._0024pIe() && GameStaticVar.gamePlayer._0024dWD(item.Value.LevelId))
			{
				return true;
			}
		}
		return false;
	}

	public static void StartUITask(UIIntent _1, OperationalActivityType _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Collection) || !CanOpenFunc(_1))
		{
			return;
		}
		if (OperateActivityUIUtil.GetActivityInfo(_1) == null)
		{
			Debug.LogError("XianJianCollectionUITask.StartUITask start fail no activity");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_ActivityType, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is XianJianCollectionUITask))
		{
			Debug.LogError("XianJianCollectionUITask.StartUITask start fail");
		}
	}

	public static bool HasNewCollection(OperationalActivityType _1)
	{
		if (!CanOpenFunc(_1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (KeyValuePair<int, ConfigDataCollectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCollectionInfo())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Value.ItemId);
			if (item.Value.ActivityId == activityInfo._0024pIe() && projectUPlayerContext.GamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType) > 0 && !projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_CollectionItem, item.Value.ID))
			{
				return true;
			}
		}
		return false;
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
			m_mainCtrl.SetButtonClickListener("m_detailPanelBackButton", null);
			m_mainCtrl.SetButtonClickListener("m_GetRewardButton", null);
			m_mainCtrl.EventOnListItemClick -= OnListItemClick;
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
			m_mainCtrl = m_uiCtrlArray[0] as XianJianCollectionUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_detailPanelBackButton", OnDetailPanelCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_GetRewardButton", OnGetRewardButtonClick);
			m_mainCtrl.EventOnListItemClick += OnListItemClick;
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
		foreach (ConfigDataCollectionInfo collectionItem in m_collectionItemList)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(collectionItem.ItemId);
			if (m_unlockItemIdSet.Contains(configDataItemInfo.ID))
			{
				list.Add(configDataItemInfo.ItemIcon);
				ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(collectionItem.Reward);
				if (configDataDropGroupInfo != null)
				{
					ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)).DropRewards.get_Item(0);
					ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
					list.Add(configDataItemInfo2.ItemIcon);
				}
			}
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

	protected override void UpdateDataCache()
	{
		m_activityId = OperateActivityUIUtil.GetActivityInfo(m_activityType)._0024pIe();
		m_collectionItemList.Clear();
		foreach (KeyValuePair<int, ConfigDataCollectionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCollectionInfo())
		{
			if (item.Value.ActivityId == m_activityId)
			{
				m_collectionItemList.Add(item.Value);
			}
		}
		m_unlockItemIdSet.Clear();
		foreach (ConfigDataCollectionInfo collectionItem in m_collectionItemList)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(collectionItem.ItemId);
			if (m_playerContext.GamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType) > 0)
			{
				m_unlockItemIdSet.Add(collectionItem.ID);
			}
		}
	}

	protected override void UpdateView()
	{
		UIProcess uIProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, (UIPlayingEffectInfo[])null);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowDetailPanel))
		{
			uIProcess.AddChild(m_mainCtrl.GetDetailPanelShowOrCloseUIProcess(true, false));
		}
		if (m_isDetailPanelShow)
		{
			m_mainCtrl.UpdateDetailPanel(m_curCollectionId);
		}
		m_mainCtrl.UpdateItemList(m_collectionItemList, m_unlockItemIdSet);
		m_mainCtrl.UpdateItemSelected(m_curCollectionId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowDetailPanel))
			{
				uIProcess.AddChild(m_mainCtrl.GetDetailPanelShowOrCloseUIProcess(false, true));
			}
			uIProcess.AddChild(m_mainCtrl.GetShowOrCloseUIProcess(true, false));
		}
		if (uIProcess != null)
		{
			PlayUIProcess(uIProcess);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_activityType = uIIntentCustom.GetStructParam<OperationalActivityType>(ParamKey_ActivityType);
		m_isDetailPanelShow = false;
		m_curCollectionId = 0;
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private void OnListItemClick(int _1)
	{
		Debug.Log("XianJianCollectionUITask.OnListItemClick");
		if (m_unlockItemIdSet.Contains(_1))
		{
			m_curCollectionId = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.ShowDetailPanel);
			m_isDetailPanelShow = true;
			StartUpdatePipeLine();
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("XianJianCollectionUITask.OnBackButtonClick");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnDetailPanelCloseButtonClick(UIControllerBase _1)
	{
		Debug.Log("XianJianCollectionUITask.OnDetailPanelCloseButtonClick");
		if (m_isDetailPanelShow)
		{
			m_isDetailPanelShow = false;
			PlayUIProcess(m_mainCtrl.GetDetailPanelShowOrCloseUIProcess(false, false));
			StartUpdatePipeLine();
		}
	}

	private void OnGetRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("XianJianCollectionUITask.OnGetRewardButtonClick");
		CollectionGetRewardReqNetTask collectionGetRewardReqNetTask = new CollectionGetRewardReqNetTask(m_curCollectionId);
		collectionGetRewardReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is CollectionGetRewardReqNetTask collectionGetRewardReqNetTask2)
			{
				if (collectionGetRewardReqNetTask2.IsNetworkError)
				{
					Debug.LogError("CollectionGetRewardReqNetTask.IsNetworkError");
				}
				else if (collectionGetRewardReqNetTask2.Result == 0)
				{
					if (collectionGetRewardReqNetTask2.RewardList.Count > 0)
					{
						ShowRewardUITask.StartUITask(collectionGetRewardReqNetTask2.RewardList);
					}
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(collectionGetRewardReqNetTask2.Result);
				}
			}
		};
		collectionGetRewardReqNetTask.Start();
	}
}
