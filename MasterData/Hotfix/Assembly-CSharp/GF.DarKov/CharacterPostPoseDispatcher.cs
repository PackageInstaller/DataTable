using System;
using UnityEngine;

namespace GF.DarKov;

[DefaultExecutionOrder(16000)]
public class CharacterPostPoseDispatcher : MonoBehaviour
{
	public Action AfterFinalPose;

	private void LateUpdate()
	{
		AfterFinalPose?.Invoke();
	}

	public CharacterPostPoseDispatcher()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
