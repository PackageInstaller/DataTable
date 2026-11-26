using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DNAConverterList
{
	[SerializeField]
	private List<UnityEngine.Object> _converters = new List<UnityEngine.Object>();

	public IDNAConverter this[int key]
	{
		get
		{
			if (_converters.get_Item(key) is IDNAConverter)
			{
				return _converters.get_Item(key) as IDNAConverter;
			}
			return null;
		}
		set
		{
			_converters.set_Item(key, value as UnityEngine.Object);
		}
	}

	public int Length
	{
		get
		{
			Validate();
			return _converters.Count;
		}
	}

	public int Count
	{
		get
		{
			Validate();
			return _converters.Count;
		}
	}

	public DNAConverterList()
	{
	}

	public DNAConverterList(DNAConverterList other)
	{
		other.Validate();
		_converters = new List<UnityEngine.Object>(other._converters);
	}

	public DNAConverterList(IDNAConverter[] dnaConverters)
	{
		_converters.Clear();
		for (int i = 0; i < dnaConverters.Length; i++)
		{
			_converters.Add(dnaConverters[i] as UnityEngine.Object);
		}
	}

	public DNAConverterList(List<IDNAConverter> dnaConverters)
	{
		_converters.Clear();
		for (int i = 0; i < dnaConverters.Count; i++)
		{
			_converters.Add(dnaConverters.get_Item(i) as UnityEngine.Object);
		}
	}

	private void Validate()
	{
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		for (int i = 0; i < _converters.Count; i++)
		{
			if (_converters.get_Item(i) is IDNAConverter)
			{
				list.Add(_converters.get_Item(i));
			}
		}
		_converters = list;
	}

	public void Add(UnityEngine.Object converter)
	{
		if (!(converter == null))
		{
			if (converter.GetType() == typeof(GameObject))
			{
				IDNAConverter component = (converter as GameObject).GetComponent<IDNAConverter>();
				converter = ((component == null) ? null : (component as UnityEngine.Object));
			}
			if (converter is IDNAConverter && !_converters.Contains(converter))
			{
				_converters.Add(converter);
			}
		}
	}

	public void Remove(UnityEngine.Object converter)
	{
		if (!(converter == null))
		{
			if (converter.GetType() == typeof(GameObject))
			{
				IDNAConverter component = (converter as GameObject).GetComponent<IDNAConverter>();
				converter = ((component == null) ? null : (component as UnityEngine.Object));
			}
			if (_converters.Contains(converter))
			{
				_converters.Remove(converter);
			}
		}
	}

	public void Add(IDNAConverter converter)
	{
		if (converter != null && !_converters.Contains(converter as UnityEngine.Object))
		{
			_converters.Add(converter as UnityEngine.Object);
		}
	}

	public void Remove(IDNAConverter converter)
	{
		if (converter != null && _converters.Contains(converter as UnityEngine.Object))
		{
			_converters.Remove(converter as UnityEngine.Object);
		}
	}

	public void AddRange(IEnumerable<IDNAConverter> converters)
	{
		foreach (IDNAConverter converter in converters)
		{
			Add(converter);
		}
	}

	public bool Contains(UnityEngine.Object converter)
	{
		if (converter == null)
		{
			return false;
		}
		if (converter.GetType() == typeof(GameObject))
		{
			IDNAConverter component = (converter as GameObject).GetComponent<IDNAConverter>();
			converter = ((component == null) ? null : (component as UnityEngine.Object));
		}
		if (converter == null)
		{
			return false;
		}
		return _converters.Contains(converter);
	}

	public bool Contains(IDNAConverter converter)
	{
		if (converter == null)
		{
			return false;
		}
		return _converters.Contains(converter as UnityEngine.Object);
	}

	public bool Contains(DnaConverterBehaviour converter)
	{
		if (converter == null)
		{
			return false;
		}
		for (int i = 0; i < _converters.Count; i++)
		{
			if (_converters.get_Item(i) is DnaConverterBehaviour && _converters.get_Item(i) == converter)
			{
				return true;
			}
		}
		return false;
	}

	public void Clear()
	{
		_converters.Clear();
	}

	public int IndexOf(UnityEngine.Object converter)
	{
		if (converter == null)
		{
			return -1;
		}
		if (converter.GetType() == typeof(GameObject))
		{
			IDNAConverter component = (converter as GameObject).GetComponent<IDNAConverter>();
			converter = ((component == null) ? null : (component as UnityEngine.Object));
		}
		Validate();
		for (int i = 0; i < _converters.Count; i++)
		{
			if (_converters.get_Item(i) == converter)
			{
				return i;
			}
		}
		return -1;
	}

	public int IndexOf(IDNAConverter converter)
	{
		if (converter == null)
		{
			return -1;
		}
		Validate();
		for (int i = 0; i < _converters.Count; i++)
		{
			if (_converters.get_Item(i) == converter as UnityEngine.Object)
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, IDNAConverter converter)
	{
		if (converter != null)
		{
			_converters.Insert(index, converter as UnityEngine.Object);
		}
	}

	public void InsertRange(int index, IEnumerable<IDNAConverter> converters)
	{
		List<UnityEngine.Object> list = new List<UnityEngine.Object>();
		foreach (IDNAConverter converter in converters)
		{
			if (converter != null)
			{
				list.Add(converter as UnityEngine.Object);
			}
		}
		_converters.InsertRange(index, list);
	}

	public void RemoveAt(int index)
	{
		_converters.RemoveAt(index);
	}

	public void RemoveRange(int index, int count)
	{
		_converters.RemoveRange(index, count);
	}

	public bool Replace(IDNAConverter oldConverter, IDNAConverter newConverter)
	{
		if (oldConverter == null || newConverter == null)
		{
			return false;
		}
		int num = _converters.IndexOf(oldConverter as UnityEngine.Object);
		if (num != -1)
		{
			_converters.set_Item(num, newConverter as UnityEngine.Object);
			return true;
		}
		return false;
	}

	public IDNAConverter[] ToArray()
	{
		Validate();
		IDNAConverter[] array = new IDNAConverter[_converters.Count];
		for (int i = 0; i < _converters.Count; i++)
		{
			array[i] = _converters.get_Item(i) as IDNAConverter;
		}
		return array;
	}
}
