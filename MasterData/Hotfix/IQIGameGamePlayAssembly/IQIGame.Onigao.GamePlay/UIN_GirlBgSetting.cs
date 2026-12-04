using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GirlBgSetting : UIBaseNode
{
	protected class UIB_UIN_GirlBgSetting
	{
		public RectTransform screenCenter { get; protected set; }

		public GameObject commonBgItem { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public GameObject useView { get; protected set; }

		public ExButton closeBtn { get; protected set; }

		public GameObject root { get; protected set; }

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
			__binding.TryGetVariableValue<ExButton>("closeBtn", out var value5);
			closeBtn = value5;
			__binding.TryGetVariableValue<GameObject>("root", out var value6);
			root = value6;
		}
	}

	private ListScrollAdapter<UIN_CommonBgItem> _bgItemList;

	private List<CfgCustomUIBG> _showList = new List<CfgCustomUIBG>();

	private UIBigBGAssetController _bgAsset;

	private int _selectedBgCid;

	protected UIB_UIN_GirlBgSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GirlBgSetting();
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
		ui.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
		ui.closeBtn.AddClickEvent(Hide);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_bgAsset.Dispose();
		_bgAsset = null;
	}

	public void Refresh()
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
			CfgCustomUIBG cfgCustomUIBG = _showList.get_Item(i);
			if (cfgCustomUIBG.Id == GameDataCenter.PlayerData.soulBackground || (GameDataCenter.PlayerData.soulBackground == 0 && cfgCustomUIBG.Id == Singleton<CustomBackgroundModule>.Instance.defaultBgCid))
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
		CfgCustomUIBG cfgCustomUIBG = _showList.get_Item(index);
		bool used = cfgCustomUIBG.Id == GameDataCenter.PlayerData.soulBackground || (GameDataCenter.PlayerData.soulBackground == 0 && cfgCustomUIBG.Id == Singleton<CustomBackgroundModule>.Instance.defaultBgCid);
		cell.Show(cfgCustomUIBG, used);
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
		bool flag = cfgCustomUIBG.Id == GameDataCenter.PlayerData.soulBackground || (GameDataCenter.PlayerData.soulBackground == 0 && cfgCustomUIBG.Id == Singleton<CustomBackgroundModule>.Instance.defaultBgCid);
		ui.btnConfirm.SetActive(!flag);
		ui.useView.SetActive(flag);
		_bgAsset.ReLoad(cfgCustomUIBG.Id, cfgCustomUIBG.Background_fullPath, ui.screenCenter).Forget();
	}

	private void OnClickBtnConfirm()
	{
		if (_selectedBgCid != 0 && _selectedBgCid != GameDataCenter.PlayerData.soulBackground && (GameDataCenter.PlayerData.soulBackground != 0 || _selectedBgCid != Singleton<CustomBackgroundModule>.Instance.defaultBgCid))
		{
			ChangeBg(_selectedBgCid).Forget();
		}
	}

	private async UniTaskVoid ChangeBg(int backgroundCid)
	{
		await Singleton<CustomBackgroundModule>.Instance.SendSetSoulBg(backgroundCid);
		if (isActive)
		{
			Refresh();
		}
	}
}
