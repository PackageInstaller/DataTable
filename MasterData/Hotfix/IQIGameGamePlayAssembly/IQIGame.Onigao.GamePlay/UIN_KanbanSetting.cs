using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_KanbanSetting : UIBaseNode
{
	protected class UIB_UIN_KanbanSetting
	{
		public ExLoopVerticalScrollRect loopScrollRect { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExButton button_Fitler { get; protected set; }

		public GameObject state_Normal { get; protected set; }

		public GameObject state_Add_Mode { get; protected set; }

		public GameObject state_Delete_Mode { get; protected set; }

		public ExButton button_EnterDelete_Mode { get; protected set; }

		public ExButton button_EnterAdd_Mode { get; protected set; }

		public ExButtonBack button_Exit_AddMode { get; protected set; }

		public ExButton button_Add_Confirm { get; protected set; }

		public ExButtonBack button_Exit_DeleteMode { get; protected set; }

		public ExButton button_Delete_Confirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScrollRect", out var value);
			loopScrollRect = value;
			__binding.TryGetVariableValue<GameObject>("empty", out var value2);
			empty = value2;
			__binding.TryGetVariableValue<ExButton>("button_Fitler", out var value3);
			button_Fitler = value3;
			__binding.TryGetVariableValue<GameObject>("state_Normal", out var value4);
			state_Normal = value4;
			__binding.TryGetVariableValue<GameObject>("state_Add_Mode", out var value5);
			state_Add_Mode = value5;
			__binding.TryGetVariableValue<GameObject>("state_Delete_Mode", out var value6);
			state_Delete_Mode = value6;
			__binding.TryGetVariableValue<ExButton>("button_EnterDelete_Mode", out var value7);
			button_EnterDelete_Mode = value7;
			__binding.TryGetVariableValue<ExButton>("button_EnterAdd_Mode", out var value8);
			button_EnterAdd_Mode = value8;
			__binding.TryGetVariableValue<ExButtonBack>("button_Exit_AddMode", out var value9);
			button_Exit_AddMode = value9;
			__binding.TryGetVariableValue<ExButton>("button_Add_Confirm", out var value10);
			button_Add_Confirm = value10;
			__binding.TryGetVariableValue<ExButtonBack>("button_Exit_DeleteMode", out var value11);
			button_Exit_DeleteMode = value11;
			__binding.TryGetVariableValue<ExButton>("button_Delete_Confirm", out var value12);
			button_Delete_Confirm = value12;
		}
	}

	private LoopScrollAdapter<UIN_KanbanSettingSkinItem> _soulSkinListAdapter;

	private List<SkinData> _skinList = new List<SkinData>();

	private KanbanSkinFilterData _filterData;

	private KanbanOperationType _currentPanleMode;

	private List<SkinData> _selectedList = new List<SkinData>();

	private bool _sendKanban;

	private bool _isFilterSkin;

	protected UIB_UIN_KanbanSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_KanbanSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_soulSkinListAdapter = InitLoopScroll<UIN_KanbanSettingSkinItem>(ui.loopScrollRect, OnKanbanSettingItemChanged);
		_soulSkinListAdapter.InitSelector(new UIListSelector<UIN_KanbanSettingSkinItem>.SelectorData
		{
			selectedType = UnitSelectType.ByExToggle,
			maxSelectCount = TableCenter.skin.DataList.Count,
			onValueChanged = OnKanbanSettingItemSelected,
			callCheckCanSelect = OnCheckKanbanSettingItemCanSelected
		});
	}

	protected override void OnShow()
	{
		_filterData = ClassPool<KanbanSkinFilterData>.Get();
		_currentPanleMode = KanbanOperationType.Default;
		RefreshView();
	}

	protected override void OnHide()
	{
		CleanFilterData();
	}

	protected override void AddUGUIListener()
	{
		ui.button_Add_Confirm.AddClickEvent(OnBtnAddConfirm);
		ui.button_Delete_Confirm.AddClickEvent(OnBtnDeleteConfirm);
		ui.button_EnterAdd_Mode.AddClickEvent(OnBtnEnterAddMode);
		ui.button_EnterDelete_Mode.AddClickEvent(OnBtnEnterDeleteMode);
		ui.button_Exit_AddMode.AddClickEvent(OnBtnExitAddMode);
		ui.button_Exit_DeleteMode.AddClickEvent(OnBtnExitDeleteMode);
		ui.button_Fitler.AddClickEvent(OnBtnFitler);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		CleanFilterData();
	}

	private void RefreshView()
	{
		FilterSkinList();
		RefreshPanleMode();
	}

	private void FilterSkinList()
	{
		_skinList.Clear();
		_selectedList.Clear();
		List<SkinData> list = ListPool<SkinData>.Get();
		list.Clear();
		List<SkinData> list2 = ListPool<SkinData>.Get();
		Singleton<SkinModule>.Instance.GetAllOwnerSkins(list2);
		foreach (SkinData item in list2)
		{
			if (item.cfgSkin.IsHideInSignBoardGirl)
			{
				continue;
			}
			bool flag = GameDataCenter.PlayerData.kanbanList.Contains(item.cid);
			if (_currentPanleMode == KanbanOperationType.Default || _currentPanleMode == KanbanOperationType.DeleteKanBanMode)
			{
				if (flag)
				{
					list.Add(item);
				}
			}
			else if (_currentPanleMode == KanbanOperationType.AddKanBanMode && !flag)
			{
				list.Add(item);
			}
		}
		FilterTheData(list, _skinList);
		ListPool<SkinData>.Put(list2);
		ListPool<SkinData>.Put(list);
	}

	private void FilterTheData(List<SkinData> skins, List<SkinData> result)
	{
		if (_filterData == null || _filterData.IsEmpty())
		{
			result.AddRange(skins);
			return;
		}
		foreach (SkinData skin in skins)
		{
			bool num = _filterData.skinType.Count == 0 || _filterData.skinType.Contains(skin.cfgSkin.Type);
			int soulId = skin.cfgSkin.SoulId;
			bool flag = soulId <= 0 || _filterData.souls.Count == 0 || _filterData.souls.Contains(soulId);
			if (num & flag)
			{
				result.Add(skin);
			}
		}
	}

	private void OnKanbanSettingItemChanged(UIN_KanbanSettingSkinItem item, int index)
	{
		item.Show(_skinList.get_Item(index), _currentPanleMode);
	}

	private void RefreshPanleMode()
	{
		ui.state_Add_Mode.SetActive(_currentPanleMode == KanbanOperationType.AddKanBanMode);
		ui.state_Delete_Mode.SetActive(_currentPanleMode == KanbanOperationType.DeleteKanBanMode);
		ui.state_Normal.SetActive(_currentPanleMode == KanbanOperationType.Default);
		_soulSkinListAdapter.RefillCells(_skinList.Count, -1);
		foreach (SkinData selected in _selectedList)
		{
			int num = _skinList.IndexOf(selected);
			if (num != -1)
			{
				_soulSkinListAdapter.SetSelected(num, isOn: true, needNotify: false);
			}
		}
		ui.empty.SetActive(_skinList.Count == 0);
	}

	private bool OnCheckKanbanSettingItemCanSelected(int index)
	{
		return _currentPanleMode != KanbanOperationType.Default;
	}

	private void OnKanbanSettingItemSelected(int index, UIN_KanbanSettingSkinItem cell, bool isOn)
	{
		SkinData item = _skinList.get_Item(index);
		bool flag = _selectedList.Contains(item);
		if (isOn)
		{
			if (!flag)
			{
				_selectedList.Add(item);
			}
		}
		else if (flag)
		{
			_selectedList.Remove(item);
		}
	}

	private void OnBtnExitDeleteMode()
	{
		_currentPanleMode = KanbanOperationType.Default;
		RefreshView();
	}

	private void OnBtnExitAddMode()
	{
		_currentPanleMode = KanbanOperationType.Default;
		RefreshView();
	}

	private void OnBtnEnterDeleteMode()
	{
		_currentPanleMode = KanbanOperationType.DeleteKanBanMode;
		RefreshView();
	}

	private void OnBtnEnterAddMode()
	{
		_currentPanleMode = KanbanOperationType.AddKanBanMode;
		RefreshView();
	}

	private void OnBtnDeleteConfirm()
	{
		if (_selectedList.Count == GameDataCenter.PlayerData.kanbanList.Count)
		{
			NoticeModule.ShowNoticeNoCall(APIUIPlayerProfileSetting.NoticeCid_RemoveLastKanbanGirl);
		}
		else if (!_sendKanban)
		{
			SendKanban().Forget();
		}
	}

	private void OnBtnAddConfirm()
	{
		if (!_sendKanban)
		{
			SendKanban().Forget();
		}
	}

	private async UniTaskVoid SendKanban()
	{
		_sendKanban = true;
		List<int> setKanbanList = ListPool<int>.Get();
		setKanbanList.AddRange(GameDataCenter.PlayerData.kanbanList);
		if (_currentPanleMode == KanbanOperationType.AddKanBanMode)
		{
			foreach (SkinData selected in _selectedList)
			{
				if (!setKanbanList.Contains(selected.cid))
				{
					setKanbanList.Add(selected.cid);
				}
			}
		}
		else if (_currentPanleMode == KanbanOperationType.DeleteKanBanMode)
		{
			foreach (SkinData selected2 in _selectedList)
			{
				if (setKanbanList.Contains(selected2.cid))
				{
					setKanbanList.Remove(selected2.cid);
				}
			}
		}
		try
		{
			if ((await SkinModule.NetCore.CS_setKanbanList(setKanbanList)).IsSuccess)
			{
				GameDataCenter.PlayerData.kanbanList.Clear();
				GameDataCenter.PlayerData.kanbanList.AddRange(setKanbanList);
				_currentPanleMode = KanbanOperationType.Default;
				RefreshView();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_sendKanban = false;
			ListPool<int>.Put(setKanbanList);
		}
	}

	private void OnBtnFitler()
	{
		if (!_isFilterSkin)
		{
			HandleSkinFilter().Forget();
		}
	}

	private async UniTaskVoid HandleSkinFilter()
	{
		_isFilterSkin = true;
		await OpenUIAsync<UIKanbanListFilter>(CreateUDKanbanListFilter());
		UIKanbanListFilter interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIKanbanListFilter>();
		try
		{
			IQIGame.Onigao.Game.UIInteractResult<KanbanSkinFilterData> uIInteractResult = await interactTaskUI.AwaitOperation();
			if (uIInteractResult.type == IQIGame.Onigao.Game.UIInteractResultType.Success)
			{
				CleanFilterData();
				_filterData = uIInteractResult.value;
				RefreshView();
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_isFilterSkin = false;
		}
	}

	private UD_KanbanListFilter CreateUDKanbanListFilter()
	{
		return UD_KanbanListFilter.Create(_filterData);
	}

	private void CleanFilterData()
	{
		if (_filterData != null)
		{
			ClassPool<KanbanSkinFilterData>.Put(_filterData);
			_filterData = null;
		}
	}
}
