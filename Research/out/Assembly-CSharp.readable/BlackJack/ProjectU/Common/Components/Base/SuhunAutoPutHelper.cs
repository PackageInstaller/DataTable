using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SuhunAutoPutHelper
{
	private class MacComparer<T> : Comparer<T> where T : IComparable<T>
	{
		public override int Compare(T p1, T p2)
		{
			return p2.CompareTo(p1);
		}
	}

	private static int _0024sib = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BagTotalCapacity);

	private readonly List<SuhunAutoFillItem> _0024Sib = new List<SuhunAutoFillItem>();

	private readonly BinaryMinHeap<SuhunAutoFillItem> _0024tib = new BinaryMinHeap<SuhunAutoFillItem>(_0024sib, _0024Wib);

	private readonly Dictionary<PropertiesId, int> _0024Tib = new Dictionary<PropertiesId, int>();

	private readonly List<SuhunAutoFillItem> _0024uib = new List<SuhunAutoFillItem>();

	private readonly List<SuhunAutoFillItem> _0024Uib = new List<SuhunAutoFillItem>();

	private readonly List<SoulItemInfo> _0024vib = new List<SoulItemInfo>();

	private readonly List<PropertiesId> _0024Vib = new List<PropertiesId>();

	private int _0024wib;

	private static readonly MacComparer<SuhunAutoFillItem> _0024Wib = new MacComparer<SuhunAutoFillItem>();

	public void _0024anB(List<SoulItemInfo> p1, List<SoulItemInfo> p2, List<PropertiesId> p3, int p4)
	{
		_0024Vib.Clear();
		_0024Vib.AddRange(p3);
		List<SoulItemInfo> list = new List<SoulItemInfo>(p1);
		list.AddRange(p2);
		_0024Tib.Clear();
		foreach (PropertiesId item in _0024Vib)
		{
			_0024Tib.set_Item(item, 0);
		}
		_0024wib = p4;
		_0024DnB(list, p2);
		_0024Uib.Clear();
	}

	public List<SoulItemInfo> _0024AnB(int p1)
	{
		while (!_0024tib.IsEmpty && _0024Uib.Count < p1 && !_0024GnB(_0024Tib))
		{
			SuhunAutoFillItem suhunAutoFillItem = _0024tib.ExtractMin();
			if (!_0024Uib.Contains(suhunAutoFillItem))
			{
				_0024Uib.Add(suhunAutoFillItem);
				_0024fnB(suhunAutoFillItem);
				_0024hnB();
			}
		}
		if (_0024GnB(_0024Tib))
		{
			_0024bnB(p1);
		}
		_0024Uib.Sort((SuhunAutoFillItem suhunAutoFillItem2, SuhunAutoFillItem suhunAutoFillItem3) => (int)((suhunAutoFillItem2.MatchPropertyCount != suhunAutoFillItem3.MatchPropertyCount) ? (suhunAutoFillItem3.MatchPropertyCount - suhunAutoFillItem2.MatchPropertyCount) : (suhunAutoFillItem3.SoulItem.InstanceId - suhunAutoFillItem2.SoulItem.InstanceId)));
		_0024vib.Clear();
		foreach (SuhunAutoFillItem item in _0024Uib)
		{
			_0024vib.Add(item.SoulItem);
		}
		return _0024vib;
	}

	private void _0024bnB(int p1)
	{
		int num = _0024Uib.Count;
		if (num == 0)
		{
			return;
		}
		_0024Sib.Sort(_0024Wib);
		List<SuhunAutoFillItem> list = _0024Sib;
		for (int i = 0; i < num; i++)
		{
			if (num >= p1)
			{
				break;
			}
			SuhunAutoFillItem p2 = _0024Uib.get_Item(i);
			KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem> keyValuePair = new KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem>(null, null);
			for (int j = 0; j < list.Count; j++)
			{
				SuhunAutoFillItem suhunAutoFillItem = list.get_Item(j);
				if (suhunAutoFillItem == null || _0024Uib.Contains(suhunAutoFillItem))
				{
					continue;
				}
				SuhunAutoFillItem suhunAutoFillItem2;
				for (int k = j + 1; k < list.Count; k++)
				{
					suhunAutoFillItem2 = list.get_Item(k);
					if (suhunAutoFillItem2 != null && !_0024Uib.Contains(suhunAutoFillItem2) && !suhunAutoFillItem.Equals(suhunAutoFillItem2) && _0024cnB(p2, suhunAutoFillItem, suhunAutoFillItem2))
					{
						keyValuePair = new KeyValuePair<SuhunAutoFillItem, SuhunAutoFillItem>(suhunAutoFillItem, suhunAutoFillItem2);
						break;
					}
				}
				suhunAutoFillItem = keyValuePair.Key;
				suhunAutoFillItem2 = keyValuePair.Value;
				if (suhunAutoFillItem != null)
				{
					_0024Uib.set_Item(i, suhunAutoFillItem);
					_0024Uib.Add(suhunAutoFillItem2);
					num++;
					_0024CnB(p2, suhunAutoFillItem, suhunAutoFillItem2);
					break;
				}
			}
		}
		if (_0024BnB() == _0024Vib.Count * _0024wib)
		{
			return;
		}
		for (int l = 0; l < num; l++)
		{
			SuhunAutoFillItem suhunAutoFillItem3 = _0024Uib.get_Item(l);
			if (suhunAutoFillItem3.MatchPropertyCount != _0024Vib.Count - 1)
			{
				continue;
			}
			for (int m = 0; m < list.Count; m++)
			{
				SuhunAutoFillItem suhunAutoFillItem4 = list.get_Item(m);
				if (!_0024Uib.Contains(suhunAutoFillItem4) && _0024cnB(suhunAutoFillItem3, suhunAutoFillItem4))
				{
					_0024Uib.set_Item(l, suhunAutoFillItem4);
					_0024CnB(suhunAutoFillItem3, suhunAutoFillItem4);
					break;
				}
			}
		}
	}

	private int _0024BnB()
	{
		int num = 0;
		foreach (KeyValuePair<PropertiesId, int> item in _0024Tib)
		{
			num += item.Value;
		}
		return num;
	}

	private bool _0024cnB(SuhunAutoFillItem p1, SuhunAutoFillItem p2, SuhunAutoFillItem p3 = null)
	{
		Dictionary<PropertiesId, int> dictionary = new Dictionary<PropertiesId, int>(_0024Tib);
		foreach (PropertiesId property in p1.Properties)
		{
			if (_0024Vib.Contains(property) && dictionary.TryGetValue(property, out var value))
			{
				dictionary.set_Item(property, value - 1);
			}
		}
		if (p2 != null)
		{
			foreach (PropertiesId property2 in p2.Properties)
			{
				if (_0024Vib.Contains(property2))
				{
					dictionary.TryGetValue(property2, out var value2);
					dictionary.set_Item(property2, value2 + 1);
				}
			}
		}
		if (p3 != null)
		{
			foreach (PropertiesId property3 in p3.Properties)
			{
				if (_0024Vib.Contains(property3))
				{
					dictionary.TryGetValue(property3, out var value3);
					dictionary.set_Item(property3, value3 + 1);
				}
			}
		}
		return _0024GnB(dictionary);
	}

	private void _0024CnB(SuhunAutoFillItem p1, SuhunAutoFillItem p2, SuhunAutoFillItem p3 = null)
	{
		_0024FnB(p1);
		if (p2 != null)
		{
			_0024fnB(p2);
		}
		if (p3 != null)
		{
			_0024fnB(p3);
		}
	}

	private int _0024dnB(SuhunAutoFillItem p1, SuhunAutoFillItem p2)
	{
		if (p1.MatchPropertyCount != p2.MatchPropertyCount)
		{
			return p2.MatchPropertyCount - p1.MatchPropertyCount;
		}
		return (int)(p2.SoulItem.InstanceId - p1.SoulItem.InstanceId);
	}

	private void _0024DnB(List<SoulItemInfo> p1, List<SoulItemInfo> p2)
	{
		_0024tib.Clear();
		_0024uib.Clear();
		_0024Sib.Clear();
		foreach (SoulItemInfo item in p1)
		{
			SuhunAutoFillItem suhunAutoFillItem = new SuhunAutoFillItem(item, _0024enB(item));
			suhunAutoFillItem._0024ZMB(_0024EnB(suhunAutoFillItem));
			_0024tib.Add(suhunAutoFillItem);
			_0024uib.Add(suhunAutoFillItem);
			if (p2.Contains(item))
			{
				_0024Sib.Add(suhunAutoFillItem);
			}
		}
	}

	private int _0024enB(SoulItemInfo p1)
	{
		int num = 0;
		foreach (CommonPropertyInfo advanceProperty in p1.AdvanceProperties)
		{
			if (_0024Vib.Contains(advanceProperty.Id))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024EnB(SuhunAutoFillItem p1)
	{
		int num = p1.MatchPropertyCount * 1000;
		int num2 = 0;
		foreach (PropertiesId property in p1.Properties)
		{
			int num3 = _0024gnB(property);
			num2 = ((num3 >= _0024wib) ? (num2 + 1000) : (num2 + num3 * 100));
		}
		return num - num2;
	}

	private void _0024fnB(SuhunAutoFillItem p1)
	{
		foreach (PropertiesId property in p1.Properties)
		{
			if (_0024Vib.Contains(property))
			{
				_0024Tib.set_Item(property, _0024gnB(property) + 1);
			}
		}
	}

	private void _0024FnB(SuhunAutoFillItem p1)
	{
		foreach (PropertiesId property in p1.Properties)
		{
			if (_0024Vib.Contains(property))
			{
				_0024Tib.set_Item(property, Math.Max(0, _0024gnB(property) - 1));
			}
		}
	}

	private int _0024gnB(PropertiesId p1)
	{
		_0024Tib.TryGetValue(p1, out var value);
		return value;
	}

	private bool _0024GnB(Dictionary<PropertiesId, int> p1)
	{
		if (p1.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<PropertiesId, int> item in p1)
		{
			if (item.Value < _0024wib)
			{
				return false;
			}
		}
		return true;
	}

	private void _0024hnB()
	{
		foreach (SuhunAutoFillItem item in _0024uib)
		{
			item._0024ZMB(_0024EnB(item));
		}
		_0024tib.RebuildHeap();
	}
}
