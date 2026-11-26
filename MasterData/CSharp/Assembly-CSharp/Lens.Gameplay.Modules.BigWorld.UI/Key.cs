using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class Key
{
	public string name;

	public CombinationKey mainKey;

	public KeyCode secondarykey;

	public CombinationKey joystickCode;

	public EInputControlType inputType;

	public Key()
	{
	}

	public Key(KeyCode mainKeyCode)
	{
		mainKey = new CombinationKey();
		mainKey.key1 = mainKeyCode;
	}
}
