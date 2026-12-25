using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.UI;

public class XiYouSingleResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouSingleResultUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouReceiveAwardPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouSingleResultRoguePlayerInfoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouDownListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouSingleResultUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouSingleResultUICtrl"),
			m_ctrlName = "XiYouSingleResultUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouSingleResultRoguePlayerInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRoguePlayerInfoUIController"),
			m_ctrlName = "XiYouRoguePlayerInfoUIController"
		}
	};

	private XiYouSingleResultUICtrl m_mainCtrl;

	private XiYouRoguePlayerInfoUIController m_playerInfoCtrl;

	private List<XiyouGetRewardReqParam> m_rewardParams = new List<XiyouGetRewardReqParam>();

	private Dictionary<int, List<XiyouRelicInfo>> m_chooseChestDict = new Dictionary<int, List<XiyouRelicInfo>>();

	private bool m_isInChoose;

	private XiyouRewardEventInfo m_rewardEventInfo;

	private const string m_eventInfoParam = "p0";

	private bool IsAllGet
	{
		get
		{
			foreach (XiyouRewardEventInfo.RewardItem rewardItem in m_rewardEventInfo.RewardItems)
			{
				if (!rewardItem.IsSelect)
				{
					return false;
				}
			}
			return true;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XiYouSingleResultUITask StartTask(XiyouRewardEventInfo p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(XiYouSingleResultUITask).Name);
		uIIntentCustom.SetParam("p0", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as XiYouSingleResultUITask;
	}

	public XiYouSingleResultUITask(string p1)
		: base(typeof(XiYouSingleResultUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (m_playerInfoCtrl != null)
		{
			m_playerInfoCtrl.Show(p1: false, p2: true);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XiYouSingleResultUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCollect = OnOneCollect;
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_acceptButton", OnCollectAllClick);
			m_mainCtrl.SetButtonClickListener("m_skipButton", OnSkipClick);
		}
		m_playerInfoCtrl = m_uiCtrlArray[1] as XiYouRoguePlayerInfoUIController;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray.Length >= 2 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCollect = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(CreateUIProcess(p1: true));
			m_playerInfoCtrl.Show(p1: true, p2: true);
		}
		m_playerInfoCtrl.UpdatePlayerInfo(GameStaticVar.gamePlayer._0024nbe(), m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		m_mainCtrl.UpdateView(m_rewardEventInfo.RewardItems);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_rewardEventInfo = p1.GetClassParam<XiyouRewardEventInfo>("p0");
		p1.RemoveParam("p0");
		m_rewardParams.Clear();
	}

	private UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = m_mainCtrl.CreateUIPlayingEffectInfo(p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void Close(bool p1 = false)
	{
		if (p1 || IsAllGet)
		{
			new XiYouWayPointEventCompleteNetTask().Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
			{
				if (xiYouWayPointEventCompleteNetTask.Result == 0)
				{
					PlayUIProcess(CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
					{
						if (flag)
						{
							Pause();
							Singleton<EventManager>.Instance._0024bOb(EventID.XiYouWayPointFinish);
						}
					});
				}
			});
			return;
		}
		PlayUIProcess(CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnOneCollect(int p1)
	{
		List<XiyouRewardEventInfo.RewardItem> rewardItems = m_rewardEventInfo.RewardItems;
		if (p1 < 0 || p1 >= rewardItems.Count)
		{
			Debug.LogError($"xiyou reward index={p1}, list count={rewardItems.Count}");
			return;
		}
		XiyouRewardEventInfo.RewardItem rewardItem = rewardItems.get_Item(p1);
		if (!rewardItem.IsSelect)
		{
			m_rewardParams.Clear();
			if (rewardItem.Type == XiyouRewardType.XiyouRewardType_RelicChest)
			{
				m_chooseChestDict.Clear();
				m_chooseChestDict.set_Item(p1, rewardItem.Relics);
				OpenSelectRelicTask();
			}
			else
			{
				XiyouGetRewardReqParam xiyouGetRewardReqParam = Singleton<ClassPoolManager>.Instance.Fetch<XiyouGetRewardReqParam>();
				xiyouGetRewardReqParam.Index = p1;
				xiyouGetRewardReqParam.SubIndex = 0;
				m_rewardParams.Add(xiyouGetRewardReqParam);
				GetReward();
			}
		}
	}

	private void OnCollectAllClick(UIControllerBase p1)
	{
		if (IsAllGet)
		{
			Close();
			return;
		}
		m_rewardParams.Clear();
		int num = -1;
		foreach (XiyouRewardEventInfo.RewardItem rewardItem in m_rewardEventInfo.RewardItems)
		{
			num++;
			if (!rewardItem.IsSelect && rewardItem.Type != XiyouRewardType.XiyouRewardType_RelicChest)
			{
				XiyouGetRewardReqParam xiyouGetRewardReqParam = Singleton<ClassPoolManager>.Instance.Fetch<XiyouGetRewardReqParam>();
				xiyouGetRewardReqParam.Index = num;
				xiyouGetRewardReqParam.SubIndex = 0;
				m_rewardParams.Add(xiyouGetRewardReqParam);
			}
		}
		m_chooseChestDict.Clear();
		num = 0;
		foreach (XiyouRewardEventInfo.RewardItem rewardItem2 in m_rewardEventInfo.RewardItems)
		{
			if (!rewardItem2.IsSelect && rewardItem2.Type == XiyouRewardType.XiyouRewardType_RelicChest)
			{
				m_chooseChestDict.set_Item(num, rewardItem2.Relics);
			}
			num++;
		}
		if (!m_chooseChestDict.IsNullOrEmpty())
		{
			OpenSelectRelicTask();
		}
		else
		{
			GetReward();
		}
	}

	private void OpenSelectRelicTask()
	{
		m_corutineHelper.StartCorutine(ChooseChestEnumerator);
	}

	private IEnumerator ChooseChestEnumerator()
	{
		m_isInChoose = false;
		while (!m_chooseChestDict.IsNullOrEmpty())
		{
			while (m_isInChoose)
			{
				yield return null;
			}
			if (m_chooseChestDict.IsNullOrEmpty())
			{
				EnableUIInput(p1: true, p2: true);
				GetReward();
				break;
			}
			EnableUIInput(p1: true, p2: true);
			m_isInChoose = true;
			XiYouRelicChooseUITask.StartUITask(null, m_chooseChestDict.First().Value, 1, OnSelectRelicBack, p5: false);
		}
	}

	private void OnSelectRelicBack(List<int> p1, bool p2)
	{
		if (!p2)
		{
			EnableUIInput(p1: false, p2: false);
			KeyValuePair<int, List<XiyouRelicInfo>> keyValuePair = m_chooseChestDict.First();
			int num = -1;
			if (!p1.IsNullOrEmpty())
			{
				num = p1.First();
			}
			if (num >= 0)
			{
				XiyouGetRewardReqParam xiyouGetRewardReqParam = Singleton<ClassPoolManager>.Instance.Fetch<XiyouGetRewardReqParam>();
				xiyouGetRewardReqParam.Index = keyValuePair.Key;
				xiyouGetRewardReqParam.SubIndex = num;
				m_rewardParams.Add(xiyouGetRewardReqParam);
			}
			m_chooseChestDict.Remove(keyValuePair.Key);
			m_isInChoose = false;
		}
	}

	private void GetReward()
	{
		if (m_rewardParams.IsNullOrEmpty())
		{
			return;
		}
		XiYouWayPointRewardGetNetTask xiYouWayPointRewardGetNetTask = new XiYouWayPointRewardGetNetTask(m_rewardParams);
		xiYouWayPointRewardGetNetTask.Send((XiYouWayPointRewardGetNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				StartUpdatePipeLine(null, p2: false, p3: false, p4: true, (bool flag) =>
				{
					if (flag && IsAllGet)
					{
						Close();
					}
				});
			}
		});
		xiYouWayPointRewardGetNetTask.Start();
		m_rewardParams.Clear();
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		Close();
	}

	private void OnSkipClick(UIControllerBase p1)
	{
		Close(p1: true);
	}
}
