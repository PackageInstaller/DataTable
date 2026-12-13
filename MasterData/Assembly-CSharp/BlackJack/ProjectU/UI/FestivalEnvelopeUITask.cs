using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalEnvelopeUITask(string _1) : UITask(typeof(FestivalEnvelopeUITask).Name)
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
		foreach (ReceiveWordInfo item in GameStaticVar.gamePlayer._0024BpD())
		{
			if (item.m_source == ReceiveWordSource.Friend)
			{
				list.Add(item.m_friendUserId);
			}
		}
		GetUserSummaryNetTask getUserSummaryNetTask = new GetUserSummaryNetTask(list);
		getUserSummaryNetTask.EventOnStop += (Task task) =>
		{
			GetUserSummaryNetTask getUserSummaryNetTask2 = task as GetUserSummaryNetTask;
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
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FestivalEnvelopeUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is FestivalEnvelopeUITask result))
		{
			Debug.LogError("start FestivalEnvelopeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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

	private void OnCloseCb(UIControllerBase _1)
	{
		Stop();
	}

	private void OnReceiveCb(UIControllerBase _1)
	{
		if (!m_playerContext.GamePlayer._0024YOD(out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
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
					List<BagItem> _3 = new List<BagItem>();
					foreach (int word in wordsAuspiciousConfirmWordNetTask2.m_wordList)
					{
						_3.Clear();
						CommonLogicUtil.ConvertDropIdToBagItemBase(ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(word).WordItem, out _3);
						if (_3.Count > 0)
						{
							list.AddRange(_3);
						}
					}
					Singleton<EventManager>.Instance._0024RNb(EventID.SpringFestival_RedPointUpdate);
					ShowRewardUITask.StartUITask(list, _1: false, () =>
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

	private void InitIntent(UIIntentCustom _1)
	{
	}
}
