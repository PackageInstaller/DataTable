namespace VGame.ModelView
{
	public struct DisplayEvent
	{
		public List<int> SlotIndices;

		public readonly DisplayEventType EventType;

		public DisplayEvent(DisplayEventType eventType, int[] slotIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					EventType = eventType;
					SlotIndices = new List<int>();
					if (slotIndex != null)
					{
						break;
					}
					return;
				case 0:
					SlotIndices.AddRange(slotIndex);
					return;
				}
				num = 0;
			}
		}
	}
}
