using System;

namespace Lens.Framework.UI;

[Serializable]
public class StaticTextKeyPair
{
	public string key;

	public string value;

	public StaticTextKeyPair(string key, string value)
	{
		this.key = key;
		this.value = value;
	}
}
