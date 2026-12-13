using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public sealed class SoulIntensifyUITask(string _1) : UITask(typeof(SoulIntensifyUITask).Name)
{
	public enum PipeLineStateMaskType
	{
		SoulMerge
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulIntensifyUILayer",
			m_layerResPath = ConstDefine.m_soulIntensifyResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulIntensifyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulIntensifyUIController"),
			m_ctrlName = "SoulIntensifyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SoulIntensifyUILayer",
			m_attachPath = "./Margin/SoulIntensifyItemListPanel/PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	public SoulIntensifyUIController m_mainCtrl;

	public PlayerCurrencyUIController m_playerResourceCtrl;

	public const string ParamKeySoulItemInfo = "SoulItemInfo";

	public int m_origdragThred = -1;

	public static int s_dragThred = 15;

	public static int s_iLastPLvLimit = 0;

	public static int s_iCurPLvLimit = 0;

	public static int s_iMaxSoulLv = 0;

	public static int s_iLossExpLv = -1;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static int LossExpLv
	{
		get
		{
			if (s_iLossExpLv >= 0)
			{
				return s_iLossExpLv;
			}
			foreach (KeyValuePair<int, ConfigDataSoulLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo())
			{
				if (item.Value.KeepRatio < 100)
				{
					s_iLossExpLv = item.Key - 1;
					break;
				}
			}
			return s_iLossExpLv;
		}
	}

	public static SoulIntensifyUITask StartTask(SoulItemInfo _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulIntensifyUITask).Name);
		uIIntentReturnable.SetParam("SoulItemInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is SoulIntensifyUITask result))
		{
			Debug.LogError("start SoulIntensifyUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDragThred();
		RegisterEvent();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.RefreshState();
		}
		RegisterEvent();
		InitDragThred();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		RestoreDragThred();
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		RestoreDragThred();
		UnRegisterEvent();
		base.OnPause();
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	public void InitDragThred()
	{
		m_origdragThred = -1;
		if (EventSystem.current != null)
		{
			m_origdragThred = EventSystem.current.pixelDragThreshold;
			EventSystem.current.pixelDragThreshold = s_dragThred;
		}
	}

	public void RestoreDragThred()
	{
		if (m_origdragThred > 0 && EventSystem.current != null)
		{
			EventSystem.current.pixelDragThreshold = m_origdragThred;
			m_origdragThred = -1;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return list;
		}
		SoulItemInfo classParam = uIIntentCustom.GetClassParam<SoulItemInfo>("SoulItemInfo");
		foreach (BagItem item in m_playerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Soul))
		{
			SoulItemInfo soulItemInfo = item as SoulItemInfo;
			if (soulItemInfo.Config == null)
			{
				Debug.LogError("Missing SoulCfg ID:" + soulItemInfo.m_itemId);
			}
			else if (soulItemInfo != null && soulItemInfo.Config.Group == classParam.Config.Group)
			{
				CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
			}
			else if (SoulIntensifyUIController.IsCommonMat(classParam, item))
			{
				CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
			}
		}
		return list;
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

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackCb -= SoulIntensifyUIController_OnBack;
			m_mainCtrl.EventOnMergeCb -= SoulIntensifyUIController_SoulMerge;
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulIntensifyUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnBackCb += SoulIntensifyUIController_OnBack;
				m_mainCtrl.EventOnMergeCb += SoulIntensifyUIController_SoulMerge;
				m_mainCtrl.SetButtonClickListener("m_ExplainButton", SoulIntensifyUIController_OnExplain);
				m_mainCtrl.BelongTask = this;
			}
			m_playerResourceCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
			if (m_playerResourceCtrl != null)
			{
				m_playerResourceCtrl.InitCurrencyInfo(new ShowCurrencyType[1]);
				m_playerResourceCtrl.m_belongTask = this;
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			StoreUITask.StopMiscUITask(typeof(SoulStoneDesTask).Name);
			SoulItemInfo classParam = uIIntentCustom.GetClassParam<SoulItemInfo>("SoulItemInfo");
			SoulItemInfo soulItemInfo = m_playerContext.GamePlayer._0024JhD<SoulItemInfo>(classParam.InstanceId);
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
			}
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SoulMerge))
			{
				m_mainCtrl.UpdateAftMerge(soulItemInfo);
			}
			else
			{
				m_mainCtrl.UpdateView(soulItemInfo);
			}
		}
	}

	private void SoulIntensifyUIController_OnBack()
	{
		Pause();
		m_mainCtrl.CleanCache();
		ReturnPrevUITask();
	}

	private void SoulIntensifyUIController_OnGetPath(BagItem _1)
	{
		ItemGetApproachUITask.StartUITask(_1.m_type, _1.m_itemId, m_currIntent);
	}

	private void SoulIntensifyUIController_OnExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulStarUp);
	}

	public void OnComposeFinish()
	{
	}

	private void SoulIntensifyUIController_SoulMerge(long _1, List<long> _1, List<BagItem> _1)
	{
		SoulStoneUpgradeNetTask soulStoneUpgradeNetTask = new SoulStoneUpgradeNetTask(_1, _1, _1.Where((BagItem bagItem) => bagItem.m_count > 0).ToList());
		soulStoneUpgradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is SoulStoneUpgradeNetTask { IsNetworkError: false } soulStoneUpgradeNetTask2)
			{
				if (soulStoneUpgradeNetTask2.Result == 0)
				{
					EnablePipelineStateMask(PipeLineStateMaskType.SoulMerge);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(soulStoneUpgradeNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("SoulStoneMergeNetTask is null or error !");
			}
		};
		soulStoneUpgradeNetTask.Start();
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	public static void UpdateSoulLvLimit()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		s_iLastPLvLimit = 0;
		s_iCurPLvLimit = 0;
		for (int num = projectUPlayerContext.GamePlayer._0024uiD(); num > 0; num--)
		{
			int soulReachableLevel = ConfigDataLoader.Instance.GetSoulReachableLevel(num);
			if (soulReachableLevel <= 0)
			{
				break;
			}
			if (s_iCurPLvLimit == 0)
			{
				s_iCurPLvLimit = soulReachableLevel;
			}
			else if (soulReachableLevel != s_iCurPLvLimit)
			{
				s_iLastPLvLimit = soulReachableLevel;
				break;
			}
		}
		s_iMaxSoulLv = 0;
		IEnumerable<SoulItemInfo> source = projectUPlayerContext.GamePlayer._0024khD<SoulItemInfo>(ItemType.ItemType_Soul);
		if (source.Count() > 0)
		{
			s_iMaxSoulLv = source.Max((SoulItemInfo soulItemInfo) => soulItemInfo.Level);
		}
	}

	public static bool IsShowUpgrade(SoulItemInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_SoulStarUp, out var _))
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		if (s_iMaxSoulLv > s_iLastPLvLimit)
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024XHD(_1.InstanceId))
		{
			return false;
		}
		bool _3 = false;
		int num = MaxLv(_1, ref _3);
		if (_1.Level >= num)
		{
			return false;
		}
		if (_1.Level == s_iLastPLvLimit)
		{
			return true;
		}
		return false;
	}

	public static int MaxLv(SoulItemInfo _1, ref bool _1)
	{
		int num = 0;
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(_1.ItemConfig.Rarity);
		if (configDataSoulRarityInfo != null)
		{
			num = configDataSoulRarityInfo.LevelLimit;
		}
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LHD(_1, out var _2);
		_1 = _2 < num;
		return Math.Min(_2, num);
	}
}
