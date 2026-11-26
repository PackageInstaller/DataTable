using System;

namespace Lens.Framework.Managers;

[Serializable]
public class InputDispatchRuleConfigData
{
	public string keyName;

	public int keyType;

	public int group;

	public int policy;

	public bool enable = true;
}
