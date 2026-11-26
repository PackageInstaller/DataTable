using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI;

public class AreaKeyBinding
{
	public string pageName;

	public string areaName;

	public EInputKeyType keyType;

	public List<InputManager.KeyCallback> keyCallbacks = new List<InputManager.KeyCallback>();

	public InputManager.KeyCallback inputManagerCallback;
}
