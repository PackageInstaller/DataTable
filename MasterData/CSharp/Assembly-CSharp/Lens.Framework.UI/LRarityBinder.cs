using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LRarity))]
public class LRarityBinder : BinderBase
{
	public enum AttributeType
	{
		total = 10004,
		current = 20004,
		enabled = 30003
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			LRarity lRarity = mono as LRarity;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.total:
				lRarity.total = value;
				break;
			case AttributeType.current:
				lRarity.current = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LRarity lRarity = mono as LRarity;
			if (linkerType == 30003)
			{
				lRarity.enabled = value;
			}
		}
	}
}
