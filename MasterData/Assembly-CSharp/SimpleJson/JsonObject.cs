using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace SimpleJson;

[GeneratedCode("simple-json", "1.0.0")]
[EditorBrowsable(EditorBrowsableState.Never)]
public class JsonObject : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	private readonly Dictionary<string, object> _members;

	public object this[int _1] => GetAtIndex(_members, _1);

	public ICollection<string> Keys => _members.Keys;

	public ICollection<object> Values => _members.Values;

	public object this[string _1]
	{
		get
		{
			return _members.get_Item(_1);
		}
		set
		{
			_members.set_Item(_1, value);
		}
	}

	public int Count => _members.Count;

	public bool IsReadOnly => false;

	public JsonObject()
	{
		_members = new Dictionary<string, object>();
	}

	public JsonObject(IEqualityComparer<string> _1)
	{
		_members = new Dictionary<string, object>(_1);
	}

	internal static object GetAtIndex(IDictionary<string, object> _1, int _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (_1 >= _1.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = 0;
		foreach (KeyValuePair<string, object> item in _1)
		{
			if (num++ == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void Add(string _1, object _1)
	{
		_members.Add(_1, _1);
	}

	public bool ContainsKey(string _1)
	{
		return _members.ContainsKey(_1);
	}

	public bool Remove(string _1)
	{
		return _members.Remove(_1);
	}

	public bool TryGetValue(string _1, out object _1)
	{
		return _members.TryGetValue(_1, out _1);
	}

	public void Add(KeyValuePair<string, object> _1)
	{
		_members.Add(_1.Key, _1.Value);
	}

	public void Clear()
	{
		_members.Clear();
	}

	public bool Contains(KeyValuePair<string, object> _1)
	{
		if (_members.ContainsKey(_1.Key))
		{
			return _members.get_Item(_1.Key) == _1.Value;
		}
		return false;
	}

	public void CopyTo(KeyValuePair<string, object>[] _1, int _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("array");
		}
		int num = Count;
		using IEnumerator<KeyValuePair<string, object>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, object> current = enumerator.Current;
			_1[_1++] = current;
			if (--num <= 0)
			{
				break;
			}
		}
	}

	public bool Remove(KeyValuePair<string, object> _1)
	{
		return _members.Remove(_1.Key);
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return _members.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _members.GetEnumerator();
	}

	public override string ToString()
	{
		return SimpleJson.SerializeObject(this);
	}
}
