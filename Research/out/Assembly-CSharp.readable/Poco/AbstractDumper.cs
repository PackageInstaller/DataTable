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
		return dumpHierarchyImpl(getRoot(), p2: true);
	}

	public Dictionary<string, object> dumpHierarchy(bool p1)
	{
		return dumpHierarchyImpl(getRoot(), p1);
	}

	private Dictionary<string, object> dumpHierarchyImpl(AbstractNode p1, bool p2)
	{
		if (p1 == null)
		{
			return null;
		}
		Dictionary<string, object> value = p1.enumerateAttrs();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string value2 = (string)p1.getAttr("name");
		dictionary.Add("name", value2);
		dictionary.Add("payload", value);
		List<object> list = new List<object>();
		foreach (AbstractNode child in p1.getChildren())
		{
			if (!p2 || (bool)child.getAttr("visible"))
			{
				list.Add(dumpHierarchyImpl(child, p2));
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
