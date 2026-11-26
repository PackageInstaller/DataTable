using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(LCaptureContainer))]
public class LCaptureContainerBinder : BinderBase
{
	public enum AttributeType
	{
		renderTexutreSize = 10000,
		enabled = 20003
	}

	public override void SetVector2(Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			LCaptureContainer lCaptureContainer = mono as LCaptureContainer;
			if (linkerType == 10000)
			{
				lCaptureContainer?.OnlyResetRtSize(value);
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LCaptureContainer lCaptureContainer = mono as LCaptureContainer;
			if (linkerType == 20003)
			{
				lCaptureContainer.enabled = value;
			}
		}
	}
}
