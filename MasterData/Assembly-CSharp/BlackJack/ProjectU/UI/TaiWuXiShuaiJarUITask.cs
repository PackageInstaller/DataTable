using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiJarUITask(string p1) : UITask(p1)
{
	private const int SlotCount = 3;

	private const int RareSellConfirmGrade1 = 7;

	private const int RareSellConfirmGrade2 = 8;

	private const string ParamEntryId = "EntryId";

	private int m_entryId;

	private int m_activeSlot;

	private long m_detailCricketUid;

	private TaiWuXiShuaiJarPanelState m_panelState;

	private TaiWuXiShuaiEntryInfo m_entryInfo;

	private TaiWuXiShuaiJarUIController m_mainCtrl;

	private readonly List<long> m_commonCricketUids = new List<long>(3);

	private readonly HashSet<long> m_sellCricketUids = new HashSet<long>();

	private readonly List<long> m_sellUidCache = new List<long>();

	private readonly List<long> m_sellRemoveCache = new List<long>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_allCrickets = new List<TaiWuXiShuaiCricketInfo>();

	private readonly List<TaiWuXiShuaiCricketInfo> m_commonCricketCache = new List<TaiWuXiShuaiCricketInfo>(3);

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiJarLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72XiShuaiSaleUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiJarLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiJarUIController"),
			m_ctrlName = "TaiWuXiShuaiJarUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiJarUITask StartUITask(int p1, UIIntent p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(TaiWuXiShuaiJarUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as TaiWuXiShuaiJarUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_panelState = TaiWuXiShuaiJarPanelState.Normal;
			m_activeSlot = 0;
			m_detailCricketUid = 0L;
			m_sellCricketUids.Clear();
			RefreshRuntimeData();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiJarUIController;
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
			m_mainCtrl.SetButtonClickListener("m_sellButton", OnEnterSellClick);
			m_mainCtrl.SetButtonClickListener("m_cancelButton", OnCancelSellClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnConfirmSellClick);
			m_mainCtrl.SetButtonClickListener("m_saveButton", OnSaveCommonClick);
			m_mainCtrl.SetButtonClickListener("m_battleSaveExitButton", OnBattleSaveExitClick);
			m_mainCtrl.SetButtonClickListener("m_currencyButton", OnCurrencyClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			if (m_mainCtrl.DetailCtrl != null)
			{
				m_mainCtrl.DetailCtrl.SetButtonClickListener("m_sellButton", OnDetailSellClick);
				m_mainCtrl.DetailCtrl.SetButtonClickListener("m_identifyButton", OnDetailIdentifyClick);
				m_mainCtrl.DetailCtrl.ActionOnClose = OnDetailClose;
			}
			m_mainCtrl.ActionOnSlotClick = OnSlotClick;
			m_mainCtrl.ActionOnCricketClick = OnCricketClick;
		}
	}

	protected override void UpdateView()
	{
		RefreshController();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnSlotClick = null;
			m_mainCtrl.ActionOnCricketClick = null;
			m_mainCtrl.SetButtonClickListener("m_battleSaveExitButton", null);
			m_mainCtrl.SetButtonClickListener("m_currencyButton", null);
			if (m_mainCtrl.DetailCtrl != null)
			{
				m_mainCtrl.DetailCtrl.SetButtonClickListener("m_sellButton", null);
				m_mainCtrl.DetailCtrl.SetButtonClickListener("m_identifyButton", null);
				m_mainCtrl.DetailCtrl.ActionOnClose = null;
			}
			m_mainCtrl.HideDetail();
		}
		m_detailCricketUid = 0L;
		base.ClearAllContextAndRes();
	}

	private void OnBackClick(UIControllerBase p1)
	{
		if (m_panelState == TaiWuXiShuaiJarPanelState.NormalSell)
		{
			ExitSellMode();
			return;
		}
		if (m_panelState == TaiWuXiShuaiJarPanelState.BattleSave)
		{
			TryExitBattleSaveMode();
			return;
		}
		ReturnPrevUITask();
		Pause();
	}

	private void OnEnterSellClick(UIControllerBase p1)
	{
		m_sellCricketUids.Clear();
		SetPanelState(TaiWuXiShuaiJarPanelState.NormalSell);
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TaiWuXiShuai);
	}

	private void OnCurrencyClick(UIControllerBase p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(m_entryId);
		if (configDataTaiWuXiShuaiEntryInfo != null && configDataTaiWuXiShuaiEntryInfo.CurrencyItemId > 0 && !(m_mainCtrl == null) && !(m_mainCtrl.m_currencyButton == null))
		{
			ItemGetApproachUITask.StartUITask(ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTaiWuXiShuaiEntryInfo.CurrencyItemId)?.ItemType ?? ItemType.ItemType_Item, configDataTaiWuXiShuaiEntryInfo.CurrencyItemId, CurrentIntent);
		}
	}

	private void OnCancelSellClick(UIControllerBase p1)
	{
		ExitSellMode();
	}

	private void OnBattleSaveExitClick(UIControllerBase p1)
	{
		if (m_panelState == TaiWuXiShuaiJarPanelState.BattleSave)
		{
			TryExitBattleSaveMode();
		}
	}

	private void OnConfirmSellClick(UIControllerBase p1)
	{
		List<long> sellUids = GetValidSellUids();
		if (sellUids.Count <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiSelectSellCricketEmptyTip);
			return;
		}
		MessageBox.Show(HasRareSellCricket(sellUids) ? string.Format(StringTableId.StringTableId_TaiWuXiShuaiSellRareCricketConfirm.GetString(), CalcSellPrice(sellUids)) : string.Format(StringTableId.StringTableId_TaiWuXiShuaiBatchSellConfirm.GetString(), sellUids.Count, CalcSellPrice(sellUids)), () =>
		{
			SendSellCrickets(sellUids);
		}, null);
	}

	private void TryExitBattleSaveMode()
	{
		if (NeedConfirmExitBattleSaveMode())
		{
			MessageBox.Show(StringTableId.StringTableId_TaiWuXiShuaiBattleSaveExitConfirmTip, ExitBattleSaveMode, null);
		}
		else
		{
			ExitBattleSaveMode();
		}
	}

	private bool NeedConfirmExitBattleSaveMode()
	{
		List<long> commonCricketUidsForSave = GetCommonCricketUidsForSave();
		IReadOnlyList<long> p = GameStaticVar.gamePlayer._0024jge(m_entryId);
		if (IsSameCommonCricketUids(commonCricketUidsForSave, p))
		{
			return false;
		}
		int p2;
		return GameStaticVar.gamePlayer._0024fge(m_entryId, commonCricketUidsForSave, out p2);
	}

	private void ExitBattleSaveMode()
	{
		RefreshCommonCricketUids();
		SetPanelState(TaiWuXiShuaiJarPanelState.Normal);
	}

	private void OnSlotClick(int p1)
	{
		if (p1 < 0 || p1 >= 3)
		{
			return;
		}
		if (m_panelState == TaiWuXiShuaiJarPanelState.BattleSave && m_activeSlot == p1)
		{
			ClearCommonSlotCricket(p1);
			RefreshController();
			return;
		}
		m_detailCricketUid = 0L;
		m_mainCtrl?.HideDetail();
		m_activeSlot = p1;
		if (m_panelState != TaiWuXiShuaiJarPanelState.BattleSave)
		{
			SetPanelState(TaiWuXiShuaiJarPanelState.BattleSave);
		}
		else
		{
			RefreshController();
		}
	}

	private void OnSaveCommonClick(UIControllerBase p1)
	{
		List<long> commonCricketUidsForSave = GetCommonCricketUidsForSave();
		if (IsSameCommonCricketUids(commonCricketUidsForSave, GameStaticVar.gamePlayer._0024jge(m_entryId)))
		{
			SetPanelState(TaiWuXiShuaiJarPanelState.Normal);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024fge(m_entryId, commonCricketUidsForSave, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		new TaiWuXiShuaiCommonCricketSetNetTask(m_entryId, commonCricketUidsForSave).Send((TaiWuXiShuaiCommonCricketSetNetTask taiWuXiShuaiCommonCricketSetNetTask) =>
		{
			if (taiWuXiShuaiCommonCricketSetNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(taiWuXiShuaiCommonCricketSetNetTask.Result, TipWindowUITask.TipType.Normal);
				RefreshController();
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSuccess);
				RefreshRuntimeData();
				SetPanelState(TaiWuXiShuaiJarPanelState.Normal);
			}
		});
	}

	private void SendIdentifyCricket(long p1)
	{
		new TaiWuXiShuaiCricketIdentifyNetTask(m_entryId, p1).Send((TaiWuXiShuaiCricketIdentifyNetTask taiWuXiShuaiCricketIdentifyNetTask) =>
		{
			if (taiWuXiShuaiCricketIdentifyNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(taiWuXiShuaiCricketIdentifyNetTask.Result, TipWindowUITask.TipType.Normal);
				RefreshController();
			}
			else
			{
				bool p2 = taiWuXiShuaiCricketIdentifyNetTask.IdentifyResult != null && taiWuXiShuaiCricketIdentifyNetTask.IdentifyResult.Success;
				PlayIdentifyDialogThenShowResult(p1, p2, taiWuXiShuaiCricketIdentifyNetTask.IdentifyResult);
			}
		});
	}

	private void PlayIdentifyDialogThenShowResult(long p1, bool p2, TaiWuXiShuaiIdentifyResult p3)
	{
		int identifyDialogId = GetIdentifyDialogId(p2);
		if (identifyDialogId <= 0)
		{
			RefreshAfterIdentifyDialog(p1, p2, p3);
			ShowIdentifyResult(p2, p3);
			return;
		}
		UIProcess p4 = ProjectUUIProcessFactory.CreateDialogProcess(this, identifyDialogId);
		PlayUIProcess(p4, p2: false, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				RefreshAfterIdentifyDialog(p1, p2, p3);
				ShowIdentifyResult(p2, p3);
			}
		});
	}

	private void RefreshAfterIdentifyDialog(long p1, bool p2, TaiWuXiShuaiIdentifyResult p3)
	{
		if (m_detailCricketUid == p1)
		{
			m_detailCricketUid = ((p2 && p3 != null && p3.NewCricketInfo != null) ? p3.NewCricketInfo.CricketUid : p1);
		}
		RefreshRuntimeData();
		RefreshController();
		RefreshCurrentDetail();
	}

	private void ShowIdentifyResult(bool p1, TaiWuXiShuaiIdentifyResult p2)
	{
		if (!p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiIdentifyFailTip);
		}
		else if (p2 != null && p2.NewCricketInfo != null)
		{
			TaiWuXiShuaiIdentifyEffectUITask.StartUITask(p2.NewCricketInfo);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiIdentifySuccessTip);
		}
	}

	private int GetIdentifyDialogId(bool p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(m_entryId);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return 0;
		}
		return GetRandomDialogId(p1 ? configDataTaiWuXiShuaiEntryInfo.IndentifySuccDialogIds : configDataTaiWuXiShuaiEntryInfo.IndentifyFailDialogIds);
	}

	private static int GetRandomDialogId(IList<int> p1)
	{
		if (p1 == null || p1.Count <= 0)
		{
			return 0;
		}
		return p1.get_Item(UnityEngine.Random.Range(0, p1.Count));
	}

	private void OnCricketClick(long p1, GameObject p2)
	{
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = FindCricket(p1);
		if (taiWuXiShuaiCricketInfo == null)
		{
			return;
		}
		if (m_panelState == TaiWuXiShuaiJarPanelState.NormalSell)
		{
			ToggleSellCricket(p1);
		}
		else if (m_panelState == TaiWuXiShuaiJarPanelState.BattleSave)
		{
			bool flag = FindCommonSlotIndex(p1) >= 0;
			SetCommonSlotCricket(m_activeSlot, p1);
			RefreshController();
			if (flag)
			{
				TaiWuXiShuaiDescUITask.StartUITask(taiWuXiShuaiCricketInfo, p2);
			}
		}
		else
		{
			m_detailCricketUid = p1;
			m_mainCtrl?.ShowDetail(taiWuXiShuaiCricketInfo, p2);
			RefreshController();
		}
	}

	private void OnDetailClose()
	{
		if (m_detailCricketUid > 0)
		{
			m_detailCricketUid = 0L;
			if (m_panelState == TaiWuXiShuaiJarPanelState.Normal)
			{
				RefreshController();
			}
		}
	}

	private void OnDetailSellClick(UIControllerBase p1)
	{
		TaiWuXiShuaiCricketInfo detailCricket = GetDetailCricket();
		if (detailCricket == null)
		{
			m_detailCricketUid = 0L;
			RefreshCurrentDetail();
			return;
		}
		List<long> sellUids = new List<long> { detailCricket.CricketUid };
		int cricketSellPrice = TaiWuXiShuaiViewDataUtility.GetCricketSellPrice(detailCricket);
		bool flag = HasRareSellCricket(sellUids);
		string format = (flag ? StringTableId.StringTableId_TaiWuXiShuaiSellRareCricketConfirm.GetString() : StringTableId.StringTableId_TaiWuXiShuaiSingleSellConfirmTip.GetString());
		format = string.Format(format, cricketSellPrice);
		if (!flag && !MessageBox.NeedConfirm(ENMessageBoxConfirmMask.TaiWuXiShuaiDetailSingleSellConfirm))
		{
			SendSellCrickets(sellUids);
			return;
		}
		if (flag)
		{
			MessageBox.Show(format, () =>
			{
				SendSellCrickets(sellUids);
			}, null);
			return;
		}
		MessageBox.Show(format, () =>
		{
			SendSellCrickets(sellUids);
		}, null, (bool flag2) =>
		{
			MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.TaiWuXiShuaiDetailSingleSellConfirm, !flag2);
		});
	}

	private void OnDetailIdentifyClick(UIControllerBase p1)
	{
		TaiWuXiShuaiCricketInfo detailCricket = GetDetailCricket();
		if (detailCricket == null)
		{
			m_detailCricketUid = 0L;
			RefreshCurrentDetail();
			return;
		}
		if (detailCricket.Identified)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiIdentifiedTip);
			return;
		}
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = TaiWuXiShuaiViewDataUtility.FindIdentifyConfig(detailCricket);
		if (detailCricket.CricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal || configDataTaiWuXiShuaiIdentifyInfo == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiIdentifyMaxGradeTip);
			return;
		}
		if (!GameStaticVar.gamePlayer._0024Fge(m_entryId, detailCricket.CricketUid, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			RefreshController();
			return;
		}
		long cricketUid = detailCricket.CricketUid;
		string p3 = string.Format(StringTableId.StringTableId_TaiWuXiShuaiIdentifyConfirmTip.GetString(), configDataTaiWuXiShuaiIdentifyInfo.CostItemCount, GetCricketGradeName(configDataTaiWuXiShuaiIdentifyInfo.SourceGrade), TaiWuXiShuaiUIUtility.GetCricketName(detailCricket), FormatSuccessRate(configDataTaiWuXiShuaiIdentifyInfo.SuccessRate), GetCricketGradeName(configDataTaiWuXiShuaiIdentifyInfo.TargetGrade));
		if (!MessageBox.NeedConfirm(ENMessageBoxConfirmMask.TaiWuXiShuaiDetailIdentifyConfirm))
		{
			SendIdentifyCricket(cricketUid);
			return;
		}
		MessageBox.Show(p3, () =>
		{
			SendIdentifyCricket(cricketUid);
		}, null, (bool flag) =>
		{
			MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.TaiWuXiShuaiDetailIdentifyConfirm, !flag);
		});
	}

	private TaiWuXiShuaiCricketInfo GetDetailCricket()
	{
		return FindCricket(m_detailCricketUid);
	}

	private void RefreshRuntimeData()
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024Ige(m_entryId);
		m_allCrickets.Clear();
		if (m_entryInfo?.CricketInfos != null)
		{
			m_allCrickets.AddRange(from p1 in m_entryInfo.CricketInfos.Values
				orderby p1.Grade descending, p1.CricketUid
				select p1);
		}
		RefreshCommonCricketUids();
		RemoveInvalidSellUids();
	}

	private void RefreshCommonCricketUids()
	{
		m_commonCricketUids.Clear();
		IReadOnlyList<long> p = GameStaticVar.gamePlayer._0024jge(m_entryId);
		for (int i = 0; i < 3; i++)
		{
			long slotUid = GetSlotUid(p, i);
			m_commonCricketUids.Add((slotUid > 0 && FindCricket(slotUid) != null) ? slotUid : 0);
		}
	}

	private void RefreshController()
	{
		m_commonCricketCache.Clear();
		for (int i = 0; i < 3; i++)
		{
			m_commonCricketCache.Add(FindCricket(m_commonCricketUids.get_Item(i)));
		}
		m_mainCtrl?.Show(m_entryId, m_panelState, m_allCrickets, m_commonCricketCache, m_activeSlot, m_detailCricketUid, m_sellCricketUids, CalcSellPrice(m_sellCricketUids));
	}

	private void RefreshCurrentDetail()
	{
		if (m_detailCricketUid <= 0)
		{
			m_mainCtrl?.RefreshDetail(null);
			return;
		}
		TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = FindCricket(m_detailCricketUid);
		if (taiWuXiShuaiCricketInfo == null)
		{
			m_detailCricketUid = 0L;
		}
		m_mainCtrl?.RefreshDetail(taiWuXiShuaiCricketInfo);
	}

	private void SetPanelState(TaiWuXiShuaiJarPanelState p1)
	{
		m_panelState = p1;
		RefreshController();
	}

	private void ExitSellMode()
	{
		m_sellCricketUids.Clear();
		SetPanelState(TaiWuXiShuaiJarPanelState.Normal);
	}

	private void SetCommonSlotCricket(int p1, long p2)
	{
		if (p1 < 0 || p1 >= 3 || FindCricket(p2) == null)
		{
			return;
		}
		long value = m_commonCricketUids.get_Item(p1);
		int num = FindCommonSlotIndex(p2);
		if (num >= 0 && num != p1)
		{
			m_commonCricketUids.set_Item(num, value);
			m_commonCricketUids.set_Item(p1, p2);
			return;
		}
		for (int i = 0; i < m_commonCricketUids.Count; i++)
		{
			if (i != p1 && m_commonCricketUids.get_Item(i) == p2)
			{
				m_commonCricketUids.set_Item(i, 0L);
			}
		}
		m_commonCricketUids.set_Item(p1, p2);
	}

	private int FindCommonSlotIndex(long p1)
	{
		if (p1 <= 0)
		{
			return -1;
		}
		for (int i = 0; i < m_commonCricketUids.Count; i++)
		{
			if (m_commonCricketUids.get_Item(i) == p1)
			{
				return i;
			}
		}
		return -1;
	}

	private void ClearCommonSlotCricket(int p1)
	{
		if (p1 >= 0 && p1 < 3)
		{
			m_commonCricketUids.set_Item(p1, 0L);
		}
	}

	private void ToggleSellCricket(long p1)
	{
		if (m_sellCricketUids.Contains(p1))
		{
			m_sellCricketUids.Remove(p1);
		}
		else
		{
			m_sellCricketUids.Add(p1);
		}
		RefreshController();
	}

	private void RemoveInvalidSellUids()
	{
		m_sellRemoveCache.Clear();
		foreach (long sellCricketUid in m_sellCricketUids)
		{
			if (FindCricket(sellCricketUid) == null)
			{
				m_sellRemoveCache.Add(sellCricketUid);
			}
		}
		foreach (long item in m_sellRemoveCache)
		{
			m_sellCricketUids.Remove(item);
		}
		m_sellRemoveCache.Clear();
	}

	private List<long> GetValidSellUids()
	{
		m_sellUidCache.Clear();
		foreach (TaiWuXiShuaiCricketInfo allCricket in m_allCrickets)
		{
			if (m_sellCricketUids.Contains(allCricket.CricketUid))
			{
				m_sellUidCache.Add(allCricket.CricketUid);
			}
		}
		return new List<long>(m_sellUidCache);
	}

	private void SendSellCrickets(List<long> p1)
	{
		if (p1 == null || p1.Count <= 0)
		{
			return;
		}
		bool isDetailCricketSold = m_detailCricketUid > 0 && p1.Contains(m_detailCricketUid);
		if (!GameStaticVar.gamePlayer._0024ege(m_entryId, p1, out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			RefreshController();
			return;
		}
		new TaiWuXiShuaiCricketSellNetTask(m_entryId, p1).Send((TaiWuXiShuaiCricketSellNetTask taiWuXiShuaiCricketSellNetTask) =>
		{
			if (taiWuXiShuaiCricketSellNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(taiWuXiShuaiCricketSellNetTask.Result, TipWindowUITask.TipType.Normal);
				RefreshController();
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiCricketSellSuccessTip);
				if (taiWuXiShuaiCricketSellNetTask.Rewards != null)
				{
					ShowRewardUITask.StartUITask(taiWuXiShuaiCricketSellNetTask.Rewards);
				}
				m_sellCricketUids.Clear();
				RefreshRuntimeData();
				if (isDetailCricketSold)
				{
					m_detailCricketUid = 0L;
					RefreshCurrentDetail();
				}
				SetPanelState(TaiWuXiShuaiJarPanelState.Normal);
			}
		});
	}

	private List<long> GetCommonCricketUidsForSave()
	{
		List<long> list = new List<long>(3);
		for (int i = 0; i < 3; i++)
		{
			long slotUid = GetSlotUid(m_commonCricketUids, i);
			list.Add((slotUid > 0 && FindCricket(slotUid) != null) ? slotUid : 0);
		}
		return list;
	}

	private static bool IsSameCommonCricketUids(IReadOnlyList<long> p1, IReadOnlyList<long> p2)
	{
		for (int i = 0; i < 3; i++)
		{
			if (GetSlotUid(p1, i) != GetSlotUid(p2, i))
			{
				return false;
			}
		}
		return true;
	}

	private static long GetSlotUid(IReadOnlyList<long> p1, int p2)
	{
		if (p1 == null || p2 < 0 || p2 >= p1.Count)
		{
			return 0L;
		}
		return p1.get_Item(p2);
	}

	private int CalcSellPrice(IEnumerable<long> p1)
	{
		int num = 0;
		if (p1 == null)
		{
			return num;
		}
		foreach (long item in p1)
		{
			num += TaiWuXiShuaiViewDataUtility.GetCricketSellPrice(FindCricket(item));
		}
		return num;
	}

	private bool HasRareSellCricket(IEnumerable<long> p1)
	{
		foreach (long item in p1)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = FindCricket(item);
			if (taiWuXiShuaiCricketInfo != null && (taiWuXiShuaiCricketInfo.Grade == 7 || taiWuXiShuaiCricketInfo.Grade == 8))
			{
				return true;
			}
		}
		return false;
	}

	private TaiWuXiShuaiCricketInfo FindCricket(long p1)
	{
		if (p1 <= 0)
		{
			return null;
		}
		foreach (TaiWuXiShuaiCricketInfo allCricket in m_allCrickets)
		{
			if (allCricket.CricketUid == p1)
			{
				return allCricket;
			}
		}
		return null;
	}

	private static string GetCricketGradeName(int p1)
	{
		ConfigDataTaiWuXiShuaiIGradeInfo configDataTaiWuXiShuaiIGradeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiIGradeInfo(p1);
		if (configDataTaiWuXiShuaiIGradeInfo != null)
		{
			return configDataTaiWuXiShuaiIGradeInfo.GradeName;
		}
		return p1.ToString();
	}

	private static string FormatSuccessRate(int p1)
	{
		if (p1 <= 0)
		{
			return "0%";
		}
		int num = p1 / 100;
		int num2 = p1 % 100;
		if (num2 == 0)
		{
			return $"{num}%";
		}
		if (num2 % 10 == 0)
		{
			return $"{num}.{num2 / 10}%";
		}
		return $"{num}.{num2:00}%";
	}

	internal static bool IsHandbookItemOwned(int p1, TaiWuXiShuaiHandbookDisplayItem p2)
	{
		TaiWuXiShuaiHandbookInfo p3;
		return p2?.TryGetRuntimeHandbookInfo(p1, out p3) ?? false;
	}

	internal static bool SendGmAddHandbookCricket(int p1, TaiWuXiShuaiHandbookDisplayItem p2, Action<int> p3)
	{
		if (!TryBuildGmAddCricketCmd(p1, p2, out var p4))
		{
			return false;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq(p4, p3);
		return true;
	}

	private static bool TryBuildGmAddCricketCmd(int p1, TaiWuXiShuaiHandbookDisplayItem p2, out string p3)
	{
		p3 = string.Empty;
		if (p1 <= 0 || p2 == null)
		{
			return false;
		}
		int p4 = 0;
		int p5 = 0;
		int p6 = 0;
		int p7 = 0;
		if (!TryBuildGmAddCricketParams(p2.Key, ref p4, ref p5, ref p6, ref p7))
		{
			return false;
		}
		p3 = $"taiwuxsadd {p1} {p4} {p5} {p6} {p7}";
		return true;
	}

	private static bool TryBuildGmAddCricketParams(TaiWuXiShuaiHandbookKey p1, ref int p2, ref int p3, ref int p4, ref int p5)
	{
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null || configDataTaiWuXiShuaiCricketNormalColorInfo.ColorType == TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All)
			{
				return false;
			}
			p4 = configDataTaiWuXiShuaiCricketNormalColorInfo.ID;
			p5 = configDataTaiWuXiShuaiCricketPartInfo.ID;
			return true;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo == null)
			{
				return false;
			}
			p3 = configDataTaiWuXiShuaiTrueColorCricketInfo.ID;
			return true;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare)
		{
			ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId);
			if (configDataTaiWuXiShuaiRareCricketInfo == null)
			{
				return false;
			}
			p2 = configDataTaiWuXiShuaiRareCricketInfo.ID;
			return true;
		}
		return false;
	}
}
