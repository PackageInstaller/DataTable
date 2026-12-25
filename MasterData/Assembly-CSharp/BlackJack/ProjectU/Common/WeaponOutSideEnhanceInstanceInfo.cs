using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class WeaponOutSideEnhanceInstanceInfo
{
	[CompilerGenerated]
	private GameFunctionType _0024pcA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024PcA;

	[CompilerGenerated]
	private List<int> _0024qcA;

	public GameFunctionType Source
	{
		[CompilerGenerated]
		get
		{
			return _0024pcA;
		}
		[CompilerGenerated]
		set
		{
			_0024pcA = value;
		}
	}

	public Dictionary<int, int> SourceExtInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PcA;
		}
		[CompilerGenerated]
		set
		{
			_0024PcA = value;
		}
	}

	public List<int> BufIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qcA;
		}
		[CompilerGenerated]
		set
		{
			_0024qcA = value;
		}
	}

	public WeaponOutSideEnhanceInstanceInfo()
	{
		SourceExtInfo = new Dictionary<int, int>();
		BufIds = new List<int>();
	}

	public WeaponOutSideEnhanceInstanceInfo(GameFunctionType p1)
	{
		Source = p1;
		SourceExtInfo = new Dictionary<int, int>();
		BufIds = new List<int>();
	}

	public WeaponOutSideEnhanceInstanceInfo _0024aGb()
	{
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = new WeaponOutSideEnhanceInstanceInfo(Source);
		foreach (KeyValuePair<int, int> item in SourceExtInfo)
		{
			weaponOutSideEnhanceInstanceInfo.SourceExtInfo.Add(item.Key, item.Value);
		}
		if (BufIds.Count > 0)
		{
			weaponOutSideEnhanceInstanceInfo.BufIds.AddRange(BufIds);
		}
		return weaponOutSideEnhanceInstanceInfo;
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo))
		{
			return false;
		}
		if (Source != weaponOutSideEnhanceInstanceInfo.Source)
		{
			return false;
		}
		if (!SourceExtInfo.DictionaryEquals(weaponOutSideEnhanceInstanceInfo.SourceExtInfo))
		{
			return false;
		}
		if (!BufIds.Equal(weaponOutSideEnhanceInstanceInfo.BufIds, p3: false))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
