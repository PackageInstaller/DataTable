using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class InstanceBagItem : BagItem
{
	public InstanceBagItem()
	{
		IsLocked = false;
	}

	public InstanceBagItem(ItemType _1, int _1, long _1)
		: base(_1, _1, 1)
	{
		InstanceId = _1;
		IsLocked = false;
	}

	public override BagItem _0024bCd()
	{
		return new InstanceBagItem(m_type, m_itemId, InstanceId);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is InstanceBagItem instanceBagItem))
		{
			return false;
		}
		if (InstanceId != instanceBagItem.InstanceId)
		{
			return false;
		}
		if (m_type != instanceBagItem.m_type)
		{
			return false;
		}
		if (m_count != instanceBagItem.m_count)
		{
			return false;
		}
		if (m_itemId != instanceBagItem.m_itemId)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public virtual string _0024BCd(Dictionary<string, object> _1 = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("realid", (object)InstanceId);
		dictionary.set_Item("level", (object)0);
		if (_1 != null && _1.Count > 0)
		{
			foreach (KeyValuePair<string, object> item in _1)
			{
				string key = item.Key.ToLower();
				if (!dictionary.ContainsKey(key))
				{
					dictionary.set_Item(key, item.Value);
				}
			}
		}
		return JsonConvert.SerializeObject(dictionary);
	}
}
