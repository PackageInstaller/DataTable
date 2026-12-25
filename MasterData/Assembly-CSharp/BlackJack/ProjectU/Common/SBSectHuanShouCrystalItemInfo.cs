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
	private ConfigDataSBSectHuanShouCrystalInfo _0024Rz;

	[JsonIgnore]
	public ConfigDataSBSectHuanShouCrystalInfo Config
	{
		get
		{
			if (_0024Rz == null)
			{
				_0024Rz = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(m_itemId);
			}
			return _0024Rz;
		}
	}

	public SBSectHuanShouCrystalItemInfo(ItemType p1, int p2, long p3)
		: base(p1, p2, p3)
	{
		InstanceInfo.CrystalId = p2;
	}

	public override BagItem _0024fid()
	{
		SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = new SBSectHuanShouCrystalItemInfo(m_type, m_itemId, InstanceId);
		sBSectHuanShouCrystalItemInfo.IsLocked = IsLocked;
		if (InstanceInfo != null)
		{
			sBSectHuanShouCrystalItemInfo.InstanceInfo = InstanceInfo._0024emb();
		}
		return sBSectHuanShouCrystalItemInfo;
	}

	public override string _0024Fid(Dictionary<string, object> p1 = null)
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
		if (p1 != null && p1.Count > 0)
		{
			foreach (KeyValuePair<string, object> item in p1)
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
