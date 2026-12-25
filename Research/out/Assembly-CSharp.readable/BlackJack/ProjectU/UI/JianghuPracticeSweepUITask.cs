using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeSweepUITask(string p1) : UITask(p1)
{
	private bool m_isShowExtraReward;

	private JianghuPracticeSweepUIController m_mainCtrl;

	private List<int> m_storyIdList = new List<int>();

	private List<JianghuSweepItemInfo> m_sweepItemInfoList = new List<JianghuSweepItemInfo>();

	private int m_selectedItemIndex = -1;

	private const string ParamKey_StoryList = "StoryList";

	private bool m_isNeedShowTeamLevelUp;

	private bool m_isSweeping;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuPracticeSweepUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JianghuUnitingPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeSweepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeSweepUIController"),
			m_ctrlName = "JianghuPracticeSweepUIController"
		}
	};

	public static string TaskName = "JianghuPracticeSweepUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent p1, List<int> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("StoryList", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is JianghuPracticeSweepUITask result))
		{
			Debug.LogError("start JianghuPracticeSweepUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		m_playerContext.GamePlayer._0024jpd(OnTeamLevelUp);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		m_playerContext.GamePlayer._0024Jpd(OnTeamLevelUp);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", null);
			m_mainCtrl.SetButtonClickListener("m_exRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_addTimeButton", null);
			m_mainCtrl.EventOnRewardItemClick -= OnRewardItemClick;
			m_mainCtrl.EventOnCenterItemClick -= OnCenterItemClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeSweepUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepButtonClick);
			m_mainCtrl.SetButtonClickListener("m_exRewardButton", OnExRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_addTimeButton", OnAddTimeButtonClick);
			m_mainCtrl.EventOnRewardItemClick += OnRewardItemClick;
			m_mainCtrl.EventOnCenterItemClick += OnCenterItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_isNeedShowTeamLevelUp = false;
		m_isSweeping = false;
		m_selectedItemIndex = -1;
		m_sweepItemInfoList.Clear();
		Dictionary<int, JianghuSweepItemInfo> dictionary = new Dictionary<int, JianghuSweepItemInfo>();
		foreach (int storyId in m_storyIdList)
		{
			foreach (int item in JianghuPracticeUtil.GetLevelListByStoryId(storyId, CliqueChallengeMode.CliqueChallengeMode_Normal))
			{
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item);
				int num = 0;
				foreach (ItemInfo item2 in JianghuPracticeUtil.GetSweepItemByLevelId(item))
				{
					if (!dictionary.ContainsKey(item2.ItemId))
					{
						JianghuSweepItemInfo jianghuSweepItemInfo = new JianghuSweepItemInfo(storyId, item2);
						dictionary.Add(item2.ItemId, jianghuSweepItemInfo);
						m_sweepItemInfoList.Add(jianghuSweepItemInfo);
						jianghuSweepItemInfo.AddUnlockLevel(storyId, configDataCliqueChallengeLevelInfo.ID);
						jianghuSweepItemInfo.SweepGroupIndex = num;
					}
					else
					{
						JianghuSweepItemInfo jianghuSweepItemInfo2 = dictionary.get_Item(item2.ItemId);
						if (jianghuSweepItemInfo2.ContainStoryId(storyId))
						{
							if (jianghuSweepItemInfo2.GetItemCount(storyId) < item2.Count)
							{
								jianghuSweepItemInfo2.RepalceItemInfo(storyId, item2);
								jianghuSweepItemInfo2.AddUnlockLevel(storyId, configDataCliqueChallengeLevelInfo.ID);
							}
						}
						else
						{
							jianghuSweepItemInfo2.AddSweepInfo(storyId, item2);
						}
					}
					num++;
				}
			}
		}
		m_sweepItemInfoList.Sort(OnSweepItemSort);
		m_isShowExtraReward = false;
		foreach (int storyId2 in m_storyIdList)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(storyId2).IsAccumulateTimes)
			{
				m_isShowExtraReward = true;
			}
		}
	}

	private int OnSweepItemSort(JianghuSweepItemInfo p1, JianghuSweepItemInfo p2)
	{
		if (p1.GetCurStoryLevelItemCount() * p2.GetCurStoryLevelItemCount() > 0)
		{
			int num = p1.StoryList.get_Item(0) - p2.StoryList.get_Item(0);
			if (num != 0)
			{
				return num;
			}
			return p1.SweepGroupIndex - p2.SweepGroupIndex;
		}
		if (p1.GetCurStoryLevelItemCount() < 0 && p2.GetCurStoryLevelItemCount() > 0)
		{
			return 1;
		}
		if (p1.GetCurStoryLevelItemCount() > 0 && p2.GetCurStoryLevelItemCount() < 0)
		{
			return -1;
		}
		return 0;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UpdatePanel();
		}
		JianghuSweepItemInfo jianghuSweepItemInfo = ((m_selectedItemIndex >= 0) ? m_sweepItemInfoList.get_Item(m_selectedItemIndex) : null);
		m_mainCtrl.UpdatePanel((jianghuSweepItemInfo != null) ? JianghuPracticeUtil.GetCurStoryLevelId(jianghuSweepItemInfo.StoryList.get_Item(0), CliqueChallengeMode.CliqueChallengeMode_Normal) : 0, m_isShowExtraReward);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnCenterItemClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeSweepUITask.OnCenterItemClick");
		JianghuSweepRewardItemUIController jianghuSweepRewardItemUIController = p1 as JianghuSweepRewardItemUIController;
		if (!(jianghuSweepRewardItemUIController == null))
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(jianghuSweepRewardItemUIController.ItemId);
			CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, jianghuSweepRewardItemUIController.ItemId, jianghuSweepRewardItemUIController.gameObject, 1);
		}
	}

	private void OnExRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeSweepUITask.OnExRewardButtonClick");
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CliqueAccumulateSweepRewardDropId), list);
		ItemInfo itemInfo = ((list.Count > 0) ? list.get_Item(0) : null);
		if (itemInfo != null)
		{
			CommonUITask.Instance.ShowItemDescView(itemInfo.ItemType, itemInfo.ItemId, m_mainCtrl.m_exRewardButton.gameObject, 1);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (m_isNeedShowTeamLevelUp)
		{
			CommonUITask.Instance.HandlePlayerLevelUp(GameStaticVar.gamePlayer._0024wjD(), null);
		}
		ReturnPrevUITask();
		Pause();
	}

	private void OnRewardItemClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeSweepUITask.OnRewardItemClick");
		JianghuSweepRewardItemUIController jianghuSweepRewardItemUIController = p1 as JianghuSweepRewardItemUIController;
		if (!(jianghuSweepRewardItemUIController == null))
		{
			JianghuSweepItemInfo jianghuSweepItemInfo = m_sweepItemInfoList.get_Item(jianghuSweepRewardItemUIController.Index);
			if (jianghuSweepRewardItemUIController.ItemCount < 0)
			{
				TipWindowUITask.ShowTipWindow(JianghuPracticeUtil.GetSweepItemUnlockTip(jianghuSweepItemInfo.StoryList.get_Item(0), jianghuSweepItemInfo.GetNextUnlockLevel(jianghuSweepItemInfo.StoryList.get_Item(0))));
			}
			else if (jianghuSweepRewardItemUIController.Index != m_selectedItemIndex)
			{
				m_mainCtrl.UpdateCenterSweepItem(jianghuSweepRewardItemUIController.Index, jianghuSweepRewardItemUIController.ItemId, jianghuSweepRewardItemUIController.ItemCount, jianghuSweepItemInfo.IsRare);
				PlayUIProcess(m_mainCtrl.GetRewardItemShowOrHideUIProcess(jianghuSweepItemInfo.IsRare), p2: false);
				m_selectedItemIndex = jianghuSweepRewardItemUIController.Index;
				StartUpdatePipeLine();
			}
		}
	}

	private void OnSweepButtonClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeSweepUITask.OnSweepButtonClick");
		JianghuSweepItemInfo sweepItem = ((m_selectedItemIndex >= 0) ? m_sweepItemInfoList.get_Item(m_selectedItemIndex) : null);
		if (sweepItem == null)
		{
			return;
		}
		int sweepTimes = JianghuPracticeUtil.GetAccumulateSweepTimes();
		m_isSweeping = true;
		JianghuSweepNetTask jianghuSweepNetTask = new JianghuSweepNetTask(sweepItem.StoryList.get_Item(0), sweepItem.SweepGroupIndex);
		jianghuSweepNetTask.EventOnStop += (Task task) =>
		{
			JianghuSweepNetTask sweepTask = task as JianghuSweepNetTask;
			if (sweepTask == null)
			{
				Debug.LogError($"JianghuSweepNetTask networkError {task.GetType().Name}");
			}
			else if (sweepTask.Result != 0)
			{
				if (m_isNeedShowTeamLevelUp)
				{
					CommonUITask.Instance.HandlePlayerLevelUp(GameStaticVar.gamePlayer._0024wjD(), null);
				}
				m_isNeedShowTeamLevelUp = false;
				m_isSweeping = false;
				WorldMapUtil.HanleEnterLevelError(sweepTask.Result);
			}
			else
			{
				m_mainCtrl.UpdateExRewardProcess(sweepTimes + 1, m_isShowExtraReward);
				PlayUIProcess(m_mainCtrl.GetSweepResultUIProcess(sweepItem.IsRare, sweepTask.IsBigSuccess), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					ShowRewardUITask.StartUITask(sweepTask.RewardList, p2: false, () =>
					{
						if (m_isNeedShowTeamLevelUp)
						{
							CommonUITask.Instance.HandlePlayerLevelUp(GameStaticVar.gamePlayer._0024wjD(), null);
						}
						m_isNeedShowTeamLevelUp = false;
						m_isSweeping = false;
					});
					PlayUIProcess(m_mainCtrl.GetRewardItemShowOrHideUIProcess(sweepItem.IsRare));
					StartUpdatePipeLine();
				});
			}
		};
		jianghuSweepNetTask.Start();
	}

	private void OnAddTimeButtonClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeSweepUITask.OnAddTimeButtonClick");
		JianghuAddSweepTimeUITask.StartUITask(m_currIntent, ItemFunType.ItemFunType_AddCliqueChallengeSweep, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnTeamLevelUp(int p1)
	{
		if (!m_isSweeping)
		{
			CommonUITask.Instance.HandlePlayerLevelUp(p1, null);
		}
		else
		{
			m_isNeedShowTeamLevelUp = true;
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_storyIdList = uIIntentCustom.GetClassParam<List<int>>("StoryList");
		}
	}

	private void UpdatePanel()
	{
		m_mainCtrl.ClearPanel();
		m_mainCtrl.AddSweepItem(m_sweepItemInfoList);
	}
}
