using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class SelectCardStatistics
{
	private bool _0024hpA = true;

	private SelectedCardUnit _0024HpA;

	private SelectedPoolStatistics _0024ipA;

	private List<SelectedCardUnit> _0024IpA = new List<SelectedCardUnit>(100);

	private Dictionary<int, SelectedPoolStatistics> _0024jpA = new Dictionary<int, SelectedPoolStatistics>();

	private Queue<SelectedCardUnit> _0024JpA = new Queue<SelectedCardUnit>(100);

	private const int _0024kpA = 100;

	public SelectCardStatistics()
	{
		for (int i = 0; i < 100; i++)
		{
			_0024JpA.Enqueue(new SelectedCardUnit());
		}
	}

	public void _0024zKb(int _1)
	{
		if (_0024hpA)
		{
			_0024HpA = _0024dlb();
			_0024HpA.m_cardPoolId = _1;
			if (!_0024jpA.ContainsKey(_1))
			{
				_0024jpA.set_Item(_1, new SelectedPoolStatistics(_1));
			}
			_0024ipA = _0024jpA.get_Item(_1);
		}
	}

	public void _0024ZKb(int _1)
	{
		if (_0024hpA)
		{
			_0024HpA.m_times = _1;
		}
	}

	public void _0024alb(bool _1)
	{
		if (_0024hpA)
		{
			_0024HpA.m_isSingle = _1;
		}
	}

	public void _0024Alb(bool _1)
	{
		if (_0024hpA)
		{
			_0024HpA.m_isTenGuarantee = _1;
			if (_1)
			{
				_0024HpA.m_groupId2Rates = new Dictionary<int, int>();
			}
		}
	}

	public void _0024blb(int _1, Dictionary<int, int> _1)
	{
		if (_0024hpA)
		{
			_0024HpA.m_selectedGroupId = _1;
			_0024HpA.m_groupId2Rates = new Dictionary<int, int>(_1);
			if (!_0024ipA.m_groupId2Times.ContainsKey(_1))
			{
				_0024ipA.m_groupId2Times.set_Item(_1, 1);
			}
			else
			{
				_0024ipA.m_groupId2Times.get_Item(_1)++;
			}
		}
	}

	public void _0024Blb(int _1, Dictionary<int, int> _1)
	{
		if (_0024hpA)
		{
			_0024HpA.m_selectedCardItemsId = _1;
			_0024HpA.m_cardItemsId2Rates = new Dictionary<int, int>(_1);
			if (!_0024ipA.m_cardItemsId2Times.ContainsKey(_1))
			{
				_0024ipA.m_cardItemsId2Times.set_Item(_1, 1);
			}
			else
			{
				_0024ipA.m_cardItemsId2Times.get_Item(_1)++;
			}
		}
	}

	public void _0024clb()
	{
		if (_0024hpA && _0024HpA != null)
		{
			if (_0024IpA.Count >= 100)
			{
				_0024IpA.get_Item(0)._0024YKb();
				_0024JpA.Enqueue(_0024IpA.get_Item(0));
				_0024IpA.RemoveAt(0);
			}
			_0024ipA.m_times++;
			_0024IpA.Add(_0024HpA);
			_0024HpA = null;
		}
	}

	public void _0024Clb(bool _1)
	{
		_0024hpA = _1;
	}

	private SelectedCardUnit _0024dlb()
	{
		if (_0024JpA.Count > 0)
		{
			return _0024JpA.Dequeue();
		}
		SelectedCardUnit selectedCardUnit = _0024IpA.get_Item(0);
		selectedCardUnit._0024YKb();
		_0024IpA.RemoveAt(0);
		return selectedCardUnit;
	}

	public List<SelectedCardUnit> _0024Dlb(int _1, int _1)
	{
		if (_0024IpA.Count > _1)
		{
			int count = Math.Min(_0024IpA.Count, _1 + _1);
			return _0024IpA.GetRange(_1, count);
		}
		return null;
	}

	public Dictionary<int, SelectedPoolStatistics> _0024elb()
	{
		return _0024jpA;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, SelectedPoolStatistics> item in _0024jpA)
		{
			stringBuilder.AppendLine(item.Value.ToString());
		}
		foreach (SelectedCardUnit item2 in _0024IpA)
		{
			stringBuilder.AppendLine(item2.ToString());
		}
		return stringBuilder.ToString();
	}
}
