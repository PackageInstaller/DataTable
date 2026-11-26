using System;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageBindTrackTypeAttribute : Attribute
{
	public readonly Type trackType;

	public MontageBindTrackTypeAttribute(Type trackClass)
	{
		trackType = trackClass;
	}
}
