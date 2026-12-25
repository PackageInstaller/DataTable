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

public sealed class InnerUpgradeOneStepUITask(string p1) : UITask(typeof(InnerUpgradeOneStepUITask).Name)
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

	public static InnerUpgradeOneStepUITask StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(InnerUpgradeOneStepUITask).Name);
		uIIntentReturnable.SetParam("charId", p2);
		uIIntentReturnable.SetParam("onUpgradeFinished", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as InnerUpgradeOneStepUITask;
	}

	private void ExtractParams(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_charId = uIIntentCustom.GetStructParam<int>("charId");
			m_onUpgradeFinished = uIIntentCustom.GetClassParam<Action>("onUpgradeFinished");
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		GameStaticVar.gamePlayer._0024mPd(OnMaterialCountChange, ItemType.ItemType_Material, 0);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.gamePlayer._0024MPd(OnMaterialCountChange, ItemType.ItemType_Material, 0);
		base.UnregisterPlayerContextEvents();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParams(p1);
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
		ExtractParams(p1);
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

	private void OnMaterialItemClick(ItemInfo p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		if (configDataItemInfo != null)
		{
			SpecificMaterialType p2 = SpecificMaterialType.UnKnow;
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_InnerPowerPoint || SpecificMaterialUtility.CanBeReplacedByExclusiveMaterial(p1.ItemId, out p2))
			{
				SpecificMaterialListUITask.StartUITask(m_charId, p2, CurrentIntent);
			}
			else
			{
				ItemGetApproachUITask.StartUITask(p1.ItemType, p1.ItemId, m_currIntent, p1.Count);
			}
		}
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
					ShowRewardUITask.StartUITask(p3, p2: false, () =>
					{
						m_oneStepUpgradeUICtrl.ShowUI(m_charId);
					});
				}
				else if (p1.Count > 0)
				{
					DoExchangeMaterial(p1, p2, p3);
				}
			}
		});
	}

	private void OnStartUpgrade(int p1, int p2)
	{
		if (!GameStaticVar.gamePlayer._0024JoD(p1, p2, out var p3))
		{
			if (p3 == 3002)
			{
				ItemInfo firstLackMaterial = GetFirstLackMaterial(p2);
				OnMaterialItemClick(firstLackMaterial);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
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
				SendReq(p1, p2);
			}, null);
		}
		else
		{
			SendReq(p1, p2);
		}
	}

	private void SendReq(int p1, int p2)
	{
		IStaticActor actor = InnerFakeStaticActorHelper.GetStaticActor(p1);
		CharacterInnerForceInfo characterInnerForceInfo = actor._0024Cnd();
		List<CommonPropertyInfo> propertiesSnap = characterInnerForceInfo.TotalProperties.Select((KeyValuePair<PropertiesId, int> keyValuePair) => new CommonPropertyInfo(keyValuePair.Key, keyValuePair.Value)).ToList();
		int pointSnap = characterInnerForceInfo.Point;
		new CharacterInnerForceRefinedOneClickStartNetTask(p1, p2).Send((CharacterInnerForceRefinedOneClickStartNetTask characterInnerForceRefinedOneClickStartNetTask) =>
		{
			if (characterInnerForceRefinedOneClickStartNetTask.Result == 0)
			{
				InnerUpgradeForceCompleteUITask.StartTask(m_charId, propertiesSnap, pointSnap, m_currIntent, () =>
				{
					if (!actor._0024gnd(1, out var p3) && p3 == 11119)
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

	private ItemInfo GetFirstLackMaterial(int p1)
	{
		int num = GameStaticVar.gamePlayer._0024mUd();
		foreach (ItemInfo item in InnerFakeStaticActorHelper.GetStaticActor(m_charId)._0024Gnd(p1))
		{
			if (item.ItemId != num)
			{
				if (!GameStaticVar.gamePlayer._0024viD(item))
				{
					return item;
				}
				continue;
			}
			int num2 = GameStaticVar.gamePlayer._0024MUd(m_charId);
			BagItem bagItem = GameStaticVar.gamePlayer._0024liD<BagItem>(item.ItemType, item.ItemId);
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

	private void OnMaterialCountChange(BagItem p1)
	{
		m_oneStepUpgradeUICtrl.RefreshMaterials();
	}
}
