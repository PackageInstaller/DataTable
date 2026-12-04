using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_AllowItemCell : UIBaseNode
{
	protected class UIB_UIN_AllowItemCell
	{
		public GameObject commonItem { get; protected set; }

		public GameObject selected { get; protected set; }

		public ExText textName { get; protected set; }

		public ExImage cornerMark { get; protected set; }

		public ExToggle toggleDes { get; protected set; }

		public GameObject desSelect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
			__binding.TryGetVariableValue<GameObject>("selected", out var value2);
			selected = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExImage>("cornerMark", out var value4);
			cornerMark = value4;
			__binding.TryGetVariableValue<ExToggle>("toggleDes", out var value5);
			toggleDes = value5;
			__binding.TryGetVariableValue<GameObject>("desSelect", out var value6);
			desSelect = value6;
		}
	}

	private UIN_OneItem _costItem;

	private Action<ItemData> _selectAction;

	private ItemData _itemData;

	public long uniqueId { get; private set; }

	protected UIB_UIN_AllowItemCell ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_AllowItemCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_costItem = InitChildNode<UIN_OneItem>(ui.commonItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.toggleDes.onValueChanged.AddListener(OnClickSelection);
	}

	public void RefreshCell(ItemData itemData, bool isSubmitted, bool isSelected, QuestType questType, Action<ItemData> selectItem)
	{
		uniqueId = itemData.id;
		_itemData = itemData;
		_selectAction = selectItem;
		ui.selected.SetActive(isSubmitted);
		ui.toggleDes.SetIsOnWithoutNotify(isSelected);
		ui.desSelect.SetActive(isSelected);
		CfgItem cfgItem = TableCenter.item.Get(itemData.cid);
		_costItem.SetActiveCount(isActive: false);
		_costItem.Show(cfgItem);
		ui.textName.text = cfgItem.Name;
		ui.cornerMark.gameObject.SetActive(questType != QuestType.None);
		if (questType != QuestType.None)
		{
			SetImageSprite(ui.cornerMark, APICommon.GetItemQuestCornerMark(questType));
		}
	}

	private void OnClickSelection(bool isOn)
	{
		_selectAction?.Invoke(_itemData);
	}

	protected override void OnDispose()
	{
	}
}
