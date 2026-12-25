using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeCollectUITask(string p1) : UITask(typeof(JianghuPracticeCollectUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshSweepItemData
	}

	private bool m_isShowExtraReward;

	private JianghuPracticeCollectUIController m_mainCtrl;

	private List<int> m_storyIdList = new List<int>();

	private List<JianghuSweepItemInfo> m_sweepItemInfoList = new List<JianghuSweepItemInfo>();

	private int m_selectedItemIndex = -1;

	private int m_initSelectedItemId = -1;

	private const string ParamKey_StoryList = "StoryList";

	private const string ParamKey_InitSelectedItemId = "InitSelectedItemId";

	private bool m_isNeedShowTeamLevelUp;

	private bool m_isSweeping;

	private float m_tickCounter;

	private bool m_isCollectLimit;

	private int m_collectLimitCount;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuPracticeCollectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/FuSangUnitingPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeCollectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeCollectUIController"),
			m_ctrlName = "JianghuPracticeCollectUIController"
		}
	};

	public static string TaskName = "JianghuPracticeCollectUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent p1, List<int> p2, int p3 = 0)
	{
		if (p2 == null || p2.Count == 0)
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("StoryList", p2);
		uIIntentReturnable.SetParam("InitSelectedItemId", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is JianghuPracticeCollectUITask result))
		{
			Debug.LogError("start JianghuPracticeCollectUITask error! ");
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
			m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeCollectUIController;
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
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshSweepItemData))
		{
			return;
		}
		m_isNeedShowTeamLevelUp = false;
		m_isSweeping = false;
		m_isCollectLimit = JianghuPracticeUtil.IsCollectLimitOpen(2) || JianghuPracticeUtil.IsCollectLimitOpen(3);
		m_collectLimitCount = JianghuPracticeUtil.GetCollectExtraCount();
		m_selectedItemIndex = -1;
		m_sweepItemInfoList.Clear();
		Dictionary<int, JianghuSweepItemInfo> dictionary = new Dictionary<int, JianghuSweepItemInfo>();
		foreach (int storyId in m_storyIdList)
		{
			foreach (int item in JianghuPracticeUtil.GetLevelListByStoryId(storyId, CliqueChallengeMode.CliqueChallengeMode_Normal))
			{
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item);
				int num = 0;
				foreach (ItemInfo item2 in JianghuPracticeUtil.GetCollectItemByLevelId(item))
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
							jianghuSweepItemInfo2.AddUnlockLevel(storyId, configDataCliqueChallengeLevelInfo.ID);
						}
					}
					num++;
				}
			}
		}
		m_sweepItemInfoList.Sort(OnSweepItemSort);
		foreach (ConfigDataCliqueChallengeLinBaoMatCollectInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().Values)
		{
			int p = 0;
			if (GameStaticVar.gamePlayer._0024cQD(value.Conditions, out p))
			{
				m_sweepItemInfoList.Add(new JianghuSweepItemInfoLinBao(value.ID));
			}
		}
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
		int num = p1.StoryList.get_Item(0) - p2.StoryList.get_Item(0);
		if (num != 0)
		{
			return num;
		}
		return p1.SweepGroupIndex - p2.SweepGroupIndex;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshSweepItemData))
		{
			UpdatePanel();
		}
		int p = ((m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume) ? m_initSelectedItemId : 0);
		JianghuSweepItemInfo jianghuSweepItemInfo = ((m_selectedItemIndex >= 0) ? m_sweepItemInfoList.get_Item(m_selectedItemIndex) : null);
		CliqueChallengeCliqueType p2 = jianghuSweepItemInfo?.CliqueType ?? CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow;
		int p3 = jianghuSweepItemInfo?.Energy ?? 0;
		m_mainCtrl.UpdatePanel(p2, p3, m_isShowExtraReward, p);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning || m_isSweeping)
		{
			return;
		}
		m_tickCounter -= Time.unscaledDeltaTime;
		if (m_tickCounter < 0f)
		{
			m_tickCounter = 1f;
			bool flag = JianghuPracticeUtil.IsCollectLimitOpen(2) || JianghuPracticeUtil.IsCollectLimitOpen(3);
			int collectExtraCount = JianghuPracticeUtil.GetCollectExtraCount();
			if (m_isCollectLimit != flag || m_collectLimitCount != collectExtraCount)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshSweepItemData);
				StartUpdatePipeLine();
			}
		}
	}

	private void OnCenterItemClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeCollectUITask.OnCenterItemClick");
		JianghuSweepRewardItemUIController jianghuSweepRewardItemUIController = p1 as JianghuSweepRewardItemUIController;
		if (!(jianghuSweepRewardItemUIController == null))
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(jianghuSweepRewardItemUIController.ItemId);
			CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, jianghuSweepRewardItemUIController.ItemId, jianghuSweepRewardItemUIController.gameObject, 1);
		}
	}

	private void OnExRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeCollectUITask.OnExRewardButtonClick");
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CliqueAccumulateCollectRewardShowDropId), list);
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
		Debug.Log("JianghuPracticeCollectUITask.OnRewardItemClick");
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
		Debug.Log("JianghuPracticeCollectUITask.OnSweepButtonClick");
		JianghuSweepItemInfo sweepItem = ((m_selectedItemIndex >= 0) ? m_sweepItemInfoList.get_Item(m_selectedItemIndex) : null);
		if (sweepItem == null)
		{
			return;
		}
		int sweepTimes = JianghuPracticeUtil.GetAccumulateCollectTimes();
		m_isSweeping = true;
		if (sweepItem is JianghuSweepItemInfoLinBao)
		{
			JianghuLinBaoCollectNetTask jianghuLinBaoCollectNetTask = new JianghuLinBaoCollectNetTask();
			jianghuLinBaoCollectNetTask.EventOnStop += (Task task) =>
			{
				JianghuLinBaoCollectNetTask sweepTask = task as JianghuLinBaoCollectNetTask;
				if (sweepTask == null)
				{
					Debug.LogError($"JianghuLinBaoCollectNetTask networkError {task.GetType().Name}");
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
					PlayUIProcess(m_mainCtrl.GetSweepResultUIProcess(sweepItem.IsRare, p2: false), p2: true, (UIProcess uIProcess, bool flag) =>
					{
						if (JianghuPracticeUtil.GetAccumulateCollectTimes() != sweepTimes)
						{
							m_mainCtrl.UpdateExRewardProcess(sweepTimes + 1, m_isShowExtraReward);
						}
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
			jianghuLinBaoCollectNetTask.Start();
			return;
		}
		JianghuCollectNetTask jianghuCollectNetTask = new JianghuCollectNetTask(sweepItem.StoryList, sweepItem.SweepGroupIndex);
		jianghuCollectNetTask.EventOnStop += (Task task) =>
		{
			JianghuCollectNetTask sweepTask = task as JianghuCollectNetTask;
			if (sweepTask == null)
			{
				Debug.LogError($"JianghuCollectNetTask networkError {task.GetType().Name}");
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
				PlayUIProcess(m_mainCtrl.GetSweepResultUIProcess(sweepItem.IsRare, sweepTask.IsBigSuccess), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					m_mainCtrl.UpdateExRewardProcess(sweepTimes + 1, m_isShowExtraReward);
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
		jianghuCollectNetTask.Start();
	}

	private void OnAddTimeButtonClick(UIControllerBase p1)
	{
		Debug.Log("JianghuPracticeCollectUITask.OnAddTimeButtonClick");
		JianghuAddSweepTimeUITask.StartUITask(m_currIntent, ItemFunType.ItemFunType_AddCliqueChallengeCollectTimes, () =>
		{
			StartUpdatePipeLine();
		});
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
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
			m_initSelectedItemId = uIIntentCustom.GetStructParam<int>("InitSelectedItemId");
		}
	}

	private void UpdatePanel()
	{
		m_mainCtrl.InitPanel(m_storyIdList);
		m_mainCtrl.AddSweepItem(m_sweepItemInfoList);
	}
}
