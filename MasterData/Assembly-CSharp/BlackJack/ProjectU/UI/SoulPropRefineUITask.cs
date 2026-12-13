using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SoulPropRefineUITask(string _1) : UITask(typeof(SoulPropRefineUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulPropRefineUILayer",
			m_layerResPath = ConstDefine.m_soulProprefineResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulPropRefineUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulPropRefineUIController"),
			m_ctrlName = "SoulPropRefineUIController"
		}
	};

	public SoulPropRefineUIController m_mainCtrl;

	private static string ParamSoulID = "SoulID";

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulPropRefineUITask StartTask(long _1, UIIntent _1, Action<bool> _1 = null)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuhunWin_Open");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulPropRefineUITask).Name);
		uIIntentReturnable.SetParam(ParamSoulID, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is SoulPropRefineUITask result))
		{
			Debug.LogError("start SoulPropRefineUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running && m_mainCtrl != null)
		{
			m_mainCtrl.RefreshFilterContent();
		}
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
		List<string> list = new List<string>();
		foreach (BagItem item in m_playerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Soul))
		{
			CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackCb -= SoulPropRefineUIController_OnBack;
			m_mainCtrl.EventOnSelectCb -= SoulPropRefine_PropSel;
			m_mainCtrl.EventOnRefineCb -= SoulPropRefine_PropRefine;
			SoulPropRefineUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Remove(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
		}
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulPropRefineUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnBackCb += SoulPropRefineUIController_OnBack;
				m_mainCtrl.EventOnSelectCb += SoulPropRefine_PropSel;
				m_mainCtrl.EventOnRefineCb += SoulPropRefine_PropRefine;
				SoulPropRefineUIController mainCtrl = m_mainCtrl;
				mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Combine(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
				m_mainCtrl.SetButtonClickListener("m_ExplainButton", SoulPropRefineUIController_OnExplain);
				m_mainCtrl.BelongTask = this;
				Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mainCtrl.gameObject);
			}
		}
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		StoreUITask.StopMiscUITask(typeof(SoulStoneDesTask).Name);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(), _1: true, delegate
			{
				Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mainCtrl.gameObject.name);
			});
			long structParam = uIIntentCustom.GetStructParam<long>(ParamSoulID);
			m_mainCtrl.UpdateProp(structParam);
			m_mainCtrl.UpdateView();
		}
		else
		{
			m_mainCtrl.RefreshProp();
			m_mainCtrl.UpdateCurrentView();
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
	}

	private void SoulPropRefineUIController_OnBack()
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void SoulPropRefineUIController_OnExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulPropRefine);
	}

	private void SoulPropRefine_PropSel(long _1, int _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine))
		{
			string arg = ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(_1).NameStrKey);
			MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulPropRefineWarning1), arg), () =>
			{
				PropSelReq(_1, _1);
			}, () =>
			{
			});
		}
	}

	public void PropSelReq(long _1, int _1)
	{
		SoulStoneRefineLockPropNetTask soulStoneRefineLockPropNetTask = new SoulStoneRefineLockPropNetTask(_1, _1);
		soulStoneRefineLockPropNetTask.EventOnStop += (Task task) =>
		{
			SoulStoneRefineLockPropNetTask soulStoneRefineLockPropNetTask2 = task as SoulStoneRefineLockPropNetTask;
			if (soulStoneRefineLockPropNetTask2.Result == 0)
			{
				if (State == TaskState.Running)
				{
					m_mainCtrl.RefreshCurItem();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(soulStoneRefineLockPropNetTask2.Result);
			}
		};
		soulStoneRefineLockPropNetTask.Start();
	}

	private void SoulPropRefine_PropRefine(long _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine))
		{
			return;
		}
		SoulStoneRefinePropNetTask soulStoneRefinePropNetTask = new SoulStoneRefinePropNetTask(_1);
		soulStoneRefinePropNetTask.EventOnStop += (Task task) =>
		{
			SoulStoneRefinePropNetTask soulStoneRefinePropNetTask2 = task as SoulStoneRefinePropNetTask;
			if (soulStoneRefinePropNetTask2.Result == 0)
			{
				m_mainCtrl.ShowRefineRes(soulStoneRefinePropNetTask2.m_bsuc);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(soulStoneRefinePropNetTask2.Result);
			}
		};
		soulStoneRefinePropNetTask.Start();
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		TongHunGetApproachUITask.StartUITask(_1, CurrentIntent, _1);
	}
}
