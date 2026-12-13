using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactInnerTipUITask(string _1) : UITask(typeof(ArtifactInnerTipUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactInnerTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponLittleTipUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactInnerTipUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactInnerTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactInnerTipUIController")
		}
	};

	private ArtifactInnerTipUIController m_mainCtrl;

	private StaticActor m_actor;

	private int m_charId;

	private CharacterMode m_mode;

	private ConfigDataDivineWeaponEnhanceUnitInfo m_unitConf;

	private GameObject m_objectPos;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactInnerTipUITask StartUITask(UIIntent _1, StaticActor _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, GameObject _1, CharacterMode _1 = CharacterMode.MyCharacter)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ArtifactInnerTipUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", _1);
		uIIntentReturnable.SetParam("UnitInfo", _1);
		uIIntentReturnable.SetParam("GameObject", _1);
		uIIntentReturnable.SetParam("CharacterMode", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is ArtifactInnerTipUITask result))
		{
			Debug.LogError("start ArtifactInnerTipUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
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
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void OnReconnectInitEnd()
	{
		if (m_mode == CharacterMode.MyCharacter)
		{
			m_actor = m_playerContext.GamePlayer._0024qmD(m_actor._0024MIC()) as StaticActor;
			StartUpdatePipeLine();
		}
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
		m_assets.Clear();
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
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ArtifactInnerTipUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_bGBlackImage", MainCtrlOnEventOnClose);
				m_mainCtrl.SetButtonClickListener("m_confirmButton", InnerDivineCb);
				m_mainCtrl.SetButtonClickListener("m_slotCenter", OnCenterCb);
				m_mainCtrl.SetButtonClickListener("m_goStarCryButton", OnGoStarCb);
				m_mainCtrl.EventWeaponShowMat += ArtifactInner_OnPathCb;
			}
			Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventWeaponShowMat -= ArtifactInner_OnPathCb;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_actor, m_unitConf, m_objectPos, m_mode);
	}

	protected override void PostUpdateView()
	{
	}

	private void MainCtrlOnEventOnClose(UIControllerBase _1)
	{
		Stop();
	}

	private void InnerDivineCb(UIControllerBase _1)
	{
		DivineWeaponEnhanceGroupType cType = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int index = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(m_actor, m_unitConf, ref cType, ref index);
		int _2 = 0;
		bool flag = m_playerContext.GamePlayer._0024rMD(m_charId, cType, index, out _2);
		int _3;
		int[] _4;
		if (_2 == 10305)
		{
			ShowLackItem();
		}
		else if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else if (SpecificMaterialUtility.NeedExclusiveDivineWeaponMaterial(m_charId, cType, index) && SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(m_charId, out _3, out _4) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveDivineWeaponMaterialUse))
		{
			string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(_4);
			MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), _3, exclusiveMaterialNames), () =>
			{
				SendNetTask(cType, index);
			}, null, (bool flag2) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ExclusiveDivineWeaponMaterialUse, !flag2);
			}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
		}
		else
		{
			SendNetTask(cType, index);
		}
	}

	private void SendNetTask(DivineWeaponEnhanceGroupType _1, int _1)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(m_charId) as StaticActor;
		CharacterDivineWeaponEnhanceUnitInfo unitInfo = staticActor._0024Tld(m_unitConf.ID);
		DivineWeaponEnhanceNetTask divineWeaponEnhanceNetTask = new DivineWeaponEnhanceNetTask(m_charId, _1, _1);
		divineWeaponEnhanceNetTask.EventOnStop += (Task task) =>
		{
			if (task is DivineWeaponEnhanceNetTask { IsNetworkError: false } divineWeaponEnhanceNetTask2)
			{
				if (divineWeaponEnhanceNetTask2.Result == 0)
				{
					if (unitInfo.Config.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_PropertyUnit && unitInfo.Level < unitInfo.Config.UnitLevelInfos.Count)
					{
						m_mainCtrl.SetPropLevelUpAni(() =>
						{
							StartUpdatePipeLine();
						});
					}
					else
					{
						Stop();
					}
					Singleton<EventManager>.Instance._0024VNb(EventID.DivineWeapon_Enhance, m_unitConf);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(divineWeaponEnhanceNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("DivineWeaponEnhanceNetTask is null or error !");
			}
		};
		divineWeaponEnhanceNetTask.SetAutoRetry(_1: false);
		divineWeaponEnhanceNetTask.Start();
	}

	public bool ShowLackItem()
	{
		CharacterDivineWeaponEnhanceUnitInfo divineWeaponEnhanceUnitInfo = m_mainCtrl.DivineWeaponEnhanceUnitInfo;
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = divineWeaponEnhanceUnitInfo.GetLevelConf(divineWeaponEnhanceUnitInfo.Level + 1);
		if (levelConf == null)
		{
			Debug.LogError("in ShowMat, mat is null !");
			return false;
		}
		foreach (ItemInfo needItem in levelConf.NeedItems)
		{
			if (m_playerContext.GamePlayer._0024Qtd(needItem.ItemId, needItem.ItemType) < needItem.Count)
			{
				ArtifactInner_OnPathCb(needItem.ItemType, needItem.ItemId, needItem.Count);
				return true;
			}
		}
		return false;
	}

	private void OnCenterCb(UIControllerBase _1)
	{
		if (m_mode == CharacterMode.MyCharacter)
		{
			ArtifactSkillUITask.StartUITask(m_currIntent, m_charId, m_unitConf);
		}
		else
		{
			ArtifactSkillUITask.StartShowOtherUITask(m_currIntent, m_actor, m_unitConf);
		}
	}

	private void OnGoStarCb(UIControllerBase _1)
	{
		Stop();
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIUtility.StopUITask(uIIntent.TargetTaskName);
		}
		UIIntent uIIntent2 = null;
		if (WorldMapUITask.Instance != null)
		{
			uIIntent2 = WorldMapUITask.Instance.CurrentIntent;
		}
		else if (HomeMainUITask.IsActive)
		{
			uIIntent2 = UIUtility.FindUITaskWithType<HomeMainUITask>().CurrentIntent;
		}
		CharacterListUITask.StartTask(uIIntent2, null, m_charId, CharacterListMode.StarCrystal);
	}

	private void ArtifactInner_OnPathCb(ItemType _1, int _1, int _1)
	{
		if (SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(_1, out var _2))
		{
			SpecificMaterialListUITask.StartUITask(m_charId, _2, CurrentIntent);
			return;
		}
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		ItemGetApproachUITask.StartUITask(_1, _1, uIIntent, _1, OnPathGotoCb);
	}

	private void OnPathGotoCb()
	{
		Stop();
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIUtility.StopUITask(uIIntent.TargetTaskName);
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_actor = _1.GetClassParam<StaticActor>("StaticActor");
			m_unitConf = _1.GetClassParam<ConfigDataDivineWeaponEnhanceUnitInfo>("UnitInfo");
			m_objectPos = _1.GetClassParam<GameObject>("GameObject");
			m_charId = m_actor._0024MIC();
			m_mode = _1.GetStructParam<CharacterMode>("CharacterMode");
		}
	}
}
