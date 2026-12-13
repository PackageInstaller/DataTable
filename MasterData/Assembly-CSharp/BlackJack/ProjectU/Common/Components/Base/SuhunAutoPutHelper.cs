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

	private static int _0024UHb = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);

	private readonly List<SuhunAutoFillItem> _0024vHb = new List<SuhunAutoFillItem>();

	private readonly BinaryMinHeap<SuhunAutoFillItem> _0024VHb = new BinaryMinHeap<SuhunAutoFillItem>(_0024UHb, _0024zHb);

	private readonly Dictionary<PropertiesId, int> _0024wHb = new Dictionary<PropertiesId, int>();

	private readonly List<SuhunAutoFillItem> _0024WHb = new List<SuhunAutoFillItem>();

	private readonly List<SuhunAutoFillItem> _0024xHb = new List<SuhunAutoFillItem>();

	private readonly List<SoulItemInfo> _0024XHb = new List<SoulItemInfo>();

	private readonly List<PropertiesId> _0024yHb = new List<PropertiesId>();

	private int _0024YHb;

	private static readonly MacComparer<SuhunAutoFillItem> _0024zHb = new MacComparer<SuhunAutoFillItem>();

	public void _0024RmB(List<SoulItemInfo> _1, List<SoulItemInfo> _1, List<PropertiesId> _1, int _1)
	{
		_0024yHb.Clear();
		_0024yHb.AddRange(_1);
		List<SoulItemInfo> list = new List<SoulItemInfo>(_1);
		list.AddRange(_1);
		_0024wHb.Clear();
		foreach (PropertiesId item in _0024yHb)
		{
			_0024wHb.set_Item(item, 0);
		}
		_0024YHb = _1;
		_0024vmB(list, _1);
		_0024xHb.Clear();
	}

	public List<SoulItemInfo> _0024smB(int _1)
	{
		while (!_0024VHb.IsEmpty && _0024xHb.Count < _1 && !_0024ymB(_0024wHb))
		{
			SuhunAutoFillItem suhunAutoFillItem = _0024VHb.ExtractMin();
			if (!_0024xHb.Contains(suhunAutoFillItem))
			{
				_0024xHb.Add(suhunAutoFillItem);
				_0024WmB(suhunAutoFillItem);
				_0024YmB();
			}
		}
		if (_0024ymB(_0024wHb))
		{
			_0024SmB(_1);
		}
		_0024xHb.Sort((SuhunAutoFillItem suhunAutoFillItem2, SuhunAutoFillItem suhunAutoFillItem3) => (int)((suhunAutoFillItem2.MatchPropertyCount != suhunAutoFillItem3.MatchPropertyCount) ? (suhunAutoFillItem3.MatchPropertyCount - suhunAutoFillItem2.MatchPropertyCount) : (suhunAutoFillItem3.SoulItem.InstanceId - suhunAutoFillItem2.SoulItem.InstanceId)));
		_0024XHb.Clear();
		foreach (SuhunAutoFillItem item in _0024xHb)
		{
			_0024XHb.Add(item.SoulItem);
		}
		return _0024XHb;
	}

	private void _0024SmB(int _1)
	{
		int num = _0024xHb.Count;
		if (num == 0)
		{
			return;
		}
		_0024vHb.Sort(_0024zHb);
		List<SuhunAutoFillItem> list = _0024vHb;
		for (int i = 0; i < num; i++)
		{
			if (num >= _1)
			{
				break;
			}
			SuhunAutoFillItem suhunAutoFillItem = _0024xHb.get_Item(i);
			KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem> keyValuePair = new KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem>(null, null);
			for (int j = 0; j < list.Count; j++)
			{
				SuhunAutoFillItem suhunAutoFillItem2 = list.get_Item(j);
				if (suhunAutoFillItem2 == null || _0024xHb.Contains(suhunAutoFillItem2))
				{
					continue;
				}
				SuhunAutoFillItem suhunAutoFillItem3;
				for (int k = j + 1; k < list.Count; k++)
				{
					suhunAutoFillItem3 = list.get_Item(k);
					if (suhunAutoFillItem3 != null && !_0024xHb.Contains(suhunAutoFillItem3) && !suhunAutoFillItem2.Equals(suhunAutoFillItem3) && _0024TmB(suhunAutoFillItem, suhunAutoFillItem2, suhunAutoFillItem3))
					{
						keyValuePair = new KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem>(suhunAutoFillItem2, suhunAutoFillItem3);
						break;
					}
				}
				suhunAutoFillItem2 = keyValuePair.Key;
				suhunAutoFillItem3 = keyValuePair.Value;
				if (suhunAutoFillItem2 != null)
				{
					_0024xHb.set_Item(i, suhunAutoFillItem2);
					_0024xHb.Add(suhunAutoFillItem3);
					num++;
					_0024umB(suhunAutoFillItem, suhunAutoFillItem2, suhunAutoFillItem3);
					break;
				}
			}
		}
		if (_0024tmB() == _0024yHb.Count * _0024YHb)
		{
			return;
		}
		for (int l = 0; l < num; l++)
		{
			SuhunAutoFillItem suhunAutoFillItem4 = _0024xHb.get_Item(l);
			if (suhunAutoFillItem4.MatchPropertyCount != _0024yHb.Count - 1)
			{
				continue;
			}
			for (int m = 0; m < list.Count; m++)
			{
				SuhunAutoFillItem suhunAutoFillItem5 = list.get_Item(m);
				if (!_0024xHb.Contains(suhunAutoFillItem5) && _0024TmB(suhunAutoFillItem4, suhunAutoFillItem5))
				{
					_0024xHb.set_Item(l, suhunAutoFillItem5);
					_0024umB(suhunAutoFillItem4, suhunAutoFillItem5);
					break;
				}
			}
		}
	}

	private int _0024tmB()
	{
		int num = 0;
		foreach (KeyValuePair<PropertiesId, int> item in _0024wHb)
		{
			num += item.Value;
		}
		return num;
	}

	private bool _0024TmB(SuhunAutoFillItem _1, SuhunAutoFillItem _1, SuhunAutoFillItem _1 = null)
	{
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(_0024wHb);
		foreach (PropertiesId property in _1.Properties)
		{
			if (_0024yHb.Contains(property) && dictionary.TryGetValue(property, out var value))
			{
				dictionary.set_Item(property, value - 1);
			}
		}
		if (_1 != null)
		{
			foreach (PropertiesId property2 in _1.Properties)
			{
				if (_0024yHb.Contains(property2))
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
				if (_0024yHb.Contains(property3))
				{
					dictionary.TryGetValue(property3, out var value3);
					dictionary.set_Item(property3, value3 + 1);
				}
			}
		}
		return _0024ymB(dictionary);
	}

	private void _0024umB(SuhunAutoFillItem _1, SuhunAutoFillItem _1, SuhunAutoFillItem _1 = null)
	{
		_0024xmB(_1);
		if (_1 != null)
		{
			_0024WmB(_1);
		}
		if (_1 != null)
		{
			_0024WmB(_1);
		}
	}

	private int _0024UmB(SuhunAutoFillItem _1, SuhunAutoFillItem _1)
	{
		if (_1.MatchPropertyCount != _1.MatchPropertyCount)
		{
			return _1.MatchPropertyCount - _1.MatchPropertyCount;
		}
		return (int)(_1.SoulItem.InstanceId - _1.SoulItem.InstanceId);
	}

	private void _0024vmB(List<SoulItemInfo> _1, List<SoulItemInfo> _1)
	{
		_0024VHb.Clear();
		_0024WHb.Clear();
		_0024vHb.Clear();
		foreach (SoulItemInfo item in _1)
		{
			SuhunAutoFillItem suhunAutoFillItem = new SuhunAutoFillItem(item, _0024VmB(item));
			suhunAutoFillItem._0024rmB(_0024wmB(suhunAutoFillItem));
			_0024VHb.Add(suhunAutoFillItem);
			_0024WHb.Add(suhunAutoFillItem);
			if (_1.Contains(item))
			{
				_0024vHb.Add(suhunAutoFillItem);
			}
		}
	}

	private int _0024VmB(SoulItemInfo _1)
	{
		int num = 0;
		foreach (CommonPropertyInfo advanceProperty in _1.AdvanceProperties)
		{
			if (_0024yHb.Contains(advanceProperty.Id))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024wmB(SuhunAutoFillItem _1)
	{
		int num = _1.MatchPropertyCount * 1000;
		int num2 = 0;
		foreach (PropertiesId property in _1.Properties)
		{
			int num3 = _0024XmB(property);
			num2 = ((num3 >= _0024YHb) ? (num2 + 1000) : (num2 + num3 * 100));
		}
		return num - num2;
	}

	private void _0024WmB(SuhunAutoFillItem _1)
	{
		foreach (PropertiesId property in _1.Properties)
		{
			if (_0024yHb.Contains(property))
			{
				_0024wHb.set_Item(property, _0024XmB(property) + 1);
			}
		}
	}

	private void _0024xmB(SuhunAutoFillItem _1)
	{
		foreach (PropertiesId property in _1.Properties)
		{
			if (_0024yHb.Contains(property))
			{
				_0024wHb.set_Item(property, Math.Max(0, _0024XmB(property) - 1));
			}
		}
	}

	private int _0024XmB(PropertiesId _1)
	{
		_0024wHb.TryGetValue(_1, out var value);
		return value;
	}

	private bool _0024ymB(Dictionary<PropertiesId, int> _1)
	{
		if (_1.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			if (item.Value < _0024YHb)
			{
				return false;
			}
		}
		return true;
	}

	private void _0024YmB()
	{
		foreach (SuhunAutoFillItem item in _0024WHb)
		{
			item._0024rmB(_0024wmB(item));
		}
		_0024VHb.RebuildHeap();
	}
}
