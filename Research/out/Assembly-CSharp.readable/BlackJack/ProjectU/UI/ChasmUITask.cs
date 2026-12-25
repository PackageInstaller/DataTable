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

public class ChasmUITask(string p1) : UITask(typeof(ChasmUITask).Name)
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
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToMissionPrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_commitCtrl = GameObjectUtility.AddControllerToGameObject<ChasmCommitUIController>(p);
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
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToMissionRankPrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_bossMissionCtrl = GameObjectUtility.AddControllerToGameObject<ChasmBossMissionUIController>(p);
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
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToIntelligencePrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_informatinoCtrl = GameObjectUtility.AddControllerToGameObject<ChasmIntelligenceUIController>(p);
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
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/ListenToMapPrefab.prefab"), MainLayer.LayerPrefabRoot.transform.parent);
				m_mapCtrl = GameObjectUtility.AddControllerToGameObject<ChasmMapUIController>(p);
			}
			return m_mapCtrl;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(ChasmUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2);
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

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeline(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		return base.OnResume(p1, p2);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowEffect(), p2: true, OnUIPrcoessEnd);
		}
		m_mainCtrl.UpdateView();
	}

	private void OnUIPrcoessEnd(UIProcess p1, bool p2)
	{
	}

	private void CheckDialogNodes(bool p1)
	{
		IGlobalEventOfChasm chasm = ChasmUIUtil.GetChasm();
		if (chasm == null)
		{
			return;
		}
		ConfigDataChasmClientInfo configDataChasmClientInfo = ConfigDataLoader.Instance.GetConfigDataChasmClientInfo(chasm._0024gId());
		if (configDataChasmClientInfo == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < configDataChasmClientInfo.DialogNodes.Count; i++)
		{
			IChasmNodeBase nodeInfo = ChasmUIUtil.GetNodeInfo(configDataChasmClientInfo.DialogNodes.get_Item(i));
			if (nodeInfo == null || !nodeInfo._0024Uid() || !ChasmUIUtil.NeedPlayDialogEffect(nodeInfo._0024uid()))
			{
				continue;
			}
			num = ((nodeInfo._0024tid().NodeParam != null && nodeInfo._0024tid().NodeParam.Count > 0) ? nodeInfo._0024tid().NodeParam.get_Item(0) : 0);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
			if (num != 0 && (uITaskBase == null || uITaskBase.State != TaskState.Running))
			{
				ChasmUIUtil.SetDialogEffectRedPoint(nodeInfo._0024uid());
				DialogUITask.StartDialogUITask(num, DialogCallType.Normal, (int num2) =>
				{
					CheckDialogNodes(p1: true);
				});
				break;
			}
		}
	}

	private void InitPipeline(UIIntent p1)
	{
		ChasmUIUtil.UpdateGlobalChasmInfo(OnGetGlobalChasmInfoBack);
	}

	private void OnGetGlobalChasmInfoBack(bool p1)
	{
		if (State == TaskState.Running)
		{
			if (!p1)
			{
				OnCloseBtnClick(null);
			}
			else
			{
				StartUpdatePipeLine();
			}
		}
	}

	private void OnCloseBtnClick(UIControllerBase p1)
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
		int p = 7801;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(projectUPlayerContext.GamePlayer._0024yvd()._0024DId().ItemId);
			int p2 = ((configDataItemInfo != null) ? projectUPlayerContext.GamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType) : 0);
			projectUPlayerContext.GamePlayer._0024XOD(projectUPlayerContext.GamePlayer._0024yvd()._0024gId(), p2, out p, out var p3);
			if (p != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(p);
				return;
			}
			SubmitChasmItemNetwork submitChasmItemNetwork = new SubmitChasmItemNetwork(projectUPlayerContext.GamePlayer._0024yvd()._0024gId(), p3);
			submitChasmItemNetwork.EventOnStop += OnSubmitBack;
			submitChasmItemNetwork.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
		}
	}

	private void OnSubmitBack(Task p1)
	{
		if (p1 is SubmitChasmItemNetwork submitChasmItemNetwork)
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

	private void OnInformationNodeBtnClick(ConfigDataChasmNodeInfo p1)
	{
		IChasmNodeBase chasmNodeBase = ((p1 != null) ? ChasmUIUtil.GetNodeInfo(p1.ID) : null);
		if (chasmNodeBase != null)
		{
			if (!chasmNodeBase._0024Uid())
			{
				TipWindowUITask.ShowTipWindow(ChasmUIUtil.GetChasmNodeUnlockHint(p1));
				return;
			}
			Debug.Log("ChasmUITask show information ConfigId = " + p1.ID);
			informationCtrl.Show(p1);
		}
	}

	private void OnBossInfoNodeBtnClick(ConfigDataChasmNodeInfo p1)
	{
		IChasmNodeBase chasmNodeBase = ((p1 != null) ? ChasmUIUtil.GetNodeInfo(p1.ID) : null);
		if (chasmNodeBase != null)
		{
			if (!chasmNodeBase._0024Uid())
			{
				TipWindowUITask.ShowTipWindow(ChasmUIUtil.GetChasmNodeUnlockHint(p1));
			}
			else if (!ChasmUIUtil.IsOldRegionOpen())
			{
				DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
				DateTime dateTime2 = ChasmUIUtil.OldRegionOpenTime();
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock3), UIUtility.TimeSpanToString3(dateTime2 - dateTime, "00:00:00")));
			}
			else
			{
				Debug.Log("ChasmUITask show bossMission ConfigId = " + p1.ID);
				bossMissionCtrl.Show(p1);
			}
		}
	}

	private void OnGetInformationNodeRewardBtnClick(ConfigDataChasmNodeInfo p1)
	{
		OnGetNodeRewardBtnClick(p1, ENChasmNodeType.Information);
	}

	private void OnGetBosssNodeRewardBtnClick(ConfigDataChasmNodeInfo p1)
	{
		OnGetNodeRewardBtnClick(p1, ENChasmNodeType.Boss);
	}

	private void OnBossGotoBtnClick(ConfigDataChasmNodeInfo p1)
	{
		Debug.Log("ChasmUITask show OldRegion ConfigId = " + (p1?.ID ?? 0));
		bool flag = ((p1 == null || p1.NodeParam.Count < 1) ? true : false);
		if (!((!flag) ? (!OldRegionUtils.CanOldRegionLevelIn(p1.NodeParam.get_Item(0), p2: true)) : flag))
		{
			OldRegionSingleUITask.StartUITask(m_currIntent, p1.NodeParam.get_Item(0));
		}
	}

	private void OnGetNodeRewardBtnClick(ConfigDataChasmNodeInfo p1, ENChasmNodeType p2)
	{
		if (!ChasmUIUtil.CanOpen())
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IChasmNodeBase chasmNodeBase = ((p1 != null) ? ChasmUIUtil.GetNodeInfo(p1.ID) : null);
		if (p1 == null || chasmNodeBase == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int p3 = 0;
		projectUPlayerContext.GamePlayer._0024WOD(projectUPlayerContext.GamePlayer._0024yvd()._0024gId(), chasmNodeBase._0024uid(), out p3);
		if (p3 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		GetChasmNodeRewardReqNetwork getChasmNodeRewardReqNetwork = new GetChasmNodeRewardReqNetwork(projectUPlayerContext.GamePlayer._0024yvd()._0024gId(), chasmNodeBase._0024uid());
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
					if (p2 == ENChasmNodeType.Information)
					{
						informationCtrl.Show(informationCtrl.m_nodeConfig, p2: false);
					}
					else if (p2 == ENChasmNodeType.Boss)
					{
						bossMissionCtrl.Show(bossMissionCtrl.m_nodeConfig, p2: false);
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
