using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DataStruct;

public class WeaponOutSideEnhanceInfo
{
	public GameFunctionType Source { get; set; }

	public Dictionary<int, int> SourceExtInfo { get; set; }

	public List<int> BufIds { get; set; }

	public static WeaponOutSideEnhanceInfo BuildFromFaBao(int _1, int _1, int _1)
	{
		return new WeaponOutSideEnhanceInfo(GameFunctionType.GameFunctionType_FaBao)
		{
			SourceExtInfo = 
			{
				{
					WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId,
					_1
				},
				{
					WeaponOutSideEnhanceExtKey.FaBaoEnhance_Level,
					_1
				},
				{
					WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId,
					_1
				}
			}
		};
	}

	public static WeaponOutSideEnhanceInfo BuildFromInstance(WeaponOutSideEnhanceInstanceInfo _1)
	{
		WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = new WeaponOutSideEnhanceInfo(_1.Source);
		foreach (KeyValuePair<int, int> item in _1.SourceExtInfo)
		{
			weaponOutSideEnhanceInfo.SourceExtInfo.Add(item.Key, item.Value);
		}
		if (_1.BufIds.Count > 0)
		{
			weaponOutSideEnhanceInfo.BufIds.AddRange(_1.BufIds);
		}
		return weaponOutSideEnhanceInfo;
	}

	public WeaponOutSideEnhanceInfo(GameFunctionType _1)
	{
		Source = _1;
		SourceExtInfo = new Dictionary<int, int>();
		BufIds = new List<int>();
	}

	public WeaponOutSideEnhanceInfo Copy()
	{
		WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = new WeaponOutSideEnhanceInfo(Source);
		foreach (KeyValuePair<int, int> item in SourceExtInfo)
		{
			weaponOutSideEnhanceInfo.SourceExtInfo.Add(item.Key, item.Value);
		}
		if (BufIds.Count > 0)
		{
			weaponOutSideEnhanceInfo.BufIds.AddRange(BufIds);
		}
		return weaponOutSideEnhanceInfo;
	}

	public WeaponOutSideEnhanceInstanceInfo ToWeaponInstanceInfo()
	{
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = new WeaponOutSideEnhanceInstanceInfo(GameFunctionType.GameFunctionType_FaBao);
		foreach (KeyValuePair<int, int> item in SourceExtInfo)
		{
			weaponOutSideEnhanceInstanceInfo.SourceExtInfo.set_Item(item.Key, item.Value);
		}
		weaponOutSideEnhanceInstanceInfo.BufIds.AddRange(BufIds);
		return weaponOutSideEnhanceInstanceInfo;
	}
}
