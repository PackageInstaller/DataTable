using System;
using LogEngine;
using UnityEngine;

namespace Framework.Model;

[Serializable]
public class Lgp
{
	public PIMILFHPNJI LgpType;

	public GameObject LgpObject;

	public Transform LgpTransform
	{
		get
		{
			if (!LgpObject)
			{
				LoggerHelper.Error($"LgpType:{LgpType} 尝试获取没有挂载节点的点位!");
				return null;
			}
			return LgpObject.transform;
		}
	}

	public Lgp MIAONEDPMMA()
	{
		return new Lgp
		{
			LgpType = LgpType,
			LgpObject = LgpObject
		};
	}

	public Lgp()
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
