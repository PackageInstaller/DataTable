using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public sealed class SpecificResourceExchangeUITask(string _1) : UITask(typeof(SpecificResourceExchangeUITask).Name)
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

	public static SpecificResourceExchangeUITask StartUITask(int _1, UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SpecificResourceExchangeUITask).Name);
		uIIntentReturnable.SetParam("charId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, null, _1) as SpecificResourceExchangeUITask;
	}

	private void ExtractParams(UIIntent _1)
	{
		if (_1 is UIIntentCustom)
		{
			m_charId = ((UIIntentCustom)_1).GetStructParam<int>("charId");
		}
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
			SpecificMaterialUtility.HaveCorrespondingExclusiveMaterial(m_charId, num, out var _, out var _2);
			if (_2 != null)
			{
				int[] array2 = _2;
				foreach (int num2 in array2)
				{
					int count = GameStaticVar.gamePlayer._0024Qtd(num2, ItemType.ItemType_Material);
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
		List<int> list = null;
		if (CurrentIntent is UIIntentCustom)
		{
			list = ((UIIntentCustom)CurrentIntent).GetClassParam<List<int>>("ExchangeHistory");
		}
		m_specificResourceExchangeUICtrl.ShowUI(m_exchangeInfos, m_charId, list);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnClose()
	{
		m_specificResourceExchangeUICtrl.CloseUI(Pause);
	}

	private void OnExchange(int _1)
	{
		if (!GameStaticVar.gamePlayer._0024oMD(m_charId, _1, _1: true, out var _, out var _, out var _4))
		{
			TipWindowUITask.ShowTipWindow(_4, TipWindowUITask.TipType.Normal);
			return;
		}
		new SpecificMaterialNetTask(m_charId, _1).Send((SpecificMaterialNetTask specificMaterialNetTask) =>
		{
			if (specificMaterialNetTask.Result == 0)
			{
				if (specificMaterialNetTask.TargetItems != null)
				{
					ShowRewardUITask.StartUITask(specificMaterialNetTask.TargetItems, _1: false, () =>
					{
						if (CurrentIntent is UIIntentCustom)
						{
							List<int> list = ((UIIntentCustom)CurrentIntent).GetClassParam<List<int>>("ExchangeHistory");
							if (list == null)
							{
								list = new List<int>();
							}
							list.Add(_1);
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
