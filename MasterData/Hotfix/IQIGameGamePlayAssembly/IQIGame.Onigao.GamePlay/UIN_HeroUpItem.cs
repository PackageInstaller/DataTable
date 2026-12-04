using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroUpItem : UIBaseNode
{
	protected class UIB_UIN_HeroUpItem
	{
		public ExText textCost { get; protected set; }

		public ExImage icon { get; protected set; }

		public GameObject data { get; protected set; }

		public ExButton btn { get; protected set; }

		public GameObject cost { get; protected set; }

		public ExButton sub { get; protected set; }

		public ExText textCount { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textCost", out var value);
			textCost = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<GameObject>("data", out var value3);
			data = value3;
			__binding.TryGetVariableValue<ExButton>("btn", out var value4);
			btn = value4;
			__binding.TryGetVariableValue<GameObject>("cost", out var value5);
			cost = value5;
			__binding.TryGetVariableValue<ExButton>("sub", out var value6);
			sub = value6;
			__binding.TryGetVariableValue<ExText>("textCount", out var value7);
			textCount = value7;
		}
	}

	public static Action<int> onItemClicked;

	public static Action<int> onItemSubClicked;

	private int _costCid;

	private int _costNum;

	private int _hasNum;

	protected UIB_UIN_HeroUpItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroUpItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	private void OnItemClick()
	{
		onItemClicked?.Invoke(_costCid);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btn.AddClickEvent(OnItemClick);
		ui.sub.onClick.AddListener(OnBtn_SubClicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int itemCid, int cost)
	{
		Show();
		if (itemCid == 0)
		{
			ShowEmpty();
			return;
		}
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (cfgItem == null)
		{
			Hide();
		}
		else
		{
			ShowData(cfgItem, cost);
		}
	}

	private void ShowData(CfgItem cfgItem, int cost)
	{
		ui.data.SetActive(value: true);
		_hasNum = Singleton<ItemModule>.Instance.GetNum(cfgItem.Id);
		ui.textCount.text = APIUIWarehouse.GetItemCount(_hasNum);
		_costCid = cfgItem.Id;
		_costNum = cost;
		if (cost > 0)
		{
			ui.cost.SetActive(value: true);
			ui.textCost.text = cost.ToString();
		}
		else
		{
			ui.cost.SetActive(value: false);
		}
		SetImageSprite(ui.icon, cfgItem.Icon_fullPath);
	}

	private void ShowEmpty()
	{
		Hide();
	}

	private void OnBtn_SubClicked()
	{
		if (_costNum > 0)
		{
			onItemSubClicked?.Invoke(_costCid);
		}
	}
}
