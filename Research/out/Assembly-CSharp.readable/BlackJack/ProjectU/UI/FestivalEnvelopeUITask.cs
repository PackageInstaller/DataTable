using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalEnvelopeUITask(string p1) : UITask(typeof(FestivalEnvelopeUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FestivalEnvelopeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/RedEnvelopesUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalEnvelopeUILayer",
			m_attachPath = "/",
			m_ctrlName = "FestivalEnvelopeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalEnvelopeUIController")
		}
	};

	private FestivalEnvelopeUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITaskWithNet()
	{
		List<string> list = new List<string>();
		foreach (ReceiveWordInfo item in GameStaticVar.gamePlayer._0024TvD())
		{
			if (item.m_source == ReceiveWordSource.Friend)
			{
				list.Add(item.m_friendUserId);
			}
		}
		GetUserSummaryNetTask getUserSummaryNetTask = new GetUserSummaryNetTask(list);
		getUserSummaryNetTask.EventOnStop += (Task p1) =>
		{
			GetUserSummaryNetTask getUserSummaryNetTask2 = p1 as GetUserSummaryNetTask;
			if (getUserSummaryNetTask2.Result == 0)
			{
				FestivalStaticVar.AddReceiveWordUsers(getUserSummaryNetTask2.m_summaries);
				StartUITask();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetTask2.Result);
			}
		};
		getUserSummaryNetTask.Start();
	}

	public static FestivalEnvelopeUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(FestivalEnvelopeUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is FestivalEnvelopeUITask result))
		{
			Debug.LogError("start FestivalEnvelopeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FestivalEnvelopeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bKImage", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_sendButton", OnReceiveCb);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.ShowView();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		Stop();
	}

	private void OnReceiveCb(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024QvD(out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		WordsAuspiciousConfirmWordNetTask wordsAuspiciousConfirmWordNetTask = new WordsAuspiciousConfirmWordNetTask();
		wordsAuspiciousConfirmWordNetTask.EventOnStop += (Task task) =>
		{
			if (task is WordsAuspiciousConfirmWordNetTask { IsNetworkError: false } wordsAuspiciousConfirmWordNetTask2)
			{
				if (wordsAuspiciousConfirmWordNetTask2.Result == 0)
				{
					Stop();
					List<BagItem> list = new List<BagItem>();
					list.AddRange(wordsAuspiciousConfirmWordNetTask2.m_rewardItems);
					List<BagItem> p3 = new List<BagItem>();
					foreach (int word in wordsAuspiciousConfirmWordNetTask2.m_wordList)
					{
						p3.Clear();
						CommonLogicUtil.ConvertDropIdToBagItemBase(ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(word).WordItem, out p3);
						if (p3.Count > 0)
						{
							list.AddRange(p3);
						}
					}
					Singleton<EventManager>.Instance._0024bOb(EventID.SpringFestival_RedPointUpdate);
					ShowRewardUITask.StartUITask(list, p2: false, () =>
					{
						FestivalWordUITask.StartUITask();
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(wordsAuspiciousConfirmWordNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		wordsAuspiciousConfirmWordNetTask.Start();
	}

	private void InitIntent(UIIntentCustom p1)
	{
	}
}
