using IWanna;
using UnityEngine;

public class LMMAEJEAJKB : HACCLGLOGIK
{
	public LMMAEJEAJKB()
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
		IWannaPlayerBlackboard wannaPlayerBlackboard = HLENOEFFOKD.LIDAOPJEMCN<IWannaPlayerBlackboard>();
		if (!(wannaPlayerBlackboard == null))
		{
			wannaPlayerBlackboard.AnimationProxy.PADJHECFOCO(PlayerAnimationStatus.Attack);
			wannaPlayerBlackboard.isShooting = true;
			wannaPlayerBlackboard.shootStartTime = Time.time;
		}
	}
}
