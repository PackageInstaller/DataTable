using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Utils;

[Serializable]
public class DelayExecHelper
{
	public interface IDelayExecItem
	{
		IDelayExecItem ContinueWith(Action p1, int p2);
	}

	[Serializable]
	private class DelayExecItem : IDelayExecItem
	{
		public Action m_action;

		public uint m_execTime;

		public DelayExecItem m_continueItem;

		IDelayExecItem IDelayExecItem.ContinueWith(Action p1, int p2)
		{
			m_continueItem = new DelayExecItem();
			m_continueItem.m_action = p1;
			m_continueItem.m_execTime = m_execTime + (uint)p2;
			return m_continueItem;
		}
	}

	private List<DelayExecItem> m_delayExecList = new List<DelayExecItem>();

	public IDelayExecItem DelayExec(Action p1, int p2, uint p3)
	{
		if (p2 <= 0)
		{
			p1();
			return null;
		}
		uint num = (uint)(p3 + p2);
		DelayExecItem delayExecItem = new DelayExecItem();
		delayExecItem.m_action = p1;
		delayExecItem.m_execTime = num;
		DelayExec(num, delayExecItem);
		return delayExecItem;
	}

	private void DelayExec(uint p1, DelayExecItem p2)
	{
		bool flag = false;
		for (int i = 0; i < m_delayExecList.Count; i++)
		{
			if (m_delayExecList.get_Item(i).m_execTime > p1)
			{
				flag = true;
				m_delayExecList.Insert(i, p2);
				break;
			}
		}
		if (!flag)
		{
			m_delayExecList.Add(p2);
		}
	}

	public void Tick(uint p1)
	{
		int num = 0;
		while (num < m_delayExecList.Count)
		{
			DelayExecItem delayExecItem = m_delayExecList.get_Item(num);
			if (delayExecItem.m_execTime < p1)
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
