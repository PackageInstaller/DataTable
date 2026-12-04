using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIKanbanListFilter : UIInteractTaskWindow<KanbanSkinFilterData>
{
	protected class UIB_UIKanbanListFilter
	{
		public ExButton btnClose { get; protected set; }

		public ExButtonBack btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public GameObject toggle_SkinType { get; protected set; }

		public GameObject toggle_Soul { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnCancel", out var value2);
			btnCancel = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
			__binding.TryGetVariableValue<GameObject>("toggle_SkinType", out var value4);
			toggle_SkinType = value4;
			__binding.TryGetVariableValue<GameObject>("toggle_Soul", out var value5);
			toggle_Soul = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIKanbanListFilter",
		layer = EUILayer.Normal
	};

	private KanbanSkinFilterData _filterData;

	private ListScrollAdapter<UIN_CommonBaseToggle> _skinTypeAdapter;

	private ListScrollAdapter<UIN_CommonBaseToggle> _soulAdapter;

	private List<SkinType> _skinTypeList = new List<SkinType>();

	private List<int> _soulList = new List<int>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIKanbanListFilter ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIKanbanListFilter();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_skinTypeAdapter = InitListScroll<UIN_CommonBaseToggle>(ui.toggle_SkinType, OnSkinTypeChanged);
		_skinTypeAdapter.InitSelectDispatcher(OnSkinTypeSelected);
		_soulAdapter = InitListScroll<UIN_CommonBaseToggle>(ui.toggle_Soul, OnSoulChanged);
		_soulAdapter.InitSelectDispatcher(OnSoulSelected);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_KanbanListFilter uD_KanbanListFilter = data as UD_KanbanListFilter;
		_filterData = uD_KanbanListFilter.filterData?.CloneFromPool() ?? ClassPool<KanbanSkinFilterData>.Get();
		_skinTypeList.Clear();
		_soulList.Clear();
		for (SkinType skinType = SkinType.Normal; skinType <= SkinType.Fashion; skinType++)
		{
			_skinTypeList.Add(skinType);
		}
		List<SkinData> list = ListPool<SkinData>.Get();
		Singleton<SkinModule>.Instance.GetAllOwnerSkins(list);
		foreach (SkinData item in list)
		{
			if (!item.cfgSkin.IsHideInSignBoardGirl && item.cfgSkin.SoulId > 0 && !TableCenter.soul.Get(item.cfgSkin.SoulId).IsHide && !_soulList.Contains(item.cfgSkin.SoulId))
			{
				_soulList.Add(item.cfgSkin.SoulId);
			}
		}
		RefreshView();
		ListPool<SkinData>.Put(list);
	}

	protected override void OnHide()
	{
		ClearFilterData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(Close);
		ui.btnCancel.AddClickEvent(Close);
		ui.btnConfirm.AddClickEvent(OnBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		_skinTypeAdapter.RefillCells(_skinTypeList.Count, -1);
		_soulAdapter.RefillCells(_soulList.Count, -1);
		for (int i = 0; i < _skinTypeList.Count; i++)
		{
			SkinType item = _skinTypeList.get_Item(i);
			_skinTypeAdapter.SetSelected(i, _filterData.skinType.Contains(item), needNotify: false);
		}
		for (int j = 0; j < _soulList.Count; j++)
		{
			int item2 = _soulList.get_Item(j);
			_soulAdapter.SetSelected(j, _filterData.souls.Contains(item2), needNotify: false);
		}
	}

	private void OnSoulChanged(UIN_CommonBaseToggle cell, int index)
	{
		int key = _soulList.get_Item(index);
		CfgSoul cfgSoul = TableCenter.soul.Get(key);
		cell.SetText(cfgSoul.Name);
	}

	private void OnSkinTypeChanged(UIN_CommonBaseToggle cell, int index)
	{
		string skinTypeName = APIUIKanbanFilter.GetSkinTypeName(_skinTypeList.get_Item(index));
		cell.SetText(skinTypeName);
	}

	private void OnSoulSelected(int index, UIN_CommonBaseToggle node, bool isOn)
	{
		if (isOn)
		{
			_filterData.souls.Add(_soulList.get_Item(index));
		}
		else
		{
			_filterData.souls.Remove(_soulList.get_Item(index));
		}
	}

	private void OnSkinTypeSelected(int index, UIN_CommonBaseToggle node, bool isOn)
	{
		if (isOn)
		{
			_filterData.skinType.Add(_skinTypeList.get_Item(index));
		}
		else
		{
			_filterData.skinType.Remove(_skinTypeList.get_Item(index));
		}
	}

	private void OnBtnConfirm()
	{
		CallTaskComplete(isOK: true, _filterData.CloneFromPool());
		ClearFilterData();
	}

	private void ClearFilterData()
	{
		if (_filterData != null)
		{
			ClassPool<KanbanSkinFilterData>.Put(_filterData);
			_filterData = null;
		}
	}
}
