using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SuhunAutoPutHelper
{
	private class MacComparer<T> : Comparer<T> where T : IComparable<T>
	{
		public override int Compare(T _1, T _1)
		{
			return _1.CompareTo(_1);
		}
	}

	private static int _0024vFb = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);

	private readonly List<SuhunAutoFillItem> _0024VFb = new List<SuhunAutoFillItem>();

	private readonly BinaryMinHeap<SuhunAutoFillItem> _0024wFb = new BinaryMinHeap<SuhunAutoFillItem>(_0024vFb, _0024ZFb);

	private readonly Dictionary<PropertiesId, int> _0024WFb = new Dictionary<PropertiesId, int>();

	private readonly List<SuhunAutoFillItem> _0024xFb = new List<SuhunAutoFillItem>();

	private readonly List<SuhunAutoFillItem> _0024XFb = new List<SuhunAutoFillItem>();

	private readonly List<SoulItemInfo> _0024yFb = new List<SoulItemInfo>();

	private readonly List<PropertiesId> _0024YFb = new List<PropertiesId>();

	private int _0024zFb;

	private static readonly MacComparer<SuhunAutoFillItem> _0024ZFb = new MacComparer<SuhunAutoFillItem>();

	public void _0024SlB(List<SoulItemInfo> _1, List<SoulItemInfo> _1, List<PropertiesId> _1, int _1)
	{
		_0024YFb.Clear();
		_0024YFb.AddRange(_1);
		List<SoulItemInfo> list = new List<SoulItemInfo>(_1);
		list.AddRange(_1);
		_0024WFb.Clear();
		foreach (PropertiesId item in _0024YFb)
		{
			_0024WFb.set_Item(item, 0);
		}
		_0024zFb = _1;
		_0024wlB(list, _1);
		_0024XFb.Clear();
	}

	public List<SoulItemInfo> _0024tlB(int _1)
	{
		while (!_0024wFb.IsEmpty && _0024XFb.Count < _1 && !_0024zlB(_0024WFb))
		{
			SuhunAutoFillItem suhunAutoFillItem = _0024wFb.ExtractMin();
			if (!_0024XFb.Contains(suhunAutoFillItem))
			{
				_0024XFb.Add(suhunAutoFillItem);
				_0024XlB(suhunAutoFillItem);
				_0024ZlB();
			}
		}
		if (_0024zlB(_0024WFb))
		{
			_0024TlB(_1);
		}
		_0024XFb.Sort((SuhunAutoFillItem suhunAutoFillItem2, SuhunAutoFillItem suhunAutoFillItem3) => (int)((suhunAutoFillItem2.MatchPropertyCount != suhunAutoFillItem3.MatchPropertyCount) ? (suhunAutoFillItem3.MatchPropertyCount - suhunAutoFillItem2.MatchPropertyCount) : (suhunAutoFillItem3.SoulItem.InstanceId - suhunAutoFillItem2.SoulItem.InstanceId)));
		_0024yFb.Clear();
		foreach (SuhunAutoFillItem item in _0024XFb)
		{
			_0024yFb.Add(item.SoulItem);
		}
		return _0024yFb;
	}

	private void _0024TlB(int _1)
	{
		int num = _0024XFb.Count;
		if (num == 0)
		{
			return;
		}
		_0024VFb.Sort(_0024ZFb);
		List<SuhunAutoFillItem> list = _0024VFb;
		for (int i = 0; i < num; i++)
		{
			if (num >= _1)
			{
				break;
			}
			SuhunAutoFillItem suhunAutoFillItem = _0024XFb.get_Item(i);
			KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem> keyValuePair = new KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem>(null, null);
			for (int j = 0; j < list.Count; j++)
			{
				SuhunAutoFillItem suhunAutoFillItem2 = list.get_Item(j);
				if (suhunAutoFillItem2 == null || _0024XFb.Contains(suhunAutoFillItem2))
				{
					continue;
				}
				SuhunAutoFillItem suhunAutoFillItem3;
				for (int k = j + 1; k < list.Count; k++)
				{
					suhunAutoFillItem3 = list.get_Item(k);
					if (suhunAutoFillItem3 != null && !_0024XFb.Contains(suhunAutoFillItem3) && !suhunAutoFillItem2.Equals(suhunAutoFillItem3) && _0024UlB(suhunAutoFillItem, suhunAutoFillItem2, suhunAutoFillItem3))
					{
						keyValuePair = new KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem>(suhunAutoFillItem2, suhunAutoFillItem3);
						break;
					}
				}
				suhunAutoFillItem2 = keyValuePair.Key;
				suhunAutoFillItem3 = keyValuePair.Value;
				if (suhunAutoFillItem2 != null)
				{
					_0024XFb.set_Item(i, suhunAutoFillItem2);
					_0024XFb.Add(suhunAutoFillItem3);
					num++;
					_0024vlB(suhunAutoFillItem, suhunAutoFillItem2, suhunAutoFillItem3);
					break;
				}
			}
		}
		if (_0024ulB() == _0024YFb.Count * _0024zFb)
		{
			return;
		}
		for (int l = 0; l < num; l++)
		{
			SuhunAutoFillItem suhunAutoFillItem4 = _0024XFb.get_Item(l);
			if (suhunAutoFillItem4.MatchPropertyCount != _0024YFb.Count - 1)
			{
				continue;
			}
			for (int m = 0; m < list.Count; m++)
			{
				SuhunAutoFillItem suhunAutoFillItem5 = list.get_Item(m);
				if (!_0024XFb.Contains(suhunAutoFillItem5) && _0024UlB(suhunAutoFillItem4, suhunAutoFillItem5))
				{
					_0024XFb.set_Item(l, suhunAutoFillItem5);
					_0024vlB(suhunAutoFillItem4, suhunAutoFillItem5);
					break;
				}
			}
		}
	}

	private int _0024ulB()
	{
		int num = 0;
		foreach (KeyValuePair<PropertiesId, int> item in _0024WFb)
		{
			num += item.Value;
		}
		return num;
	}

	private bool _0024UlB(SuhunAutoFillItem _1, SuhunAutoFillItem _1, SuhunAutoFillItem _1 = null)
	{
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(_0024WFb);
		foreach (PropertiesId property in _1.Properties)
		{
			if (_0024YFb.Contains(property) && dictionary.TryGetValue(property, out var value))
			{
				dictionary.set_Item(property, value - 1);
			}
		}
		if (_1 != null)
		{
			foreach (PropertiesId property2 in _1.Properties)
			{
				if (_0024YFb.Contains(property2))
				{
					dictionary.TryGetValue(property2, out var value2);
					dictionary.set_Item(property2, value2 + 1);
				}
			}
		}
		if (_1 != null)
		{
			foreach (PropertiesId property3 in _1.Properties)
			{
				if (_0024YFb.Contains(property3))
				{
					dictionary.TryGetValue(property3, out var value3);
					dictionary.set_Item(property3, value3 + 1);
				}
			}
		}
		return _0024zlB(dictionary);
	}

	private void _0024vlB(SuhunAutoFillItem _1, SuhunAutoFillItem _1, SuhunAutoFillItem _1 = null)
	{
		_0024ylB(_1);
		if (_1 != null)
		{
			_0024XlB(_1);
		}
		if (_1 != null)
		{
			_0024XlB(_1);
		}
	}

	private int _0024VlB(SuhunAutoFillItem _1, SuhunAutoFillItem _1)
	{
		if (_1.MatchPropertyCount != _1.MatchPropertyCount)
		{
			return _1.MatchPropertyCount - _1.MatchPropertyCount;
		}
		return (int)(_1.SoulItem.InstanceId - _1.SoulItem.InstanceId);
	}

	private void _0024wlB(List<SoulItemInfo> _1, List<SoulItemInfo> _1)
	{
		_0024wFb.Clear();
		_0024xFb.Clear();
		_0024VFb.Clear();
		foreach (SoulItemInfo item in _1)
		{
			SuhunAutoFillItem suhunAutoFillItem = new SuhunAutoFillItem(item, _0024WlB(item));
			suhunAutoFillItem._0024slB(_0024xlB(suhunAutoFillItem));
			_0024wFb.Add(suhunAutoFillItem);
			_0024xFb.Add(suhunAutoFillItem);
			if (_1.Contains(item))
			{
				_0024VFb.Add(suhunAutoFillItem);
			}
		}
	}

	private int _0024WlB(SoulItemInfo _1)
	{
		int num = 0;
		foreach (CommonPropertyInfo advanceProperty in _1.AdvanceProperties)
		{
			if (_0024YFb.Contains(advanceProperty.Id))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024xlB(SuhunAutoFillItem _1)
	{
		int num = _1.MatchPropertyCount * 1000;
		int num2 = 0;
		foreach (PropertiesId property in _1.Properties)
		{
			int num3 = _0024YlB(property);
			num2 = ((num3 >= _0024zFb) ? (num2 + 1000) : (num2 + num3 * 100));
		}
		return num - num2;
	}

	private void _0024XlB(SuhunAutoFillItem _1)
	{
		foreach (PropertiesId property in _1.Properties)
		{
			if (_0024YFb.Contains(property))
			{
				_0024WFb.set_Item(property, _0024YlB(property) + 1);
			}
		}
	}

	private void _0024ylB(SuhunAutoFillItem _1)
	{
		foreach (PropertiesId property in _1.Properties)
		{
			if (_0024YFb.Contains(property))
			{
				_0024WFb.set_Item(property, Math.Max(0, _0024YlB(property) - 1));
			}
		}
	}

	private int _0024YlB(PropertiesId _1)
	{
		_0024WFb.TryGetValue(_1, out var value);
		return value;
	}

	private bool _0024zlB(Dictionary<PropertiesId, int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			if (item.Value < _0024zFb)
			{
				return false;
			}
		}
		return true;
	}

	private void _0024ZlB()
	{
		foreach (SuhunAutoFillItem item in _0024xFb)
		{
			item._0024slB(_0024xlB(item));
		}
		_0024wFb.RebuildHeap();
	}
}
