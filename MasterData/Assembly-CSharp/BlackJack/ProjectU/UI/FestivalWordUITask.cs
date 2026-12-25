using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalWordUITask(string p1) : UITask(typeof(FestivalWordUITask).Name)
{
	public enum SendWordUIType
	{
		MyWord,
		SendFriend
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FestivalWordUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestivalPrefab_ABS/SendFontUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalWordUILayer",
			m_attachPath = "/",
			m_ctrlName = "FestivalWordUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalWordUIController")
		}
	};

	private FestivalWordUIController m_mainCtrl;

	private SendWordUIType m_curType;

	private List<AskWordInfo> m_askWordInfos = new List<AskWordInfo>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FestivalWordUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(FestivalWordUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is FestivalWordUITask result))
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

	protected override void OnTick()
	{
		base.OnTick();
		if (m_mainCtrl != null && m_mainCtrl.m_followWordItemCtrl != null && m_mainCtrl.m_followWordItemCtrl.gameObject.activeInHierarchy && !SceneManager.Instance.GetEventSystemEnableState())
		{
			m_mainCtrl.HideFollowDragItem();
		}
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
		m_mainCtrl = m_uiCtrlArray[0] as FestivalWordUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_midFont", OnReceiveRewardCb);
			FestivalWordUIController mainCtrl = m_mainCtrl;
			mainCtrl.OnChgShowType = (Action<SendWordUIType>)Delegate.Combine(mainCtrl.OnChgShowType, new Action<SendWordUIType>(OnChgShowType));
			m_mainCtrl.EventOnAskWord += OnAskWordCb;
			m_mainCtrl.EventOnFillWord += OnEventOnFillWord;
			m_mainCtrl.m_sendCtrl.EventOnSendWord += OnSendWordAction;
			m_mainCtrl.m_sendCtrl.EventOnWordItemClick += OnWordItemClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		FestivalWordUIController mainCtrl = m_mainCtrl;
		mainCtrl.OnChgShowType = (Action<SendWordUIType>)Delegate.Remove(mainCtrl.OnChgShowType, new Action<SendWordUIType>(OnChgShowType));
		m_mainCtrl.EventOnAskWord -= OnAskWordCb;
		m_mainCtrl.EventOnFillWord -= OnEventOnFillWord;
		m_mainCtrl.m_sendCtrl.EventOnSendWord -= OnSendWordAction;
		m_mainCtrl.m_sendCtrl.EventOnWordItemClick -= OnWordItemClick;
		base.ClearAllContextAndRes();
	}

	private void OnReceiveRewardCb(UIControllerBase p1)
	{
		StartReceiveWordsRewardNetTask();
	}

	private void OnChgShowType(SendWordUIType p1)
	{
		if (p1 == SendWordUIType.MyWord)
		{
			m_curType = p1;
			UpdatePanel();
		}
		else
		{
			StartAuspiciousGetAskWordOfFriendsNetTask();
		}
	}

	protected override void UpdateView()
	{
		bool p = false;
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
			p = true;
		}
		UpdatePanel(p);
	}

	protected override void PostUpdateView()
	{
	}

	private void UpdatePanel(bool p1 = false)
	{
		m_mainCtrl.ShowView(m_curType, p1);
		if (m_curType == SendWordUIType.MyWord)
		{
			m_mainCtrl.UpdateMyWord();
		}
		else
		{
			m_mainCtrl.ShowSendList(m_askWordInfos);
		}
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		m_curType = SendWordUIType.MyWord;
		Singleton<EventManager>.Instance._0024bOb(EventID.SpringFestival_RedPointUpdate);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void InitIntent(UIIntentCustom p1)
	{
	}

	private void OnAskWordCb(int p1)
	{
		StartAskWordNetTask(p1);
	}

	private void StartAskWordNetTask(int p1)
	{
		if (!m_playerContext.GamePlayer._0024qvD(p1, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		WordsAuspiciousSetAskWordNetTask wordsAuspiciousSetAskWordNetTask = new WordsAuspiciousSetAskWordNetTask(p1);
		wordsAuspiciousSetAskWordNetTask.EventOnStop += (Task task) =>
		{
			if (task is WordsAuspiciousSetAskWordNetTask { IsNetworkError: false } wordsAuspiciousSetAskWordNetTask2)
			{
				if (wordsAuspiciousSetAskWordNetTask2.Result == 0)
				{
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(wordsAuspiciousSetAskWordNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		wordsAuspiciousSetAskWordNetTask.Start();
	}

	private void OnEventOnFillWord(FestivalWordItemMyUIController p1)
	{
		StartAuspiciousFillWordNetTask(p1);
	}

	private void OnSendWordAction(EnvelopeSendItemUIController p1)
	{
		StartAuspiciousGiveWordNetTask(p1.m_userSummary.UserId, p1.m_askWordId);
	}

	private void OnWordItemClick(EnvelopeSendItemUIController p1)
	{
	}

	private void ShowRewardList()
	{
		List<ShowRewardListInfo> list = new List<ShowRewardListInfo>();
		Dictionary<int, ConfigDataWordsAuspiciousCoupletsInfo> allConfigDataWordsAuspiciousCoupletsInfo = ConfigDataLoader.Instance.GetAllConfigDataWordsAuspiciousCoupletsInfo();
		List<int> list2 = m_playerContext.GamePlayer._0024svD().ToList();
		foreach (KeyValuePair<int, ConfigDataWordsAuspiciousCoupletsInfo> item2 in allConfigDataWordsAuspiciousCoupletsInfo)
		{
			List<BagItem> p = new List<BagItem>();
			int reward = item2.Value.Reward;
			string p2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SpringFestivalTip7), item2.Key);
			CommonLogicUtil.ConvertDropIdToBagItemBase(reward, out p);
			bool p3 = list2.Contains(item2.Key);
			ShowRewardListInfo item = new ShowRewardListInfo(p, p2, p3, 0);
			list.Add(item);
		}
		ShowRewardListUITask.StartUITask(list);
	}

	private void StartReceiveWordsRewardNetTask()
	{
		if (!GameStaticVar.gamePlayer._0024PvD(out var _))
		{
			ShowRewardList();
			return;
		}
		ReceiveWordsAuspiciousRewardNetTask receiveWordsAuspiciousRewardNetTask = new ReceiveWordsAuspiciousRewardNetTask();
		receiveWordsAuspiciousRewardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ReceiveWordsAuspiciousRewardNetTask { IsNetworkError: false } receiveWordsAuspiciousRewardNetTask2)
			{
				if (receiveWordsAuspiciousRewardNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(receiveWordsAuspiciousRewardNetTask2.m_rewardItems);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(receiveWordsAuspiciousRewardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		receiveWordsAuspiciousRewardNetTask.Start();
	}

	private void StartAuspiciousFillWordNetTask(FestivalWordItemMyUIController p1)
	{
		CoupletsScrollType scrollType = p1.ScrollType;
		int wordId = p1.m_wordId;
		int wordIndex = p1.FillInfo.WordIndex;
		if (!GameStaticVar.gamePlayer._0024pvD(scrollType, wordId, wordIndex, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		WordsAuspiciousFillWordNetTask wordsAuspiciousFillWordNetTask = new WordsAuspiciousFillWordNetTask(scrollType, wordId, wordIndex);
		wordsAuspiciousFillWordNetTask.EventOnStop += (Task task) =>
		{
			if (task is WordsAuspiciousFillWordNetTask { IsNetworkError: false } wordsAuspiciousFillWordNetTask2)
			{
				if (wordsAuspiciousFillWordNetTask2.Result == 0)
				{
					p1.PlayLightAni(() =>
					{
						StartUpdatePipeLine();
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(wordsAuspiciousFillWordNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		wordsAuspiciousFillWordNetTask.Start();
	}

	private void StartAuspiciousGiveWordNetTask(string p1, int p2)
	{
		if (!GameStaticVar.gamePlayer._0024rvD(p1, p2, out var p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		WordsAuspiciousGiveWordNetTask wordsAuspiciousGiveWordNetTask = new WordsAuspiciousGiveWordNetTask(p1, p2);
		wordsAuspiciousGiveWordNetTask.EventOnStop += (Task task) =>
		{
			if (task is WordsAuspiciousGiveWordNetTask { IsNetworkError: false } wordsAuspiciousGiveWordNetTask2)
			{
				if (wordsAuspiciousGiveWordNetTask2.Result == 0)
				{
					int gainId = wordsAuspiciousGiveWordNetTask2.m_gainId;
					ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(gainId);
					List<BagItem> list = new List<BagItem>();
					if (configDataWordsAuspiciousInfo != null && configDataWordsAuspiciousInfo.WordItem != 0)
					{
						List<BagItem> p4 = new List<BagItem>();
						CommonLogicUtil.ConvertDropIdToBagItemBase(configDataWordsAuspiciousInfo.WordItem, out p4);
						list.AddRange(p4);
					}
					list.AddRange(wordsAuspiciousGiveWordNetTask2.m_rewardItems);
					ShowRewardUITask.StartUITask(list);
					foreach (AskWordInfo askWordInfo in m_askWordInfos)
					{
						if (askWordInfo.m_playerUserId == p1)
						{
							m_askWordInfos.Remove(askWordInfo);
							break;
						}
					}
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(wordsAuspiciousGiveWordNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("WordsAuspiciousGiveWordNetTask is null or error !");
			}
		};
		wordsAuspiciousGiveWordNetTask.Start();
	}

	private void StartAuspiciousGetAskWordOfFriendsNetTask()
	{
		WordsAuspiciousGetAskWordOfFriendsNetTask wordsAuspiciousGetAskWordOfFriendsNetTask = new WordsAuspiciousGetAskWordOfFriendsNetTask();
		wordsAuspiciousGetAskWordOfFriendsNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is WordsAuspiciousGetAskWordOfFriendsNetTask { IsNetworkError: false } wordsAuspiciousGetAskWordOfFriendsNetTask2)
			{
				if (wordsAuspiciousGetAskWordOfFriendsNetTask2.Result == 0)
				{
					m_curType = SendWordUIType.SendFriend;
					m_askWordInfos = wordsAuspiciousGetAskWordOfFriendsNetTask2.m_wordList;
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(wordsAuspiciousGetAskWordOfFriendsNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("WordsAuspiciousGiveWordNetTask is null or error !");
			}
		};
		wordsAuspiciousGetAskWordOfFriendsNetTask.Start();
	}
}
