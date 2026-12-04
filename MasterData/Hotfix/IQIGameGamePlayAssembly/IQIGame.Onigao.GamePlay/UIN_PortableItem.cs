using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PortableItem : UIBaseNode
{
	protected class UIB_UIN_Item
	{
		public GameObject commonItem { get; protected set; }

		public ExButton btn { get; protected set; }

		public GameObject check { get; protected set; }

		public GameObject redDot { get; protected set; }

		public ExImage cornerMark { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
			__binding.TryGetVariableValue<ExButton>("btn", out var value2);
			btn = value2;
			__binding.TryGetVariableValue<GameObject>("check", out var value3);
			check = value3;
			__binding.TryGetVariableValue<GameObject>("redDot", out var value4);
			redDot = value4;
			__binding.TryGetVariableValue<ExImage>("cornerMark", out var value5);
			cornerMark = value5;
		}
	}

	private UIN_OneItem _item;

	public static Action<ItemPortableData> onItemSelected { get; set; }

	public ItemPortableData itemData { get; private set; }

	public bool selected
	{
		get
		{
			return ui.check.activeSelf;
		}
		set
		{
			ui.check.SetActive(value);
		}
	}

	protected UIB_UIN_Item ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Item();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_item = InitChildNode<UIN_OneItem>(ui.commonItem);
		selected = false;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btn.AddClickEvent(OnClick);
	}

	protected override void OnDispose()
	{
	}

	private void OnClick()
	{
		selected = true;
		onItemSelected?.Invoke(itemData);
	}

	public void Refresh(ItemPortableData data, int curItemCid, QuestType questType)
	{
		itemData = data;
		selected = curItemCid == data.cid;
		_item.Show(itemData.cfgData);
		_item.SetCount(itemData.num, itemData.num > 1);
		int num = -1;
		foreach (int part in data.parts)
		{
			if (part > num)
			{
				num = part;
			}
		}
		string icon = ((num <= 0) ? TableCenter.item.Get(data.cid).Icon_fullPath : TableCenter.portablePart.GetCfgByItemIdAndPartId(data.cid, num).Icon_fullPath);
		_item.SetIcon(icon);
		ui.redDot.SetActive(!data.view);
		ui.cornerMark.gameObject.SetActive(questType != QuestType.None);
		if (questType != QuestType.None)
		{
			SetImageSprite(ui.cornerMark, APICommon.GetItemQuestCornerMark(questType));
		}
	}
}
