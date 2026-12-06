using System;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovNpcInstanceConfig
{
	[Header("【Identity】")]
	public uint instanceId;

	public uint templateId;

	[Header("【Transform】")]
	public Vector3 position;

	public Vector3 rotation;

	[Header("【Condition】")]
	public string spawnCondition;

	public string removeCondition;

	[Header("【Dialog】")]
	public string dialogList;

	[Header("【Store】")]
	public uint storeSubTag;

	public DarkovNpcInstanceConfig()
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
