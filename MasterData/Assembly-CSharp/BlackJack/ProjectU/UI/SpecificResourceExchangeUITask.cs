using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public sealed class SpecificResourceExchangeUITask(string p1) : UITask(typeof(SpecificResourceExchangeUITask).Name)
{
	private int m_charId;

	private List<UTuple<ItemInfo, ItemInfo>> m_exchangeInfos = new List<UTuple<ItemInfo, ItemInfo>>();

	private SpecificResourceExchangeUIController m_specificResourceExchangeUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SpecificResourceExchangeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/ZhuanShuPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SpecificResourceExchangeUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SpecificResourceExchangeUIController"),
			m_ctrlName = "SpecificResourceExchangeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SpecificResourceExchangeUITask StartUITask(int p1, UIIntent p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(SpecificResourceExchangeUITask).Name);
		uIIntentReturnable.SetParam("charId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: false, p3: false, null, p3) as SpecificResourceExchangeUITask;
	}

	private void ExtractParams(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_charId = ((UIIntentCustom)p1).GetStructParam<int>("charId");
		}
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
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_exchangeInfos.Clear();
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault();
		if (keyValuePair.Value == null)
		{
			return;
		}
		int[] array = new int[7]
		{
			keyValuePair.Value.InnerPowerMaterialId,
			keyValuePair.Value.DivineWeaponMaterialId,
			keyValuePair.Value.InnerForceMaterialId,
			keyValuePair.Value.ArcaneSkillMaterialId,
			keyValuePair.Value.StarCrystalAttackSSR,
			keyValuePair.Value.StarCrystalDefendSSR,
			keyValuePair.Value.StarCrystalHpSSR
		};
		foreach (int num in array)
		{
			ItemType itemType = ((num == keyValuePair.Value.InnerPowerMaterialId) ? ItemType.ItemType_Item : ItemType.ItemType_Material);
			SpecificMaterialUtility.HaveCorrespondingExclusiveMaterial(m_charId, num, out var _, out var p2);
			if (p2 != null)
			{
				int[] array2 = p2;
				foreach (int num2 in array2)
				{
					int count = GameStaticVar.gamePlayer._0024Sud(num2, ItemType.ItemType_Material);
					m_exchangeInfos.Add(new UTuple<ItemInfo, ItemInfo>(new ItemInfo
					{
						ItemId = num2,
						Count = count,
						ItemType = ItemType.ItemType_Material
					}, new ItemInfo
					{
						ItemId = num,
						Count = count,
						ItemType = itemType
					}));
				}
			}
		}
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
		m_specificResourceExchangeUICtrl = m_uiCtrlArray[0] as SpecificResourceExchangeUIController;
		if (m_specificResourceExchangeUICtrl != null)
		{
			m_specificResourceExchangeUICtrl.AcionOnCloseClick = OnClose;
			m_specificResourceExchangeUICtrl.ActionOnExchange = OnExchange;
		}
	}

	protected override void UpdateView()
	{
		List<int> p = null;
		if (CurrentIntent is UIIntentCustom)
		{
			p = ((UIIntentCustom)CurrentIntent).GetClassParam<List<int>>("ExchangeHistory");
		}
		m_specificResourceExchangeUICtrl.ShowUI(m_exchangeInfos, m_charId, p);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnClose()
	{
		m_specificResourceExchangeUICtrl.CloseUI(Pause);
	}

	private void OnExchange(int p1)
	{
		if (!GameStaticVar.gamePlayer._0024qND(m_charId, p1, p3: true, out var _, out var _, out var p4))
		{
			TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			return;
		}
		new SpecificMaterialNetTask(m_charId, p1).Send((SpecificMaterialNetTask specificMaterialNetTask) =>
		{
			if (specificMaterialNetTask.Result == 0)
			{
				if (specificMaterialNetTask.TargetItems != null)
				{
					ShowRewardUITask.StartUITask(specificMaterialNetTask.TargetItems, p2: false, () =>
					{
						if (CurrentIntent is UIIntentCustom)
						{
							List<int> list = ((UIIntentCustom)CurrentIntent).GetClassParam<List<int>>("ExchangeHistory");
							if (list == null)
							{
								list = new List<int>();
							}
							list.Add(p1);
							((UIIntentCustom)CurrentIntent).SetParam("ExchangeHistory", list);
						}
						StartUpdatePipeLine(CurrentIntent);
					});
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ExchangeMaterialFailed);
				}
			}
		});
	}
}
