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

public sealed class DreamSealUITask(string _1) : UITask(typeof(DreamSealUITask).Name)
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

	public static DreamSealUITask StartUITask(UIIntent _1, Action _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DreamSealUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is DreamSealUITask dreamSealUITask))
		{
			Debug.LogError("start DreamSealUITask error! ");
			return null;
		}
		dreamSealUITask.m_onClose = _1;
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.ShowOverview();
	}

	private void OnClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
			if (m_onClose != null)
			{
				m_onClose();
			}
		});
	}

	private void OnExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Halloween);
	}

	private void OnRecGroupReward(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			return;
		}
		if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		if (m_mainCtrl != null && m_mainCtrl.isActiveAndEnabled)
		{
			m_mainCtrl.UpdateGroupState(_1);
		}
	}

	private void OnRecBattleStart(int _1, int _1)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
		if (configDataHalloweenLevel != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, configDataHalloweenLevel.BattleSceneId))
		{
			if (_1 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
			else
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Halloween, configDataHalloweenLevel.BattleSceneId);
			}
		}
	}
}
