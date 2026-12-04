using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSignIn : BaseTable
{
	private readonly Dictionary<int, SignIn> _dataMap;

	private readonly List<SignIn> _dataList;

	public Dictionary<int, SignIn> DataMap => _dataMap;

	public List<SignIn> DataList => _dataList;

	public SignIn this[int key] => _dataMap[key];

	public TbSignIn(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, SignIn>();
		_dataList = new List<SignIn>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SignIn signIn = SignIn.DeserializeSignIn(_buf);
			_dataList.Add(signIn);
			_dataMap.Add(signIn.Id, signIn);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public SignIn GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SignIn Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SignIn data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
