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

public sealed class SoulPackSetUITask(string _1) : UITask(typeof(SoulPackSetUITask).Name)
{
	private WeaponInfo m_equipInfo;

	private CharacterDetailDataType m_charDataType;

	private EquipSeparatorType m_equipType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulPackSetUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/InsetPlanUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulPackSetUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulPackSetUIController"),
			m_ctrlName = "SoulPackSetUIController"
		}
	};

	public SoulPackSetUIController m_mainCtrl;

	public const string ParamKeyWeaponInfo = "WeaponInfo";

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulPackSetUITask StartTask(WeaponInfo _1, UIIntent _1, CharacterDetailDataType _1 = CharacterDetailDataType.Normal, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulPackSetUITask).Name);
		uIIntentReturnable.SetParam("WeaponInfo", _1);
		uIIntentReturnable.SetParam("charType", _1);
		uIIntentReturnable.SetParam("equipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is SoulPackSetUITask result))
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
		return base.OnResume(_1, _1);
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
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, classParam.CharacterId)._0024Did();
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
			m_mainCtrl.EventOnBackCb -= OnBack;
			SoulPackSetUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Remove(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
		}
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulPackSetUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnBackCb += OnBack;
				SoulPackSetUIController mainCtrl = m_mainCtrl;
				mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Combine(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
				m_mainCtrl.SetButtonClickListener("m_ExplainButton", SoulInsetUIController_OnExplain);
				m_mainCtrl.BelongTask = this;
				Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mainCtrl.gameObject);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			SoulIntensifyUITask.UpdateSoulLvLimit();
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowPanelState());
				WeaponInfo classParam = uIIntentCustom.GetClassParam<WeaponInfo>("WeaponInfo");
				WeaponInfo weaponInfo = CustomizedCharacterUIUtility.GetStaticActor(m_charDataType, classParam.CharacterId)._0024fid();
				m_mainCtrl.UpdateProp(weaponInfo, m_charDataType, m_equipType);
			}
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_mainCtrl.UpdateView();
			}
			else
			{
				m_mainCtrl.UpdateCurrentView();
			}
		}
	}

	private void OnBack()
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void SoulInsetUIController_OnExplain(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulSetChange);
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo _1, List<SoulItemInfo> _1)
	{
		TongHunGetApproachUITask.StartUITask(_1, CurrentIntent, _1);
	}

	private void SoulPackSet_Del(int _1, int _1, long _1)
	{
	}

	private void SoulPackSet_Create(int _1, int _1, long _1)
	{
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_equipType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (uIIntentCustom.TryGetParam("equipType", out var _2))
			{
				m_equipType = (EquipSeparatorType)_2;
			}
			if (m_equipType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, m_equipType);
			}
			m_charDataType = uIIntentCustom.GetStructParam<CharacterDetailDataType>("charType");
			m_equipInfo = uIIntentCustom.GetClassParam<WeaponInfo>("WeaponInfo");
		}
	}
}
