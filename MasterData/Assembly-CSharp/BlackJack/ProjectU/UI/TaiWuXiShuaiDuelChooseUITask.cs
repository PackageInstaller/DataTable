using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiDuelChooseUITask(string _1) : UITask(_1)
{
	private const int SlotCount = 3;

	private const string ParamEntryId = "EntryId";

	private const string ParamSelectedCricketUids = "SelectedCricketUids";

	private const string ParamActiveSlot = "ActiveSlot";

	private const string ParamActionOnMounted = "ActionOnMounted";

	private int m_entryId;

	private int m_activeSlot;

	private List<long> m_selectedCricketUids;

	private Action<List<long>> m_actionOnMounted;

	private TaiWuXiShuaiEntryInfo m_entryInfo;

	private TaiWuXiShuaiDuelChooseUIController m_chooseCtrl;

	private readonly List<TaiWuXiShuaiCricketInfo> m_selectedCricketCache = new List<TaiWuXiShuaiCricketInfo>(3);

	private readonly List<TaiWuXiShuaiCricketInfo> m_availableCrickets = new List<TaiWuXiShuaiCricketInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiDuelChooseLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72XiShuaiChooseUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiDuelChooseLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiDuelChooseUIController"),
			m_ctrlName = "TaiWuXiShuaiDuelChooseUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiDuelChooseUITask StartUITask(int _1, List<long> _1, int _1, Action<List<long>> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TaiWuXiShuaiDuelChooseUITask).Name);
		uIIntentCustom.SetParam("EntryId", _1);
		uIIntentCustom.SetParam("SelectedCricketUids", (_1 == null) ? new List<long>() : new List<long>(_1));
		uIIntentCustom.SetParam("ActiveSlot", _1);
		uIIntentCustom.SetParam("ActionOnMounted", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as TaiWuXiShuaiDuelChooseUITask;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_selectedCricketUids = uIIntentCustom.GetClassParam<List<long>>("SelectedCricketUids");
			NormalizeSelectedCricketUids();
			m_activeSlot = Math.Max(0, Math.Min(uIIntentCustom.GetStructParam<int>("ActiveSlot"), 2));
			m_actionOnMounted = uIIntentCustom.GetClassParam<Action<List<long>>>("ActionOnMounted");
			m_chooseCtrl?.ResetSelectionState();
			RefreshCricketData();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_chooseCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiDuelChooseUIController;
		if (!(m_chooseCtrl == null))
		{
			m_chooseCtrl.ActionOnClose = OnClose;
			m_chooseCtrl.ActionOnSlotClick = OnSlotClick;
			m_chooseCtrl.ActionOnPreview = OnCricketPreview;
			m_chooseCtrl.ActionOnMount = OnMount;
			m_chooseCtrl.ActionOnShowDetail = OnShowDetail;
		}
	}

	protected override void UpdateView()
	{
		RefreshCricketData();
		RefreshController();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_chooseCtrl != null)
		{
			m_chooseCtrl.ActionOnClose = null;
			m_chooseCtrl.ActionOnSlotClick = null;
			m_chooseCtrl.ActionOnPreview = null;
			m_chooseCtrl.ActionOnMount = null;
			m_chooseCtrl.ActionOnShowDetail = null;
		}
		m_actionOnMounted = null;
		base.ClearAllContextAndRes();
	}

	protected override void ClearContextOnPause()
	{
		m_chooseCtrl?.DeSpawnSpine();
		base.ClearContextOnPause();
	}

	private void OnSlotClick(int _1)
	{
		if (_1 >= 0 && _1 < 3)
		{
			m_activeSlot = _1;
			RefreshController();
		}
	}

	private void OnCricketPreview(long _1)
	{
		if (ContainsCricket(_1))
		{
			int num = m_selectedCricketUids.IndexOf(_1);
			if (num >= 0 && num != m_activeSlot)
			{
				m_selectedCricketUids.set_Item(num, m_selectedCricketUids.get_Item(m_activeSlot));
			}
			m_selectedCricketUids.set_Item(m_activeSlot, _1);
			RefreshController();
		}
	}

	private void OnMount()
	{
		if (m_selectedCricketUids.Any((long num) => !ContainsCricket(num)))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TaiWuXiShuaiMsg34);
			return;
		}
		m_actionOnMounted?.Invoke(new List<long>(m_selectedCricketUids));
		Close();
	}

	private void OnShowDetail(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		if (_1 != null)
		{
			TaiWuXiShuaiDescUITask.StartUITask(_1, _1);
		}
	}

	private void OnClose()
	{
		Close();
	}

	private void Close()
	{
		Pause();
	}

	private void RefreshCricketData()
	{
		m_entryInfo = GameStaticVar.gamePlayer._0024cZD(m_entryId);
		m_availableCrickets.Clear();
		if (m_entryInfo?.CricketInfos != null)
		{
			m_availableCrickets.AddRange(from taiWuXiShuaiCricketInfo in m_entryInfo.CricketInfos.Values
				orderby taiWuXiShuaiCricketInfo.Grade descending, taiWuXiShuaiCricketInfo.CricketUid
				select taiWuXiShuaiCricketInfo);
		}
	}

	private List<TaiWuXiShuaiCricketInfo> GetSelectedCrickets()
	{
		m_selectedCricketCache.Clear();
		for (int i = 0; i < 3; i++)
		{
			TaiWuXiShuaiCricketInfo value = null;
			if (m_selectedCricketUids != null && i < m_selectedCricketUids.Count && m_entryInfo?.CricketInfos != null)
			{
				m_entryInfo.CricketInfos.TryGetValue(m_selectedCricketUids.get_Item(i), out value);
			}
			m_selectedCricketCache.Add(value);
		}
		return m_selectedCricketCache;
	}

	private bool ContainsCricket(long _1)
	{
		if (m_entryInfo?.CricketInfos != null)
		{
			return m_entryInfo.CricketInfos.ContainsKey(_1);
		}
		return false;
	}

	private void NormalizeSelectedCricketUids()
	{
		if (m_selectedCricketUids == null)
		{
			m_selectedCricketUids = new List<long>(3);
		}
		while (m_selectedCricketUids.Count < 3)
		{
			m_selectedCricketUids.Add(0L);
		}
		if (m_selectedCricketUids.Count > 3)
		{
			m_selectedCricketUids.RemoveRange(3, m_selectedCricketUids.Count - 3);
		}
	}

	private void RefreshController()
	{
		m_chooseCtrl?.Show(m_availableCrickets, GetSelectedCrickets(), m_activeSlot);
	}
}
