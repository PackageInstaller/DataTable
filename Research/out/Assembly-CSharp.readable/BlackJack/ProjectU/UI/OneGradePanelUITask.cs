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

public sealed class OneGradePanelUITask(string p1) : UITask(typeof(OneGradePanelUITask).Name)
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

	public static OneGradePanelUITask StartUITask(CharOneGradePanelType p1, int p2, CharacterEquipType p3 = CharacterEquipType.CharacterEquipType_Cuirass)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("OneGradePanelUITask");
		uIIntentCustom.SetParam("CharId", p2);
		uIIntentCustom.SetParam("CharOneGradePanelType", p1);
		uIIntentCustom.SetParam("CharacterEquipType", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is OneGradePanelUITask result))
		{
			Debug.LogError("start OneGradePanelUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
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
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void MainCtrlOnOnEquipChg(CharacterEquipType p1)
	{
		m_equipType = p1;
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
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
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

	private void OnBackCb(UIControllerBase p1)
	{
		Stop();
	}

	private void OnConfirmCb(UIControllerBase p1)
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
		int p = 0;
		int curLevel = m_mainCtrl.m_curLevel;
		if (!m_playerContext.GamePlayer._0024jOD(m_charId, curLevel, out p))
		{
			if (p == 3002)
			{
				CharacterUIUtility.ShowLackItem(m_mainCtrl.m_confItems, m_currIntent);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p);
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
				Singleton<EventManager>.Instance._0024cOb(EventID.CharcaterOneClickWeaponEnhance, lastIndex, openSlotIndex);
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
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = (GameStaticVar.gamePlayer._0024snD(m_charId) as StaticActor)._0024iNd();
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
		if (!GameStaticVar.gamePlayer._0024UiD(m_mainCtrl.m_confItems))
		{
			CharacterUIUtility.ShowLackItem(m_mainCtrl.m_confItems, m_currIntent);
			return;
		}
		int curLevel = m_mainCtrl.m_curLevel;
		CharacterEquipOneClickEnhanceNetTask characterEquipOneClickEnhanceNetTask = new CharacterEquipOneClickEnhanceNetTask(m_charId, m_mainCtrl.m_equipInfo.EquipType, curLevel);
		characterEquipOneClickEnhanceNetTask.EventOnStop += (Task p1) =>
		{
			CharacterEquipOneClickEnhanceNetTask characterEquipOneClickEnhanceNetTask2 = p1 as CharacterEquipOneClickEnhanceNetTask;
			if (characterEquipOneClickEnhanceNetTask2.Result == 0)
			{
				Stop();
				Singleton<EventManager>.Instance._0024BOb(EventID.CharcaterOneClickEquip, characterEquipOneClickEnhanceNetTask2.m_equipType);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(characterEquipOneClickEnhanceNetTask2.Result);
			}
		};
		characterEquipOneClickEnhanceNetTask.Start();
	}

	private void OnEventOneKeyCompletionDone(OneKeyCompletionView p1, int p2)
	{
	}

	private void InitIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("CharId");
			m_panelType = uIIntentCustom.GetStructParam<CharOneGradePanelType>("CharOneGradePanelType");
			m_equipType = uIIntentCustom.GetStructParam<CharacterEquipType>("CharacterEquipType");
			Debug.Log($"[OneGradePanelUITask] InitIntent: {m_charId}, {m_panelType}, {m_equipType}");
		}
	}

	private void Character_OnPathCb(ItemType p1, int p2, int p3)
	{
		SaveIntent();
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent, p3);
	}

	private void SaveIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("CharacterEquipType", m_equipType);
		}
	}
}
