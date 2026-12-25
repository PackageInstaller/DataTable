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

public sealed class ArtifactInnerTipUITask(string p1) : UITask(typeof(ArtifactInnerTipUITask).Name)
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

	public static ArtifactInnerTipUITask StartUITask(UIIntent p1, StaticActor p2, ConfigDataDivineWeaponEnhanceUnitInfo p3, GameObject p4, CharacterMode p5 = CharacterMode.MyCharacter)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactInnerTipUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", p2);
		uIIntentReturnable.SetParam("UnitInfo", p3);
		uIIntentReturnable.SetParam("GameObject", p4);
		uIIntentReturnable.SetParam("CharacterMode", p5);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is ArtifactInnerTipUITask result))
		{
			Debug.LogError("start ArtifactInnerTipUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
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
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void OnReconnectInitEnd()
	{
		if (m_mode == CharacterMode.MyCharacter)
		{
			m_actor = m_playerContext.GamePlayer._0024snD(m_actor._0024IJC()) as StaticActor;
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
			Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventWeaponShowMat -= ArtifactInner_OnPathCb;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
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

	private void MainCtrlOnEventOnClose(UIControllerBase p1)
	{
		Stop();
	}

	private void InnerDivineCb(UIControllerBase p1)
	{
		DivineWeaponEnhanceGroupType cType = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int index = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(m_actor, m_unitConf, ref cType, ref index);
		int p2 = 0;
		bool flag = m_playerContext.GamePlayer._0024tND(m_charId, cType, index, out p2);
		int p3;
		int[] p4;
		if (p2 == 10305)
		{
			ShowLackItem();
		}
		else if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
		else if (SpecificMaterialUtility.NeedExclusiveDivineWeaponMaterial(m_charId, cType, index) && SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(m_charId, out p3, out p4) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveDivineWeaponMaterialUse))
		{
			string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(p4);
			MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), p3, exclusiveMaterialNames), () =>
			{
				SendNetTask(cType, index);
			}, null, (bool flag2) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ExclusiveDivineWeaponMaterialUse, !flag2);
			}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
		}
		else
		{
			SendNetTask(cType, index);
		}
	}

	private void SendNetTask(DivineWeaponEnhanceGroupType p1, int p2)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024snD(m_charId) as StaticActor;
		CharacterDivineWeaponEnhanceUnitInfo unitInfo = staticActor._0024Vmd(m_unitConf.ID);
		DivineWeaponEnhanceNetTask divineWeaponEnhanceNetTask = new DivineWeaponEnhanceNetTask(m_charId, p1, p2);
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
					Singleton<EventManager>.Instance._0024BOb(EventID.DivineWeapon_Enhance, m_unitConf);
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
		divineWeaponEnhanceNetTask.SetAutoRetry(p1: false);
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
			if (m_playerContext.GamePlayer._0024Sud(needItem.ItemId, needItem.ItemType) < needItem.Count)
			{
				ArtifactInner_OnPathCb(needItem.ItemType, needItem.ItemId, needItem.Count);
				return true;
			}
		}
		return false;
	}

	private void OnCenterCb(UIControllerBase p1)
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

	private void OnGoStarCb(UIControllerBase p1)
	{
		Stop();
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (uIIntent != null)
		{
			UIUtility.StopUITask(uIIntent.TargetTaskName);
		}
		UIIntent p2 = null;
		if (WorldMapUITask.Instance != null)
		{
			p2 = WorldMapUITask.Instance.CurrentIntent;
		}
		else if (HomeMainUITask.IsActive)
		{
			p2 = UIUtility.FindUITaskWithType<HomeMainUITask>().CurrentIntent;
		}
		CharacterListUITask.StartTask(p2, null, m_charId, CharacterListMode.StarCrystal);
	}

	private void ArtifactInner_OnPathCb(ItemType p1, int p2, int p3)
	{
		if (SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(p2, out var p4))
		{
			SpecificMaterialListUITask.StartUITask(m_charId, p4, CurrentIntent);
			return;
		}
		UIIntent p5 = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		ItemGetApproachUITask.StartUITask(p1, p2, p5, p3, OnPathGotoCb);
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

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_actor = p1.GetClassParam<StaticActor>("StaticActor");
			m_unitConf = p1.GetClassParam<ConfigDataDivineWeaponEnhanceUnitInfo>("UnitInfo");
			m_objectPos = p1.GetClassParam<GameObject>("GameObject");
			m_charId = m_actor._0024IJC();
			m_mode = p1.GetStructParam<CharacterMode>("CharacterMode");
		}
	}
}
