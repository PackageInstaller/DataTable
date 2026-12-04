using System.Collections;
using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class MessageTipsPanelController : APanelController
{
	private MonoMessageTipsPanelController _monoData;

	private Queue<string> _marqueeMessageQue = new Queue<string>();

	private MessageMarqueeItemView _marqueeItem;

	private List<MessageTipItemView> _itemQueue = new List<MessageTipItemView>();

	private Queue _poolQueue = new Queue();

	private const int QUEUE_MAX = 4;

	private PriorityQueue<WeightedMessageTips> _forcePriorityQueue = new PriorityQueue<WeightedMessageTips>();

	private Queue<MessageTips> _messageTipsQueue = new Queue<MessageTips>();

	private bool _isShowForce;

	private MessageTipItemView _forceTipsItem;

	private int _curWeight;

	protected override void OnOpen()
	{
		Signals.Get<ShowMessageTipsSignal>().AddListener(OnShowMessageTips);
		_isShowForce = false;
		_curWeight = -1;
	}

	protected override void OnClose()
	{
		Signals.Get<ShowMessageTipsSignal>().RemoveListener(OnShowMessageTips);
		RemoveUpdate();
		foreach (MessageTipItemView item in _itemQueue)
		{
			item.Stop();
			Object.DestroyImmediate(item.gameObject);
		}
		_itemQueue.Clear();
		foreach (object item2 in _poolQueue)
		{
			(item2 as MessageTipItemView).Stop();
			Object.DestroyImmediate(item2 as GameObject);
		}
		_forceTipsItem = null;
		_poolQueue.Clear();
		_forcePriorityQueue.Clear();
		_messageTipsQueue.Clear();
	}

	protected override void OnUpdate()
	{
		if (_messageTipsQueue.Count > 0)
		{
			OnShowMessageTips(_messageTipsQueue.Dequeue());
		}
		else
		{
			RemoveUpdate();
		}
	}

	private void OnShowMessageTips(MessageTips message)
	{
		switch (message.tipsType)
		{
		case eTipsType.Marquee:
			ShowMessageTips_Marquee(message);
			break;
		case eTipsType.Force:
			ShowForceTips(message, isOnQueue: false);
			break;
		case eTipsType.ForceOnQueue:
			ShowForceTips(message, isOnQueue: true);
			break;
		default:
			ShowMessageTips(message);
			break;
		}
	}

	public MessageTipItemView GetMessageTips()
	{
		if (_itemQueue.Count >= 4)
		{
			TipsPlayOut(_itemQueue.get_Item(0));
		}
		MessageTipItemView messageTipItemView;
		if (_poolQueue.Count > 0)
		{
			messageTipItemView = _poolQueue.Dequeue() as MessageTipItemView;
			messageTipItemView.transform.SetParent(_monoData.tipsLayout);
		}
		else
		{
			messageTipItemView = AssetFacadeAdapter.InstantiateGameObject("MessageTipItemView", _monoData.tipsLayout).GetComponent<MessageTipItemView>();
		}
		return messageTipItemView;
	}

	public void ShowMessageTips(MessageTips message)
	{
		if (_isShowForce)
		{
			_messageTipsQueue.Enqueue(message);
		}
		else if (message.tipsType == eTipsType.Reward)
		{
			ShowMessageTips(message.rewardData, message.duration);
		}
		else
		{
			ShowMessageTips(message.icon, message.tips, message.duration);
		}
	}

	public void ShowMessageTips(string iconPath, string message, float duration = 0f)
	{
		MessageTipItemView itemView = GetMessageTips();
		itemView.TipsIn(iconPath, message, () =>
		{
			TipsPlayOut(itemView);
		}, duration);
		_itemQueue.Add(itemView);
		_isShowForce = false;
	}

	public void ShowMessageTips(RewardData reward, float duration = 0f)
	{
		MessageTipItemView itemView = GetMessageTips();
		itemView.TipsIn(reward, () =>
		{
			TipsPlayOut(itemView);
		}, duration);
		_itemQueue.Add(itemView);
		_isShowForce = false;
	}

	public void TipsPlayOut(MessageTipItemView itemView)
	{
		int index = _itemQueue.IndexOf(itemView);
		_itemQueue.RemoveAt(index);
		itemView.TipsOut(() =>
		{
			TipsPlayEnd(itemView);
		});
	}

	public void TipsPlayEnd(MessageTipItemView itemView)
	{
		if (!(itemView == null))
		{
			itemView.transform.SetParent(_monoData.poolRoot);
			_poolQueue.Enqueue(itemView);
		}
	}

	private void ShowMessageTips_Marquee(MessageTips message)
	{
		if (_marqueeItem == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("MessageMarqueeTipItemView", _monoData.marqueeTip);
			_marqueeItem = gameObject.GetComponent<MessageMarqueeItemView>();
		}
		if (_marqueeItem.isPlay)
		{
			_marqueeMessageQue.Enqueue(message.tips);
		}
		else
		{
			_marqueeItem.TipsIn(message.tips, OnMarqueeEnd);
		}
	}

	private void OnMarqueeEnd()
	{
		if (_marqueeMessageQue.Count > 0)
		{
			string tips = _marqueeMessageQue.Dequeue();
			_marqueeItem.TipsIn(tips, OnMarqueeEnd);
		}
		else
		{
			_marqueeItem.TipsOut();
		}
	}

	public void ShowForceTips(MessageTips messageData, bool isOnQueue)
	{
		if (!_isShowForce)
		{
			RemoveUpdate();
			foreach (MessageTipItemView item in _itemQueue)
			{
				item.Stop();
				item.transform.SetParent(_monoData.poolRoot);
				_poolQueue.Enqueue(item);
			}
			_itemQueue.Clear();
		}
		_isShowForce = true;
		if (!isOnQueue)
		{
			_forcePriorityQueue.Clear();
		}
		if (((_forceTipsItem != null) & isOnQueue) && messageData.priority <= _curWeight)
		{
			_forcePriorityQueue.Enqueue(new WeightedMessageTips(messageData));
			return;
		}
		if (_forceTipsItem != null)
		{
			_forceTipsItem.Stop();
		}
		else
		{
			_forceTipsItem = GetMessageTips();
		}
		_forceTipsItem.TipsIn(messageData.icon, messageData.tips, ForceTipsPlayOut, messageData.duration);
		_curWeight = messageData.priority;
	}

	private void ForceTipsPlayOut()
	{
		_forceTipsItem?.TipsOut(ForceTipsPlayEnd);
	}

	private void ForceTipsPlayEnd()
	{
		if (_forcePriorityQueue.Count > 0)
		{
			MessageTips messageTips = _forcePriorityQueue.Dequeue().MessageTips;
			_forceTipsItem.TipsIn(messageTips.icon, messageTips.tips, ForceTipsPlayOut, messageTips.duration);
			_curWeight = messageTips.priority;
			return;
		}
		if (_forceTipsItem != null)
		{
			_forceTipsItem.transform.SetParent(_monoData.poolRoot);
			_poolQueue.Enqueue(_forceTipsItem);
			_forceTipsItem = null;
		}
		_curWeight = -1;
		_isShowForce = false;
		if (_messageTipsQueue.Count > 0)
		{
			AddUpdate(5);
		}
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoMessageTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
