using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenTrainingEffectMultipleResultInfo
{
	[CompilerGenerated]
	private float _0024TFA;

	public Dictionary<FengShenTrainingPropertyType, int> FixedPropertyValue = new Dictionary<FengShenTrainingPropertyType, int>();

	[CompilerGenerated]
	private float _0024uFA;

	public float PropertyMultiple
	{
		[CompilerGenerated]
		get
		{
			return _0024TFA;
		}
		[CompilerGenerated]
		set
		{
			_0024TFA = value;
		}
	}

	public float CostMoraleMultiple
	{
		[CompilerGenerated]
		get
		{
			return _0024uFA;
		}
		[CompilerGenerated]
		set
		{
			_0024uFA = value;
		}
	}

	public void _0024Lib(float p1)
	{
		PropertyMultiple += p1;
	}

	public void _0024mib(float p1)
	{
		CostMoraleMultiple += p1;
	}

	public void _0024Mib(FengShenTrainingPropertyType p1, int p2)
	{
		if (!FixedPropertyValue.TryGetValue(p1, out var _))
		{
			FixedPropertyValue.set_Item(p1, p2);
		}
		else
		{
			FixedPropertyValue.get_Item(p1) += p2;
		}
	}

	public void _0024nib(IEnumerable<FengShenTrainingPropertyInfo> p1)
	{
		foreach (FengShenTrainingPropertyInfo item in p1)
		{
			if (!FixedPropertyValue.TryGetValue(item.Key, out var _))
			{
				FixedPropertyValue.set_Item(item.Key, item.Value);
			}
			else
			{
				FixedPropertyValue.get_Item(item.Key) += item.Value;
			}
		}
	}
}
