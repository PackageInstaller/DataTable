using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class CampCliqueManualUITask(string _1) : UITask(typeof(CampCliqueManualUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CliqueUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/BookInfoUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CliqueUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampSectManualUIController"),
			m_ctrlName = "CampSectManualUIController"
		}
	};

	private CampSectManualUIController m_mainCtrl;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampCliqueManualUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CampCliqueManualUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CampCliqueManualUITask result))
		{
			Debug.LogError("start CampCliqueManualUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (PlayerContext != null)
		{
			PlayerContext.EventOnCliqueMissionGainReward -= OnCliqueMissionGetRwd;
			PlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoEnd;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueManual())
		{
			m_assets.Add(item.Value.Icon);
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
		PlayerContext.EventOnCliqueMissionGainReward += OnCliqueMissionGetRwd;
		PlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoEnd;
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CampSectManualUIController;
			_ = m_mainCtrl != null;
			m_mainCtrl.SetButtonClickListener("m_btnClose", OnClose);
			m_mainCtrl.SetButtonClickListener("m_btnExplain", OnExplain);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		_ = (bool)m_mainCtrl;
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
			DelayPlayProcess(uIProcess, 0uL);
			m_mainCtrl.ShowCliqueList();
		}
	}

	private void OnCliqueMissionGetRwd(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
			return;
		}
		if (m_mainCtrl != null && m_mainCtrl.isActiveAndEnabled)
		{
			UpdateRedPoint();
			m_mainCtrl.UpdateState();
		}
		if (_1 != null)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.UpdateBottomState();
		}
	}

	private void OnPlayerInfoEnd()
	{
		if (m_mainCtrl != null && m_mainCtrl.isActiveAndEnabled)
		{
			UpdateRedPoint();
			m_mainCtrl.UpdateState();
		}
		if (CampBookUITask.Instance != null)
		{
			CampBookUITask.Instance.UpdateBottomState();
		}
	}

	protected override void PostUpdateView()
	{
	}

	public static void UpdateRedPoint()
	{
		Dictionary<int, ConfigDataCliqueManual> allConfigDataCliqueManual = ConfigDataLoader.Instance.GetAllConfigDataCliqueManual();
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_DIARY_CLIQUE, 0);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in allConfigDataCliqueManual)
		{
			Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_DIARY_CLIQUE_ID, 0, item.Key);
			if (!playerContext.GamePlayer._0024jpD(item.Key))
			{
				continue;
			}
			for (int i = 0; i < item.Value.EventIDs.Count; i++)
			{
				CliqueMissionInfo cliqueMissionInfo = playerContext.GamePlayer._0024avd(item.Value.EventIDs.get_Item(i));
				if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Completed)
				{
					Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_DIARY_CLIQUE_ID, 1, item.Key);
					break;
				}
			}
		}
	}

	private void OnClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (CampBookUITask.Instance != null)
			{
				CampBookUITask.Instance.Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void OnExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BambooRoom);
	}
}
