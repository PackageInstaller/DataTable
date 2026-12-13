using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SBSectHuanShouCrystalItemInfo : InstanceBagItem
{
	public SBSectHuanShouCrystalInfo InstanceInfo = new SBSectHuanShouCrystalInfo();

	[JsonIgnore]
	private ConfigDataSBSectHuanShouCrystalInfo _0024bz;

	[JsonIgnore]
	public ConfigDataSBSectHuanShouCrystalInfo Config
	{
		get
		{
			if (_0024bz == null)
			{
				_0024bz = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(m_itemId);
			}
			return _0024bz;
		}
	}

	public SBSectHuanShouCrystalItemInfo(ItemType _1, int _1, long _1)
		: base(_1, _1, _1)
	{
		InstanceInfo.CrystalId = _1;
	}

	public override BagItem _0024dhd()
	{
		SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = new SBSectHuanShouCrystalItemInfo(m_type, m_itemId, InstanceId);
		sBSectHuanShouCrystalItemInfo.IsLocked = IsLocked;
		if (InstanceInfo != null)
		{
			sBSectHuanShouCrystalItemInfo.InstanceInfo = InstanceInfo._0024ylb();
		}
		return sBSectHuanShouCrystalItemInfo;
	}

	public override string _0024Dhd(Dictionary<string, object> _1 = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("realid", (object)InstanceId);
		if (InstanceInfo != null)
		{
			dictionary.set_Item("level", (object)ConfigDataSBSectHuanShouCrystalStrengthenInfo.GetLevelByExp(InstanceInfo.TotalExp));
			dictionary.set_Item("properties", (object)InstanceInfo.TermList);
		}
		else
		{
			dictionary.set_Item("level", (object)0);
			dictionary.set_Item("properties", (object)null);
		}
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
