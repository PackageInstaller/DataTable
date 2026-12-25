using System;
using System.Collections.Generic;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class SelectCardStatistics
{
	private bool _0024aPA = true;

	private SelectedCardUnit _0024APA;

	private SelectedPoolStatistics _0024bPA;

	private List<SelectedCardUnit> _0024BPA = new List<SelectedCardUnit>(100);

	private Dictionary<int, SelectedPoolStatistics> _0024cPA = new Dictionary<int, SelectedPoolStatistics>();

	private Queue<SelectedCardUnit> _0024CPA = new Queue<SelectedCardUnit>(100);

	private const int _0024dPA = 100;

	public SelectCardStatistics()
	{
		for (int i = 0; i < 100; i++)
		{
			_0024CPA.Enqueue(new SelectedCardUnit());
		}
	}

	public void _0024fLb(int p1)
	{
		if (_0024aPA)
		{
			_0024APA = _0024jLb();
			_0024APA.m_cardPoolId = p1;
			if (!_0024cPA.ContainsKey(p1))
			{
				_0024cPA.set_Item(p1, new SelectedPoolStatistics(p1));
			}
			_0024bPA = _0024cPA.get_Item(p1);
		}
	}

	public void _0024FLb(int p1)
	{
		if (_0024aPA)
		{
			_0024APA.m_times = p1;
		}
	}

	public void _0024gLb(bool p1)
	{
		if (_0024aPA)
		{
			_0024APA.m_isSingle = p1;
		}
	}

	public void _0024GLb(bool p1)
	{
		if (_0024aPA)
		{
			_0024APA.m_isTenGuarantee = p1;
			if (p1)
			{
				_0024APA.m_groupId2Rates = new Dictionary<int, int>();
			}
		}
	}

	public void _0024hLb(int p1, Dictionary<int, int> p2)
	{
		if (_0024aPA)
		{
			_0024APA.m_selectedGroupId = p1;
			_0024APA.m_groupId2Rates = new Dictionary<int, int>(p2);
			if (!_0024bPA.m_groupId2Times.ContainsKey(p1))
			{
				_0024bPA.m_groupId2Times.set_Item(p1, 1);
			}
			else
			{
				_0024bPA.m_groupId2Times.get_Item(p1)++;
			}
		}
	}

	public void _0024HLb(int p1, Dictionary<int, int> p2)
	{
		if (_0024aPA)
		{
			_0024APA.m_selectedCardItemsId = p1;
			_0024APA.m_cardItemsId2Rates = new Dictionary<int, int>(p2);
			if (!_0024bPA.m_cardItemsId2Times.ContainsKey(p1))
			{
				_0024bPA.m_cardItemsId2Times.set_Item(p1, 1);
			}
			else
			{
				_0024bPA.m_cardItemsId2Times.get_Item(p1)++;
			}
		}
	}

	public void _0024iLb()
	{
		if (_0024aPA && _0024APA != null)
		{
			if (_0024BPA.Count >= 100)
			{
				_0024BPA.get_Item(0)._0024ELb();
				_0024CPA.Enqueue(_0024BPA.get_Item(0));
				_0024BPA.RemoveAt(0);
			}
			_0024bPA.m_times++;
			_0024BPA.Add(_0024APA);
			_0024APA = null;
		}
	}

	public void _0024ILb(bool p1)
	{
		_0024aPA = p1;
	}

	private SelectedCardUnit _0024jLb()
	{
		if (_0024CPA.Count > 0)
		{
			return _0024CPA.Dequeue();
		}
		SelectedCardUnit selectedCardUnit = _0024BPA.get_Item(0);
		selectedCardUnit._0024ELb();
		_0024BPA.RemoveAt(0);
		return selectedCardUnit;
	}

	public List<SelectedCardUnit> _0024JLb(int p1, int p2)
	{
		if (_0024BPA.Count > p1)
		{
			int count = Math.Min(_0024BPA.Count, p1 + p2);
			return _0024BPA.GetRange(p1, count);
		}
		return null;
	}

	public Dictionary<int, SelectedPoolStatistics> _0024kLb()
	{
		return _0024cPA;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, SelectedPoolStatistics> item in _0024cPA)
		{
			stringBuilder.AppendLine(item.Value.ToString());
		}
		foreach (SelectedCardUnit item2 in _0024BPA)
		{
			stringBuilder.AppendLine(item2.ToString());
		}
		return stringBuilder.ToString();
	}
}
