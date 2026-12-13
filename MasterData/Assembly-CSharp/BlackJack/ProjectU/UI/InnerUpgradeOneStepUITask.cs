using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public sealed class InnerUpgradeOneStepUITask(string _1) : UITask(typeof(InnerUpgradeOneStepUITask).Name)
{
	private int m_charId;

	private Action m_onUpgradeFinished;

	private InnerUpgradeOneStepUIController m_oneStepUpgradeUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterInnerUpgradeOneStepUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/WuNeiClickImproveUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterInnerUpgradeOneStepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.InnerUpgradeOneStepUIController"),
			m_ctrlName = "InnerUpgradeOneStepUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static InnerUpgradeOneStepUITask StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(InnerUpgradeOneStepUITask).Name);
		uIIntentReturnable.SetParam("charId", _1);
		uIIntentReturnable.SetParam("onUpgradeFinished", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as InnerUpgradeOneStepUITask;
	}

	private void ExtractParams(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("charId");
			m_onUpgradeFinished = uIIntentCustom.GetClassParam<Action>("onUpgradeFinished");
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		GameStaticVar.gamePlayer._0024hkd(OnMaterialCountChange, ItemType.ItemType_Material, 0);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.gamePlayer._0024Hkd(OnMaterialCountChange, ItemType.ItemType_Material, 0);
		base.UnregisterPlayerContextEvents();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParams(_1);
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
		ExtractParams(_1);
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
		m_oneStepUpgradeUICtrl = m_uiCtrlArray[0] as InnerUpgradeOneStepUIController;
		if (m_oneStepUpgradeUICtrl != null)
		{
			m_oneStepUpgradeUICtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_oneStepUpgradeUICtrl.ActionOnMaterialClick = OnMaterialItemClick;
			m_oneStepUpgradeUICtrl.ActionOnUpgradeClick = OnStartUpgrade;
			m_oneStepUpgradeUICtrl.ActionOnBatchExchangeMaterial = BatchExchangeMaterial;
		}
	}

	protected override void UpdateView()
	{
		m_oneStepUpgradeUICtrl.ShowUI(m_charId);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnMaterialItemClick(ItemInfo _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		if (configDataItemInfo != null)
		{
			SpecificMaterialType _2 = SpecificMaterialType.UnKnow;
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_InnerPowerPoint || SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(_1.ItemId, out _2))
			{
				SpecificMaterialListUITask.StartUITask(m_charId, _2, CurrentIntent);
			}
			else
			{
				ItemGetApproachUITask.StartUITask(_1.ItemType, _1.ItemId, m_currIntent, _1.Count);
			}
		}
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
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
					ShowRewardUITask.StartUITask(_1, _1: false, () =>
					{
						m_oneStepUpgradeUICtrl.ShowUI(m_charId);
					});
				}
				else if (_1.Count > 0)
				{
					DoExchangeMaterial(_1, _1, _1);
				}
			}
		});
	}

	private void OnStartUpgrade(int _1, int _1)
	{
		if (!GameStaticVar.gamePlayer._0024RHD(_1, _1, out var _2))
		{
			if (_2 == 3002)
			{
				ItemInfo firstLackMaterial = GetFirstLackMaterial(_1);
				OnMaterialItemClick(firstLackMaterial);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
		}
		else if (m_oneStepUpgradeUICtrl.MaxedPropertiesIds.Count > 0)
		{
			string text = "";
			foreach (PropertiesId maxedPropertiesId in m_oneStepUpgradeUICtrl.MaxedPropertiesIds)
			{
				ConfigDataInnerForceRefinedProperties configDataInnerForceRefinedProperties = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedProperties((int)maxedPropertiesId);
				if (configDataInnerForceRefinedProperties != null)
				{
					text += $"<color=red>{configDataInnerForceRefinedProperties.Name}</color> ";
				}
			}
			MessageBox.Show(string.Format(StringTableId.StringTableId_InnerUpgradePropertyReachLimitTip.GetString(), text), () =>
			{
				SendReq(_1, _1);
			}, null);
		}
		else
		{
			SendReq(_1, _1);
		}
	}

	private void SendReq(int _1, int _1)
	{
		IStaticActor actor = InnerFakeStaticActorHelper.GetStaticActor(_1);
		CharacterInnerForceInfo characterInnerForceInfo = actor._0024yhd();
		List<CommonPropertyInfo> propertiesSnap = characterInnerForceInfo.TotalProperties.Select((KeyValuePair<PropertiesId, int> keyValuePair) => new CommonPropertyInfo(keyValuePair.Key, keyValuePair.Value)).ToList();
		int pointSnap = characterInnerForceInfo.Point;
		new CharacterInnerForceRefinedOneClickStartNetTask(_1, _1).Send((CharacterInnerForceRefinedOneClickStartNetTask characterInnerForceRefinedOneClickStartNetTask) =>
		{
			if (characterInnerForceRefinedOneClickStartNetTask.Result == 0)
			{
				InnerUpgradeForceCompleteUITask.StartTask(m_charId, propertiesSnap, pointSnap, m_currIntent, () =>
				{
					if (!actor._0024BHd(1, out var _2) && _2 == 11119)
					{
						Stop();
					}
					else
					{
						m_oneStepUpgradeUICtrl.ShowUI(m_charId);
					}
				});
				if (m_onUpgradeFinished != null)
				{
					m_onUpgradeFinished();
				}
			}
		});
	}

	private ItemInfo GetFirstLackMaterial(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024gpd();
		foreach (ItemInfo item in InnerFakeStaticActorHelper.GetStaticActor(m_charId)._0024cHd(_1))
		{
			if (item.ItemId != num)
			{
				if (!GameStaticVar.gamePlayer._0024UcD(item))
				{
					return item;
				}
				continue;
			}
			int num2 = GameStaticVar.gamePlayer._0024Gpd(m_charId);
			BagItem bagItem = GameStaticVar.gamePlayer._0024KcD<BagItem>(item.ItemType, item.ItemId);
			int num3 = bagItem?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				return new ItemInfo
				{
					ItemId = bagItem.m_itemId,
					ItemType = bagItem.m_type,
					Count = item.Count
				};
			}
		}
		return null;
	}

	private void OnCloseBtnClick()
	{
		m_oneStepUpgradeUICtrl.CloseUI(Pause);
	}

	private void OnMaterialCountChange(BagItem _1)
	{
		m_oneStepUpgradeUICtrl.RefreshMaterials();
	}
}
