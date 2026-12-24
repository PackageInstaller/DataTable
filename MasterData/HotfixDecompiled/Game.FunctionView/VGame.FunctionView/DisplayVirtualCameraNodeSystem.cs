namespace VGame.FunctionView
{
	public static class DisplayVirtualCameraNodeSystem
	{
		public static void OnEvent(this DisplayVirtualCameraNode self, DisplayEvent displayEvent)
		{
			TraceRt.ViewEnter((59787972));
			DisplayVirtualCameraNodeHandler displayVirtualCameraNodeHandler = ((Node)(self)).GetHandler<DisplayVirtualCameraNodeHandler>();
			TraceRt.ViewExit();
			((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).OnEvent((DisplayVirtualCameraNode)(self), (displayEvent));
		}

		public static void OnJump(this DisplayVirtualCameraNode self, DisplayCameraJumpEvent jumpEvent)
		{
			TraceRt.ViewEnter((ExprUtility.Multiply((2076424001), (-169099705))));
			DisplayVirtualCameraNodeHandler displayVirtualCameraNodeHandler = ((Node)(self)).GetHandler<DisplayVirtualCameraNodeHandler>();
			TraceRt.ViewExit();
			((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).OnJump((DisplayVirtualCameraNode)(self), (jumpEvent));
		}

		public static void OnStop(this DisplayVirtualCameraNode self, DisplayCameraStopEvent stopEvent)
		{
			TraceRt.ViewEnter((475818572));
			DisplayVirtualCameraNodeHandler displayVirtualCameraNodeHandler = ((Node)(self)).GetHandler<DisplayVirtualCameraNodeHandler>();
			TraceRt.ViewExit();
			((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).OnStop((DisplayVirtualCameraNode)(self), (stopEvent));
		}

		public static void OnSettle(this DisplayVirtualCameraNode self, DisplayCameraSettleEvent settleEvent)
		{
			TraceRt.ViewEnter((212744802));
			DisplayVirtualCameraNodeHandler displayVirtualCameraNodeHandler = ((Node)(self)).GetHandler<DisplayVirtualCameraNodeHandler>();
			TraceRt.ViewExit();
			((DisplayVirtualCameraNodeHandler)(displayVirtualCameraNodeHandler)).OnSettle((DisplayVirtualCameraNode)(self), (settleEvent));
		}
	}
}
