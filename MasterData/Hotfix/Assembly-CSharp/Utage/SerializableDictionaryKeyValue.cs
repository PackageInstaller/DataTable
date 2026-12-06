using System;
using UnityEngine;

namespace Utage;

[Serializable]
public abstract class SerializableDictionaryKeyValue
{
	[SerializeField]
	private string key;

	public string Key => key;

	public void InitKey(string key)
	{
		this.key = key;
	}

	protected SerializableDictionaryKeyValue()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
