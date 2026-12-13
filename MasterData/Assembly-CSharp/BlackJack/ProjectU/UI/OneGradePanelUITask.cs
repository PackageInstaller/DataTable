using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class OneGradePanelUITask(string _1) : UITask(typeof(OneGradePanelUITask).Name)
{
	public enum CharOneGradePanelType
	{
		Weapon,
		Equip
	}

	private OneGradePanelUIController m_mainCtrl;

	private int m_charId;

	private CharOneGradePanelType m_panelType;

	private CharacterEquipType m_equipType;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OneGradePanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/OneClickUpGradePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OneGradePanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OneGradePanelUIController"),
			m_ctrlName = "OneGradePanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static OneGradePanelUITask StartUITask(CharOneGradePanelType _1, int _1, CharacterEquipType _1 = CharacterEquipType.CharacterEquipType_Cuirass)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("OneGradePanelUITask");
		uIIntentCustom.SetParam("CharId", _1);
		uIIntentCustom.SetParam("CharOneGradePanelType", _1);
		uIIntentCustom.SetParam("CharacterEquipType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is OneGradePanelUITask result))
		{
			Debug.LogError("start OneGradePanelUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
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
		m_mainCtrl = m_uiCtrlArray[0] as OneGradePanelUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmCb);
			m_mainCtrl.OnItemPath += Character_OnPathCb;
			m_mainCtrl.OnEquipChg += MainCtrlOnOnEquipChg;
			if ((bool)m_mainCtrl.m_oneKeyCompletionView)
			{
				m_mainCtrl.m_oneKeyCompletionView.SetBelongTask(this);
				m_mainCtrl.m_oneKeyCompletionView.EventOneKeyCompletionDone += OnEventOneKeyCompletionDone;
			}
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void MainCtrlOnOnEquipChg(CharacterEquipType _1)
	{
		m_equipType = _1;
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		m_mainCtrl.OnItemPath -= Character_OnPathCb;
		m_mainCtrl.OnEquipChg -= MainCtrlOnOnEquipChg;
		if ((bool)m_mainCtrl.m_oneKeyCompletionView)
		{
			m_mainCtrl.m_oneKeyCompletionView.EventOneKeyCompletionDone -= OnEventOneKeyCompletionDone;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
		}
		m_mainCtrl.UpdateView(m_charId, m_panelType, m_equipType);
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
	}

	private void OnBackCb(UIControllerBase _1)
	{
		Stop();
	}

	private void OnConfirmCb(UIControllerBase _1)
	{
		if (m_panelType == CharOneGradePanelType.Weapon)
		{
			WeaponOneClickEnhance();
		}
		else
		{
			EquipOneClick();
		}
	}

	private void WeaponOneClickEnhance()
	{
		int  = 0;
		int curLevel = m_mainCtrl.m_curLevel;
		if (!m_playerContext.GamePlayer._0024hND(m_charId, curLevel, out ))
		{
			if ( == 3002)
			{
				CharacterUIUtility.ShowLackItem(m_mainCtrl.m_confItems, m_currIntent);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo();
			}
			return;
		}
		int lastIndex = GetLastWeaponSlotIndex();
		CharacterWeaponEnhanceNetTask characterWeaponEnhanceNetTask = new CharacterWeaponEnhanceNetTask(m_charId, curLevel);
		characterWeaponEnhanceNetTask.EventOnStop += (Task task) =>
		{
			CharacterWeaponEnhanceNetTask characterWeaponEnhanceNetTask2 = task as CharacterWeaponEnhanceNetTask;
			if (characterWeaponEnhanceNetTask2.Result == 0)
			{
				int openSlotIndex = characterWeaponEnhanceNetTask2.m_openSlotIndex;
				Stop();
				Singleton<EventManager>.Instance._0024wNb(EventID.CharcaterOneClickWeaponEnhance, lastIndex, openSlotIndex);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterWeaponEnhanceNetTask2.Result);
			}
		};
		characterWeaponEnhanceNetTask.Start();
	}

	private int GetLastWeaponSlotIndex()
	{
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = (GameStaticVar.gamePlayer._0024qmD(m_charId) as StaticActor)._0024gMd();
		int result = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Key == WeaponSlotStatus.Unlocked || array[i].Key == WeaponSlotStatus.Inlayed)
			{
				result = i;
			}
		}
		return result;
	}

	private void EquipOneClick()
	{
		if (!GameStaticVar.gamePlayer._0024ShD(m_mainCtrl.m_confItems))
		{
			CharacterUIUtility.ShowLackItem(m_mainCtrl.m_confItems, m_currIntent);
			return;
		}
		int curLevel = m_mainCtrl.m_curLevel;
		CharacterEquipOneClickEnhanceNetTask characterEquipOneClickEnhanceNetTask = new CharacterEquipOneClickEnhanceNetTask(m_charId, m_mainCtrl.m_equipInfo.EquipType, curLevel);
		characterEquipOneClickEnhanceNetTask.EventOnStop += (Task task) =>
		{
			CharacterEquipOneClickEnhanceNetTask characterEquipOneClickEnhanceNetTask2 = task as CharacterEquipOneClickEnhanceNetTask;
			if (characterEquipOneClickEnhanceNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024VNb(EventID.CharcaterOneClickEquip, characterEquipOneClickEnhanceNetTask2.m_equipType);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterEquipOneClickEnhanceNetTask2.Result);
			}
		};
		characterEquipOneClickEnhanceNetTask.Start();
	}

	private void OnEventOneKeyCompletionDone(OneKeyCompletionView _1, int _1)
	{
	}

	private void InitIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
			m_panelType = uIIntentCustom.GetStructParam<CharOneGradePanelType>("CharOneGradePanelType");
			m_equipType = uIIntentCustom.GetStructParam<CharacterEquipType>("CharacterEquipType");
			Debug.Log($"[OneGradePanelUITask] InitIntent: {m_charId}, {m_panelType}, {m_equipType}");
		}
	}

	private void Character_OnPathCb(ItemType _1, int _1, int _1)
	{
		SaveIntent();
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent, _1);
	}

	private void SaveIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharacterEquipType", m_equipType);
		}
	}
}
