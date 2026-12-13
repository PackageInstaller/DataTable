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

public class ArtifactOneUpgradeUITask(string _1) : UITask(_1)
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

	public static ArtifactOneUpgradeUITask StartUITask(UIIntent _1, StaticActor _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, CharacterMode _1 = CharacterMode.MyCharacter)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ArtifactOneUpgradeUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", _1);
		uIIntentReturnable.SetParam("UnitInfo", _1);
		uIIntentReturnable.SetParam("CharacterMode", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as ArtifactOneUpgradeUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetEvent();
		return base.OnResume(_1, _1);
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

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void BatchExchangeMaterial(List<UTuple<int, int>> _1)
	{
		List<int> list = _1.Select((UTuple<int, int> uTuple) => uTuple.Item1).ToList();
		Queue<UTuple<int, int>> queue = new Queue<UTuple<int, int>>(_1);
		List<BagItem> list2 = new List<BagItem>();
		DoExchangeMaterial(queue, list, list2);
	}

	private void DoExchangeMaterial(Queue<UTuple<int, int>> _1, List<int> _1, List<BagItem> _1)
	{
		UTuple<int, int> exchangeItem = _1.Dequeue();
		new ActivityItemExchangeNetTask(9901, exchangeItem.Item1, exchangeItem.Item2).Send((ActivityItemExchangeNetTask activityItemExchangeNetTask) =>
		{
			_1.Remove(exchangeItem.Item1);
			if (activityItemExchangeNetTask.Result == 0)
			{
				_1.AddRange(activityItemExchangeNetTask.m_bagItems);
				if (_1.Count == 0)
				{
					Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
					ShowRewardUITask.StartUITask(BagItemHelper._0024MLB(_1), _1: false, () =>
					{
						m_mainCtrl.UpdateView(m_actor, m_unitConf, _1: false);
					});
				}
				else if (_1.Count > 0)
				{
					DoExchangeMaterial(_1, _1, _1);
				}
			}
		});
	}

	private void InnerDivineCb(UIControllerBase _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		DivineWeaponEnhanceGroupType cType = DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack;
		int index = 0;
		ArtifactUtils.GetEnhanceGroupTypAndIndex(m_actor, m_unitConf, ref cType, ref index);
		int _2 = 0;
		bool flag = m_playerContext.GamePlayer._0024TMD(m_charId, cType, index, m_mainCtrl.TargetLevel, out _2);
		List<ItemInfo> list = gamePlayer._0024UMD(m_charId, cType, index, m_mainCtrl.TargetLevel);
		if (_2 == 10305)
		{
			foreach (ItemInfo item in list)
			{
				int num = m_playerContext.GamePlayer._0024Qtd(item.ItemId, item.ItemType);
				SpecificMaterialUtility.HaveCorrespondingExclusiveMaterial(m_charId, item.ItemId, out var _3, out var _);
				if (item.Count > num + _3)
				{
					ArtifactInner_OnPathCb(item.ItemType, item.ItemId, item.Count);
					break;
				}
			}
			return;
		}
		int _5;
		int[] _6;
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else if (SpecificMaterialUtility.NeedExclusiveDivineWeaponMaterial(m_charId, list) && SpecificMaterialUtility.HaveExclusiveDivineWeaponMaterial(m_charId, out _5, out _6) && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ExclusiveDivineWeaponMaterialUse))
		{
			string exclusiveMaterialNames = SpecificMaterialUtility.GetExclusiveMaterialNames(_6);
			MessageBox.Show(string.Format(StringTableId.StringTableId_SpecificItemUseTip.GetString(), _5, exclusiveMaterialNames), () =>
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
		(GameStaticVar.gamePlayer._0024qmD(m_charId) as StaticActor)._0024Tld(m_unitConf.ID);
		DivineWeaponEnhanceOneClickUpgradeNetTask divineWeaponEnhanceOneClickUpgradeNetTask = new DivineWeaponEnhanceOneClickUpgradeNetTask(m_charId, _1, _1, m_mainCtrl.TargetLevel);
		divineWeaponEnhanceOneClickUpgradeNetTask.EventOnStop += (Task task) =>
		{
			if (task is DivineWeaponEnhanceOneClickUpgradeNetTask { IsNetworkError: false } divineWeaponEnhanceOneClickUpgradeNetTask2)
			{
				if (divineWeaponEnhanceOneClickUpgradeNetTask2.Result == 0)
				{
					Singleton<EventManager>.Instance._0024VNb(EventID.DivineWeapon_Enhance, m_unitConf);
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

	private void OnCenterCb(UIControllerBase _1)
	{
		ArtifactSkillUITask.StartUITask(m_currIntent, m_charId, m_unitConf);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("StaticActor");
			m_unitConf = uIIntentCustom.GetClassParam<ConfigDataDivineWeaponEnhanceUnitInfo>("UnitInfo");
			m_charId = m_actor._0024MIC();
		}
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
