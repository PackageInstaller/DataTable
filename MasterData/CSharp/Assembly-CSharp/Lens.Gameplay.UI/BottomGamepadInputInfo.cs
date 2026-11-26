using System;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadInputInfo
{
	public enum EActiveField
	{
		InputKeyType,
		InputAxisType,
		SpecialType
	}

	public EActiveField activeField;

	[EnumString(typeof(EInputKeyType))]
	public string inputKeyTypeName;

	[EnumString(typeof(InputManager.EInputAxisType))]
	public string inputAxisTypeName;

	public string specialTypeName;
}
