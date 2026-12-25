using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public class ArtifactOneUpgradeUITask(string p1) : UITask(p1)
{
	private StaticActor m_actor;

	private int m_charId;

	private ConfigDataDivineWeaponEnhanceUnitInfo m_unitConf;

	private ArtifactOneUpgradeUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArtifactOneUpgradeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponOneClickUpgradeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactOneUpgradeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactOneUpgradeUIController"),
			m_ctrlName = "ArtifactOneUpgradeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactOneUpgradeUITask StartUITask(UIIntent p1, StaticActor p2, ConfigDataDivineWeaponEnhanceUnitInfo p3, CharacterMode p4 = CharacterMode.MyCharacter)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactOneUpgradeUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", p2);
		uIIntentReturnable.SetParam("UnitInfo", p3);
		uIIntentReturnable.SetParam("CharacterMode", p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as ArtifactOneUpgradeUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterNetEvent();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterNetEvent();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ArtifactOneUpgradeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGBlackImage", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", InnerDivineCb);
			m_mainCtrl.SetButtonClickListener("m_slotCenter", OnCenterCb);
			m_mainCtrl.EventWeaponShowMat += ArtifactInner_OnPathCb;
			m_mainCtrl.ActionOnBatchExchangeMaterial = BatchExchangeMaterial;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess());
		}
		m_mainCtrl.UpdateView(m_actor, m_unitConf, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void BatchExchangeMaterial(List<UTuple<int, int>> p1)
	{
		List<int> p2 = p1.Select((UTuple<int, int> uTuple) => uTuple.Item1).ToList();
		Queue<UTuple<int, int>> p3 = new Queue<UTuple<int, int>>(p1);
		List<BagItem> p4 = new List<BagItem>();
		DoExchangeMaterial(p3, p2, p4);
	}

	private void DoExchangeMaterial(Queue<UTuple<int, int>> p1, List<int> p2, List<BagItem> p3)
	{
		UTuple<int, int> exchangeItem = p1.Dequeue();
		new ActivityItemExchangeNetTask(9901, exchangeItem.Item1, exchangeItem.Item2).Send((ActivityItemExchangeNetTask activityItemExchangeNetTask) =>
		{
			p2.Remove(exchangeItem.Item1);
			if (activityItemExchangeNetTask.Result == 0)
			{
				p3.AddRange(activityItemExchangeNetTask.m_bagItems);
				if (p2.Count == 0)
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					ShowRewardUITask.StartUITask(BagItemHelper._0024vmB(p3), p2: false, () =>
					{
						m_mainCtrl.UpdateView(m_actor, m_unitConf, p3: false);
					});
				}
				else if (p1.Count > 0)
				{
					DoExchangeMaterial(p1, p2, p3);
				}
			}
		});
	}

	private void InnerDivineCb(UIControllerBase p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		DivineWeaponEnhanceGroupType cType = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int index = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(m_actor, m_unitConf, ref cType, ref index);
		int p2 = 0;
		bool flag = m_playerContext.GamePlayer._0024VND(m_charId, cType, index, m_mainCtrl.TargetLevel, out p2);
		List<ItemInfo> list = gamePlayer._0024WND(m_charId, cType, index, m_mainCtrl.TargetLevel);
		if (p2 == 10305)
		{
			foreach (ItemInfo item in list)
			{
				int num = m_playerContext.GamePlayer._0024Sud(item.ItemId, item.ItemType);
				SpecificMaterialUtility.HaveCorrespondingExclusiveMaterial(m_charId, item.ItemId, out var p3, out var _);
				if (item.Count > num + p3)
				{
					ArtifactInner_OnPathCb(item.ItemType, item.ItemId, item.Count);
					break;
				}
			}
			return;
		}
		int p5;
		int[] p6;
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
		else if (SpecificMaterialUtility.NeedExclusiveDivineWeaponMaterial(m_charId, list) && SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(m_charId, out p5, out p6) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveDivineWeaponMaterialUse))
		{
			string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(p6);
			MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), p5, exclusiveMaterialNames), () =>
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
		(GameStaticVar.gamePlayer._0024snD(m_charId) as StaticActor)._0024Vmd(m_unitConf.ID);
		DivineWeaponEnhanceOneClickUpgradeNetTask divineWeaponEnhanceOneClickUpgradeNetTask = new DivineWeaponEnhanceOneClickUpgradeNetTask(m_charId, p1, p2, m_mainCtrl.TargetLevel);
		divineWeaponEnhanceOneClickUpgradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is DivineWeaponEnhanceOneClickUpgradeNetTask { IsNetworkError: false } divineWeaponEnhanceOneClickUpgradeNetTask2)
			{
				if (divineWeaponEnhanceOneClickUpgradeNetTask2.Result == 0)
				{
					Singleton<EventManager>.Instance._0024BOb(EventID.DivineWeapon_Enhance, m_unitConf);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(divineWeaponEnhanceOneClickUpgradeNetTask2.Result);
				}
				Stop();
			}
			else
			{
				Debug.LogError("DivineWeaponEnhanceNetTask is null or error !");
			}
		};
		divineWeaponEnhanceOneClickUpgradeNetTask.Start();
	}

	private void OnCenterCb(UIControllerBase p1)
	{
		ArtifactSkillUITask.StartUITask(m_currIntent, m_charId, m_unitConf);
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("StaticActor");
			m_unitConf = uIIntentCustom.GetClassParam<ConfigDataDivineWeaponEnhanceUnitInfo>("UnitInfo");
			m_charId = m_actor._0024IJC();
		}
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
