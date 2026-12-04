using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MaincityBuffItem : UIBaseNode
{
	protected class UIB_UIN_MaincityBuffItem
	{
		public ExButton button { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExText textNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button", out var value);
			button = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<ExText>("textNum", out var value3);
			textNum = value3;
		}
	}

	private ItemData _itemData;

	protected UIB_UIN_MaincityBuffItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MaincityBuffItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_itemData = null;
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnClickBtn);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(ItemData itemData)
	{
		_itemData = itemData;
		SetImageSprite(ui.icon, itemData.cfgData.Icon_fullPath);
		GameObject obj = ui.textNum.transform.parent?.gameObject ?? ui.textNum.gameObject;
		int num = Math.Max(itemData.cfgData.Durability - itemData.usedNum, 0);
		obj.SetActive(num > 1);
		if (num > 1)
		{
			ui.textNum.text = num.ToString();
		}
	}

	private void OnClickBtn()
	{
		OpenUI<UIFoodBuffTip>(UD_FoodBuffTip.Create(_itemData));
	}
}
