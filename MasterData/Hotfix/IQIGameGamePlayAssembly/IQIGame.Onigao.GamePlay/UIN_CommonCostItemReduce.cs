using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonCostItemReduce : UIBaseNode
{
	protected class UIB_UIN_CommonCostItemReduce
	{
		public GameObject commonItem { get; protected set; }

		public GameObject select { get; protected set; }

		public ExText textNumUse { get; protected set; }

		public ExButton btnReduce { get; protected set; }

		public EventTriggerListener itemTriggerListener { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
			__binding.TryGetVariableValue<GameObject>("select", out var value2);
			select = value2;
			__binding.TryGetVariableValue<ExText>("textNumUse", out var value3);
			textNumUse = value3;
			__binding.TryGetVariableValue<ExButton>("btnReduce", out var value4);
			btnReduce = value4;
			__binding.TryGetVariableValue<EventTriggerListener>("itemTriggerListener", out var value5);
			itemTriggerListener = value5;
		}
	}

	private UIN_OneItem item;

	private EventTriggerListener itemTriggerListener;

	private int itemCid = -1;

	private int numCost = -1;

	private bool pressStart;

	private bool isLongPressTriggered;

	private float pressedTimeLeft;

	private Action<int, int> callOnCountChanged;

	private const float LongPressThreshold = 0.5f;

	protected UIB_UIN_CommonCostItemReduce ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonCostItemReduce();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		item = InitChildNode<UIN_OneItem>(ui.commonItem);
		item.SetCustomClick(OnClickAdd);
		ui.btnReduce.onClick.AddListener(OnClickReduce);
		itemTriggerListener = ui.itemTriggerListener;
		if (itemTriggerListener == null)
		{
			LogGame.LogError("UIN_CommonCostItemReduce: ButtonTip EventTriggerListener is missing.");
			return;
		}
		itemTriggerListener.onDown += OnPointerDown;
		itemTriggerListener.onUp += OnPointerUp;
		itemTriggerListener.onExit += OnPointerExit;
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ResetPressState();
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (pressStart)
		{
			pressedTimeLeft -= unscaledDeltaTime;
			if (!(pressedTimeLeft > 0f))
			{
				pressStart = false;
				isLongPressTriggered = true;
				ShowItemTips();
			}
		}
	}

	private void OnClickReduce()
	{
		SetNumCost(Math.Max(0, numCost - 1));
	}

	private void OnClickAdd(UIN_OneItem oneItem)
	{
		if (isLongPressTriggered)
		{
			isLongPressTriggered = false;
			return;
		}
		int num = Singleton<ItemModule>.Instance.GetNum(itemCid);
		SetNumCost(Math.Min(num, numCost + 1));
	}

	private void SetNumCost(int value)
	{
		if (value != numCost)
		{
			numCost = value;
			ViewNumCost(numCost);
			callOnCountChanged?.Invoke(itemCid, numCost);
		}
	}

	protected override void OnDispose()
	{
		if (itemTriggerListener != null)
		{
			itemTriggerListener.onDown -= OnPointerDown;
			itemTriggerListener.onUp -= OnPointerUp;
			itemTriggerListener.onExit -= OnPointerExit;
		}
		ResetPressState();
		item = null;
		itemTriggerListener = null;
		callOnCountChanged = null;
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnMsgOneItemChanged);
	}

	private void OnMsgOneItemChanged(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (itemData.cid == itemCid)
		{
			int num = Singleton<ItemModule>.Instance.GetNum(itemCid);
			ViewNumHave(num);
			SetNumCost(Math.Min(num, numCost));
		}
	}

	public void Show(int itemCid, int numCost = 1)
	{
		CfgItem cfg = TableCenter.item.Get(itemCid);
		if (!item.Show(cfg))
		{
			this.itemCid = -1;
			this.numCost = -1;
			Hide();
			return;
		}
		this.itemCid = itemCid;
		int num = Singleton<ItemModule>.Instance.GetNum(this.itemCid);
		this.numCost = Math.Min(num, Math.Max(0, numCost));
		Show();
		ViewNumHave(num);
		ViewNumCost(this.numCost);
	}

	public void SetCallOnCountChanged(Action<int, int> call)
	{
		callOnCountChanged = call;
	}

	private void ViewNumHave(int numHave)
	{
		item.SetCount(numHave, isActive: true);
	}

	private void ViewNumCost(int numCost)
	{
		bool flag = numCost > 0;
		SetSelectActive(flag);
		if (flag)
		{
			ui.textNumUse.text = numCost.ToString();
		}
	}

	private void SetSelectActive(bool active)
	{
		ui.select.SetActive(active);
	}

	private void OnPointerDown(GameObject go, PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			pressStart = true;
			isLongPressTriggered = false;
			pressedTimeLeft = 0.5f;
		}
	}

	private void OnPointerUp(GameObject go, PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			pressStart = false;
		}
	}

	private void OnPointerExit(GameObject go, PointerEventData eventData)
	{
		pressStart = false;
	}

	private void ShowItemTips()
	{
		if (itemCid >= 0)
		{
			UD_ItemTips uData = UD_ItemTips.NewFromPool().Sync(itemCid);
			OpenUI<UIItemTips>(uData);
		}
	}

	private void ResetPressState()
	{
		pressStart = false;
		isLongPressTriggered = false;
		pressedTimeLeft = 0f;
	}
}
