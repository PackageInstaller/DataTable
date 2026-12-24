namespace VGame.ModelView
{
	public struct DisplayCameraJumpEvent(int targetSlotIndex)
	{
		public readonly int TargetSlotIndex = targetSlotIndex;
	}
}
