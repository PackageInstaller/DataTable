using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class SoulItemInfo : InstanceBagItem
{
	[CompilerGenerated]
	private int _0024pz;

	[CompilerGenerated]
	private int _0024Pz;

	[CompilerGenerated]
	private int _0024qz;

	[CompilerGenerated]
	private bool _0024Qz;

	public int m_redefineLockPropertyId = -1;

	public List<CommonPropertyInfo> AdvanceProperties = new List<CommonPropertyInfo>();

	[JsonIgnore]
	private ConfigDataSoulStoneInfo _0024rz;

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024pz;
		}
		[CompilerGenerated]
		set
		{
			_0024pz = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024Pz;
		}
		[CompilerGenerated]
		set
		{
			_0024Pz = value;
		}
	}

	public int Label
	{
		[CompilerGenerated]
		get
		{
			return _0024qz;
		}
		[CompilerGenerated]
		set
		{
			_0024qz = value;
		}
	}

	public bool PreDiscard
	{
		[CompilerGenerated]
		get
		{
			return _0024Qz;
		}
		[CompilerGenerated]
		set
		{
			_0024Qz = value;
		}
	}

	public int RedefineLockPropertyId => m_redefineLockPropertyId;

	[JsonIgnore]
	public ConfigDataSoulStoneInfo Config
	{
		get
		{
			if (_0024rz == null)
			{
				_0024rz = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(m_itemId);
			}
			return _0024rz;
		}
	}

	public SoulItemInfo()
	{
		Level = 1;
		Exp = 0;
		PreDiscard = false;
		m_redefineLockPropertyId = -1;
	}

	public SoulItemInfo(ItemType p1, int p2, long p3)
		: base(p1, p2, p3)
	{
		Level = 1;
		Exp = 0;
		PreDiscard = false;
	}

	public SoulItemInfo(ItemType p1, int p2, long p3, int p4)
		: base(p1, p2, p3)
	{
		Level = p4;
		Exp = 0;
		PreDiscard = false;
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is SoulItemInfo soulItemInfo))
		{
			return false;
		}
		if (m_itemId != soulItemInfo.m_itemId || InstanceId != soulItemInfo.InstanceId || Level != soulItemInfo.Level || Exp != soulItemInfo.Exp || PreDiscard != soulItemInfo.PreDiscard)
		{
			return false;
		}
		if (AdvanceProperties.Count != soulItemInfo.AdvanceProperties.Count)
		{
			return false;
		}
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(Level);
		for (int i = 0; i < AdvanceProperties.Count; i++)
		{
			int num = 0;
			int num2 = 0;
			if (configDataSoulLevelInfo.UnlockCount > i)
			{
				num = AdvanceProperties.get_Item(i).Value;
				num2 = soulItemInfo.AdvanceProperties.get_Item(i).Value;
			}
			if (AdvanceProperties.get_Item(i).Id != soulItemInfo.AdvanceProperties.get_Item(i).Id || num != num2)
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string _0024Fid(Dictionary<string, object> p1 = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("realid", (object)InstanceId);
		dictionary.set_Item("level", (object)Level);
		dictionary.set_Item("properties", (object)AdvanceProperties);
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

	public bool _0024bEb()
	{
		if (!ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(ItemConfig.Rarity))
		{
			DebugUtility._0024WDb("soul id:{0} instanceId:{1} rarity:{2}", m_itemId, InstanceId, ItemConfig.Rarity);
			return true;
		}
		int levelLimit = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(ItemConfig.Rarity).LevelLimit;
		return Level >= levelLimit;
	}

	public override BagItem _0024fid()
	{
		SoulItemInfo soulItemInfo = new SoulItemInfo(m_type, m_itemId, InstanceId, Level);
		soulItemInfo.IsLocked = IsLocked;
		soulItemInfo.Exp = Exp;
		soulItemInfo.PreDiscard = PreDiscard;
		soulItemInfo.m_redefineLockPropertyId = m_redefineLockPropertyId;
		soulItemInfo.Label = Label;
		soulItemInfo.AdvanceProperties = new List<CommonPropertyInfo>();
		foreach (CommonPropertyInfo advanceProperty in AdvanceProperties)
		{
			soulItemInfo.AdvanceProperties.Add(new CommonPropertyInfo
			{
				Id = advanceProperty.Id,
				Value = advanceProperty.Value
			});
		}
		return soulItemInfo;
	}

	public override string ToString()
	{
		string text = base.ToString();
		text = text + " Lv:" + Level + " Exp:" + Exp + "\n";
		if (AdvanceProperties != null && AdvanceProperties.Count > 0)
		{
			foreach (CommonPropertyInfo advanceProperty in AdvanceProperties)
			{
				text = text + " PropertyId:" + advanceProperty.Id.ToString() + " Value:" + advanceProperty.Value + "\n";
			}
		}
		return text;
	}
}
