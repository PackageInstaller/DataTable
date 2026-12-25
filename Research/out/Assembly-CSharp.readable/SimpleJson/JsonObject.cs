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

	public object this[int p1] => GetAtIndex(_members, p1);

	public ICollection<string> Keys => _members.Keys;

	public ICollection<object> Values => _members.Values;

	public object this[string p1]
	{
		get
		{
			return _members.get_Item(p1);
		}
		set
		{
			_members.set_Item(p1, value);
		}
	}

	public int Count => _members.Count;

	public bool IsReadOnly => false;

	public JsonObject()
	{
		_members = new Dictionary<string, object>();
	}

	public JsonObject(IEqualityComparer<string> p1)
	{
		_members = new Dictionary<string, object>(p1);
	}

	internal static object GetAtIndex(IDictionary<string, object> p1, int p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (p2 >= p1.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = 0;
		foreach (KeyValuePair<string, object> item in p1)
		{
			if (num++ == p2)
			{
				return item.Value;
			}
		}
		return null;
	}

	public void Add(string p1, object p2)
	{
		_members.Add(p1, p2);
	}

	public bool ContainsKey(string p1)
	{
		return _members.ContainsKey(p1);
	}

	public bool Remove(string p1)
	{
		return _members.Remove(p1);
	}

	public bool TryGetValue(string p1, out object p2)
	{
		return _members.TryGetValue(p1, out p2);
	}

	public void Add(KeyValuePair<string, object> p1)
	{
		_members.Add(p1.Key, p1.Value);
	}

	public void Clear()
	{
		_members.Clear();
	}

	public bool Contains(KeyValuePair<string, object> p1)
	{
		if (_members.ContainsKey(p1.Key))
		{
			return _members.get_Item(p1.Key) == p1.Value;
		}
		return false;
	}

	public void CopyTo(KeyValuePair<string, object>[] p1, int p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("array");
		}
		int num = Count;
		using IEnumerator<KeyValuePair<string, object>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, object> current = enumerator.Current;
			p1[p2++] = current;
			if (--num <= 0)
			{
				break;
			}
		}
	}

	public bool Remove(KeyValuePair<string, object> p1)
	{
		return _members.Remove(p1.Key);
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
