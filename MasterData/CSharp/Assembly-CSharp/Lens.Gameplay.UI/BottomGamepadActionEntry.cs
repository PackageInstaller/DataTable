using System;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadActionEntry
{
	public enum EActiveField
	{
		InputKeyType,
		InputAxisType,
		SpecialType
	}

	public EActiveField activeField;

	public string inputKeyTypeName;

	public string inputAxisTypeName;

	public string specialTypeName;
}
