using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UISubmitItem : UIEntityWindow
{
	protected class UIB_UISubmitItem
	{
		public ExText text { get; protected set; }

		public ExButtonBack btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public ExLoopHorizontalScrollRect loopHorizontalScrollRect { get; protected set; }

		public ExButtonBack btnClose { get; protected set; }

		public ExText textDes { get; protected set; }

		public ExButton btnPutIn { get; protected set; }

		public ExText textPutIn { get; protected set; }

		public GrayGroup grayConfirm { get; protected set; }

		public GrayGroup grayPutIn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnCancel", out var value2);
			btnCancel = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value4);
			loopVerticalScrollRect = value4;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("loopHorizontalScrollRect", out var value5);
			loopHorizontalScrollRect = value5;
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value6);
			btnClose = value6;
			__binding.TryGetVariableValue<ExText>("textDes", out var value7);
			textDes = value7;
			__binding.TryGetVariableValue<ExButton>("btnPutIn", out var value8);
			btnPutIn = value8;
			__binding.TryGetVariableValue<ExText>("textPutIn", out var value9);
			textPutIn = value9;
			__binding.TryGetVariableValue<GrayGroup>("grayConfirm", out var value10);
			grayConfirm = value10;
			__binding.TryGetVariableValue<GrayGroup>("grayPutIn", out var value11);
			grayPutIn = value11;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISubmitItem",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private List<ItemData> _curSelectingItems = new List<ItemData>();

	private LoopScrollAdapter<UIN_AllowItemCell> _alternativeItemCells;

	private LoopScrollAdapter<UIN_SubmitItemCell> _submitItemCells;

	private QuestCornerMarkItemHelper _questItemHelper;

	private readonly List<ItemData> _alternativeItems = new List<ItemData>();

	private ItemData _selectedItem;

	private CfgLevelItemSubmit _cfgLevelItemSubmit;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISubmitItem ui { get; set; }

	private UD_SubmitItem ud_data => _data as UD_SubmitItem;

	protected override void BeforeInit()
	{
		ui = new UIB_UISubmitItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_alternativeItemCells = InitLoopScroll<UIN_AllowItemCell>(ui.loopVerticalScrollRect, RefreshAlternativeItemCell);
		_submitItemCells = InitLoopScroll<UIN_SubmitItemCell>(ui.loopHorizontalScrollRect, RefreshSubmitItemCell);
		_submitItemCells.InitSelector(UnitSelectType.ByExToggle, OnSubmitItemClicked);
		ui.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		ui.btnPutIn.onClick.AddListener(OnBtnPutInClick);
		ui.btnCancel.onClick.AddListener(OnBtnCancelClick);
		ui.btnClose.onClick.AddListener(OnBtnCancelClick);
	}

	protected override void OnHide()
	{
		_questItemHelper.Put2Pool();
		_questItemHelper = null;
		_alternativeItems.Clear();
		_curSelectingItems.Clear();
		_cfgLevelItemSubmit = null;
		_selectedItem = null;
	}

	private void OnAllowItemSelected(ItemData itemData)
	{
		_selectedItem = itemData;
		ui.textDes.text = itemData.cfgData.Describe;
		_alternativeItemCells.RefreshCells();
		RefreshButtons();
	}

	private int GetSubmittedIndex(ItemData itemData)
	{
		if (itemData == null)
		{
			return -1;
		}
		return _curSelectingItems.FindIndex((ItemData item) => item?.id == itemData.id);
	}

	private int GetEmptySlotIndex()
	{
		return _curSelectingItems.FindIndex((ItemData item) => item == null);
	}

	private bool IsSubmissionFull()
	{
		if (_curSelectingItems.Count > 0)
		{
			return GetEmptySlotIndex() == -1;
		}
		return false;
	}

	private void RefreshButtons()
	{
		bool flag = GetSubmittedIndex(_selectedItem) >= 0;
		ui.btnConfirm.interactable = IsSubmissionFull();
		ui.btnPutIn.interactable = _selectedItem != null && (flag || GetEmptySlotIndex() >= 0);
		ui.grayConfirm.isGray = !ui.btnConfirm.interactable;
		ui.grayPutIn.isGray = !ui.btnPutIn.interactable;
		ui.textPutIn.text = APIUISubmitItem.GetPutInButtonText(flag);
	}

	private void OnBtnPutInClick()
	{
		if (_selectedItem == null)
		{
			return;
		}
		int submittedIndex = GetSubmittedIndex(_selectedItem);
		if (submittedIndex >= 0)
		{
			SetSlotItem(submittedIndex, null);
			return;
		}
		int emptySlotIndex = GetEmptySlotIndex();
		if (emptySlotIndex >= 0)
		{
			SetSlotItem(emptySlotIndex, _selectedItem);
		}
	}

	private void SetSlotItem(int index, ItemData itemData)
	{
		_curSelectingItems.set_Item(index, itemData);
		_submitItemCells.RefreshCells();
		_alternativeItemCells.RefreshCells();
		RefreshButtons();
	}

	private void OnSubmitItemClicked(int index, UIN_SubmitItemCell submitItem, bool isOn)
	{
		if (isOn && _curSelectingItems.get_Item(index) != null)
		{
			SetSlotItem(index, null);
		}
		_submitItemCells.SetSelected(index, isOn: false, needNotify: false);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (!(data is UD_SubmitItem uD_SubmitItem))
		{
			LogGame.LogError("UISubmitItem 必须传参");
			return;
		}
		_questItemHelper = QuestCornerMarkItemHelper.Create();
		_cfgLevelItemSubmit = TableCenter.levelItemSubmit.Get(uD_SubmitItem.submitItemCid);
		foreach (KeyValuePair<int, int> item in _cfgLevelItemSubmit.AllowItem)
		{
			int key = item.Key;
			if (Singleton<ItemModule>.Instance.GetNum(key) > 0)
			{
				ItemData itemOneByCid = Singleton<ItemModule>.Instance.GetItemOneByCid(key);
				_alternativeItems.Add(itemOneByCid);
			}
		}
		_alternativeItems.Sort(AlternativeItemsComparator);
		int count = TableCenter.levelItemJudge.Get(_cfgLevelItemSubmit.JudgeID.get_Item(0)).ItemJudge.Count;
		for (int i = 0; i < count; i++)
		{
			_curSelectingItems.Add(null);
		}
		_selectedItem = null;
		ui.textDes.text = string.Empty;
		_alternativeItemCells.RefillCells(_alternativeItems.Count, -1);
		_submitItemCells.RefillCells(count);
		ui.text.text = _cfgLevelItemSubmit.CustomizedDes;
		RefreshButtons();
	}

	private int AlternativeItemsComparator(ItemData a, ItemData b)
	{
		QuestType itemQuestType = _questItemHelper.GetItemQuestType(a.cid);
		QuestType itemQuestType2 = _questItemHelper.GetItemQuestType(b.cid);
		int num = QuestCornerMarkItemHelper.Type2Priority(itemQuestType);
		int num2 = QuestCornerMarkItemHelper.Type2Priority(itemQuestType2);
		if (num != num2)
		{
			return num - num2;
		}
		if (a.cfgData.Sort != b.cfgData.Sort)
		{
			return a.cfgData.Sort - b.cfgData.Sort;
		}
		return (int)(a.id - b.id);
	}

	private void RefreshAlternativeItemCell(UIN_AllowItemCell item, int index)
	{
		ItemData itemData = _alternativeItems.get_Item(index);
		item.RefreshCell(itemData, GetSubmittedIndex(itemData) >= 0, _selectedItem?.id == itemData.id, _questItemHelper.GetItemQuestType(itemData.cid), OnAllowItemSelected);
	}

	private void RefreshSubmitItemCell(UIN_SubmitItemCell item, int index)
	{
		ItemData itemData = _curSelectingItems.get_Item(index);
		if (itemData == null)
		{
			item.RefreshCell(index);
		}
		else
		{
			item.RefreshCell(index, itemData, _cfgLevelItemSubmit.AllowItem.get_Item(itemData.cid), _cfgLevelItemSubmit.Type == ItemSubmitType.Ordered, _questItemHelper.GetItemQuestType(itemData.cid));
		}
	}

	private void OnBtnConfirmClick()
	{
		if (IsSubmissionFull())
		{
			Confirm().Forget();
		}
	}

	private async UniTaskVoid Confirm()
	{
		if (!IsSubmissionFull())
		{
			OnLocalSubmitFail();
			return;
		}
		List<long> list = ListPool<long>.Get();
		for (int i = 0; i < _curSelectingItems.Count; i++)
		{
			ItemData itemData = _curSelectingItems.get_Item(i);
			if (itemData != null)
			{
				int num = _cfgLevelItemSubmit.AllowItem.get_Item(itemData.cid);
				if (itemData.cfgData.Type != ItemType.Basic && Singleton<ItemModule>.Instance.GetNum(itemData.cid) < num)
				{
					OnLocalSubmitFail();
					ListPool<long>.Put(list);
					return;
				}
				list.Add(_curSelectingItems.get_Item(i).id);
			}
		}
		CNetLevelLogic.ConfirmItemSubmitResultData confirmItemSubmitResultData = await CLevelLogicModule.NetCore.CS_ConfirmItemSubmit(list);
		ListPool<long>.Put(list);
		if (confirmItemSubmitResultData.IsSuccess)
		{
			Close();
		}
	}

	private void OnLocalSubmitFail()
	{
		for (int i = 0; i < _curSelectingItems.Count; i++)
		{
			_curSelectingItems.set_Item(i, (ItemData)null);
		}
		_submitItemCells.RefreshCells();
		_alternativeItemCells.RefillCells(_alternativeItems.Count, -1);
		RefreshButtons();
		NoticeModule.ShowNoticeNoCall(500011);
	}

	private void OnBtnCancelClick()
	{
		CLevelLogicModule.NetCore.CS_ConfirmItemSubmit(null).Forget();
		Close();
	}

	protected override void OnDispose()
	{
	}
}
