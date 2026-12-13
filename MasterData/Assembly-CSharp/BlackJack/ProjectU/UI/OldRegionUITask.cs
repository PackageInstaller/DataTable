using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class OldRegionUITask(string _1) : UITask(typeof(OldRegionUITask).Name)
{
	private OldRegionUIController m_mainCtrl;

	private OldRegionCopyType m_defaultCopyType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "OldRegionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OldAreaPrefab_ABS/OldArenaBGPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OldRegionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OldRegionUIController"),
			m_ctrlName = "OldRegionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static OldRegionUITask StartUITask(UIIntent _1, Action _1 = null, OldRegionCopyType _1 = OldRegionCopyType.OldRegionCopyType_None)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OldRegionUITask).Name);
		uIIntentReturnable.SetParam("OldRegionCopyType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is OldRegionUITask result))
		{
			Debug.LogError("start OldRegionUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudioChange();
		InintFromIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_leaveButton", null);
			m_mainCtrl.SetButtonClickListener("m_enterButton", null);
			m_mainCtrl.SetButtonClickListener("m_shopButton", null);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudioChange();
		InintFromIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudioChange();
		return base.OnNewIntent(_1, _1);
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
		m_mainCtrl = m_uiCtrlArray[0] as OldRegionUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_leaveButton", OnLeaveBtnCb);
			m_mainCtrl.SetButtonClickListener("m_enterButton", OnEntertnCb);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		_ = m_mainCtrl != null;
		base.ClearAllContextAndRes();
	}

	public void OnLeaveBtnCb(UIControllerBase _1)
	{
		m_mainCtrl.m_curLvCfg = null;
		Pause();
		ReturnPrevUITask();
	}

	public void OnEntertnCb(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curLvCfg == null)
		{
			return;
		}
		if (!m_mainCtrl.m_curLvCfg.IsInOpenTimeRange(m_playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(7906, TipWindowUITask.TipType.Normal);
			return;
		}
		IGamePlayerCompConditionBase gamePlayerCompConditionBase = (m_playerContext.GamePlayer as IGamePlayerCompOwner)._0024ikD<IGamePlayerCompConditionBase>("Condition");
		if (gamePlayerCompConditionBase != null && !gamePlayerCompConditionBase._0024kkD(m_mainCtrl.m_curLvCfg.OpenCondition, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateEnterUIProcess(), _1: true, delegate
		{
			EnterCopyByType(m_mainCtrl.m_curLvCfg);
		});
	}

	public void OnShopButtonClick(UIControllerBase _1)
	{
		Debug.Log("OldRegionUITask.OnShopButtonClick");
		CommonActivityStoreUITask.StartUITask(m_currIntent, StoreId.StoreId_OldWorldClassic, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void EnterCopyByType(ConfigDataOldRegionCopyInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("in EnterCopyByType ,copy info is null ");
			return;
		}
		if (_1.CopyType == OldRegionCopyType.OldRegionCopyType_Single)
		{
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegionSingle))
			{
				return;
			}
		}
		else if (m_mainCtrl.m_curLvCfg.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
		{
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegionTeam))
			{
				return;
			}
		}
		else if (m_mainCtrl.m_curLvCfg.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha && !BuddhaUIUtil.CanOpen())
		{
			return;
		}
		StartCopyFunc(_1);
	}

	private void StartCopyFunc(ConfigDataOldRegionCopyInfo _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			if (_1.CopyType == OldRegionCopyType.OldRegionCopyType_Single)
			{
				OldRegionSingleUITask.StartUITask(m_currIntent, 0, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(OldRegionSingleUITask));
				});
			}
			else if (_1.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
			{
				OldRegionTeamUITask.StartUITask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(OldRegionTeamUITask));
				});
			}
			else if (_1.CopyType == OldRegionCopyType.OldRegionCopyType_Buddha)
			{
				BuddhaOldRegionUITask.StartTaskFromOldRegionCopyInfo(_1, m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(BuddhaOldRegionUITask));
				});
			}
		});
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			int? curOldRegionID = m_playerContext.GamePlayer._0024ETd();
			if (curOldRegionID.HasValue)
			{
				ConfigDataOldRegionInfo configDataOldRegionInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(curOldRegionID.Value);
				if (configDataOldRegionInfo != null && IsFirstEnter(curOldRegionID.Value))
				{
					ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataOldRegionInfo.Video);
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
						{
							ShowUI(curOldRegionID.Value, m_defaultCopyType);
						});
						return;
					}
				}
				ShowUI(curOldRegionID.Value, m_defaultCopyType);
			}
			else
			{
				ShowUI(0, m_defaultCopyType);
			}
		}
		OldRegionUtils.AddOldRedPoint();
	}

	protected override void PostUpdateView()
	{
	}

	public bool IsFirstEnter(int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!projectUPlayerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_OldRegionBattle, _1))
		{
			projectUPlayerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_OldRegionBattle, _1);
			return true;
		}
		return false;
	}

	public void ShowUI(int _1, OldRegionCopyType _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess());
		m_mainCtrl.UpdateView(_1, _1: true, m_defaultCopyType);
	}

	private void HandleUIAudioChange()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
	}

	private void InintFromIntent(UIIntentCustom _1)
	{
		m_defaultCopyType = _1.GetStructParam<OldRegionCopyType>("OldRegionCopyType");
	}
}
