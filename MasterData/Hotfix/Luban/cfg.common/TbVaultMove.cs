using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbVaultMove : BaseTable
{
	private readonly Dictionary<int, VaultMove> _dataMap;

	private readonly List<VaultMove> _dataList;

	public Dictionary<int, VaultMove> DataMap => _dataMap;

	public List<VaultMove> DataList => _dataList;

	public VaultMove this[int key] => _dataMap[key];

	public TbVaultMove(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, VaultMove>();
		_dataList = new List<VaultMove>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			VaultMove vaultMove = VaultMove.DeserializeVaultMove(_buf);
			_dataList.Add(vaultMove);
			_dataMap.Add(vaultMove.Id, vaultMove);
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

	public VaultMove GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public VaultMove Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (VaultMove data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
