using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Utils;

[Serializable]
public class DelayExecHelper
{
	public interface IDelayExecItem
	{
		IDelayExecItem ContinueWith(Action _1, int _1);
	}

	[Serializable]
	private class DelayExecItem : IDelayExecItem
	{
		public Action m_action;

		public uint m_execTime;

		public DelayExecItem m_continueItem;

		IDelayExecItem IDelayExecItem.ContinueWith(Action _1, int _1)
		{
			m_continueItem = new DelayExecItem();
			m_continueItem.m_action = _1;
			m_continueItem.m_execTime = m_execTime + (uint)_1;
			return m_continueItem;
		}
	}

	private List<DelayExecItem> m_delayExecList = new List<DelayExecItem>();

	public IDelayExecItem DelayExec(Action _1, int _1, uint _1)
	{
		if (_1 <= 0)
		{
			_1();
			return null;
		}
		uint num = (uint)(_1 + _1);
		DelayExecItem delayExecItem = new DelayExecItem();
		delayExecItem.m_action = _1;
		delayExecItem.m_execTime = num;
		DelayExec(num, delayExecItem);
		return delayExecItem;
	}

	private void DelayExec(uint _1, DelayExecItem _1)
	{
		bool flag = false;
		for (int i = 0; i < m_delayExecList.Count; i++)
		{
			if (m_delayExecList.get_Item(i).m_execTime > _1)
			{
				flag = true;
				m_delayExecList.Insert(i, _1);
				break;
			}
		}
		if (!flag)
		{
			m_delayExecList.Add(_1);
		}
	}

	public void Tick(uint _1)
	{
		int num = 0;
		while (num < m_delayExecList.Count)
		{
			DelayExecItem delayExecItem = m_delayExecList.get_Item(num);
			if (delayExecItem.m_execTime < _1)
			{
				m_delayExecList.Remove(delayExecItem);
				num--;
				delayExecItem.m_action();
				if (delayExecItem.m_continueItem != null)
				{
					DelayExec(delayExecItem.m_continueItem.m_execTime, delayExecItem.m_continueItem);
				}
				num++;
				continue;
			}
			break;
		}
	}
}
