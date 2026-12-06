using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_RotateActivityChip : UIBase
{
	public UINode_RotateChip[] uINode_RotateChips;

	public NewCommonLoopScrollList loopScrollList;

	private Ctrl_RotateChallengeDetail ctrl_RotateChallengeDetail;

	private List<GameData_RotationChip> _showList = new List<GameData_RotationChip>();

	private int _selectIndex;

	private int _selectChipId = -1;

	private List<int> _topChips = new List<int>();

	private List<int> _limitChips = new List<int>();

	private List<int> _openChips = new List<int>();

	public override void Init()
	{
		base.Init();
		ctrl_RotateChallengeDetail = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RotateChallengeDetail>();
		loopScrollList.refreshFunc = RefreshChipItem;
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateActivityChip_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateActivityChip_RefreshPanel>(CallBack_RefreshPanel);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RotateActivityChipTitle", PrefabName);
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		PlayAnim("UI_RotateActivityChip_Loop", 1);
	}

	private void CallBack_RefreshPanel(List<int> chips, List<int> openChips, List<int> limitChips, int index)
	{
		_topChips = chips;
		_limitChips = limitChips;
		_selectIndex = index;
		_openChips = openChips;
		RefreshTopChips();
		RefreshTopChipsSelect();
		RefreshList();
	}

	private void RefreshTopChips()
	{
		if (_topChips == null)
		{
			return;
		}
		for (int i = 0; i < uINode_RotateChips.Length; i++)
		{
			if (_openChips.Contains(i + 1))
			{
				if (i < _topChips.Count)
				{
					int index = i;
					uINode_RotateChips[i].RefreshData(_topChips.get_Item(i), () =>
					{
						_selectChipId = -1;
						_selectIndex = index;
						RefreshTopChipsSelect();
						RefreshList();
					});
				}
			}
			else
			{
				uINode_RotateChips[i].RefreshEmpty();
			}
		}
	}

	private void RefreshTopChipsSelect()
	{
		for (int i = 0; i < uINode_RotateChips.Length; i++)
		{
			uINode_RotateChips[i].RefreshSelect(i == _selectIndex);
		}
	}

	private void RefreshList(bool resetPanel = true)
	{
		UpdateChipDataList();
		loopScrollList.RefreshList(_showList.Count, resetPanel);
	}

	private void RefreshChipItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _showList.Count)
		{
			return;
		}
		GameData_RotationChip data = _showList.get_Item(dataIndex);
		if (data == null)
		{
			return;
		}
		UINode_RotateChipDetail uINode_RotateChipDetail = trans.gameObject.SafeAddComponent<UINode_RotateChipDetail>();
		if (!(uINode_RotateChipDetail == null))
		{
			uINode_RotateChipDetail.RefreshData(data, () =>
			{
				_selectChipId = data.ID;
				RefreshList(resetPanel: false);
			});
			bool flag = _selectChipId == data.ID;
			bool loaded = CheckChipIsLoaded(data.ID);
			uINode_RotateChipDetail.RefreshState(flag, loaded);
		}
	}

	private void UpdateChipDataList()
	{
		_showList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RotationChip> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).SlotId == _selectIndex + 1 && _limitChips != null && _limitChips.Contains(dataList.get_Item(i).ID))
			{
				_showList.Add(dataList.get_Item(i));
			}
		}
	}

	public void CB_ClickEquipBtn()
	{
		if (_selectIndex >= 0 && _selectIndex < _topChips.Count && _selectChipId != -1)
		{
			_topChips.set_Item(_selectIndex, _selectChipId);
			RefreshTopChips();
			RefreshList(resetPanel: false);
			ctrl_RotateChallengeDetail.RP_EquipChip(_selectIndex, _selectChipId);
		}
	}

	public void CB_ClickUnequipBtn()
	{
		if (_selectIndex >= 0 && _selectIndex < _topChips.Count)
		{
			_topChips.set_Item(_selectIndex, 0);
			RefreshTopChips();
			RefreshList(resetPanel: false);
			ctrl_RotateChallengeDetail.RP_EquipChip(_selectIndex, 0);
		}
	}

	private bool CheckChipIsLoaded(int id)
	{
		if (_selectIndex < 0 || _selectIndex >= _topChips.Count)
		{
			return false;
		}
		return id == _topChips.get_Item(_selectIndex);
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}
}
