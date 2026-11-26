using Lens.Framework.UI;
using UnityEngine;

[Binder(typeof(LGuideMask))]
public class LGuideMaskBinder : BinderBase
{
	public enum AttributeType
	{
		bindData = 10011,
		play = 20003
	}

	public override void SetSystemObject(Object mono, int linkerType, object value, bool ignoreRefresh = false)
	{
		base.SetSystemObject(mono, linkerType, value, ignoreRefresh);
		if (!(mono as LGuideMask == null))
		{
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		LGuideMask lGuideMask = mono as LGuideMask;
		if (!(lGuideMask == null) && linkerType == 20003)
		{
			if (value)
			{
				lGuideMask.Play();
			}
			else
			{
				lGuideMask.Stop();
			}
		}
	}
}
