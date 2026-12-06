using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public class TransitionData
{
	[HideInInspector]
	[SerializeField]
	public int id;

	public string toState;

	[SerializeField]
	[HideInInspector]
	public string fromState;

	public float duration;

	public bool hasExitTime;

	public float exitTime;

	public List<ConditionData> conditions;

	public TransitionData()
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
