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

	public static XiYouSingleResultUITask StartTask(XiyouRewardEventInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(XiYouSingleResultUITask).Name);
		uIIntentCustom.SetParam("p0", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as XiYouSingleResultUITask;
	}

	public XiYouSingleResultUITask(string _1)
		: base(typeof(XiYouSingleResultUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (m_playerInfoCtrl != null)
		{
			m_playerInfoCtrl.Show(false, true);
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
			PlayUIProcess(CreateUIProcess(_1: true));
			m_playerInfoCtrl.Show(true, true);
		}
		m_playerInfoCtrl.UpdatePlayerInfo(GameStaticVar.gamePlayer._0024TUD(), m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		m_mainCtrl.UpdateView(m_rewardEventInfo.RewardItems);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_rewardEventInfo = _1.GetClassParam<XiyouRewardEventInfo>("p0");
		_1.RemoveParam("p0");
		m_rewardParams.Clear();
	}

	private UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = m_mainCtrl.CreateUIPlayingEffectInfo(_1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void Close(bool _1 = false)
	{
		if (_1 || IsAllGet)
		{
			new XiYouWayPointEventCompleteNetTask().Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
			{
				if (xiYouWayPointEventCompleteNetTask.Result == 0)
				{
					PlayUIProcess(CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
					{
						if (flag)
						{
							Pause();
							Singleton<EventManager>.Instance._0024RNb(EventID.XiYouWayPointFinish);
						}
					});
				}
			});
			return;
		}
		PlayUIProcess(CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnOneCollect(int _1)
	{
		List<XiyouRewardEventInfo.RewardItem> rewardItems = m_rewardEventInfo.RewardItems;
		if (_1 < 0 || _1 >= rewardItems.Count)
		{
			Debug.LogError($"xiyou reward index={_1}, list count={rewardItems.Count}");
			return;
		}
		XiyouRewardEventInfo.RewardItem rewardItem = rewardItems.get_Item(_1);
		if (!rewardItem.IsSelect)
		{
			m_rewardParams.Clear();
			if (rewardItem.Type == XiyouRewardType.XiyouRewardType_RelicChest)
			{
				m_chooseChestDict.Clear();
				m_chooseChestDict.set_Item(_1, rewardItem.Relics);
				OpenSelectRelicTask();
			}
			else
			{
				XiyouGetRewardReqParam xiyouGetRewardReqParam = Singleton<ClassPoolManager>.Instance.Fetch<XiyouGetRewardReqParam>();
				xiyouGetRewardReqParam.Index = _1;
				xiyouGetRewardReqParam.SubIndex = 0;
				m_rewardParams.Add(xiyouGetRewardReqParam);
				GetReward();
			}
		}
	}

	private void OnCollectAllClick(UIControllerBase _1)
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
				EnableUIInput(true, true);
				GetReward();
				break;
			}
			EnableUIInput(true, true);
			m_isInChoose = true;
			XiYouRelicChooseUITask.StartUITask(null, m_chooseChestDict.First().Value, 1, OnSelectRelicBack, false);
		}
	}

	private void OnSelectRelicBack(List<int> _1, bool _1)
	{
		if (!_1)
		{
			EnableUIInput(false, false);
			KeyValuePair<int, List<XiyouRelicInfo>> keyValuePair = m_chooseChestDict.First();
			int num = -1;
			if (!_1.IsNullOrEmpty())
			{
				num = _1.First();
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
		xiYouWayPointRewardGetNetTask.Send((XiYouWayPointRewardGetNetTask xiYouWayPointRewardGetNetTask2) =>
		{
			if (xiYouWayPointRewardGetNetTask2.Result == 0)
			{
				StartUpdatePipeLine(null, _1: false, _1: false, _1: true, (bool flag) =>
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

	private void OnCloseClick(UIControllerBase _1)
	{
		Close();
	}

	private void OnSkipClick(UIControllerBase _1)
	{
		Close(_1: true);
	}
}
