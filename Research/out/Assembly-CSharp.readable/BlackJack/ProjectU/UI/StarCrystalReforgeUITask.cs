using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalReforgeUITask(string p1) : UITask("StarCrystalReforgeUITask")
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StarCrystalReforgeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponRemakeUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalReforgeUI",
			m_attachPath = "./",
			m_ctrlName = "StarCrystalReforgeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalReforgeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalReforgeUI",
			m_attachPath = "./Detail/CondensationAgainGroup",
			m_ctrlName = "OriginalCrystal",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalResultItemInfoUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalReforgeUI",
			m_attachPath = "./Detail/SaveGroup",
			m_ctrlName = "NewCrystal",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalResultItemInfoUIController")
		}
	};

	private StarCrystalReforgeUIController m_mainCtrl;

	private StarCrystalResultItemInfoUIController m_originalCtrl;

	private StarCrystalResultItemInfoUIController m_newCtrl;

	private ConfigDataStarCrystalReforgeInfo m_config;

	private List<int> m_candidates;

	private string m_slotIcon;

	private int m_charId;

	private int m_slotId;

	private int m_originalId;

	private int m_selectedId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static StarCrystalReforgeUITask StartUITask(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("StarCrystalReforgeUITask");
		uIIntentCustom.SetParam("CharId", p1);
		uIIntentCustom.SetParam("SlotId", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as StarCrystalReforgeUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnNewIntent(p1, p2);
	}

	private void InitIntent(UIIntentCustom p1)
	{
		m_charId = p1.GetStructParam<int>("CharId");
		m_slotId = p1.GetStructParam<int>("SlotId");
		m_selectedId = 0;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_config = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		m_originalId = m_playerContext.GamePlayer._0024snD(m_charId)?._0024CPC(m_slotId) ?? 0;
		m_slotIcon = ArtifactUtils.GetUnitLevelConf(m_charId, m_slotId)?.OutIcon;
		m_candidates = m_playerContext.GamePlayer._0024YoD(m_charId, m_slotId);
		if (!m_candidates.Contains(m_selectedId))
		{
			m_selectedId = 0;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		CollectSprite(m_assets, m_slotIcon);
		ConfigDataItemInfo configDataItemInfo = ((m_config != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(m_config.ConsumeItemID) : null);
		if (configDataItemInfo != null)
		{
			CollectSprite(m_assets, UIUtility.GetItemIcon(configDataItemInfo.ID, configDataItemInfo.ItemType));
		}
		CollectCrystal(m_originalId);
		foreach (int candidate in m_candidates)
		{
			CollectCrystal(candidate);
		}
		return m_assets;
	}

	private void CollectCrystal(int p1)
	{
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p1);
		if (configDataStarCrystalInfo != null)
		{
			CollectSprite(m_assets, configDataStarCrystalInfo.Icon);
			CollectSprite(m_assets, configDataStarCrystalInfo.RarityBg);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = (StarCrystalReforgeUIController)m_uiCtrlArray[0];
		m_originalCtrl = (StarCrystalResultItemInfoUIController)m_uiCtrlArray[1];
		m_newCtrl = (StarCrystalResultItemInfoUIController)m_uiCtrlArray[2];
		m_mainCtrl.EventOnSelect -= OnSelect;
		m_mainCtrl.EventOnSelect += OnSelect;
		m_mainCtrl.EventOnConfirm -= OnConfirm;
		m_mainCtrl.EventOnConfirm += OnConfirm;
		m_mainCtrl.EventOnClose -= OnClose;
		m_mainCtrl.EventOnClose += OnClose;
		m_mainCtrl.EventOnCostClick -= OnCostClick;
		m_mainCtrl.EventOnCostClick += OnCostClick;
	}

	protected override void UpdateView()
	{
		m_originalCtrl.ShowInfo(m_originalId);
		m_newCtrl.ShowInfo(m_selectedId);
		m_mainCtrl.ShowSlot(m_slotIcon);
		m_mainCtrl.ShowCandidates(m_candidates, m_selectedId);
		RefreshCost();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
	}

	private void RefreshCost()
	{
		ConfigDataItemInfo configDataItemInfo = ((m_config != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(m_config.ConsumeItemID) : null);
		int p = ((configDataItemInfo != null) ? m_playerContext.GamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType) : 0);
		bool p2 = m_selectedId != 0 && m_playerContext.GamePlayer._0024zoD(m_charId, m_slotId, m_selectedId, out var _);
		m_mainCtrl.UpdateCost(p, (m_config != null) ? m_config.ConsumeItemNum : 0, p2, (configDataItemInfo != null) ? UIUtility.GetItemIcon(configDataItemInfo.ID, configDataItemInfo.ItemType) : null);
	}

	private void OnSelect(int p1)
	{
		if (m_selectedId != p1)
		{
			m_selectedId = p1;
			m_newCtrl.ShowInfo(p1);
			m_mainCtrl.UpdateSelection(p1);
			RefreshCost();
		}
	}

	private void OnConfirm()
	{
		Reforge(p1: false);
	}

	private void Reforge(bool p1)
	{
		if (State != TaskState.Running)
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ((m_config != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(m_config.ConsumeItemID) : null);
		if (configDataItemInfo != null && m_playerContext.GamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType) < m_config.ConsumeItemNum)
		{
			TipWindowUITask.ShowTipWindow(3002, TipWindowUITask.TipType.Normal);
			RefreshCost();
		}
		else
		{
			if (m_selectedId == 0)
			{
				return;
			}
			IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(m_charId);
			if (staticActor == null || staticActor._0024CPC(m_slotId) != m_originalId)
			{
				m_selectedId = 0;
				StartUpdatePipeLine();
				return;
			}
			if (!m_playerContext.GamePlayer._0024zoD(m_charId, m_slotId, m_selectedId, out var p2))
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
				RefreshCost();
				return;
			}
			if (!p1)
			{
				MessageBox.Show(StringTableId.StringTableId_ReCrystalConfirmTip, () =>
				{
					Reforge(p1: true);
				}, () =>
				{
				});
				return;
			}
			RefreshCost();
			StarCrystalReforgeNetTask netTask = new StarCrystalReforgeNetTask(m_charId, m_slotId, m_selectedId);
			netTask.EventOnStop += (Task task) =>
			{
				if (State == TaskState.Running && !(m_mainCtrl == null))
				{
					if (!netTask.IsNetworkError && netTask.Result == 0)
					{
						OnClose(() =>
						{
							TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CrystalReforgeSuccessTip);
						});
					}
					else
					{
						if (!netTask.IsNetworkError)
						{
							TipWindowUITask.ShowTipWindow(netTask.Result, TipWindowUITask.TipType.Normal);
						}
						RefreshCost();
					}
				}
			};
			netTask.Start();
		}
	}

	private void OnCostClick()
	{
		if (m_config != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_config.ConsumeItemID);
			if (configDataItemInfo != null)
			{
				ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, m_currIntent, m_config.ConsumeItemNum);
			}
		}
	}

	private void OnClose()
	{
		OnClose(null);
	}

	private void OnClose(Action p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (p1 != null)
			{
				p1();
			}
		});
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnSelect -= OnSelect;
			m_mainCtrl.EventOnConfirm -= OnConfirm;
			m_mainCtrl.EventOnClose -= OnClose;
			m_mainCtrl.EventOnCostClick -= OnCostClick;
		}
		m_mainCtrl = null;
		m_originalCtrl = (m_newCtrl = null);
		base.ClearAllContextAndRes();
	}
}
