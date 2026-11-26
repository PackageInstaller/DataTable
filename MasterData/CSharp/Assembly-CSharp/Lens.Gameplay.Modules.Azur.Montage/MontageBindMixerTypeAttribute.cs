using System;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageBindMixerTypeAttribute : Attribute
{
	public readonly Type mixerType;

	public MontageBindMixerTypeAttribute(Type mixerClass)
	{
		mixerType = mixerClass;
	}
}
