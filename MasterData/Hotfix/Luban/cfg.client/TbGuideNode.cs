using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbGuideNode : BaseTable
{
	private readonly Dictionary<int, GuideNode> _dataMap;

	private readonly List<GuideNode> _dataList;

	public Dictionary<int, GuideNode> DataMap => _dataMap;

	public List<GuideNode> DataList => _dataList;

	public GuideNode this[int key] => _dataMap[key];

	public TbGuideNode(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, GuideNode>();
		_dataList = new List<GuideNode>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			GuideNode guideNode = GuideNode.DeserializeGuideNode(_buf);
			_dataList.Add(guideNode);
			_dataMap.Add(guideNode.ID, guideNode);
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

	public GuideNode GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public GuideNode Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GuideNode data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
