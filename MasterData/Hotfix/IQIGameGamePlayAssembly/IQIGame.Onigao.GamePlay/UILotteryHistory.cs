using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILotteryHistory : UIBaseWindow
{
	protected class UIB_UILotteryHistory
	{
		public ExButtonBack btnClose { get; protected set; }

		public GameObject emptyView { get; protected set; }

		public GameObject block { get; protected set; }

		public ExButton btnClose2 { get; protected set; }

		public GameObject dropdownCheckBox { get; protected set; }

		public ExText textPage { get; protected set; }

		public ExButton btnPrev { get; protected set; }

		public ExButton btnNext { get; protected set; }

		public GameObject historyItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<GameObject>("emptyView", out var value2);
			emptyView = value2;
			__binding.TryGetVariableValue<GameObject>("block", out var value3);
			block = value3;
			__binding.TryGetVariableValue<ExButton>("btnClose2", out var value4);
			btnClose2 = value4;
			__binding.TryGetVariableValue<GameObject>("dropdownCheckBox", out var value5);
			dropdownCheckBox = value5;
			__binding.TryGetVariableValue<ExText>("textPage", out var value6);
			textPage = value6;
			__binding.TryGetVariableValue<ExButton>("btnPrev", out var value7);
			btnPrev = value7;
			__binding.TryGetVariableValue<ExButton>("btnNext", out var value8);
			btnNext = value8;
			__binding.TryGetVariableValue<GameObject>("historyItem", out var value9);
			historyItem = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILotteryHistory",
		layer = EUILayer.Normal
	};

	private static Comparison<(int, string)> _sortDropdown = DropDownDataComparator;

	private ListScrollAdapter<UIN_LotteryHistoryItem> _historyList;

	private UIN_CommonDropdown _dropdown;

	private List<LotteryHistoryPOD> _rawDataList;

	private List<LotteryHistoryPOD> _dataList = new List<LotteryHistoryPOD>();

	private List<LotteryHistoryPOD> _pageDataList = new List<LotteryHistoryPOD>();

	private List<CfgLottery> _avalablePoolCfgList = new List<CfgLottery>();

	private Dictionary<int, List<CfgLottery>> _typePools = new Dictionary<int, List<CfgLottery>>();

	private List<int> _dropdownValues = new List<int>();

	private List<string> _dropdownNames = new List<string>();

	private int _page;

	private int _maxPage;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILotteryHistory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILotteryHistory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_historyList = InitListScroll<UIN_LotteryHistoryItem>(ui.historyItem, OnHistoryItemRefresh);
		_dropdown = InitChildNode<UIN_CommonDropdown>(ui.dropdownCheckBox, showFollowParent: true);
		_dropdown.onRadioValueChanged += OnDropdownValueChanged;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_LotteryHistory uD_LotteryHistory = data as UD_LotteryHistory;
		Refresh(uD_LotteryHistory.lotteryCid);
	}

	protected override void OnHide()
	{
		_rawDataList = null;
		_dataList.Clear();
		_pageDataList.Clear();
		_avalablePoolCfgList.Clear();
		foreach (KeyValuePair<int, List<CfgLottery>> typePool in _typePools)
		{
			typePool.Deconstruct(out var _, out var value);
			ListPool<CfgLottery>.Put(value);
		}
		_typePools.Clear();
		_dropdownValues.Clear();
		_dropdownNames.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
		ui.btnClose2.onClick.AddListener(Close);
		ui.btnPrev.onClick.AddListener(OnClickBtnPrev);
		ui.btnNext.onClick.AddListener(OnClickBtnNext);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnDropdownValueChanged(int index)
	{
		RefreshList(_dropdownValues.get_Item(index)).Forget();
	}

	private void Refresh(int lotteryCid)
	{
		Singleton<LotteryModule>.Instance.GetAvailablePoolCfgList(_avalablePoolCfgList);
		Dictionary<int, string> dictionary = DictionaryPool<int, string>.Get();
		foreach (CfgLottery avalablePoolCfg in _avalablePoolCfgList)
		{
			if (!_typePools.TryGetValue(avalablePoolCfg.InsureId, out var value))
			{
				value = ListPool<CfgLottery>.Get();
				_typePools.Add(avalablePoolCfg.InsureId, value);
			}
			value.Add(avalablePoolCfg);
			dictionary.TryAdd(avalablePoolCfg.InsureId, avalablePoolCfg.InsureName);
		}
		List<(int, string)> list = ListPool<(int, string)>.Get();
		foreach (var (item, item2) in dictionary)
		{
			list.Add((item, item2));
		}
		list.Sort(_sortDropdown);
		foreach (var (item3, item4) in list)
		{
			_dropdownValues.Add(item3);
			_dropdownNames.Add(item4);
		}
		ListPool<(int, string)>.Put(list);
		DictionaryPool<int, string>.Put(dictionary);
		int num2 = 0;
		foreach (CfgLottery avalablePoolCfg2 in _avalablePoolCfgList)
		{
			if (avalablePoolCfg2.Id == lotteryCid)
			{
				num2 = _dropdownValues.IndexOf(avalablePoolCfg2.InsureId);
				break;
			}
		}
		_dropdown.SetValues(_dropdownNames, isRadio: true, firstIsAll: false, num2);
		RefreshList(_dropdownValues.get_Item(num2)).Forget();
	}

	private static int DropDownDataComparator((int, string) e1, (int, string) e2)
	{
		return e1.Item1 - e2.Item1;
	}

	private async UniTaskVoid RefreshList(int insureId)
	{
		ui.block.SetActive(value: true);
		CNetLottery.GetLotteryHistoryResultData getLotteryHistoryResultData = await LotteryModule.NetCore.CS_getLotteryHistory(insureId);
		if (isActive)
		{
			ui.block.SetActive(value: false);
			if (getLotteryHistoryResultData.IsSuccess)
			{
				_rawDataList = getLotteryHistoryResultData.historys;
				_rawDataList.Reverse();
				_dataList.Clear();
				_dataList.AddRange(_rawDataList);
				ui.emptyView.SetActive(_dataList.Count == 0);
				_maxPage = (int)Math.Ceiling((float)_dataList.Count / 5f);
				GoPage(0);
			}
		}
	}

	private void GoPage(int page)
	{
		_page = Math.Max(0, Math.Min(page, _maxPage - 1));
		ui.btnPrev.interactable = _page > 0;
		ui.btnNext.interactable = _page < _maxPage - 1;
		ui.textPage.text = $"{((_maxPage != 0) ? (_page + 1) : 0)}/{_maxPage}";
		_pageDataList.Clear();
		int num = _page * 5;
		int num2 = Math.Min(_dataList.Count - 1, num + 5 - 1);
		for (int i = num; i <= num2; i++)
		{
			_pageDataList.Add(_dataList.get_Item(i));
		}
		_historyList.RefillCells(_pageDataList.Count);
	}

	private void OnHistoryItemRefresh(UIN_LotteryHistoryItem cell, int index)
	{
		cell.Show(_pageDataList.get_Item(index), index);
	}

	private void OnClickBtnNext()
	{
		GoPage(_page + 1);
	}

	private void OnClickBtnPrev()
	{
		GoPage(_page - 1);
	}
}
