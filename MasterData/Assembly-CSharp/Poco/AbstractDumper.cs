using System.Collections.Generic;

namespace Poco;

public class AbstractDumper : IDumper
{
	public virtual AbstractNode getRoot()
	{
		return null;
	}

	public Dictionary<string, object> dumpHierarchy()
	{
		return dumpHierarchyImpl(getRoot(), _1: true);
	}

	public Dictionary<string, object> dumpHierarchy(bool _1)
	{
		return dumpHierarchyImpl(getRoot(), _1);
	}

	private Dictionary<string, object> dumpHierarchyImpl(AbstractNode _1, bool _1)
	{
		if (_1 == null)
		{
			return null;
		}
		Dictionary<string, object> value = _1.enumerateAttrs();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string value2 = (string)_1.getAttr("name");
		dictionary.Add("name", value2);
		dictionary.Add("payload", value);
		List<object> list = new List<object>();
		foreach (AbstractNode child in _1.getChildren())
		{
			if (!_1 || (bool)child.getAttr("visible"))
			{
				list.Add(dumpHierarchyImpl(child, _1));
			}
		}
		if (list.Count > 0)
		{
			dictionary.Add("children", list);
		}
		return dictionary;
	}

	public virtual List<float> getPortSize()
	{
		return null;
	}
}
