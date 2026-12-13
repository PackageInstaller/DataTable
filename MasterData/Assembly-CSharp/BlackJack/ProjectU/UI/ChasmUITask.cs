using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Client;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ChasmUITask(string _1) : UITask(typeof(ChasmUITask).Name)
{
	private ChasmUIController m_mainCtrl;

	private ChasmCommitUIController m_commitCtrl;

	private ChasmBossMissionUIController m_bossMissionCtrl;

	private ChasmIntelligenceUIController m_informatinoCtrl;

	private ChasmMapUIController m_mapCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ChasmUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToInfoPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "ChasmUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChasmUIController"),
			m_attachLayerName = "ChasmUILayer",
			m_attachPath = "./"
		}
	};

	private ChasmCommitUIController commitCtrl
	{
		get
		{
			if (null == m_commitCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToMissionPrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_commitCtrl = GameObjectUtility.AddControllerToGameObject<ChasmCommitUIController>(gameObject);
				m_commitCtrl.EventOnConfirmBtnClick += OnSubmitToServerBtnClick;
			}
			return m_commitCtrl;
		}
	}

	private ChasmBossMissionUIController bossMissionCtrl
	{
		get
		{
			if (null == m_bossMissionCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToMissionRankPrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_bossMissionCtrl = GameObjectUtility.AddControllerToGameObject<ChasmBossMissionUIController>(gameObject);
				m_bossMissionCtrl.EventOnGetRewardBtnClick += OnGetBosssNodeRewardBtnClick;
				m_bossMissionCtrl.EventOnBossGotoBtnClick += OnBossGotoBtnClick;
				m_bossMissionCtrl.EventOnClose += OnRefreshFromSubPanel;
			}
			return m_bossMissionCtrl;
		}
	}

	private ChasmIntelligenceUIController informationCtrl
	{
		get
		{
			if (null == m_informatinoCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToIntelligencePrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_informatinoCtrl = GameObjectUtility.AddControllerToGameObject<ChasmIntelligenceUIController>(gameObject);
				m_informatinoCtrl.EventOnInformationNodeBtnClick += OnGetInformationNodeRewardBtnClick;
				m_informatinoCtrl.EventOnClose += OnRefreshFromSubPanel;
			}
			return m_informatinoCtrl;
		}
	}

	private ChasmMapUIController mapCtrl
	{
		get
		{
			if (null == m_mapCtrl)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToMapPrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_mapCtrl = GameObjectUtility.AddControllerToGameObject<ChasmMapUIController>(gameObject);
			}
			return m_mapCtrl;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ChasmUITask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ChasmUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.EventOnSubmitBtnClick += OnSubmitBtnClick;
		m_mainCtrl.EventOnInformationNodeBtnClick += OnInformationNodeBtnClick;
		m_mainCtrl.EventOnBossInfoNodeBtnClick += OnBossInfoNodeBtnClick;
		m_mainCtrl.EventOnMapBtnClick += OnMapBtnClick;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowEffect(), _1: true, OnUIPrcoessEnd);
		}
		m_mainCtrl.UpdateView();
	}

	private void OnUIPrcoessEnd(UIProcess _1, bool _1)
	{
	}

	private void CheckDialogNodes(bool _1)
	{
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		if (chasm == null)
		{
			return;
		}
		ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(chasm._0024cdd());
		if (configDataChasmClientInfo == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < configDataChasmClientInfo.DialogNodes.Count; i++)
		{
			IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo(configDataChasmClientInfo.DialogNodes.get_Item(i));
			if (nodeInfo == null || !nodeInfo._0024QCd() || !ChasmUIUtil.NeedPlayDialogEffect(nodeInfo._0024qCd()))
			{
				continue;
			}
			num = ((nodeInfo._0024pCd().NodeParam != null && nodeInfo._0024pCd().NodeParam.Count > 0) ? nodeInfo._0024pCd().NodeParam.get_Item(0) : 0);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
			if (num != 0 && (uITaskBase == null || uITaskBase.State != TaskState.Running))
			{
				ChasmUIUtil.SetDialogEffectRedPoint(nodeInfo._0024qCd());
				DialogUITask.StartDialogUITask(num, DialogCallType.Normal, delegate
				{
					CheckDialogNodes(_1: true);
				});
				break;
			}
		}
	}

	private void InitPipeline(UIIntent _1)
	{
		ChasmUIUtil.UpdateGlobalChasmInfo(OnGetGlobalChasmInfoBack);
	}

	private void OnGetGlobalChasmInfoBack(bool _1)
	{
		if (State == TaskState.Running)
		{
			if (!_1)
			{
				OnCloseBtnClick(null);
			}
			else
			{
				StartUpdatePipeLine();
			}
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnMapBtnClick()
	{
		Debug.Log("ChasmUITask show Map");
		mapCtrl.Show();
	}

	private void OnSubmitBtnClick()
	{
		Debug.Log("ChasmUITask show submit");
		commitCtrl.Show();
	}

	private void OnSubmitToServerBtnClick()
	{
		if (!ChasmUIUtil.CanOpen())
		{
			return;
		}
		int  = 7801;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(projectUPlayerContext.GamePlayer._0024sPd()._0024ZCd().ItemId);
			int num = ((configDataItemInfo != null) ? projectUPlayerContext.GamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType) : 0);
			projectUPlayerContext.GamePlayer._0024FID(projectUPlayerContext.GamePlayer._0024sPd()._0024cdd(), num, out , out var _2);
			if ( != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo();
				return;
			}
			SubmitChasmItemNetwork submitChasmItemNetwork = new SubmitChasmItemNetwork(projectUPlayerContext.GamePlayer._0024sPd()._0024cdd(), _2);
			submitChasmItemNetwork.EventOnStop += OnSubmitBack;
			submitChasmItemNetwork.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo();
		}
	}

	private void OnSubmitBack(Task _1)
	{
		if (_1 is SubmitChasmItemNetwork submitChasmItemNetwork)
		{
			if (submitChasmItemNetwork.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(submitChasmItemNetwork.Result);
			}
			else
			{
				ShowRewardUITask.StartUITask(submitChasmItemNetwork.RewardItems);
			}
			commitCtrl.Show();
			OnRefreshFromSubPanel();
			ChasmUIUtil.UpdateRedPoint();
		}
	}

	private void OnInformationNodeBtnClick(ConfigDataChasmNodeInfo _1)
	{
		IChasmNodeBase chasmNodeBase = ((_1 != null) ? ChasmUIUtil.GetNodeInfo(_1.ID) : null);
		if (chasmNodeBase != null)
		{
			if (!chasmNodeBase._0024QCd())
			{
				TipWindowUITask.ShowTipWindow(ChasmUIUtil.GetChasmNodeUnlockHint(_1));
				return;
			}
			Debug.Log("ChasmUITask show information ConfigId = " + _1.ID);
			informationCtrl.Show(_1);
		}
	}

	private void OnBossInfoNodeBtnClick(ConfigDataChasmNodeInfo _1)
	{
		IChasmNodeBase chasmNodeBase = ((_1 != null) ? ChasmUIUtil.GetNodeInfo(_1.ID) : null);
		if (chasmNodeBase != null)
		{
			if (!chasmNodeBase._0024QCd())
			{
				TipWindowUITask.ShowTipWindow(ChasmUIUtil.GetChasmNodeUnlockHint(_1));
			}
			else if (!ChasmUIUtil.IsOldRegionOpen())
			{
				DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
				DateTime dateTime2 = ChasmUIUtil.OldRegionOpenTime();
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmBossUnlock3), UIUtility.TimeSpanToString3(dateTime2 - dateTime, "00:00:00")));
			}
			else
			{
				Debug.Log("ChasmUITask show bossMission ConfigId = " + _1.ID);
				bossMissionCtrl.Show(_1);
			}
		}
	}

	private void OnGetInformationNodeRewardBtnClick(ConfigDataChasmNodeInfo _1)
	{
		OnGetNodeRewardBtnClick(_1, ENChasmNodeType.Information);
	}

	private void OnGetBosssNodeRewardBtnClick(ConfigDataChasmNodeInfo _1)
	{
		OnGetNodeRewardBtnClick(_1, ENChasmNodeType.Boss);
	}

	private void OnBossGotoBtnClick(ConfigDataChasmNodeInfo _1)
	{
		Debug.Log("ChasmUITask show OldRegion ConfigId = " + (_1?.ID ?? 0));
		bool flag = ((_1 == null || _1.NodeParam.Count < 1) ? true : false);
		if (!((!flag) ? (!OldRegionUtils.CanOldRegionLevelIn(_1.NodeParam.get_Item(0), _1: true)) : flag))
		{
			OldRegionSingleUITask.StartUITask(m_currIntent, _1.NodeParam.get_Item(0));
		}
	}

	private void OnGetNodeRewardBtnClick(ConfigDataChasmNodeInfo _1, ENChasmNodeType _1)
	{
		if (!ChasmUIUtil.CanOpen())
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IChasmNodeBase chasmNodeBase = ((_1 != null) ? ChasmUIUtil.GetNodeInfo(_1.ID) : null);
		if (_1 == null || chasmNodeBase == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int _2 = 0;
		projectUPlayerContext.GamePlayer._0024EID(projectUPlayerContext.GamePlayer._0024sPd()._0024cdd(), chasmNodeBase._0024qCd(), out _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		GetChasmNodeRewardReqNetwork getChasmNodeRewardReqNetwork = new GetChasmNodeRewardReqNetwork(projectUPlayerContext.GamePlayer._0024sPd()._0024cdd(), chasmNodeBase._0024qCd());
		getChasmNodeRewardReqNetwork.EventOnStop += (Task task) =>
		{
			if (task is GetChasmNodeRewardReqNetwork getChasmNodeRewardReqNetwork2)
			{
				if (getChasmNodeRewardReqNetwork2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(getChasmNodeRewardReqNetwork2.Result);
				}
				else
				{
					ShowRewardUITask.StartUITask(getChasmNodeRewardReqNetwork2.RewardItems);
					if (_1 == ENChasmNodeType.Information)
					{
						informationCtrl.Show(informationCtrl.m_nodeConfig, _1: false);
					}
					else if (_1 == ENChasmNodeType.Boss)
					{
						bossMissionCtrl.Show(bossMissionCtrl.m_nodeConfig, _1: false);
					}
				}
			}
		};
		getChasmNodeRewardReqNetwork.Start();
	}

	private void OnRefreshFromSubPanel()
	{
		Debug.Log("ChasmUITask show Main window From Others");
		StartUpdatePipeLine();
	}
}
