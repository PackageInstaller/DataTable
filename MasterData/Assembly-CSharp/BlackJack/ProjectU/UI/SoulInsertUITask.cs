using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public sealed class SoulInsertUITask(string _1) : UITask(typeof(SoulInsertUITask).Name)
{
	public enum PipeLineStateMaskType
	{
		SoulInsert
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulInsetUILayer",
			m_layerResPath = ConstDefine.m_soulInsertResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulInsetUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulInsertUIController"),
			m_ctrlName = "SoulInsertUIController"
		}
	};

	public SoulInsertUIController m_mainCtrl;

	public const string ParamKeyWeaponInfo = "WeaponInfo";

	public const string ParamKeySlotIndex = "SlotIndex";

	public const string ParamChrList = "CharLst";

	public const string ParamCharDataType = "CharDataType";

	public const string ParamEquipSeparatorType = "EquipSeparatorType";

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulInsertUITask StartTask(WeaponInfo _1, int _1, UIIntent _1, bool _1 = true, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, Action<bool> _1 = null, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuhunWin_Open");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulInsertUITask).Name);
		uIIntentReturnable.SetParam("WeaponInfo", _1);
		uIIntentReturnable.SetParam("SlotIndex", _1);
		uIIntentReturnable.SetParam("CharLst", _1);
		uIIntentReturnable.SetParam("CharDataType", _1);
		uIIntentReturnable.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is SoulInsertUITask result))
		{
			Debug.LogError("start SoulInsertUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		AnalyseIntent(_1);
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
		AnalyseIntent(_1);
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
		Singleton<EventManager>.Instance._0024MNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024pNb(EventID.Bag_ItemChange, OnItemChangeCb);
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
		foreach (BagItem item in m_playerContext.GamePlayer._0024NOd<BagItem>(ItemType.ItemType_Soul))
		{
			CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
		}
		CollectWeaponSoul(list);
		return list;
	}

	private void CollectWeaponSoul(List<string> _1)
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		WeaponInfo classParam = uIIntentCustom.GetClassParam<WeaponInfo>("WeaponInfo");
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = CustomizedCharacterUIUtility.GetStaticActor(uIIntentCustom.GetStructParam<CharacterDetailDataType>("CharDataType"), classParam.CharacterId)._0024Did();
		foreach (KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair in array)
		{
			SoulItemInfo value = keyValuePair.Value;
			if (value != null)
			{
				CollectSprite(_1, UIUtility.GetItemIcon(value.m_itemId, value.m_type));
			}
		}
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
			m_mainCtrl.EventOnBackCb -= SoulInsetUIController_OnBack;
			m_mainCtrl.EventOnChangeCb -= SoulInsetUIController_OnChange;
			m_mainCtrl.EventOnInsertCb -= SoulInsetUIController_OnInsert;
			SoulInsertUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Remove(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
		}
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulInsertUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnBackCb += SoulInsetUIController_OnBack;
				m_mainCtrl.EventOnChangeCb += SoulInsetUIController_OnChange;
				m_mainCtrl.EventOnInsertCb += SoulInsetUIController_OnInsert;
				SoulInsertUIController mainCtrl = m_mainCtrl;
				mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Combine(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
				m_mainCtrl.EventOnUninstallCb += SoulInsetUIController_OnOnUninstall;
				m_mainCtrl.SetButtonClickListener("m_ExplainButton", SoulInsetUIController_OnExplain);
				m_mainCtrl.SetButtonClickListener("m_dissolveButton", OnDissolve);
				m_mainCtrl.SetButtonClickListener("m_mergeButton", OnMerge);
				m_mainCtrl.SetButtonClickListener("m_storeButton", OnStore);
				m_mainCtrl.SetButtonClickListener("m_refineButton", OnRefine);
				m_mainCtrl.SetButtonClickListener("m_arrangeButton", OnArrageCb);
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
		SoulIntensifyUITask.UpdateSoulLvLimit();
		StoreUITask.StopMiscUITask(typeof(SoulStoneDesTask).Name);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.UpdateShowState();
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(), _1: true, delegate
			{
				Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mainCtrl.gameObject.name);
				m_mainCtrl.UpdateShowState();
			});
			WeaponInfo classParam = uIIntentCustom.GetClassParam<WeaponInfo>("WeaponInfo");
			CharacterDetailDataType structParam = uIIntentCustom.GetStructParam<CharacterDetailDataType>("CharDataType");
			int structParam2 = uIIntentCustom.GetStructParam<int>("SlotIndex");
			bool structParam3 = uIIntentCustom.GetStructParam<bool>("CharLst");
			WeaponInfo weaponInfo = CustomizedCharacterUIUtility.GetStaticActor(structParam, classParam.CharacterId)._0024fid();
			m_mainCtrl.UpdateProp(weaponInfo, structParam2, structParam3, structParam);
		}
		else
		{
			m_mainCtrl.UpdateShowState();
			m_mainCtrl.RefreshProp();
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SoulInsert))
		{
			m_mainCtrl.UpdateViewAftInsert();
		}
		else if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.UpdateView();
		}
		else
		{
			m_mainCtrl.UpdateCurrentView();
		}
	}

	public void OnDissolve(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulDecompose))
		{
			SoulDissolveUITask.StartTask(CurrentIntent);
		}
	}

	public void OnMerge(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulMerge) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc))
		{
			return;
		}
		SoulMergeUITask.StartTask(CurrentIntent, SoulMergeUITask.SoulMergeUIType.Merge, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	public void OnRefine(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulPropRefine) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine))
		{
			return;
		}
		SoulPropRefineUITask.StartTask(m_mainCtrl.GetCurSoulItem()?.InstanceId ?? 0, CurrentIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnArrageCb(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulArrange) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulArrage))
		{
			return;
		}
		SoulArrangeUITask.StartTask(CurrentIntent, _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	public void OnStore(UIControllerBase _1)
	{
		StoreUITask.StartUITask(StoreId.StoreId_SoulStone, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(StoreUITask));
			Pause();
		}, CurrentIntent);
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		TongHunGetApproachUITask.StartUITask(_1, CurrentIntent, _1);
	}

	private void SoulInsetUIController_OnBack()
	{
		if (CharacterListUITask.s_Instance != null)
		{
			CharacterListUITask.s_Instance.SaveHeroIntent(m_mainCtrl.m_CharId);
		}
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void SoulInsetUIController_OnChange(int _1, int _1, long _1)
	{
		SoulInsetUIController_WeaponInlaySoul(_1, _1, _1);
	}

	private void SoulInsetUIController_OnInsert(int _1, int _1, long _1)
	{
		SoulInsetUIController_WeaponInlaySoul(_1, _1, _1);
	}

	private void SoulInsetUIController_OnExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_WeaponInlaySoul);
	}

	private void SoulInsetUIController_OnOnUninstall(int _1, int _1, long _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponInlaySoul))
		{
			return;
		}
		int _2 = 0;
		if (!CustomizedCharacterUIUtility.CanWeaponTakeDownSoul(m_mainCtrl.m_charDataType, _1, _1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		switch (m_mainCtrl.m_charDataType)
		{
		case CharacterDetailDataType.Pvp:
			SoulInsetUIController_OnOnUninstall_Pvp(_1, _1, _1);
			return;
		case CharacterDetailDataType.SBSect:
			SoulInsetUIController_OnOnUninstall_SBSect(_1, _1, _1);
			return;
		case CharacterDetailDataType.EquipSeparator:
			EquipSeparatorWrapper.SendEquipSoulMsg(_1, _1, _1, _1: false, delegate
			{
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			});
			return;
		}
		WeaponTakeDownSoulNetTask weaponTakeDownSoulNetTask = new WeaponTakeDownSoulNetTask(_1, _1);
		weaponTakeDownSoulNetTask.EventOnStop += (Task task) =>
		{
			WeaponTakeDownSoulNetTask weaponTakeDownSoulNetTask2 = task as WeaponTakeDownSoulNetTask;
			if (weaponTakeDownSoulNetTask2.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(weaponTakeDownSoulNetTask2.Result);
			}
		};
		weaponTakeDownSoulNetTask.Start();
	}

	private void SoulInsetUIController_WeaponInlaySoul(int _1, int _1, long _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WeaponInlaySoul))
		{
			return;
		}
		int _2 = 0;
		if (!CustomizedCharacterUIUtility.CanWeaponInlaySoul(m_mainCtrl.m_charDataType, _1, _1, _1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		switch (m_mainCtrl.m_charDataType)
		{
		case CharacterDetailDataType.Pvp:
			SoulInsetUIController_WeaponInlaySoul_Pvp(_1, _1, _1);
			return;
		case CharacterDetailDataType.SBSect:
			SoulInsetUIController_WeaponInlaySoul_SBSect(_1, _1, _1);
			return;
		case CharacterDetailDataType.EquipSeparator:
			EquipSeparatorWrapper.SendEquipSoulMsg(_1, _1, _1, _1: true, delegate
			{
				(m_currIntent as UIIntentCustom).SetParam("SlotIndex", _1);
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			});
			return;
		}
		UIIntentCustom intent = m_currIntent as UIIntentCustom;
		if (intent == null)
		{
			return;
		}
		WeaponInlaySoulNetTask weaponInlaySoulNetTask = new WeaponInlaySoulNetTask(_1, _1, _1);
		weaponInlaySoulNetTask.EventOnStop += (Task task) =>
		{
			WeaponInlaySoulNetTask weaponInlaySoulNetTask2 = task as WeaponInlaySoulNetTask;
			if (weaponInlaySoulNetTask2.Result == 0)
			{
				intent.SetParam("SlotIndex", _1);
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(weaponInlaySoulNetTask2.Result);
			}
		};
		weaponInlaySoulNetTask.Start();
	}

	private void SoulInsetUIController_WeaponInlaySoul_Pvp(int _1, int _1, long _1)
	{
		UIIntentCustom intent = m_currIntent as UIIntentCustom;
		if (intent == null)
		{
			return;
		}
		new CustomizedCharEquipSoulReqNetTask(_1, _1, _1).Send((CustomizedCharEquipSoulReqNetTask customizedCharEquipSoulReqNetTask) =>
		{
			if (customizedCharEquipSoulReqNetTask.Result == 0)
			{
				intent.SetParam("SlotIndex", _1);
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			}
		});
	}

	private void SoulInsetUIController_OnOnUninstall_Pvp(int _1, int _1, long _1)
	{
		new CustomizedCharUnEquipSoulReqNetTask(_1, _1).Send((CustomizedCharUnEquipSoulReqNetTask customizedCharUnEquipSoulReqNetTask) =>
		{
			if (customizedCharUnEquipSoulReqNetTask.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			}
		});
	}

	private void SoulInsetUIController_WeaponInlaySoul_SBSect(int _1, int _1, long _1)
	{
		UIIntentCustom intent = m_currIntent as UIIntentCustom;
		if (intent == null)
		{
			return;
		}
		new SBSectCharEquipSoulReqNetTask(_1, _1, _1).Send((SBSectCharEquipSoulReqNetTask sBSectCharEquipSoulReqNetTask) =>
		{
			if (sBSectCharEquipSoulReqNetTask.Result == 0)
			{
				intent.SetParam("SlotIndex", _1);
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			}
		});
	}

	private void SoulInsetUIController_OnOnUninstall_SBSect(int _1, int _1, long _1)
	{
		new SBSectCharUnEquipSoulReqNetTask(_1, _1).Send((SBSectCharUnEquipSoulReqNetTask sBSectCharUnEquipSoulReqNetTask) =>
		{
			if (sBSectCharUnEquipSoulReqNetTask.Result == 0)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.SoulInsert);
				StartUpdatePipeLine();
			}
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (uIIntentCustom.TryGetParam("equipType", out var _2))
			{
				equipSeparatorType = (EquipSeparatorType)_2;
			}
			if (equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, equipSeparatorType);
			}
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
