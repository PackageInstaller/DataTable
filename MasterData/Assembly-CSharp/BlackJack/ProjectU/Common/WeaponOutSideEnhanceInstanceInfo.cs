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
	private GameFunctionType _0024uBA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024UBA;

	[CompilerGenerated]
	private List<int> _0024vBA;

	public GameFunctionType Source
	{
		[CompilerGenerated]
		get
		{
			return _0024uBA;
		}
		[CompilerGenerated]
		set
		{
			_0024uBA = value;
		}
	}

	public Dictionary<int, int> SourceExtInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024UBA;
		}
		[CompilerGenerated]
		set
		{
			_0024UBA = value;
		}
	}

	public List<int> BufIds
	{
		[CompilerGenerated]
		get
		{
			return _0024vBA;
		}
		[CompilerGenerated]
		set
		{
			_0024vBA = value;
		}
	}

	public WeaponOutSideEnhanceInstanceInfo()
	{
		SourceExtInfo = new Dictionary<int, int>();
		BufIds = new List<int>();
	}

	public WeaponOutSideEnhanceInstanceInfo(GameFunctionType _1)
	{
		Source = _1;
		SourceExtInfo = new Dictionary<int, int>();
		BufIds = new List<int>();
	}

	public WeaponOutSideEnhanceInstanceInfo _0024RFb()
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

	public override bool Equals(object _1)
	{
		if (!(_1 is WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo))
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
		if (!BufIds.Equal(weaponOutSideEnhanceInstanceInfo.BufIds, _1: false))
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
