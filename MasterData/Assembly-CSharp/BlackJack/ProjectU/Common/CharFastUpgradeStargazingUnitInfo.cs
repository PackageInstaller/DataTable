using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharFastUpgradeStargazingUnitInfo : CharFastUpgradeUnitBaseInfo
{
	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024ucA;

	[CompilerGenerated]
	private readonly Dictionary<int, int> _0024UcA;

	public override int TargetLevel => 0;

	public Dictionary<int, int> CurBigStarInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ucA;
		}
	}

	public Dictionary<int, int> CurSmallStarInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024UcA;
		}
	}

	public CharFastUpgradeStargazingUnitInfo(CharacterFastUpgradeInfo _1)
		: base(_1)
	{
		_0024ucA = new Dictionary<int, int>();
		_0024UcA = new Dictionary<int, int>();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(Owner.CharId);
		if (configDataCharacterStargazingInfo != null)
		{
			for (int i = 0; i < configDataCharacterStargazingInfo.StarStepKey.Count; i++)
			{
				int key = configDataCharacterStargazingInfo.StarStepKey.get_Item(i);
				CurBigStarInfos.set_Item(key, 0);
			}
			for (int j = 0; j < configDataCharacterStargazingInfo.StepKey.Count; j++)
			{
				int key2 = configDataCharacterStargazingInfo.StepKey.get_Item(j);
				CurSmallStarInfos.set_Item(key2, 0);
			}
		}
	}

	public override int _0024qhd()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> curSmallStarInfo in CurSmallStarInfos)
		{
			num += ((curSmallStarInfo.Value >= 0) ? curSmallStarInfo.Value : 0);
		}
		foreach (KeyValuePair<int, int> curBigStarInfo in CurBigStarInfos)
		{
			num += ((curBigStarInfo.Value >= 0) ? curBigStarInfo.Value : 0);
		}
		return num;
	}

	public override int _0024Phd()
	{
		int num = 0;
		foreach (int item in Owner.TargetLevelConf.SStargazingLevel)
		{
			num += item;
		}
		foreach (int item2 in Owner.TargetLevelConf.BStargazingLevel)
		{
			num += item2;
		}
		return num;
	}

	public override bool _0024Qhd()
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(Owner.CharId) == null)
		{
			return false;
		}
		if (_0024dgb().Count > 0)
		{
			return true;
		}
		if (_0024egb().Count > 0)
		{
			return true;
		}
		return false;
	}

	public Dictionary<int, int> _0024dgb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(Owner.CharId);
		for (int i = 0; i < configDataCharacterStargazingInfo.StarStepKey.Count && i < Owner.TargetLevelConf.BStargazingLevel.Count; i++)
		{
			int key = configDataCharacterStargazingInfo.StarStepKey.get_Item(i);
			int num = CurBigStarInfos.get_Item(key);
			num = ((num >= 0) ? num : 0);
			if (num < Owner.TargetLevelConf.BStargazingLevel.get_Item(i))
			{
				dictionary.set_Item(key, Owner.TargetLevelConf.BStargazingLevel.get_Item(i) - num);
			}
		}
		return dictionary;
	}

	public Dictionary<int, int> _0024Dgb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(Owner.CharId);
		for (int i = 0; i < configDataCharacterStargazingInfo.StarStepKey.Count && i < Owner.TargetLevelConf.BStargazingLevel.Count; i++)
		{
			int key = configDataCharacterStargazingInfo.StarStepKey.get_Item(i);
			dictionary.set_Item(key, Owner.TargetLevelConf.BStargazingLevel.get_Item(i));
		}
		return dictionary;
	}

	public Dictionary<int, int> _0024egb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(Owner.CharId);
		for (int i = 0; i < configDataCharacterStargazingInfo.StepKey.Count && i < Owner.TargetLevelConf.SStargazingLevel.Count; i++)
		{
			int key = configDataCharacterStargazingInfo.StepKey.get_Item(i);
			int num = CurSmallStarInfos.get_Item(key);
			num = ((num >= 0) ? num : 0);
			if (num < Owner.TargetLevelConf.SStargazingLevel.get_Item(i))
			{
				dictionary.set_Item(key, Owner.TargetLevelConf.SStargazingLevel.get_Item(i) - num);
			}
		}
		return dictionary;
	}

	public Dictionary<int, int> _0024Egb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(Owner.CharId);
		for (int i = 0; i < configDataCharacterStargazingInfo.StepKey.Count && i < Owner.TargetLevelConf.SStargazingLevel.Count; i++)
		{
			int key = configDataCharacterStargazingInfo.StepKey.get_Item(i);
			dictionary.set_Item(key, Owner.TargetLevelConf.SStargazingLevel.get_Item(i));
		}
		return dictionary;
	}
}
