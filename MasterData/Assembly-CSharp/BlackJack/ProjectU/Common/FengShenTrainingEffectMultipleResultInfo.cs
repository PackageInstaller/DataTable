using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenTrainingEffectMultipleResultInfo
{
	[CompilerGenerated]
	private float _0024YfA;

	public Dictionary<FengShenTrainingPropertyType, int> FixedPropertyValue = new Dictionary<FengShenTrainingPropertyType, int>();

	[CompilerGenerated]
	private float _0024zfA;

	public float PropertyMultiple
	{
		[CompilerGenerated]
		get
		{
			return _0024YfA;
		}
		[CompilerGenerated]
		set
		{
			_0024YfA = value;
		}
	}

	public float CostMoraleMultiple
	{
		[CompilerGenerated]
		get
		{
			return _0024zfA;
		}
		[CompilerGenerated]
		set
		{
			_0024zfA = value;
		}
	}

	public void _0024dHb(float _1)
	{
		PropertyMultiple += _1;
	}

	public void _0024DHb(float _1)
	{
		CostMoraleMultiple += _1;
	}

	public void _0024eHb(FengShenTrainingPropertyType _1, int _1)
	{
		if (!FixedPropertyValue.TryGetValue(_1, out var _))
		{
			FixedPropertyValue.set_Item(_1, _1);
		}
		else
		{
			FixedPropertyValue.get_Item(_1) += _1;
		}
	}

	public void _0024EHb(IEnumerable<FengShenTrainingPropertyInfo> _1)
	{
		foreach (FengShenTrainingPropertyInfo item in _1)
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
