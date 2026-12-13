using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class SelectCardStatistics
{
	private bool _0024WoA = true;

	private SelectedCardUnit _0024xoA;

	private SelectedPoolStatistics _0024XoA;

	private List<SelectedCardUnit> _0024yoA = new List<SelectedCardUnit>(100);

	private Dictionary<int, SelectedPoolStatistics> _0024YoA = new Dictionary<int, SelectedPoolStatistics>();

	private Queue<SelectedCardUnit> _0024zoA = new Queue<SelectedCardUnit>(100);

	private const int _0024ZoA = 100;

	public SelectCardStatistics()
	{
		for (int i = 0; i < 100; i++)
		{
			_0024zoA.Enqueue(new SelectedCardUnit());
		}
	}

	public void _0024VKb(int _1)
	{
		if (_0024WoA)
		{
			_0024xoA = _0024ZKb();
			_0024xoA.m_cardPoolId = _1;
			if (!_0024YoA.ContainsKey(_1))
			{
				_0024YoA.set_Item(_1, new SelectedPoolStatistics(_1));
			}
			_0024XoA = _0024YoA.get_Item(_1);
		}
	}

	public void _0024wKb(int _1)
	{
		if (_0024WoA)
		{
			_0024xoA.m_times = _1;
		}
	}

	public void _0024WKb(bool _1)
	{
		if (_0024WoA)
		{
			_0024xoA.m_isSingle = _1;
		}
	}

	public void _0024xKb(bool _1)
	{
		if (_0024WoA)
		{
			_0024xoA.m_isTenGuarantee = _1;
			if (_1)
			{
				_0024xoA.m_groupId2Rates = new Dictionary<int, int>();
			}
		}
	}

	public void _0024XKb(int _1, Dictionary<int, int> _1)
	{
		if (_0024WoA)
		{
			_0024xoA.m_selectedGroupId = _1;
			_0024xoA.m_groupId2Rates = new Dictionary<int, int>(_1);
			if (!_0024XoA.m_groupId2Times.ContainsKey(_1))
			{
				_0024XoA.m_groupId2Times.set_Item(_1, 1);
			}
			else
			{
				_0024XoA.m_groupId2Times.get_Item(_1)++;
			}
		}
	}

	public void _0024yKb(int _1, Dictionary<int, int> _1)
	{
		if (_0024WoA)
		{
			_0024xoA.m_selectedCardItemsId = _1;
			_0024xoA.m_cardItemsId2Rates = new Dictionary<int, int>(_1);
			if (!_0024XoA.m_cardItemsId2Times.ContainsKey(_1))
			{
				_0024XoA.m_cardItemsId2Times.set_Item(_1, 1);
			}
			else
			{
				_0024XoA.m_cardItemsId2Times.get_Item(_1)++;
			}
		}
	}

	public void _0024YKb()
	{
		if (_0024WoA && _0024xoA != null)
		{
			if (_0024yoA.Count >= 100)
			{
				_0024yoA.get_Item(0)._0024vKb();
				_0024zoA.Enqueue(_0024yoA.get_Item(0));
				_0024yoA.RemoveAt(0);
			}
			_0024XoA.m_times++;
			_0024yoA.Add(_0024xoA);
			_0024xoA = null;
		}
	}

	public void _0024zKb(bool _1)
	{
		_0024WoA = _1;
	}

	private SelectedCardUnit _0024ZKb()
	{
		if (_0024zoA.Count > 0)
		{
			return _0024zoA.Dequeue();
		}
		SelectedCardUnit selectedCardUnit = _0024yoA.get_Item(0);
		selectedCardUnit._0024vKb();
		_0024yoA.RemoveAt(0);
		return selectedCardUnit;
	}

	public List<SelectedCardUnit> _0024alb(int _1, int _1)
	{
		if (_0024yoA.Count > _1)
		{
			int count = Math.Min(_0024yoA.Count, _1 + _1);
			return _0024yoA.GetRange(_1, count);
		}
		return null;
	}

	public Dictionary<int, SelectedPoolStatistics> _0024Alb()
	{
		return _0024YoA;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, SelectedPoolStatistics> item in _0024YoA)
		{
			stringBuilder.AppendLine(item.Value.ToString());
		}
		foreach (SelectedCardUnit item2 in _0024yoA)
		{
			stringBuilder.AppendLine(item2.ToString());
		}
		return stringBuilder.ToString();
	}
}
