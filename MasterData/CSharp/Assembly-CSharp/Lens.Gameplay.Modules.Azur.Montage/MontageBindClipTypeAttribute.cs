using System;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageBindClipTypeAttribute : Attribute
{
	public readonly Type clipType;

	public MontageBindClipTypeAttribute(Type clipClass)
	{
		clipType = clipClass;
	}
}
