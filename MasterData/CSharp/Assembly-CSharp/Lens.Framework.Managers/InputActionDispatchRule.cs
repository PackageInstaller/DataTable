using System;

namespace Lens.Framework.Managers;

[Serializable]
public class InputActionDispatchRule
{
	public string actionName;

	public string keyName;

	public int keyType;

	public string actionType;

	public string expectedControlType;

	public bool matched;

	public int group;

	public int policy;

	public int param;

	public bool enable = true;
}
