using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SweepResultUITask : UITask
{
	public enum ESweepType
	{
		None,
		Secrets,
		Rift,
		WayPoint,
		JiuRuTower,
		BossChallengeEx,
		UnRealSea,
		SouShen,
		Store,
		SoulAbyssNewHard,
		SpiritLight,
		SoulAbyss,
		JiangHu
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "SweepResultUILayer",
			m_layerResPath = ConstDefine.m_sweepResultResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SweepResultDetailUILayer",
			m_layerResPath = ConstDefine.m_sweepResultResDetailPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SweepResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SweepResultUIController"),
			m_ctrlName = "SweepResultUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SweepResultDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SweepResultDetailUIController"),
			m_ctrlName = "SweepResultDetailUIController"
		}
	};

	private SweepResultUIController m_mainCtrl;

	private SweepResultDetailUIController m_sweepDetailCtrl;

	private ESweepType m_sweepType;

	private SecretsCopyType m_secretsType;

	private int m_sectionId;

	private int m_eventId;

	private Action<bool> m_actionOnSweepSuccess;

	private Action<int> m_actionOnSweepFail;

	private BattleResultDataCollection m_collection;

	private ItemGetApproachData m_approachData;

	private SweepInstanceBase m_sweepInstance;

	private bool m_isBatchSweep;

	private const string ApproachGetDataInfo = "ApproachGetDataInfo";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SweepResultUITask StartTaskSecrets(SecretsCopyType p1, int p2, BattleResultDataCollection p3, ItemGetApproachData p4, Action<bool> p5, Action<int> p6 = null)
	{
		return StartTask(ESweepType.Secrets, p1, p2, 0, p3, p4, p5, p6);
	}

	public static SweepResultUITask StartTaskWayPoint(int p1, int p2, BattleResultDataCollection p3, ItemGetApproachData p4, Action<bool> p5)
	{
		return StartTask(ESweepType.WayPoint, SecretsCopyType.SecretsCopyType_None, p1, p2, p3, p4, p5);
	}

	public static SweepResultUITask StartTaskRift(int p1, BattleResultDataCollection p2, ItemGetApproachData p3, Action<bool> p4)
	{
		return StartTask(ESweepType.Rift, SecretsCopyType.SecretsCopyType_None, p1, 0, p2, p3, p4);
	}

	public static SweepResultUITask StartTaskJiuRuTower(JiuruTowerType p1, int p2, BattleResultDataCollection p3, ItemGetApproachData p4 = null, Action<bool> p5 = null, Action<int> p6 = null)
	{
		return StartTask(ESweepType.JiuRuTower, SecretsCopyType.SecretsCopyType_JiuRuTower, (int)p1, p2, p3, p4, p5, p6);
	}

	public static SweepResultUITask StartTaskBossChallengeEx(int p1, BattleResultDataCollection p2, ItemGetApproachData p3, Action<bool> p4)
	{
		return StartTask(ESweepType.BossChallengeEx, SecretsCopyType.SecretsCopyType_None, p1, 0, p2, p3, p4);
	}

	public static SweepResultUITask StartTaskUnRealSea(int p1, int p2, BattleResultDataCollection p3, ItemGetApproachData p4, Action<bool> p5 = null)
	{
		return StartTask(ESweepType.UnRealSea, SecretsCopyType.SecretsCopyType_None, p1, p2, p3, p4, p5);
	}

	public static SweepResultUITask StartTaskStoreSweep(int p1, BattleResultDataCollection p2, ItemGetApproachData p3, Action<bool> p4)
	{
		return StartTask(ESweepType.Store, SecretsCopyType.SecretsCopyType_None, p1, 0, p2, p3, p4);
	}

	public static SweepResultUITask StartSweepTask(ESweepType p1, int p2, BattleResultDataCollection p3, ItemGetApproachData p4, Action<bool> p5)
	{
		return StartTask(p1, SecretsCopyType.SecretsCopyType_None, p2, 0, p3, p4, p5);
	}

	private static SweepResultUITask StartTask(ESweepType p1, SecretsCopyType p2, int p3, int p4, BattleResultDataCollection p5, ItemGetApproachData p6, Action<bool> p7, Action<int> p8 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(SweepResultUITask).Name);
		uIIntentReturnable.SetParam("secretsType", p2);
		uIIntentReturnable.SetParam("sectionId", p3);
		uIIntentReturnable.SetParam("eventId", p4);
		uIIntentReturnable.SetParam("sweepType", p1);
		uIIntentReturnable.SetParam("collection", p5);
		uIIntentReturnable.SetParam("actionOnSweepSuccess", p7);
		uIIntentReturnable.SetParam("actionOnSweepFail", p8);
		uIIntentReturnable.SetParam("ApproachGetDataInfo", p6);
		Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is SweepResultUITask result))
		{
			Debug.LogError("start SweepResultUITask error! ");
			return null;
		}
		return result;
	}

	public SweepResultUITask(string p1)
		: base(p1)
	{
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.GamePlayer._0024npd(PlayerContext_OnEnergyChange);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024Npd(PlayerContext_OnEnergyChange);
		base.UnregisterPlayerContextEvents();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SweepResultUIController;
		if (m_mainCtrl != null)
		{
			SweepResultUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnAgainBtnClicked = (Action<int>)Delegate.Combine(mainCtrl.actionOnAgainBtnClicked, new Action<int>(OnAgainBtnClicked));
			SweepResultUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnCloseStateEnd = (Action<bool>)Delegate.Combine(mainCtrl2.actionOnCloseStateEnd, new Action<bool>(OnCloseStateEnd));
			SweepResultUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnRewardDetailBtnClicked = (Action)Delegate.Combine(mainCtrl3.actionOnRewardDetailBtnClicked, new Action(OnSweepRewardDetailClicked));
			SweepResultUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.actionOnSweepCountChange = (Action<int>)Delegate.Combine(mainCtrl4.actionOnSweepCountChange, new Action<int>(OnSweepCountChange));
		}
		m_sweepDetailCtrl = m_uiCtrlArray[1] as SweepResultDetailUIController;
		if (m_sweepDetailCtrl != null)
		{
			SweepResultDetailUIController sweepDetailCtrl = m_sweepDetailCtrl;
			sweepDetailCtrl.actionOnDetailPanelClose = (Action)Delegate.Combine(sweepDetailCtrl.actionOnDetailPanelClose, new Action(OnSweepRewardDetailClose));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			SweepResultUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnAgainBtnClicked = (Action<int>)Delegate.Remove(mainCtrl.actionOnAgainBtnClicked, new Action<int>(OnAgainBtnClicked));
			SweepResultUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnCloseStateEnd = (Action<bool>)Delegate.Remove(mainCtrl2.actionOnCloseStateEnd, new Action<bool>(OnCloseStateEnd));
			SweepResultUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnRewardDetailBtnClicked = (Action)Delegate.Remove(mainCtrl3.actionOnRewardDetailBtnClicked, new Action(OnSweepRewardDetailClicked));
			SweepResultUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.actionOnSweepCountChange = (Action<int>)Delegate.Remove(mainCtrl4.actionOnSweepCountChange, new Action<int>(OnSweepCountChange));
		}
		if (m_sweepDetailCtrl != null)
		{
			SweepResultDetailUIController sweepDetailCtrl = m_sweepDetailCtrl;
			sweepDetailCtrl.actionOnDetailPanelClose = (Action)Delegate.Remove(sweepDetailCtrl.actionOnDetailPanelClose, new Action(OnSweepRewardDetailClose));
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_sweepInstance = null;
		AnalyzeParam(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_sweepInstance = null;
		AnalyzeParam(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return m_sweepInstance == null;
	}

	protected override void UpdateDataCache()
	{
		switch (m_sweepType)
		{
		case ESweepType.Secrets:
			m_sweepInstance = new SweepInstanceSecrets(m_secretsType, m_sectionId, m_approachData);
			break;
		case ESweepType.Rift:
			m_sweepInstance = new SweepInstanceRift(m_sectionId, m_approachData);
			break;
		case ESweepType.WayPoint:
			m_sweepInstance = new SweepInstanceWayPoint(m_sectionId, m_eventId, m_approachData);
			break;
		case ESweepType.JiuRuTower:
			m_sweepInstance = new SweepInstanceJiuRuTower((JiuruTowerType)m_sectionId, m_eventId, m_approachData);
			break;
		case ESweepType.BossChallengeEx:
			m_sweepInstance = new SweepInstanceBossChallengeEx(m_sectionId, m_approachData);
			break;
		case ESweepType.UnRealSea:
			m_sweepInstance = new SweepInstanceUnRealSea(m_sectionId, m_eventId, m_approachData);
			break;
		case ESweepType.Store:
			m_sweepInstance = new SweepInstanceStore(m_sectionId, m_approachData);
			return;
		case ESweepType.SoulAbyssNewHard:
			m_sweepInstance = new SweepInstanceSoulAbyssNew(m_sectionId, m_approachData);
			return;
		case ESweepType.SoulAbyss:
			m_sweepInstance = new SweepInstanceSoulAbyss(m_sectionId, m_approachData);
			return;
		case ESweepType.SpiritLight:
			m_sweepInstance = new SweepInstanceSpiritLight(m_sectionId, m_approachData);
			return;
		case ESweepType.JiangHu:
			m_sweepInstance = new SweepInstanceJiangHu(m_sectionId, m_approachData);
			return;
		}
		base.UpdateDataCache();
	}

	private void AnalyzeParam(UIIntentCustom p1)
	{
		m_sweepType = p1.GetStructParam<ESweepType>("sweepType");
		m_secretsType = p1.GetStructParam<SecretsCopyType>("secretsType");
		m_sectionId = p1.GetStructParam<int>("sectionId");
		m_eventId = p1.GetStructParam<int>("eventId");
		m_collection = p1.GetClassParam<BattleResultDataCollection>("collection");
		m_actionOnSweepSuccess = p1.GetClassParam<Action<bool>>("actionOnSweepSuccess");
		m_actionOnSweepFail = p1.GetClassParam<Action<int>>("actionOnSweepFail");
		m_approachData = p1.GetClassParam<ItemGetApproachData>("ApproachGetDataInfo");
	}

	private void OnAgainBtnClicked(int p1)
	{
		if (m_sweepInstance != null)
		{
			m_sweepInstance.StartSweep(p1, OnBatchSweepEnd);
		}
		else
		{
			Debug.LogWarning("m_sweepInstance is null!");
		}
	}

	private void OnSweepRewardDetailClicked()
	{
		if (m_sweepDetailCtrl != null)
		{
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
			}
			m_sweepDetailCtrl.ShowRewardDetails(m_sweepInstance, m_approachData);
		}
	}

	private void OnSweepRewardDetailClose()
	{
		if (m_sweepDetailCtrl != null)
		{
			m_sweepDetailCtrl.Close(() =>
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			});
		}
	}

	private void OnCloseStateEnd(bool p1)
	{
		InvokeSweepSuccess(p1: true);
		Pause();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		int p = ((m_sweepInstance == null) ? 1 : m_sweepInstance.BatchSweepMaxCount);
		bool p2 = m_sweepInstance == null || !m_sweepInstance.ShowBatchSweep();
		m_mainCtrl.Show(m_collection, m_approachData, flag, p, !flag && m_isBatchSweep, p2);
		switch (m_sweepType)
		{
		case ESweepType.Rift:
			AudioPlayUtility.PlaySoundIndependently("UI_ShiZhiXi_SaoDangShowUp");
			break;
		case ESweepType.Secrets:
			AudioPlayUtility.PlaySoundIndependently("UI_ShanHeZhi_SaoDangShowUp");
			break;
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		InvokeSweepSuccess();
	}

	private void OnBatchSweepEnd(bool p1, int p2, bool p3, BattleResultDataCollection p4)
	{
		if (!p1)
		{
			if (m_actionOnSweepFail != null)
			{
				m_actionOnSweepFail(p2);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			}
		}
		else
		{
			m_collection = p4;
			m_isBatchSweep = p3;
			StartUpdatePipeLine();
		}
	}

	private void PlayerContext_OnEnergyChange(int p1, int p2)
	{
		m_mainCtrl.UpdateEnergyCost(m_mainCtrl.NeedEnergy);
	}

	private void InvokeSweepSuccess(bool p1 = false)
	{
		if (m_actionOnSweepSuccess != null)
		{
			m_actionOnSweepSuccess(p1);
		}
	}

	private void OnSweepCountChange(int p1)
	{
		int p2 = ((m_sweepInstance != null) ? m_sweepInstance.GetTotalEnergyNeeded(p1) : 0);
		m_mainCtrl.UpdateEnergyCost(p2);
	}
}
