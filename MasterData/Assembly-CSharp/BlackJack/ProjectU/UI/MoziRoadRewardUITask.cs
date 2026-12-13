using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MoziRoadRewardUITask(string _1) : UITask(_1)
{
	private int m_moziContentId;

	private int m_selfScore;

	private MoziRoadRewardUIController m_mainCtrl;

	private List<MoziRoadRewardItemData> m_rewardList = new List<MoziRoadRewardItemData>();

	private readonly LayerDesc[][] m_layerDescs = new LayerDesc[4][]
	{
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadRewardUILayer",
				m_layerResPath = ConstDefine.m_moziRoadRewardResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadRewardUILayer",
				m_layerResPath = ConstDefine.m_xuanHaiYaoRewardResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadRewardUILayer",
				m_layerResPath = ConstDefine.m_tianJingShaRewardResPath,
				m_isUILayer = true
			}
		},
		new LayerDesc[1]
		{
			new LayerDesc
			{
				m_layerName = "MoziRoadRewardUILayer",
				m_layerResPath = ConstDefine.m_tianJingShaRewardResPath,
				m_isUILayer = true
			}
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadRewardUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadRewardUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadRewardUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs[(int)(MoziRoadUITask.m_type - 1)];

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MoziRoadRewardUITask StartTask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(MoziRoadRewardUITask).Name);
		uIIntentReturnable.SetParam("MoziContentId", _1);
		MoziRoadRewardUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as MoziRoadRewardUITask;
		if (obj == null)
		{
			Debug.LogError("MoziRoadRewardUITask start failed!");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AnalyseParam(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_moziContentId = uIIntentCustom.GetStructParam<int>("MoziContentId");
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as MoziRoadRewardUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.EventOnRewardGetBtnClick = OnRewardGetBtnClick;
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnRewardGetBtnClick = null;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume || !m_mainCtrl.IsInShowState())
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
		}
		m_mainCtrl.UpdateSelfInfo(m_selfScore);
		m_mainCtrl.UpdateListView(m_rewardList);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			m_rewardList.Clear();
			Pause();
		});
	}

	private void OnRewardGetBtnClick(MoziRoadRewardItemData _1)
	{
		if (!MoziRoadUtils.IsActivityOpen(MoziRoadUITask.s_moziActivityId) || _1 == null || _1.IsGot || _1.RewardConfig.Score > m_selfScore)
		{
			return;
		}
		new MoziRoadReceiveScoreRewardNetTask(_1.RewardConfig.ID).Send((MoziRoadReceiveScoreRewardNetTask moziRoadReceiveScoreRewardNetTask) =>
		{
			if (moziRoadReceiveScoreRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(moziRoadReceiveScoreRewardNetTask.Rewards);
				UpdateData();
				m_mainCtrl.UpdateListView(m_rewardList, _1: false);
				Singleton<EventManager>.Instance._0024RNb(EventID.MoziRoad_RefreshRedPoint);
			}
		});
	}

	private void UpdateData()
	{
		if (m_rewardList.Count <= 0)
		{
			foreach (KeyValuePair<int, ConfigDataMoziScoreRewardInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataMoziScoreRewardInfo())
			{
				if (item.Value.ContentId == m_moziContentId)
				{
					MoziRoadRewardItemData moziRoadRewardItemData = new MoziRoadRewardItemData();
					moziRoadRewardItemData.RewardConfig = item.Value;
					m_rewardList.Add(moziRoadRewardItemData);
				}
			}
		}
		m_selfScore = m_playerContext.GamePlayer._0024LuD(m_moziContentId);
		for (int i = 0; i < m_rewardList.Count; i++)
		{
			m_rewardList.get_Item(i).IsGot = MoziRoadUtils.IsRewardGot(m_moziContentId, m_rewardList.get_Item(i).RewardConfig.ID);
		}
	}
}
