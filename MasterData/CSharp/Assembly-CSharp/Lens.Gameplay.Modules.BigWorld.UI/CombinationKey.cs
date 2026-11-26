using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class CombinationKey
{
	public KeyCode key1;

	public KeyCode key2;

	public bool IsButtonDown()
	{
		if (key1 == KeyCode.None)
		{
			return Input.GetKeyDown(key2);
		}
		if (key2 == KeyCode.None)
		{
			return Input.GetKeyDown(key1);
		}
		if (Input.GetKeyDown(key1))
		{
			return Input.GetKeyDown(key2);
		}
		return false;
	}

	public bool IsButtonUp()
	{
		if (key1 == KeyCode.None)
		{
			return Input.GetKeyUp(key2);
		}
		if (key2 == KeyCode.None)
		{
			return Input.GetKeyUp(key1);
		}
		if (Input.GetKeyUp(key1))
		{
			return Input.GetKeyUp(key2);
		}
		return false;
	}

	public bool IsButtonPress()
	{
		if (key1 == KeyCode.None)
		{
			return Input.GetKey(key2);
		}
		if (key2 == KeyCode.None)
		{
			return Input.GetKey(key1);
		}
		if (Input.GetKey(key1))
		{
			return Input.GetKey(key2);
		}
		return false;
	}
}
