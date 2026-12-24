namespace VGame.FunctionView
{
	public static class DisplayCameraUtil
	{
		public static void JumpToSlot(int targetSlotIndex)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Warning((string)(ZString.Format((string)("[DisplayCameraUtil]EventDispatcher 不可用，跳转到槽位 {0} 失败"), (targetSlotIndex))));
					return;
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					num = ((eventDispatcherComponent == null) ? 2 : 1);
					break;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new DisplayCameraJumpEvent(targetSlotIndex)));
					return;
				}
			}
		}

		public static bool TryGetJumpableFlowSlot<TFlow>(out int slotIndex) where TFlow : LobbySlotFlow
		{
			slotIndex = -1;
			if (YIUIComponent.ClientScene == null)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			DisplayContext displayContext = DisplayUtility.GetActiveContext((Scene)(YIUIComponent.ClientScene));
			LobbySlotPlan lobbySlotPlan = ((displayContext != null) ? ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>() : null);
			if (lobbySlotPlan == null || lobbySlotPlan.AvatarTransitionRunning)
			{
				return (byte)(0) != 0;
			}
			if (!((DisplayContext)(displayContext)).HasPlayingCamera || DisplayCameraIndex.IsShow0((((DisplayContext)(displayContext)).PlayingCameraIndex)))
			{
				return (byte)(0) != 0;
			}
			if (!lobbySlotPlan.TryGetSlotByFlow<TFlow>(out slotIndex))
			{
				return (byte)(0) != 0;
			}
			return (((DisplayContext)(displayContext)).PlayingCameraSlots.Contains(slotIndex) ? 1 : 0) == 0;
		}
	}
}
