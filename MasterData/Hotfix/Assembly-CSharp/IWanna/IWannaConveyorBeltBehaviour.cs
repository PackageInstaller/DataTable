namespace IWanna;

public class IWannaConveyorBeltBehaviour : IWannaCommonBehaviour
{
	private void EFFJNEAHKPH(CBBFMNPDMID FJIJPJEHALB)
	{
		IWannaConveyorBeltBlackboard wannaConveyorBeltBlackboard = LIDAOPJEMCN<IWannaConveyorBeltBlackboard>();
		if (!(wannaConveyorBeltBlackboard == null) && FJIJPJEHALB != null)
		{
			wannaConveyorBeltBlackboard.moveSpeed = FJIJPJEHALB.AKCLENMNPLF;
			if (wannaConveyorBeltBlackboard.conveyorBeltMover != null)
			{
				wannaConveyorBeltBlackboard.conveyorBeltMover.moveSpeed = FJIJPJEHALB.AKCLENMNPLF;
			}
		}
	}

	public override void HBLIGMPPIDN(MENFPKLIBDM IPGDKGJKDNO)
	{
		base.HBLIGMPPIDN(IPGDKGJKDNO);
		PNPHMCOCELJ nLCEOGLCJCH = IPGDKGJKDNO.NLCEOGLCJCH;
		if (nLCEOGLCJCH == PNPHMCOCELJ.SetBeltSpeed)
		{
			EFFJNEAHKPH(IPGDKGJKDNO as CBBFMNPDMID);
		}
	}

	public IWannaConveyorBeltBehaviour()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public unsafe override void DHOKOFBGMEO()
	{
		//IL_0004: Expected F4, but got I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(float*)(nint)/*Error near IL_0004: Stack underflow*/ = checked((sbyte)/*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
