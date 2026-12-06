using System;
using System.Collections.Generic;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dExpressionFrameData : ScriptableObject
{
	[Serializable]
	public struct SerializableExpressionFrameData
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public float Value;
	}

	public SerializableExpressionFrameData[] FrameDatas;

	[SerializeField]
	public Dictionary<string, List<Vector3>> FrameData;

	public void LPGHBBNLIFA()
	{
		FrameData = new Dictionary<string, List<Vector3>>();
	}

	public CustomLive2dExpressionFrameData()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(string OJHGGPICBLG, List<Vector3> JDEPPHKMMHG)
	{
		if (FrameData.TryGetValue(OJHGGPICBLG, out var _))
		{
			Debug.LogError(" 重复的meshname ");
			return;
		}
		List<Vector3> list = new List<Vector3>();
		list.AddRange(JDEPPHKMMHG);
		FrameData.Add(OJHGGPICBLG, list);
	}
}
