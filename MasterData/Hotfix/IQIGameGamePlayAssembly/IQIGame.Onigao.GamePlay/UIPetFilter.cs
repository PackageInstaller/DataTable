using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay.Param;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPetFilter : UIBaseWindow
{
	protected class UIB_UIPetFilter
	{
		public GameObject statusToggle { get; protected set; }

		public GameObject qualityToggle { get; protected set; }

		public GameObject affix1Toggle { get; protected set; }

		public GameObject affix2Toggle { get; protected set; }

		public GameObject affix3Toggle { get; protected set; }

		public ExButtonBack btnCancel { get; protected set; }

		public ExButton btnSure { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExButton btnReset { get; protected set; }

		public GameObject statusTitle { get; protected set; }

		public GameObject statusGroup { get; protected set; }

		public GameObject qualityTitle { get; protected set; }

		public GameObject qualityGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("statusToggle", out var value);
			statusToggle = value;
			__binding.TryGetVariableValue<GameObject>("qualityToggle", out var value2);
			qualityToggle = value2;
			__binding.TryGetVariableValue<GameObject>("affix1Toggle", out var value3);
			affix1Toggle = value3;
			__binding.TryGetVariableValue<GameObject>("affix2Toggle", out var value4);
			affix2Toggle = value4;
			__binding.TryGetVariableValue<GameObject>("affix3Toggle", out var value5);
			affix3Toggle = value5;
			__binding.TryGetVariableValue<ExButtonBack>("btnCancel", out var value6);
			btnCancel = value6;
			__binding.TryGetVariableValue<ExButton>("btnSure", out var value7);
			btnSure = value7;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value8);
			btnClose = value8;
			__binding.TryGetVariableValue<ExButton>("btnReset", out var value9);
			btnReset = value9;
			__binding.TryGetVariableValue<GameObject>("statusTitle", out var value10);
			statusTitle = value10;
			__binding.TryGetVariableValue<GameObject>("statusGroup", out var value11);
			statusGroup = value11;
			__binding.TryGetVariableValue<GameObject>("qualityTitle", out var value12);
			qualityTitle = value12;
			__binding.TryGetVariableValue<GameObject>("qualityGroup", out var value13);
			qualityGroup = value13;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetFilter",
		layer = EUILayer.Normal
	};

	private static readonly PetFilterStatus[] StatusOptions = new PetFilterStatus[2]
	{
		PetFilterStatus.Lock,
		PetFilterStatus.Wear
	};

	private ListScrollAdapter<UIN_CommonBaseToggle> _statusAdapter;

	private ListScrollAdapter<UIN_CommonBaseToggle> _qualityAdapter;

	private ListScrollAdapter<UIN_CommonBaseToggle> _affix1Adapter;

	private ListScrollAdapter<UIN_CommonBaseToggle> _affix2Adapter;

	private ListScrollAdapter<UIN_CommonBaseToggle> _affix3Adapter;

	private PetFilter _filter = PetFilter.Default;

	private bool _affixOnly;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetFilter ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetFilter();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_statusAdapter = InitListScroll<UIN_CommonBaseToggle>(ui.statusToggle, OnStatusChanged);
		_statusAdapter.InitSelector(OnStatusSelected);
		_statusAdapter.SetMaxSelectCount(int.MaxValue);
		_qualityAdapter = InitListScroll<UIN_CommonBaseToggle>(ui.qualityToggle, OnQualityChanged);
		_qualityAdapter.InitSelector(OnQualitySelected);
		_qualityAdapter.SetMaxSelectCount(int.MaxValue);
		_affix1Adapter = InitListScroll<UIN_CommonBaseToggle>(ui.affix1Toggle, OnAffix1Changed);
		_affix1Adapter.InitSelector(OnAffix1Selected);
		_affix1Adapter.SetMaxSelectCount(int.MaxValue);
		_affix2Adapter = InitListScroll<UIN_CommonBaseToggle>(ui.affix2Toggle, OnAffix2Changed);
		_affix2Adapter.InitSelector(OnAffix2Selected);
		_affix2Adapter.SetMaxSelectCount(int.MaxValue);
		_affix3Adapter = InitListScroll<UIN_CommonBaseToggle>(ui.affix3Toggle, OnAffix3Changed);
		_affix3Adapter.InitSelector(OnAffix3Selected);
		_affix3Adapter.SetMaxSelectCount(int.MaxValue);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_UIPetFilter uD_UIPetFilter = data as UD_UIPetFilter;
		_filter.Sync(uD_UIPetFilter.filter);
		_affixOnly = uD_UIPetFilter.affixOnly;
		if (_affixOnly)
		{
			_filter.orgTypeMask = 0;
			_filter.wearState = 0;
			_filter.lockState = 0;
		}
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnCancel.onClick.AddListener(OnClickCancel);
		ui.btnSure.onClick.AddListener(OnClickConfirm);
		ui.btnClose.onClick.AddListener(OnClickCancel);
		ui.btnReset.onClick.AddListener(OnClickReset);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetFilterSectionActive(GameObject title, GameObject group, bool active)
	{
		title.SetActive(active);
		group.SetActive(active);
	}

	private void RefreshView()
	{
		_statusAdapter.RefillCells(StatusOptions.Length, -1);
		_statusAdapter.SetSelected(0, _filter.lockState == 1, needNotify: false);
		_statusAdapter.SetSelected(1, _filter.wearState == 1, needNotify: false);
		int num = 3;
		_qualityAdapter.RefillCells(num, -1);
		ApplyMaskSelection(_qualityAdapter, num, _filter.orgTypeMask);
		int count = TableCenter.global.PetAttrPool1.Count;
		_affix1Adapter.RefillCells(count, -1);
		ApplyMaskSelection(_affix1Adapter, count, _filter.affix1AttrMask);
		int count2 = TableCenter.global.PetAttrPool2.Count;
		_affix2Adapter.RefillCells(count2, -1);
		ApplyMaskSelection(_affix2Adapter, count2, _filter.affix2AttrMask);
		int count3 = TableCenter.global.PetAttrPool3.Count;
		_affix3Adapter.RefillCells(count3, -1);
		ApplyMaskSelection(_affix3Adapter, count3, _filter.affix3AttrMask);
		SetFilterSectionActive(ui.statusTitle, ui.statusGroup, !_affixOnly);
		SetFilterSectionActive(ui.qualityTitle, ui.qualityGroup, !_affixOnly);
		RefreshResetButton();
	}

	private void ApplyMaskSelection(ListScrollAdapter<UIN_CommonBaseToggle> adapter, int count, int mask)
	{
		for (int i = 0; i < count; i++)
		{
			if ((mask & (1 << i)) != 0)
			{
				adapter.SetSelected(i, isOn: true, needNotify: false);
			}
		}
	}

	private void RefreshResetButton()
	{
		ui.btnReset.gameObject.SetActive(_filter != PetFilter.Default);
	}

	private IReadOnlyList<int> GetAffixAttrIds(int slot)
	{
		return slot switch
		{
			0 => TableCenter.global.PetAttrPool1, 
			1 => TableCenter.global.PetAttrPool2, 
			_ => TableCenter.global.PetAttrPool3, 
		};
	}

	private void OnStatusChanged(UIN_CommonBaseToggle item, int index)
	{
		item.SetText(APIUIPet.GetStrFilterStatus((int)StatusOptions[index]));
	}

	private void OnStatusSelected(int index, UIN_CommonBaseToggle item, bool isOn)
	{
		switch (StatusOptions[index])
		{
		case PetFilterStatus.Lock:
			_filter.lockState = (isOn ? 1 : 0);
			break;
		case PetFilterStatus.Wear:
			_filter.wearState = (isOn ? 1 : 0);
			break;
		}
		RefreshResetButton();
	}

	private void OnQualityChanged(UIN_CommonBaseToggle item, int index)
	{
		item.SetText(APIUIPet.GetStrType((PetType)(index + 1)));
	}

	private void OnQualitySelected(int index, UIN_CommonBaseToggle item, bool isOn)
	{
		_filter.orgTypeMask = SetMaskValue(_filter.orgTypeMask, index, isOn);
		RefreshResetButton();
	}

	private void OnAffix1Changed(UIN_CommonBaseToggle item, int index)
	{
		RefreshAffixItem(item, 0, index);
	}

	private void OnAffix2Changed(UIN_CommonBaseToggle item, int index)
	{
		RefreshAffixItem(item, 1, index);
	}

	private void OnAffix3Changed(UIN_CommonBaseToggle item, int index)
	{
		RefreshAffixItem(item, 2, index);
	}

	private void RefreshAffixItem(UIN_CommonBaseToggle item, int slot, int index)
	{
		int key = GetAffixAttrIds(slot).get_Item(index);
		item.SetText(TableCenter.attribute.Get(key).Name);
	}

	private void OnAffix1Selected(int index, UIN_CommonBaseToggle item, bool isOn)
	{
		_filter.affix1AttrMask = SetMaskValue(_filter.affix1AttrMask, index, isOn);
		RefreshResetButton();
	}

	private void OnAffix2Selected(int index, UIN_CommonBaseToggle item, bool isOn)
	{
		_filter.affix2AttrMask = SetMaskValue(_filter.affix2AttrMask, index, isOn);
		RefreshResetButton();
	}

	private void OnAffix3Selected(int index, UIN_CommonBaseToggle item, bool isOn)
	{
		_filter.affix3AttrMask = SetMaskValue(_filter.affix3AttrMask, index, isOn);
		RefreshResetButton();
	}

	private int SetMaskValue(int mask, int index, bool isOn)
	{
		int num = 1 << index;
		if (!isOn)
		{
			return mask & ~num;
		}
		return mask | num;
	}

	private void OnClickReset()
	{
		_filter = PetFilter.Default;
		RefreshView();
	}

	private void OnClickConfirm()
	{
		MsgDispatcher.Broadcast(MsgEventType.PetFilter, _filter);
		CloseParentWindow();
	}

	private void OnClickCancel()
	{
		CloseParentWindow();
	}
}
