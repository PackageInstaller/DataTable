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

public sealed class CampCliqueManualUITask(string p1) : UITask(typeof(CampCliqueManualUITask).Name)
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

	public static CampCliqueManualUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(CampCliqueManualUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is CampCliqueManualUITask result))
		{
			Debug.LogError("start CampCliqueManualUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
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
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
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
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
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
		return base.OnNewIntent(p1, p2);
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
			UIProcess p = m_mainCtrl.CreateUIProcess(p1: true);
			DelayPlayProcess(p, 0uL);
			m_mainCtrl.ShowCliqueList();
		}
	}

	private void OnCliqueMissionGetRwd(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
			return;
		}
		if (m_mainCtrl != null && m_mainCtrl.isActiveAndEnabled)
		{
			UpdateRedPoint();
			m_mainCtrl.UpdateState();
		}
		if (p3 != null)
		{
			ShowRewardUITask.StartUITask(p3);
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
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DIARY_CLIQUE, 0);
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		foreach (KeyValuePair<int, ConfigDataCliqueManual> item in allConfigDataCliqueManual)
		{
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_DIARY_CLIQUE_ID, 0, item.Key);
			if (!playerContext.GamePlayer._0024lqD(item.Key))
			{
				continue;
			}
			for (int i = 0; i < item.Value.EventIDs.Count; i++)
			{
				CliqueMissionInfo cliqueMissionInfo = playerContext.GamePlayer._0024cwd(item.Value.EventIDs.get_Item(i));
				if (cliqueMissionInfo != null && cliqueMissionInfo.State == CliqueMissionState.Completed)
				{
					Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_DIARY_CLIQUE_ID, 1, item.Key);
					break;
				}
			}
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (CampBookUITask.Instance != null)
			{
				CampBookUITask.Instance.Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void OnExplain(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BambooRoom);
	}
}
