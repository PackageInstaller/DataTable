using IWanna;
using UnityEngine;

public class EJKFMDAEFIA : HACCLGLOGIK
{
	public EJKFMDAEFIA()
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

	public void DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		LocomotionBlackboard locomotionBlackboard = HLENOEFFOKD.LIDAOPJEMCN<LocomotionBlackboard>();
		if (!(locomotionBlackboard == null))
		{
			if (Time.time - locomotionBlackboard.shootStartTime < locomotionBlackboard.shootAnimMinDuration)
			{
				locomotionBlackboard.move.x = 0f;
			}
			else if (Mathf.Abs(locomotionBlackboard.move.x) > 1E-06f)
			{
				locomotionBlackboard.isShooting = false;
			}
		}
	}
}
