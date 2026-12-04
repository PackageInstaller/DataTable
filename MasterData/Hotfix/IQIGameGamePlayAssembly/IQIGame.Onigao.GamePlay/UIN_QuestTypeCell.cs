using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestTypeCell : UIBaseNode
{
	protected class UIB_UIN_QuestTypeCell
	{
		public ExImage icon { get; protected set; }

		public ExText text { get; protected set; }

		public ExToggle toggle { get; protected set; }

		public GameObject toggleQuest { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value3);
			toggle = value3;
			__binding.TryGetVariableValue<GameObject>("toggleQuest", out var value4);
			toggleQuest = value4;
		}
	}

	private ListScrollAdapter<UIN_QuestCell> _questCells;

	private List<int> _questCids;

	private Action<int, bool> _onQuestSelected;

	public QuestType QuestType { get; private set; }

	protected UIB_UIN_QuestTypeCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestTypeCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_questCells = InitListScroll<UIN_QuestCell>(ui.toggleQuest, OnQuestCellChanged);
		_questCells.InitSelector(UnitSelectType.ByExToggle, OnQuestCellSelected);
		ui.toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_questCids = null;
		_onQuestSelected = null;
	}

	public void Show(QuestType questType, List<int> questCids, int selectedQuestIndex, Action<int, bool> onQuestSelected)
	{
		Show();
		QuestType = questType;
		_questCids = questCids;
		_onQuestSelected = onQuestSelected;
		ui.text.text = APIUIQuest.GetQuestTypeName(questType);
		SetImageSprite(ui.icon, APIUIQuest.GetQuestTypeIcon(questType));
		ui.toggle.SetIsOnWithoutNotify(value: true);
		ui.toggleQuest.SetActive(value: false);
		_questCells.RefillCells(questCids.Count, selectedQuestIndex);
		SetQuestCellsActive(isActive: true);
	}

	private void OnQuestCellChanged(UIN_QuestCell item, int index)
	{
		int questCid = _questCids.get_Item(index);
		bool showWarning = CheckShowWaring(questCid);
		item.Show(questCid, showWarning);
	}

	private bool CheckShowWaring(int questCid)
	{
		return QuestModule.IsYeild2HigherPriorityLayer(questCid);
	}

	private void OnQuestCellSelected(int index, UIN_QuestCell item, bool isOn)
	{
		if (isOn && _questCids != null && index >= 0 && index < _questCids.Count)
		{
			int num = _questCids.get_Item(index);
			bool arg = CheckShowWaring(num);
			_onQuestSelected?.Invoke(num, arg);
		}
	}

	private void OnToggleValueChanged(bool isOn)
	{
		SetQuestCellsActive(isOn);
	}

	private void SetQuestCellsActive(bool isActive)
	{
		if (_questCells == null)
		{
			return;
		}
		foreach (UIN_QuestCell node in _questCells.nodes)
		{
			node.gameObject.SetActive(isActive);
		}
	}
}
