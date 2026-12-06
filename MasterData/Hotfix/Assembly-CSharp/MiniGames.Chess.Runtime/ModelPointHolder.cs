using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace MiniGames.Chess.Runtime;

[DefaultMember("Item")]
public class ModelPointHolder : MonoBehaviour
{
	[Serializable]
	public class ModelPoint
	{
		public string key;

		public Transform node;

		public ModelPoint()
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

	public List<ModelPoint> points = new List<ModelPoint>();

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public Transform JOKJKBCBJAG(string JJHIEGJDPCP)
	{
		foreach (ModelPoint point in points)
		{
			if (point.key == JJHIEGJDPCP)
			{
				return point.node;
			}
		}
		return null;
	}
}
