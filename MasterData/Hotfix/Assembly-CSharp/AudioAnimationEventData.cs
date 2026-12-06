using System;
using UnityEngine;

[Serializable]
public class AudioAnimationEventData
{
	public double time;

	public string functionName;

	public double floatParameter;

	public int intParameter;

	public string stringParameter;

	public AudioAnimationEventData(AnimationEvent ILCDDLDDHCM)
	{
		time = ILCDDLDDHCM.time;
		functionName = ILCDDLDDHCM.functionName;
		floatParameter = ILCDDLDDHCM.floatParameter;
		intParameter = ILCDDLDDHCM.intParameter;
		stringParameter = ILCDDLDDHCM.stringParameter;
	}

	public AnimationEvent DOMAOFAMFFH()
	{
		return new AnimationEvent
		{
			time = (float)time,
			functionName = functionName,
			floatParameter = (float)floatParameter,
			intParameter = intParameter,
			stringParameter = stringParameter
		};
	}

	public AudioAnimationEventData()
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
