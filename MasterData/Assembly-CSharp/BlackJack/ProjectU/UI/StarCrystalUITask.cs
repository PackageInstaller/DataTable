using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalUITask(string _1) : UITask(typeof(StarCrystalUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StarCrystalUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponcoagulationUIPrefabNew.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StarCrystalResUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/CondensationResultUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalUI",
			m_attachPath = "/",
			m_ctrlName = "StarCrystalUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalUI",
			m_attachPath = "./Margin/MainItemListPanel/PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "StarCrystalResUI",
			m_attachPath = "/",
			m_ctrlName = "StarCrystalResultUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StarCrystalResultUIController")
		}
	};

	private StarCrystalUIController m_mainCtrl;

	private StarCrystalResultUIController m_resCtrl;

	private PlayerCurrencyUIController m_playerResourceCtrl;

	private int m_charId;

	private int m_unitInfoId;

	public int m_curConsumeItemId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static StarCrystalUITask StartUITask(UIIntent _1, int _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(StarCrystalUITask).Name);
		uIIntentReturnable.SetParam("CharId", _1);
		uIIntentReturnable.SetParam("UnitInfoId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is StarCrystalUITask result))
		{
			Debug.LogError("start StarCrystalUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		RegisterEvent();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		RegisterEvent();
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		List<BagItem>  = new List<BagItem>();
		StarCrystalUtils.GetStarCrystalItems(ref , StarCrystalSlotType.StarCrystalSlotType_None);
		foreach (BagItem item in )
		{
			m_assets.Add(UIUtility.GetItemIcon(item.m_itemId, item.m_type));
		}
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
			m_mainCtrl = m_uiCtrlArray[0] as StarCrystalUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnBackCb);
				m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainCb);
				m_mainCtrl.SetButtonClickListener("m_soulIntensifyButton", OnIntensifyCb);
				m_mainCtrl.BelongTask = this;
				m_mainCtrl.EventTreasureBoxItemClick = OnTreasureBoxItemClick;
				m_mainCtrl.EventItemApproachClick = OnItemApproachClick;
			}
			m_playerResourceCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
			if (m_playerResourceCtrl != null)
			{
				m_playerResourceCtrl.InitCurrencyInfo(new ShowCurrencyType[1]);
				m_playerResourceCtrl.m_belongTask = this;
			}
			m_resCtrl = m_uiCtrlArray[2] as StarCrystalResultUIController;
			if (m_resCtrl != null)
			{
				m_resCtrl.SetButtonClickListener("m_closeButton", OnCloseResCb);
				m_resCtrl.SetButtonClickListener("m_saveButton", OnSaveResCb);
				m_resCtrl.SetButtonClickListener("m_condensationAgainButton", OnIntensifyResCb);
				m_resCtrl.SetButtonClickListener("m_cancelButton", OnCloseResCb);
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		_ = m_mainCtrl != null;
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024tNb<string>(EventID.UITask_OnPause, OnUITaskStopOrPause);
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	private void OnUITaskStopOrPause(string _1)
	{
		if (_1 == typeof(ItemGetApproachUITask).Name && State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnBackCb(UIControllerBase _1)
	{
		MainCtrlOnEventOnClose();
		ReturnPrevUITask();
	}

	private void OnTreasureBoxItemClick(int _1)
	{
		StarCrystalBoxItemTipUITask.StartUITask(_1, m_currIntent);
	}

	private void OnItemApproachClick(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent);
	}

	private void OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_StarCrystalUp);
	}

	public void OnIntensifyCb(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curbagItem == null)
		{
			return;
		}
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(m_unitInfoId);
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return;
		}
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(m_charId);
		if (staticActor == null)
		{
			return;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = GameStaticVar.gamePlayer._0024wnD(m_charId, configDataDivineWeaponEnhanceUnitInfo.SlotType, m_mainCtrl.m_curbagItem.m_itemId);
		if (configDataStarCrystalCondense == null)
		{
			return;
		}
		m_curConsumeItemId = m_mainCtrl.m_curbagItem.m_itemId;
		if (!m_mainCtrl.chooseBatch)
		{
			if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.StarCrystalShine))
			{
				if ((float)staticActor._0024Xmd((int)configDataDivineWeaponEnhanceUnitInfo.SlotType) + (float)configDataStarCrystalCondense.SparkleAdd >= 100f)
				{
					MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_StarCrystalWarningShining), () =>
					{
						Intensify(_1: false);
					}, () =>
					{
					}, (bool flag) =>
					{
						MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.StarCrystalShine, !flag);
					}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
				}
				else
				{
					Intensify(_1: false);
				}
			}
			else
			{
				Intensify(_1: false);
			}
			return;
		}
		if (staticActor._0024Xmd((int)configDataDivineWeaponEnhanceUnitInfo.SlotType) + m_mainCtrl.GetBatchTotalSparkleAdd() < 100)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_StarCrystalSparkleMaterialNotEnough));
			return;
		}
		int batchTotalGoldCost = m_mainCtrl.GetBatchTotalGoldCost();
		if (PlayerContext.GamePlayer._0024ajD(CurrencyType.CurrencyType_Gold) < batchTotalGoldCost)
		{
			TipWindowUITask.ShowTipWindow(2007, TipWindowUITask.TipType.Normal);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.StarCrystalBatchShine))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_StarCrystalWarningBatchShine), SendIntensifyBatchedReq, () =>
			{
			}, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.StarCrystalBatchShine, !flag);
			}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
		}
		else
		{
			SendIntensifyBatchedReq();
		}
	}

	public bool CheckCost()
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(m_unitInfoId);
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return false;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = GameStaticVar.gamePlayer._0024wnD(m_charId, configDataDivineWeaponEnhanceUnitInfo.SlotType, m_curConsumeItemId);
		if (configDataStarCrystalCondense != null && configDataStarCrystalCondense.NeedItems.Count > 0)
		{
			List<ItemInfo> list = new List<ItemInfo>();
			foreach (ItemInfo needItem in configDataStarCrystalCondense.NeedItems)
			{
				ItemInfo itemInfo = new ItemInfo(needItem);
				list.Add(itemInfo);
				if (itemInfo.ItemType == ItemType.ItemType_Material)
				{
					itemInfo.ItemId = m_curConsumeItemId;
					break;
				}
			}
			foreach (ItemInfo item in list)
			{
				if (!PlayerContext.GamePlayer._0024thD(item))
				{
					if (item.ItemType == ItemType.ItemType_Currency)
					{
						TipWindowUITask.ShowTipWindow(2007, TipWindowUITask.TipType.Normal);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(3002, TipWindowUITask.TipType.Normal);
					}
					return false;
				}
			}
		}
		return true;
	}

	public void IntensifyContinue()
	{
		ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(m_unitInfoId);
		if (configDataDivineWeaponEnhanceUnitInfo == null)
		{
			return;
		}
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(m_charId);
		if (staticActor == null || !CheckCost())
		{
			return;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = GameStaticVar.gamePlayer._0024wnD(m_charId, configDataDivineWeaponEnhanceUnitInfo.SlotType, m_curConsumeItemId);
		if (configDataStarCrystalCondense == null)
		{
			return;
		}
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.StarCrystalShine))
		{
			if ((float)staticActor._0024Xmd((int)configDataDivineWeaponEnhanceUnitInfo.SlotType) + (float)configDataStarCrystalCondense.SparkleAdd >= 100f)
			{
				MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_StarCrystalWarningShining), () =>
				{
					IntensifyContinueReq();
				}, () =>
				{
				}, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.StarCrystalShine, !flag);
				}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				IntensifyContinueReq();
			}
		}
		else
		{
			IntensifyContinueReq();
		}
	}

	public void IntensifyContinueReq()
	{
		StarCrystalUpAbandonNetTask starCrystalUpAbandonNetTask = new StarCrystalUpAbandonNetTask(m_charId, m_unitInfoId);
		starCrystalUpAbandonNetTask.EventOnStop += (Task task) =>
		{
			if (task is StarCrystalUpAbandonNetTask starCrystalUpAbandonNetTask2)
			{
				if (starCrystalUpAbandonNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(starCrystalUpAbandonNetTask2.Result, TipWindowUITask.TipType.Normal);
					IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(m_charId);
					if (staticActor != null)
					{
						int num = staticActor._0024Wmd(m_unitInfoId);
						ShowRes(num, true, true);
					}
				}
				else
				{
					Intensify(_1: true);
				}
			}
		};
		starCrystalUpAbandonNetTask.Start();
	}

	public void Intensify(bool _1)
	{
		int _2 = 0;
		if (!PlayerContext.GamePlayer._0024UnD(m_charId, m_unitInfoId, m_curConsumeItemId, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		StarCrystalUpReqNetTask starCrystalUpReqNetTask = new StarCrystalUpReqNetTask(m_charId, m_unitInfoId, m_curConsumeItemId);
		starCrystalUpReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is StarCrystalUpReqNetTask starCrystalUpReqNetTask2)
			{
				if (starCrystalUpReqNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(starCrystalUpReqNetTask2.Result, TipWindowUITask.TipType.Normal);
					if (_1)
					{
						IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(m_charId);
						if (staticActor != null)
						{
							int num = staticActor._0024Wmd(m_unitInfoId);
							ShowRes(num, _1);
						}
					}
				}
				else
				{
					m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
					if (PlayerContext.GamePlayer._0024qmD(m_charId) != null)
					{
						ShowRes(starCrystalUpReqNetTask2.m_randomCrystalID, !_1);
					}
				}
			}
		};
		starCrystalUpReqNetTask.Start();
	}

	private void SendIntensifyBatchedReq()
	{
		BagItem bagItem = ((m_mainCtrl.m_curbagItem != null) ? PlayerContext.GamePlayer._0024jhD<BagItem>(ItemType.ItemType_Material, m_mainCtrl.m_curbagItem.m_itemId) : null);
		if (m_mainCtrl.m_curbagItem == null || bagItem == null || bagItem.m_count <= 0)
		{
			TipWindowUITask.ShowTipWindow(3002, TipWindowUITask.TipType.Normal);
			m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
			return;
		}
		List<BagItem> list = new List<BagItem>(2);
		m_mainCtrl.GetLowLevelMaterialUseNum(list);
		int  = 0;
		if (!PlayerContext.GamePlayer._0024vnD(m_charId, m_unitInfoId, m_curConsumeItemId, list, out ))
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
			return;
		}
		StarCrystalBatchUpReqNetTask starCrystalBatchUpReqNetTask = new StarCrystalBatchUpReqNetTask(m_charId, m_unitInfoId, m_curConsumeItemId, list);
		starCrystalBatchUpReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is StarCrystalBatchUpReqNetTask { IsNetworkError: false } starCrystalBatchUpReqNetTask2)
			{
				if (starCrystalBatchUpReqNetTask2.Result == 0)
				{
					m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
					ShowRes(starCrystalBatchUpReqNetTask2.rawStarCrystalId, true, false);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(starCrystalBatchUpReqNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
			}
			else
			{
				Debug.LogError("StarCrystalBatchUpReqNetTask is null or error !");
			}
		};
		starCrystalBatchUpReqNetTask.Start();
	}

	public void OnCloseResCb(UIControllerBase _1)
	{
		if (!m_resCtrl.focusstart && m_resCtrl.m_bInteract)
		{
			MessageBox.Show(StringTableId.StringTableId_StarCrystalAbandon, OnAbandon, () =>
			{
			});
		}
	}

	public void OnAbandon()
	{
		StarCrystalUpAbandonNetTask starCrystalUpAbandonNetTask = new StarCrystalUpAbandonNetTask(m_charId, m_unitInfoId);
		starCrystalUpAbandonNetTask.EventOnStop += (Task task) =>
		{
			if (task is StarCrystalUpAbandonNetTask starCrystalUpAbandonNetTask2)
			{
				if (starCrystalUpAbandonNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(starCrystalUpAbandonNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
				CloseRes();
			}
		};
		starCrystalUpAbandonNetTask.Start();
	}

	public void CloseRes()
	{
		PlayUIProcess(m_resCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			ShowRes(0, false, true);
		});
	}

	public void OnSaveResCb(UIControllerBase _1)
	{
		if (!m_resCtrl.focusstart && m_resCtrl.m_bInteract)
		{
			if (m_resCtrl.m_OldItem.m_CrystalCfg != null && m_resCtrl.m_NewItem.m_CrystalCfg != null && m_resCtrl.m_NewItem.m_CrystalCfg.Level < m_resCtrl.m_OldItem.m_CrystalCfg.Level)
			{
				MessageBox.Show(StringTableId.StringTableId_StarCrystalWarningLv, SaveReq, () =>
				{
				});
			}
			else
			{
				SaveReq();
			}
		}
	}

	public void SaveReq()
	{
		StarCrystalUpConfirmNetTask starCrystalUpConfirmNetTask = new StarCrystalUpConfirmNetTask(m_charId, m_unitInfoId);
		starCrystalUpConfirmNetTask.EventOnStop += (Task task) =>
		{
			if (task is StarCrystalUpConfirmNetTask starCrystalUpConfirmNetTask2)
			{
				if (starCrystalUpConfirmNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(starCrystalUpConfirmNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
					CloseRes();
				}
			}
		};
		starCrystalUpConfirmNetTask.Start();
	}

	public void OnIntensifyResCb(UIControllerBase _1)
	{
		Debug.Log("StarCrystalUITask OnIntensifyResCb");
		if (m_mainCtrl.chooseBatch)
		{
			Debug.LogError("StarCrystalUITask chooseBatch Return");
		}
		else if (m_resCtrl.focusstart)
		{
			Debug.LogError("StarCrystalUITask focusstart Return");
		}
		else if (!m_resCtrl.m_bInteract)
		{
			Debug.LogError("StarCrystalUITask !m_bInteract Return");
		}
		else if (ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(m_unitInfoId) == null)
		{
			Debug.LogError("StarCrystalUITask unitcnf==null Return " + m_unitInfoId);
		}
		else if (!CheckCost())
		{
			Debug.LogError("StarCrystalUITask CheckCost Return");
		}
		else
		{
			MessageBox.Show(StringTableId.StringTableId_StarCrystalContinue, IntensifyContinue, () =>
			{
			});
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
			m_mainCtrl.CleanCache();
		}
		m_mainCtrl.UpdateView(m_charId, m_unitInfoId);
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(m_charId);
		if (staticActor != null)
		{
			int num = staticActor._0024Wmd(m_unitInfoId);
			ShowRes(num, true, true);
		}
	}

	public void ShowRes(int _1, bool _1, bool _1 = true)
	{
		if (_1 > 0)
		{
			if (PlayerContext.GamePlayer._0024qmD(m_charId) == null)
			{
				return;
			}
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
			}
			m_resCtrl.Show(m_charId, m_unitInfoId, ref m_curConsumeItemId, _1, _1);
			m_resCtrl.InitialShow();
			AudioPlayUtility.PlayUISound("UI_CondensationResult_IconImageDi_Normal");
			if (_1)
			{
				PlayUIProcess(m_resCtrl.CreateUIProcess(), _1: true, delegate
				{
					m_resCtrl.StartCoroutine(m_resCtrl.StartShowProcess());
				});
			}
			else
			{
				m_resCtrl.StartCoroutine(m_resCtrl.StartShowProcess());
			}
		}
		else if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void MainCtrlOnEventOnClose()
	{
		Pause();
		m_mainCtrl.CleanCache();
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("CharId");
			m_unitInfoId = _1.GetStructParam<int>("UnitInfoId");
		}
	}
}
