using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class DreamSealUITask(string p1) : UITask(typeof(DreamSealUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CampDreamSealUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/DreamSealUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampDreamSealUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DreamSealUIController"),
			m_ctrlName = "DreamSealUIController"
		}
	};

	private DreamSealUIController m_mainCtrl;

	private Action m_onClose;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DreamSealUITask StartUITask(UIIntent p1, Action p2, Action p3 = null)
	{
		UIIntentReturnable p4 = new UIIntentReturnable(p1, typeof(DreamSealUITask).Name);
		if (!(UIManager.Instance.StartUITask(p4, p2: true, p3: false, p3) is DreamSealUITask dreamSealUITask))
		{
			Debug.LogError("start DreamSealUITask error! ");
			return null;
		}
		dreamSealUITask.m_onClose = p2;
		return dreamSealUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DreamSealUIController;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnClose);
		m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplain);
		PlayerContext.EventOnReceiveHalloweenGroupReward += OnRecGroupReward;
		PlayerContext.EventOnHalloweenBattleStart += OnRecBattleStart;
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (PlayerContext != null)
		{
			PlayerContext.EventOnReceiveHalloweenGroupReward -= OnRecGroupReward;
			PlayerContext.EventOnHalloweenBattleStart -= OnRecBattleStart;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.ShowOverview();
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
			if (m_onClose != null)
			{
				m_onClose();
			}
		});
	}

	private void OnExplain(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Halloween);
	}

	private void OnRecGroupReward(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			return;
		}
		if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		if (m_mainCtrl != null && m_mainCtrl.isActiveAndEnabled)
		{
			m_mainCtrl.UpdateGroupState(p2);
		}
	}

	private void OnRecBattleStart(int p1, int p2)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(p2);
		if (configDataHalloweenLevel != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, configDataHalloweenLevel.BattleSceneId))
		{
			if (p1 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(p1);
			}
			else
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Halloween, configDataHalloweenLevel.BattleSceneId);
			}
		}
	}
}
