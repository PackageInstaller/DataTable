using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_KanbanBgSetting : UIBaseNode
{
	protected class UIB_UIN_KanbanBgSetting
	{
		public RectTransform screenCenter { get; protected set; }

		public GameObject commonBgItem { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public GameObject useView { get; protected set; }

		public ExText text_LockDesc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("screenCenter", out var value);
			screenCenter = value;
			__binding.TryGetVariableValue<GameObject>("commonBgItem", out var value2);
			commonBgItem = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
			__binding.TryGetVariableValue<GameObject>("useView", out var value4);
			useView = value4;
			__binding.TryGetVariableValue<ExText>("text_LockDesc", out var value5);
			text_LockDesc = value5;
		}
	}

	private ListScrollAdapter<UIN_CommonBgItem> _bgItemList;

	private List<CfgCustomUIBG> _showList = new List<CfgCustomUIBG>();

	private UIBigBGAssetController _bgAsset;

	private int _selectedBgCid;

	protected UIB_UIN_KanbanBgSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_KanbanBgSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_bgItemList = InitListScroll<UIN_CommonBgItem>(ui.commonBgItem, OnRefreshBgItem);
		_bgItemList.InitSelector(UnitSelectType.ByExToggle, OnSelectBgItem);
		_bgAsset = new UIBigBGAssetController();
	}

	protected override void OnShow()
	{
		Refresh();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnConfirm.onClick.AddListener(() =>
		{
			OnClickBtnConfirm().Forget();
		});
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_bgAsset.Dispose();
		_bgAsset = null;
	}

	private void Refresh()
	{
		_showList.Clear();
		foreach (CfgCustomUIBG data in TableCenter.customUIBG.DataList)
		{
			if (Singleton<CustomBackgroundModule>.Instance.IsUnlocked(data) || !data.IsHide)
			{
				_showList.Add(data);
			}
		}
		int num = -1;
		for (int i = 0; i < _showList.Count; i++)
		{
			if (_showList.get_Item(i).Id == GameDataCenter.PlayerData.phoneBackground)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			num = 0;
		}
		_bgItemList.RefillCells(_showList.Count, num);
		ChangeBackground(_showList.get_Item(num));
	}

	private void OnRefreshBgItem(UIN_CommonBgItem cell, int index)
	{
		cell.Show(_showList.get_Item(index));
	}

	private void OnSelectBgItem(int index, UIN_CommonBgItem node, bool isOn)
	{
		if (isOn)
		{
			ChangeBackground(_showList.get_Item(index));
		}
	}

	private void ChangeBackground(CfgCustomUIBG cfgCustomUIBG)
	{
		_selectedBgCid = cfgCustomUIBG.Id;
		bool flag = cfgCustomUIBG.Id == GameDataCenter.PlayerData.phoneBackground;
		bool flag2 = Singleton<CustomBackgroundModule>.Instance.IsUnlocked(cfgCustomUIBG);
		ui.btnConfirm.SetActive(!flag & flag2);
		ui.useView.SetActive(flag);
		ui.text_LockDesc.SetActive(!flag2);
		ui.text_LockDesc.text = cfgCustomUIBG.GainWay;
		_bgAsset.ReLoad(cfgCustomUIBG.Id, cfgCustomUIBG.Background_fullPath, ui.screenCenter).Forget();
	}

	private async UniTaskVoid OnClickBtnConfirm()
	{
		if (_selectedBgCid != 0 && _selectedBgCid != GameDataCenter.PlayerData.phoneBackground && await Singleton<CustomBackgroundModule>.Instance.SendSetBg(_selectedBgCid))
		{
			Refresh();
		}
	}
}
