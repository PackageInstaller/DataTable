using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SettingPCResolution : UIBaseNode
{
	protected class UIB_UIN_SettingPCResolution
	{
		public ExButton button_Close { get; protected set; }

		public GameObject mould { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("mould", out var value2);
			mould = value2;
		}
	}

	private ListScrollAdapter<UIN_SettingResolutionItem> _resolutionsAdapter;

	private Action<Resolution> _selectCallBack;

	private List<Resolution> _resloutionList => APIUISettings.PCResolutions;

	protected UIB_UIN_SettingPCResolution ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SettingPCResolution();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_resolutionsAdapter = InitListScroll<UIN_SettingResolutionItem>(ui.mould, OnItemRefresh);
	}

	protected override void OnShow()
	{
		_resolutionsAdapter.RefillCells(_resloutionList.Count);
	}

	protected override void OnHide()
	{
		_selectCallBack = null;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(OnBtnClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnBtnClose()
	{
		Hide();
	}

	private void OnItemRefresh(UIN_SettingResolutionItem cell, int index)
	{
		cell.Show(_resloutionList.get_Item(index), SelectItem);
	}

	private void SelectItem(Resolution select)
	{
		_selectCallBack?.Invoke(select);
		Hide();
	}

	public void Show(Action<Resolution> select)
	{
		_selectCallBack = select;
		Show();
	}
}
